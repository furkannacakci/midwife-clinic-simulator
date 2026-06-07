using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using MidwifeClinic.Input;
using MidwifeClinic.Player;

namespace MidwifeClinic.Clinical
{
    public sealed class Patient : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 1.8f;
        [SerializeField] private Transform destination;
        [SerializeField] private Renderer bodyRenderer;
        [SerializeField] private TextMesh label;
        [SerializeField] private SpriteRenderer progressRing;
        [SerializeField] private TextMesh progressText;
        [SerializeField] private NavMeshAgent navAgent;
        [SerializeField] private GameObject deliveryModelPrefab;
        [SerializeField] private float maxPatience = 100f;
        [SerializeField] private TextMesh patienceText;

        private bool destinationIsReception;
        private bool destinationIsRoom;
        private bool destinationIsWaitingArea;
        private bool treatmentFollowUpActive;
        private bool usingNavMesh;
        private bool modelWalkingActive;
        private bool crisisResolved;
        private bool furkanHelpRequested;
        private float patience;
        private float nextPatienceComplaintAt = 55f;
        private float nextAttackDamageAt;
        private float attackComposure;
        private float nextDefenseAttemptAt;
        private float nextPunchAt;
        private float nextKickAt;
        private float complainingUntil;
        private readonly List<Vector3> pathPoints = new();
        private int pathIndex;

        // Shared corridor spine used when NavMesh is unavailable
        private static readonly Vector3 EntranceLobby  = new Vector3( 0f, 0f, -13f);
        private static readonly Vector3 LobbyCenter    = new Vector3( 0f, 0f,  -6f);
        private static readonly Vector3 CorridorCenter = new Vector3( 0f, 0f,   4f);
        private float procedureDuration;
        private float procedureElapsed;
        private int pendingPayment;
        private string pendingPaymentReason;
        private Vector3 visualBaseScale;
        private Vector3 visualBaseLocalPosition;
        private bool waitingSeatPoseActive;
        private Transform visualRoot;
        private GameObject specialModelInstance;
        private Animator specialModelAnimator;
        private int specialWalkStateHash;
        private GameObject procedureVisual;
        private GameObject resultVisual;
        private const float MinX = -17.4f;
        private const float MaxX = 17.4f;
        private const float MinZ = -17.6f;
        private const float MaxZ = 15.4f;

        public ClinicalCase Case { get; private set; }
        public Transform Destination => destination;
        public RoomType CurrentTargetRoom => treatmentFollowUpActive ? RoomType.Treatment : Case.TargetRoom;
        public ProcedureType CurrentProcedure => treatmentFollowUpActive ? ProcedureType.Treatment : Case.RequiredProcedure;
        public float CurrentProcedureDuration => treatmentFollowUpActive ? Case.TreatmentDuration : Case.ProcedureDuration;
        public int CurrentPayment => treatmentFollowUpActive ? Case.TreatmentPayment : Case.Payment;
        public string CurrentResultMessage => treatmentFollowUpActive ? Case.TreatmentResultMessage : Case.ResultMessage;
        public bool NeedsTreatmentFollowUp => !treatmentFollowUpActive && Case.NeedsTreatmentAfterResult;
        public bool IsWaitingAtReception { get; private set; }
        public bool IsResolved { get; private set; }
        public PatientState State { get; private set; }
        public float Patience01 => maxPatience <= 0f ? 1f : Mathf.Clamp01(patience / maxPatience);
        public bool IsIrritated => Patience01 <= 0.35f;
        public bool IsReadyForProcedure => State == PatientState.WaitingForProcedure;
        public bool IsInProcedure => State == PatientState.InProcedure;
        public bool IsWaitingForPayment => State == PatientState.WaitingForPayment;
        public int PendingPayment => pendingPayment;
        public string PendingPaymentReason => pendingPaymentReason;

        public void Initialize(ClinicalCase clinicalCase, Transform receptionPoint)
        {
            Case = clinicalCase;
            IsWaitingAtReception = false;
            IsResolved = false;
            State = PatientState.WalkingToReception;
            treatmentFollowUpActive = false;
            procedureDuration = 0f;
            procedureElapsed = 0f;
            pendingPayment = 0;
            pendingPaymentReason = string.Empty;
            patience = maxPatience;
            nextPatienceComplaintAt = 55f;
            crisisResolved = false;
            furkanHelpRequested = false;
            nextAttackDamageAt = 0f;
            attackComposure = 0f;
            nextDefenseAttemptAt = 0f;
            nextPunchAt = 0f;
            nextKickAt = 0f;
            complainingUntil = 0f;
            visualRoot = transform.Find("Visual");
            if (visualRoot != null)
            {
                visualBaseScale = visualRoot.localScale;
                visualBaseLocalPosition = visualRoot.localPosition;
            }

            ApplyAppearance();
            ConfigureNavAgent();
            SetReceptionDestination(receptionPoint);
            name = $"Patient_{clinicalCase.PatientName}_{clinicalCase.Gender}";
        }

        public void SetDestination(Transform target)
        {
            SetPathDestination(target, null);
        }

        public void SendToWaitingArea(Transform waitingPoint, IReadOnlyList<Vector3> path)
        {
            RestoreWaitingSeatPose();
            destination = waitingPoint;
            destinationIsReception = false;
            destinationIsRoom = false;
            destinationIsWaitingArea = true;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToWaitingArea;
            SetPath(path);
            MoveToDestination();
        }

        /// <summary>Send patient to a room, routing through safe corridor waypoints to avoid walls.</summary>
        public void SetRoomDestination(Transform waitingPoint, RoomType roomType)
        {
            RestoreWaitingSeatPose();
            destination = waitingPoint;
            destinationIsReception = false;
            destinationIsRoom = true;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToRoom;

            if (!usingNavMesh)
            {
                SetPath(BuildRoomPath(transform.position, roomType, waitingPoint.position));
            }
            else
            {
                SetPath(null);
            }
            MoveToDestination();
        }

        public void SetPathDestination(Transform target, IReadOnlyList<Vector3> path)
        {
            RestoreWaitingSeatPose();
            destination = target;
            destinationIsReception = false;
            destinationIsRoom = true;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToRoom;
            SetPath(path);
            MoveToDestination();
        }

        public void SendToRoom(Transform target, IReadOnlyList<Vector3> path)
        {
            SetPathDestination(target, path);
        }

        public void SetReceptionDestination(Transform target)
        {
            RestoreWaitingSeatPose();
            if (destination == target && IsWaitingAtReception)
            {
                return;
            }

            destination = target;
            destinationIsReception = true;
            destinationIsRoom = false;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToReception;

            if (!usingNavMesh)
            {
                SetPath(BuildReceptionPath(transform.position, target.position));
            }
            else
            {
                SetPath(null);
            }
            MoveToDestination();
        }

        private static List<Vector3> BuildReceptionPath(Vector3 from, Vector3 receptionPos)
        {
            return new List<Vector3>
            {
                EntranceLobby,
                new Vector3(receptionPos.x, 0f, receptionPos.z - 2f),
            };
        }

        private static List<Vector3> BuildRoomPath(Vector3 from, RoomType roomType, Vector3 waitingPoint)
        {
            List<Vector3> path = new();

            // If starting near entrance, pass through lobby first
            if (from.z < LobbyCenter.z)
            {
                path.Add(LobbyCenter);
            }

            // Corridor spine
            path.Add(CorridorCenter);

            // Lateral step: move to room's X while staying on corridor Z (avoids cutting through walls)
            path.Add(new Vector3(waitingPoint.x, 0f, CorridorCenter.z));

            // Room doorway (just outside front wall)
            path.Add(new Vector3(waitingPoint.x, 0f, waitingPoint.z - 1.2f));

            // Final waiting point
            path.Add(new Vector3(waitingPoint.x, 0f, waitingPoint.z));
            return path;
        }

        public void MarkWaitingAtReception()
        {
            IsWaitingAtReception = true;
            State = PatientState.WaitingAtReception;
        }

        public void SendToPayment(Transform paymentPoint, IReadOnlyList<Vector3> path, int amount, string reason)
        {
            DestroyIfExists(resultVisual);
            pendingPayment += Mathf.Max(0, amount);
            pendingPaymentReason = reason;
            destination = paymentPoint;
            destinationIsReception = false;
            destinationIsRoom = false;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToPayment;
            SetPath(path);
            MoveToDestination();
        }

        public int CollectPayment()
        {
            int amount = pendingPayment;
            pendingPayment = 0;
            return amount;
        }

        public int AdjustPaymentByPatience(int baseAmount)
        {
            float multiplier = Mathf.Lerp(0.65f, 1.25f, Patience01);
            return Mathf.Max(1, Mathf.RoundToInt(baseAmount * multiplier));
        }

        public void ApplyPatiencePenalty(float amount, string reason)
        {
            patience = Mathf.Max(0f, patience - Mathf.Max(0f, amount));
            if (label != null && Case != null && !string.IsNullOrWhiteSpace(reason))
            {
                label.text = $"{Case.PatientName}\n{reason}";
            }
            UpdatePatienceText();
        }

        public void SendToExit(Transform exitPoint)
        {
            DestroyIfExists(resultVisual);
            destination = exitPoint;
            destinationIsReception = false;
            destinationIsRoom = false;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.WalkingToExit;
            SetPath(BuildExitPath(exitPoint.position));
            MoveToDestination();
        }

        public void ResolveAttackByFurkan(Transform exitPoint)
        {
            DestroyIfExists(procedureVisual);
            DestroyIfExists(resultVisual);
            crisisResolved = true;
            furkanHelpRequested = true;
            SetProgressVisible(false);
            if (label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\nEtkisiz";
            }

            if (exitPoint != null)
            {
                SendToExit(exitPoint);
            }
            else
            {
                State = PatientState.Neutralized;
                MarkResolved();
            }

            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            progression?.AddSatisfaction(5);
            ClinicHUDResult("Furkan saldiran hastayi etkisizlestirdi.");
        }

        private static List<Vector3> BuildExitPath(Vector3 exitPoint)
        {
            return new List<Vector3>
            {
                LobbyCenter,
                EntranceLobby,
                new Vector3(exitPoint.x, 0f, exitPoint.z)
            };
        }

        public void BeginProcedure(float duration)
        {
            BeginProcedure(duration, CurrentProcedure, null);
        }

        public void BeginProcedure(float duration, ProcedureType procedureType, Transform station)
        {
            procedureDuration = Mathf.Max(0.1f, duration);
            procedureElapsed = 0f;
            State = PatientState.InProcedure;
            if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                navAgent.ResetPath();
            }

            ApplyProcedurePose(procedureType, station);
            CreateProcedureVisual(procedureType, station);
            SetProgressVisible(true);
        }

        public bool TickProcedure(float deltaTime)
        {
            if (State != PatientState.InProcedure)
            {
                return false;
            }

            procedureElapsed = Mathf.Min(procedureDuration, procedureElapsed + Mathf.Max(0f, deltaTime));
            return procedureElapsed >= procedureDuration;
        }

        public bool TryCompleteProcedure()
        {
            if (State != PatientState.InProcedure || procedureElapsed < procedureDuration)
            {
                return false;
            }

            State = PatientState.WaitingForDischarge;
            CreateResultVisual(CurrentProcedure);
            RestoreProcedurePose();
            SetProgressVisible(false);
            return true;
        }

        public void BeginTreatmentFollowUp()
        {
            treatmentFollowUpActive = true;
            State = PatientState.WalkingToRoom;
            SetProgressVisible(false);
        }

        public float ProcedureProgress01
        {
            get
            {
                if (State != PatientState.InProcedure || procedureDuration <= 0f)
                {
                    return 0f;
                }

                return Mathf.Clamp01(procedureElapsed / procedureDuration);
            }
        }

        public void MarkResolved()
        {
            DestroyIfExists(procedureVisual);
            DestroyIfExists(resultVisual);
            IsResolved = true;
            IsWaitingAtReception = false;
            State = PatientState.Discharged;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (destination == null || IsResolved)
            {
                return;
            }

            if (State == PatientState.Complaining)
            {
                TickComplaining();
                TickPatience();
                AnimateWalk(Vector3.zero);
                return;
            }

            if (State == PatientState.AttackingBegum)
            {
                TickAttack();
                UpdatePatienceText();
                return;
            }

            Vector3 current = transform.position;
            Vector3 direction = Vector3.zero;

            // Re-check NavMesh each frame in case it was baked after spawn
            if (!usingNavMesh && navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                usingNavMesh = true;
                MoveToDestination(); // Set destination now that NavMesh is ready
            }

            if (usingNavMesh && navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                if (destination != null && (!navAgent.hasPath || navAgent.remainingDistance <= navAgent.stoppingDistance + 0.1f) && Vector3.Distance(transform.position, destination.position) > 0.5f)
                {
                    navAgent.SetDestination(destination.position);
                }

                if (!navAgent.pathPending && navAgent.remainingDistance > navAgent.stoppingDistance)
                {
                    direction = navAgent.desiredVelocity;
                    direction.y = 0f;
                }
            }
            else
            {
                // Fallback waypoint mode: move through pathPoints then to destination
                Vector3 target = GetCurrentMoveTarget();
                target.y = current.y;

                direction = target - current;
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.position = Vector3.MoveTowards(current, target, moveSpeed * Time.deltaTime);
                }

                AvoidOtherPatients();
                KeepInsideClinic();

                // Advance waypoint
                if (direction.sqrMagnitude > 0f && Vector3.Distance(transform.position, target) <= 0.22f)
                {
                    if (pathIndex < pathPoints.Count)
                    {
                        pathIndex++;
                    }
                }
            }

            // Rotation
            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up),
                    Time.deltaTime * 8f);
            }

            // Arrival checks (both modes)
            float distToDest = Vector3.Distance(transform.position, destination.position);
            bool reachedDestination = distToDest <= 0.35f;

            if (usingNavMesh && navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                reachedDestination = !navAgent.pathPending && navAgent.remainingDistance <= navAgent.stoppingDistance + 0.1f;
            }

            if (destinationIsReception && reachedDestination)
            {
                MarkWaitingAtReception();
            }

            if (destinationIsRoom && reachedDestination)
            {
                State = PatientState.WaitingForProcedure;
                destinationIsRoom = false;
            }

            if (destinationIsWaitingArea && reachedDestination)
            {
                State = PatientState.WaitingForRoom;
                destinationIsWaitingArea = false;
                ApplyWaitingSeatPose();
            }

            if (State == PatientState.WalkingToPayment && reachedDestination)
            {
                State = PatientState.WaitingForPayment;
            }

            if (State == PatientState.WalkingToExit && reachedDestination)
            {
                MarkResolved();
            }

            UpdateProcedureVisuals();
            TickPatience();
            AnimateWalk(direction);
        }

        private void ApplyAppearance()
        {
            ConfigureSpecialModel();

            if (bodyRenderer != null && Case != null)
            {
                Color color = Case.Gender == PatientGender.Female
                    ? new Color(Random.Range(0.75f, 1f), Random.Range(0.35f, 0.7f), Random.Range(0.55f, 0.95f))
                    : new Color(Random.Range(0.2f, 0.55f), Random.Range(0.45f, 0.8f), Random.Range(0.75f, 1f));
                bodyRenderer.material.color = color;
            }

            if (label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\n{Case.Gender}";
            }
            UpdatePatienceText();
        }

        private void AnimateWalk(Vector3 direction)
        {
            bool moving = direction.sqrMagnitude > 0.01f && State != PatientState.InProcedure;
            SetSpecialModelWalking(moving);

            if (waitingSeatPoseActive || visualRoot == null || visualBaseScale == Vector3.zero)
            {
                return;
            }

            float bob = moving ? Mathf.Sin(Time.time * 10f) * 0.04f : 0f;
            visualRoot.localScale = visualBaseScale + new Vector3(0f, bob, 0f);
        }

        private void ApplyWaitingSeatPose()
        {
            if (destination != null)
            {
                transform.position = destination.position;
                transform.rotation = destination.rotation;
            }

            waitingSeatPoseActive = true;
            SetSpecialModelWalking(false);

            if (visualRoot != null && visualBaseScale != Vector3.zero)
            {
                visualRoot.localPosition = visualBaseLocalPosition + new Vector3(0f, -0.38f, 0.72f);
                visualRoot.localScale = new Vector3(visualBaseScale.x * 0.92f, visualBaseScale.y * 0.62f, visualBaseScale.z * 1.08f);
            }
        }

        private void RestoreWaitingSeatPose()
        {
            if (!waitingSeatPoseActive)
            {
                return;
            }

            waitingSeatPoseActive = false;
            if (visualRoot != null && visualBaseScale != Vector3.zero)
            {
                visualRoot.localPosition = visualBaseLocalPosition;
                visualRoot.localScale = visualBaseScale;
            }
        }

        private void ConfigureSpecialModel()
        {
            bool useDeliveryModel = Case != null && Case.TargetRoom == RoomType.Delivery && deliveryModelPrefab != null;

            if (specialModelInstance != null)
            {
                Destroy(specialModelInstance);
                specialModelInstance = null;
                specialModelAnimator = null;
                specialWalkStateHash = 0;
                modelWalkingActive = false;
            }

            if (visualRoot != null)
            {
                visualRoot.gameObject.SetActive(!useDeliveryModel);
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.enabled = !useDeliveryModel;
            }

            if (!useDeliveryModel)
            {
                return;
            }

            specialModelInstance = Instantiate(deliveryModelPrefab, transform);
            specialModelInstance.name = "Delivery Patient Model";
            specialModelInstance.SetActive(true);
            specialModelInstance.transform.localPosition = Vector3.zero;
            specialModelInstance.transform.localRotation = Quaternion.identity;
            specialModelInstance.transform.localScale = Vector3.one * 0.92f;
            RemoveModelColliders(specialModelInstance);

            specialModelAnimator = specialModelInstance.GetComponentInChildren<Animator>(true);
            if (specialModelAnimator == null)
            {
                return;
            }

            specialModelAnimator.applyRootMotion = false;
            specialModelAnimator.speed = 0f;
            specialModelAnimator.Rebind();
            specialModelAnimator.Update(0f);
            specialWalkStateHash = specialModelAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        }

        private void SetSpecialModelWalking(bool walking)
        {
            if (specialModelAnimator == null || !specialModelAnimator.isActiveAndEnabled)
            {
                return;
            }

            if (modelWalkingActive == walking)
            {
                KeepSpecialModelLooping();
                return;
            }

            modelWalkingActive = walking;
            if (walking)
            {
                specialModelAnimator.speed = 1f;
                if (specialWalkStateHash != 0)
                {
                    specialModelAnimator.Play(specialWalkStateHash, 0, 0f);
                }
                return;
            }

            specialModelAnimator.speed = 0f;
            specialModelAnimator.Rebind();
            specialModelAnimator.Update(0f);
            specialWalkStateHash = specialModelAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        }

        private void KeepSpecialModelLooping()
        {
            if (!modelWalkingActive || specialModelAnimator == null || !specialModelAnimator.isActiveAndEnabled || specialWalkStateHash == 0)
            {
                return;
            }

            AnimatorStateInfo stateInfo = specialModelAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.length > 0.01f && stateInfo.normalizedTime >= 0.98f)
            {
                specialModelAnimator.Play(specialWalkStateHash, 0, 0f);
            }
        }

        private static void RemoveModelColliders(GameObject instance)
        {
            Collider[] colliders = instance.GetComponentsInChildren<Collider>(true);
            foreach (Collider collider in colliders)
            {
                Destroy(collider);
            }
        }

        private void UpdateProcedureVisuals()
        {
            if (progressRing == null)
            {
                return;
            }

            if (State == PatientState.InProcedure)
            {
                float progress = ProcedureProgress01;
                progressRing.transform.localScale = Vector3.one * 1.05f;
                progressRing.color = Color.Lerp(new Color(1f, 0.55f, 0.2f), new Color(0.35f, 1f, 0.45f), progress);
                if (progressText != null)
                {
                    progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
                }
            }
            else if (State == PatientState.WaitingForProcedure)
            {
                if (progressText != null)
                {
                    progressText.text = "Bekliyor";
                }
            }

            Camera camera = Camera.main;
            if (camera != null)
            {
                progressRing.transform.LookAt(camera.transform);
                progressRing.transform.Rotate(0f, 180f, 0f);
                if (progressText != null)
                {
                    progressText.transform.LookAt(camera.transform);
                    progressText.transform.Rotate(0f, 180f, 0f);
                }
            }

            UpdatePatienceText();
        }

        private void TickPatience()
        {
            if (State == PatientState.InProcedure || State == PatientState.WalkingToPayment ||
                State == PatientState.WaitingForPayment || State == PatientState.WalkingToExit ||
                State == PatientState.Discharged)
            {
                UpdatePatienceText();
                return;
            }

            float drain = State switch
            {
                PatientState.WaitingForRoom => 2.1f,
                PatientState.WaitingForProcedure => 2.6f,
                PatientState.WaitingAtReception => 1.8f,
                _ => 0.55f
            };

            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            float multiplier = progression != null ? progression.PatienceDrainMultiplier : 1f;
            patience = Mathf.Max(0f, patience - drain * multiplier * Time.deltaTime);
            if (patience <= nextPatienceComplaintAt && label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\nCok bekledim!";
                nextPatienceComplaintAt -= 25f;
            }

            if (patience <= 0f && !crisisResolved)
            {
                TriggerPatienceCrisis();
                return;
            }

            UpdatePatienceText();
        }

        private void TriggerPatienceCrisis()
        {
            crisisResolved = true;
            SetProgressVisible(false);

            ClinicRoomRegistry registry = FindObjectOfType<ClinicRoomRegistry>();
            registry?.ReleaseRoom(CurrentTargetRoom, this);

            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            progression?.AddSatisfaction(-8);

            bool attacks = Random.value < 0.35f;
            if (!attacks)
            {
                State = PatientState.Complaining;
                destinationIsReception = false;
                destinationIsRoom = false;
                destinationIsWaitingArea = false;
                IsWaitingAtReception = false;
                complainingUntil = Time.time + 6f;
                if (label != null && Case != null)
                {
                    label.text = $"{Case.PatientName}\n{RandomComplaintLine()}";
                }
                ClinicHUDMessage($"{Case.PatientName} sinirlendi ve soyleniyor.");
                return;
            }

            BeginAttack();
        }

        private void TickComplaining()
        {
            if (Time.time < complainingUntil)
            {
                return;
            }

            ClinicRoomRegistry registry = FindObjectOfType<ClinicRoomRegistry>();
            if (registry != null && registry.ExitPoint != null)
            {
                SendToExit(registry.ExitPoint);
            }
            else
            {
                MarkResolved();
            }
        }

        private void BeginAttack()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                State = PatientState.Complaining;
                complainingUntil = Time.time + 4f;
                return;
            }

            destination = player.transform;
            destinationIsReception = false;
            destinationIsRoom = false;
            destinationIsWaitingArea = false;
            IsWaitingAtReception = false;
            State = PatientState.AttackingBegum;
            attackComposure = 100f;
            nextDefenseAttemptAt = 0f;
            nextPunchAt = 0f;
            nextKickAt = 0f;
            SetPath(null);
            if (label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\nSaldirganlasti!";
            }
            ClinicHUDResult("Dikkat! Hasta Begum'e saldiriyor. Yumruk: E, Tekme: T.");

            FurkanVisitController furkan = FindObjectOfType<FurkanVisitController>();
            if (furkan != null && furkan.RequestHelpAgainst(this))
            {
                furkanHelpRequested = true;
            }
        }

        private void TickAttack()
        {
            if (destination == null)
            {
                BeginAttack();
                return;
            }

            Vector3 current = transform.position;
            Vector3 target = destination.position;
            target.y = current.y;
            Vector3 direction = target - current;

            if (usingNavMesh && navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                navAgent.SetDestination(destination.position);
                direction = navAgent.desiredVelocity;
                direction.y = 0f;
            }
            else if (direction.sqrMagnitude > 0.001f)
            {
                transform.position = Vector3.MoveTowards(current, target, moveSpeed * 1.35f * Time.deltaTime);
            }

            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up),
                    Time.deltaTime * 10f);
            }

            AnimateWalk(direction);

            float distance = Vector3.Distance(transform.position, destination.position);
            if (distance <= 2.25f)
            {
                ClinicHUDPrompt($"Kavga: E yumruk | T tekme | Direnc %{Mathf.RoundToInt(attackComposure)}");
                if ((UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileInputBridge.ConsumeInteract() || MobileInputBridge.ConsumePunch()) && Time.time >= nextPunchAt)
                {
                    TryFightHit(distance, false);
                }

                if ((UnityEngine.Input.GetKeyDown(KeyCode.T) || MobileInputBridge.ConsumeKick()) && Time.time >= nextKickAt)
                {
                    TryFightHit(distance, true);
                }
            }

            if (distance <= 1.2f && Time.time >= nextAttackDamageAt)
            {
                ClinicProgression progression = FindObjectOfType<ClinicProgression>();
                progression?.DamageBegum(furkanHelpRequested ? 3 : 9);
                progression?.AddSatisfaction(-2);
                nextAttackDamageAt = Time.time + 1.4f;
                if (label != null && Case != null)
                {
                    label.text = furkanHelpRequested
                        ? $"{Case.PatientName}\nFurkan geliyor!"
                        : $"{Case.PatientName}\nSakinlesmiyor!";
                }
            }
        }

        private void TryFightHit(float distance, bool kick)
        {
            FpsPlayerController player = FindObjectOfType<FpsPlayerController>();
            if (kick)
            {
                player?.PlayKickAnimation();
            }
            else
            {
                player?.PlayPunchAnimation();
            }

            nextDefenseAttemptAt = Time.time + (kick ? 1.05f : 0.55f);
            if (kick)
            {
                nextKickAt = Time.time + 1.05f;
            }
            else
            {
                nextPunchAt = Time.time + 0.55f;
            }

            float hitAmount = kick ? 48f : 28f;
            if (distance > (kick ? 1.75f : 1.35f))
            {
                hitAmount *= 0.45f;
                ClinicHUDMessage(kick ? "Tekme tam isabet etmedi." : "Yumruk zayif kaldi.");
            }
            else
            {
                ClinicHUDMessage(kick ? "Begum tekme atti!" : "Begum yumruk atti!");
                ApplyHitKnockback(kick ? 0.65f : 0.35f);
            }

            attackComposure = Mathf.Max(0f, attackComposure - hitAmount);
            if (label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\nDirenc %{Mathf.RoundToInt(attackComposure)}";
            }

            if (attackComposure > 0f)
            {
                return;
            }

            CalmAttackAndExit("Etkisiz");
        }

        private void ApplyHitKnockback(float distance)
        {
            if (destination == null)
            {
                return;
            }

            Vector3 direction = transform.position - destination.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = -transform.forward;
            }

            if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                navAgent.Warp(transform.position + direction.normalized * distance);
            }
            else
            {
                transform.position += direction.normalized * distance;
            }
        }

        private void CalmAttackAndExit(string reason)
        {
            State = PatientState.Neutralized;
            if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            {
                navAgent.ResetPath();
            }

            if (label != null && Case != null)
            {
                label.text = $"{Case.PatientName}\n{reason}";
            }

            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            progression?.AddSatisfaction(3);
            ClinicHUDResult($"{Case.PatientName} etkisiz hale geldi ve cikisa gidiyor.");

            ClinicRoomRegistry registry = FindObjectOfType<ClinicRoomRegistry>();
            if (registry != null && registry.ExitPoint != null)
            {
                SendToExit(registry.ExitPoint);
            }
            else
            {
                MarkResolved();
            }
        }

        private void UpdatePatienceText()
        {
            if (patienceText == null || Case == null)
            {
                return;
            }

            int percent = Mathf.RoundToInt(Patience01 * 100f);
            patienceText.text = $"Sabir {percent}%";
            patienceText.color = Color.Lerp(new Color(1f, 0.24f, 0.18f), new Color(0.45f, 1f, 0.45f), Patience01);

            Camera camera = Camera.main;
            if (camera != null)
            {
                patienceText.transform.LookAt(camera.transform);
                patienceText.transform.Rotate(0f, 180f, 0f);
            }
        }

        private static string RandomComplaintLine()
        {
            string[] lines =
            {
                "Cok bekledim!",
                "Bu kadar beklenir mi?",
                "Ben gidiyorum!",
                "Kimse ilgilenmiyor mu?",
                "Sabirim kalmadi!"
            };

            return lines[Random.Range(0, lines.Length)];
        }

        private static void ClinicHUDPrompt(string message)
        {
            MidwifeClinic.UI.ClinicHUD hud = FindObjectOfType<MidwifeClinic.UI.ClinicHUD>();
            hud?.ShowPrompt(message);
        }

        private static void ClinicHUDMessage(string message)
        {
            MidwifeClinic.UI.ClinicHUD hud = FindObjectOfType<MidwifeClinic.UI.ClinicHUD>();
            hud?.ShowMessage(message);
        }

        private static void ClinicHUDResult(string message)
        {
            MidwifeClinic.UI.ClinicHUD hud = FindObjectOfType<MidwifeClinic.UI.ClinicHUD>();
            hud?.ShowResult(message);
        }

        private void SetProgressVisible(bool visible)
        {
            if (progressRing != null)
            {
                progressRing.gameObject.SetActive(visible);
            }

            if (progressText != null)
            {
                progressText.gameObject.SetActive(visible);
            }
        }

        private void AvoidOtherPatients()
        {
            Patient[] patients = FindObjectsOfType<Patient>();
            Vector3 push = Vector3.zero;
            foreach (Patient other in patients)
            {
                if (other == this || other.IsResolved)
                {
                    continue;
                }

                Vector3 delta = transform.position - other.transform.position;
                delta.y = 0f;
                float distance = delta.magnitude;
                if (distance > 0.01f && distance < 0.75f)
                {
                    push += delta.normalized * (0.75f - distance);
                }
            }

            if (push.sqrMagnitude > 0.001f)
            {
                transform.position += push * Time.deltaTime * 1.7f;
            }
        }

        private void KeepInsideClinic()
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, MinX, MaxX);
            position.z = Mathf.Clamp(position.z, MinZ, MaxZ);
            transform.position = position;
        }

        private void ConfigureNavAgent()
        {
            navAgent = navAgent == null ? GetComponent<NavMeshAgent>() : navAgent;
            if (navAgent == null && NavMesh.SamplePosition(transform.position, out _, 2f, NavMesh.AllAreas))
            {
                navAgent = gameObject.AddComponent<NavMeshAgent>();
            }

            if (navAgent == null)
            {
                usingNavMesh = false;
                return;
            }

            navAgent.speed = moveSpeed;
            navAgent.angularSpeed = 540f;
            navAgent.acceleration = 12f;
            navAgent.radius = 0.34f;
            navAgent.height = 1.75f;
            navAgent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            navAgent.avoidancePriority = Random.Range(20, 80);
            navAgent.stoppingDistance = 0.15f;

            usingNavMesh = navAgent.enabled && navAgent.isOnNavMesh;
        }

        private void MoveToDestination()
        {
            if (destination == null)
            {
                return;
            }

            if (navAgent == null)
            {
                ConfigureNavAgent();
            }

            usingNavMesh = navAgent != null && navAgent.enabled && navAgent.isOnNavMesh;
            if (!usingNavMesh)
            {
                return;
            }

            Vector3 target = pathPoints.Count > 0 ? GetCurrentMoveTarget() : destination.position;
            if (NavMesh.SamplePosition(target, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                navAgent.SetDestination(hit.position);
            }
            else
            {
                navAgent.SetDestination(target);
            }
        }

        private Vector3 GetCurrentMoveTarget()
        {
            if (pathIndex < pathPoints.Count)
            {
                return pathPoints[pathIndex];
            }

            return destination.position;
        }

        private void SetPath(IReadOnlyList<Vector3> path)
        {
            pathPoints.Clear();
            pathIndex = 0;
            if (path == null)
            {
                return;
            }

            for (int i = 0; i < path.Count; i++)
            {
                pathPoints.Add(path[i]);
            }
        }

        private void CreateProcedureVisual(ProcedureType procedureType, Transform station)
        {
            DestroyIfExists(procedureVisual);
            DestroyIfExists(resultVisual);

            procedureVisual = new GameObject(procedureType + " Visual");
            Vector3 basePosition = station != null
                ? station.position + Vector3.up * 1.05f + station.forward * 0.35f
                : transform.position + transform.forward * 0.65f + Vector3.up * 1.1f;
            procedureVisual.transform.position = basePosition;
            procedureVisual.transform.rotation = station != null ? station.rotation : transform.rotation;

            switch (procedureType)
            {
                case ProcedureType.Vaccine:
                    CreateSyringeVisual(procedureVisual.transform);
                    break;
                case ProcedureType.Ultrasound:
                    CreateUltrasoundVisual(procedureVisual.transform);
                    break;
                case ProcedureType.XRay:
                    CreateXRayVisual(procedureVisual.transform);
                    break;
                case ProcedureType.Medicine:
                    CreateMedicineVisual(procedureVisual.transform);
                    break;
                case ProcedureType.DeliverySupport:
                    CreateDeliveryVisual(procedureVisual.transform);
                    break;
                case ProcedureType.Treatment:
                    CreateTreatmentVisual(procedureVisual.transform);
                    break;
                default:
                    CreateExamVisual(procedureVisual.transform);
                    break;
            }
        }

        private void CreateResultVisual(ProcedureType procedureType)
        {
            DestroyIfExists(procedureVisual);
            DestroyIfExists(resultVisual);

            resultVisual = new GameObject(procedureType + " Result");
            resultVisual.transform.position = transform.position + transform.right * 0.85f + Vector3.up * 1.45f;
            resultVisual.transform.rotation = transform.rotation;

            GameObject sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sheet.name = "Result Sheet";
            sheet.transform.SetParent(resultVisual.transform, false);
            sheet.transform.localPosition = Vector3.zero;
            sheet.transform.localScale = new Vector3(0.75f, 0.52f, 0.04f);
            sheet.GetComponent<Renderer>().material = RuntimeMaterial(ResultColor(procedureType));
            Destroy(sheet.GetComponent<Collider>());

            GameObject textObject = new GameObject("Result Text");
            textObject.transform.SetParent(resultVisual.transform, false);
            textObject.transform.localPosition = new Vector3(0f, 0f, -0.05f);
            textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            TextMesh text = textObject.AddComponent<TextMesh>();
            text.text = ResultTitle(procedureType);
            text.fontSize = 34;
            text.characterSize = 0.035f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.black;
        }

        private static void CreateSyringeVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cylinder, "Syringe Body", parent, Vector3.zero, Quaternion.Euler(0f, 0f, 90f), new Vector3(0.07f, 0.32f, 0.07f), new Color(0.9f, 0.96f, 1f));
            PrimitivePart(PrimitiveType.Cube, "Syringe Needle", parent, new Vector3(0.36f, 0f, 0f), Quaternion.identity, new Vector3(0.34f, 0.025f, 0.025f), new Color(0.75f, 0.78f, 0.8f));
            PrimitivePart(PrimitiveType.Sphere, "Syringe Medicine", parent, new Vector3(-0.12f, 0f, 0f), Quaternion.identity, Vector3.one * 0.1f, new Color(0.55f, 0.95f, 0.8f));
        }

        private static void CreateUltrasoundVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cube, "Ultrasound Screen", parent, new Vector3(0f, 0.15f, 0f), Quaternion.identity, new Vector3(0.7f, 0.45f, 0.06f), new Color(0.08f, 0.18f, 0.22f));
            PrimitivePart(PrimitiveType.Sphere, "Ultrasound Probe", parent, new Vector3(-0.45f, -0.18f, 0.1f), Quaternion.identity, new Vector3(0.18f, 0.1f, 0.1f), new Color(0.9f, 0.9f, 0.86f));
            PrimitivePart(PrimitiveType.Cube, "Ultrasound Wave", parent, new Vector3(0.1f, 0.15f, -0.04f), Quaternion.identity, new Vector3(0.42f, 0.05f, 0.02f), new Color(0.45f, 1f, 0.7f));
        }

        private static void CreateXRayVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cube, "XRay Film", parent, Vector3.zero, Quaternion.identity, new Vector3(0.68f, 0.52f, 0.04f), new Color(0.06f, 0.12f, 0.18f));
            PrimitivePart(PrimitiveType.Cube, "XRay Bone A", parent, new Vector3(-0.08f, 0.02f, -0.05f), Quaternion.Euler(0f, 0f, 18f), new Vector3(0.06f, 0.42f, 0.02f), Color.white);
            PrimitivePart(PrimitiveType.Cube, "XRay Bone B", parent, new Vector3(0.1f, 0.02f, -0.05f), Quaternion.Euler(0f, 0f, -16f), new Vector3(0.06f, 0.42f, 0.02f), Color.white);
        }

        private static void CreateMedicineVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cylinder, "Medicine Bottle", parent, Vector3.zero, Quaternion.identity, new Vector3(0.18f, 0.28f, 0.18f), new Color(0.95f, 0.85f, 0.45f));
            PrimitivePart(PrimitiveType.Cube, "Medicine Label", parent, new Vector3(0f, 0f, -0.16f), Quaternion.identity, new Vector3(0.22f, 0.14f, 0.02f), Color.white);
        }

        private static void CreateDeliveryVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Sphere, "Delivery Heart", parent, Vector3.zero, Quaternion.identity, new Vector3(0.28f, 0.22f, 0.12f), new Color(1f, 0.28f, 0.45f));
            PrimitivePart(PrimitiveType.Cube, "Delivery Monitor", parent, new Vector3(0.42f, 0.05f, 0f), Quaternion.identity, new Vector3(0.42f, 0.28f, 0.04f), new Color(0.08f, 0.16f, 0.18f));
        }

        private static void CreateTreatmentVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cube, "Treatment Kit", parent, Vector3.zero, Quaternion.identity, new Vector3(0.46f, 0.22f, 0.32f), new Color(0.9f, 0.15f, 0.16f));
            PrimitivePart(PrimitiveType.Cube, "Treatment Cross H", parent, new Vector3(0f, 0.02f, -0.18f), Quaternion.identity, new Vector3(0.28f, 0.05f, 0.02f), Color.white);
            PrimitivePart(PrimitiveType.Cube, "Treatment Cross V", parent, new Vector3(0f, 0.02f, -0.19f), Quaternion.identity, new Vector3(0.05f, 0.22f, 0.02f), Color.white);
        }

        private static void CreateExamVisual(Transform parent)
        {
            PrimitivePart(PrimitiveType.Cube, "Exam Clipboard", parent, Vector3.zero, Quaternion.identity, new Vector3(0.48f, 0.64f, 0.035f), new Color(0.96f, 0.92f, 0.76f));
            PrimitivePart(PrimitiveType.Cube, "Exam Clip", parent, new Vector3(0f, 0.31f, -0.04f), Quaternion.identity, new Vector3(0.22f, 0.05f, 0.02f), new Color(0.32f, 0.34f, 0.36f));
        }

        private static GameObject PrimitivePart(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localRotation = localRotation;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().material = RuntimeMaterial(color);
            Destroy(part.GetComponent<Collider>());
            return part;
        }

        private static Color ResultColor(ProcedureType procedureType)
        {
            return procedureType switch
            {
                ProcedureType.XRay => new Color(0.65f, 0.82f, 1f),
                ProcedureType.Ultrasound => new Color(0.58f, 1f, 0.76f),
                ProcedureType.Vaccine => new Color(1f, 0.88f, 0.62f),
                ProcedureType.DeliverySupport => new Color(1f, 0.72f, 0.82f),
                _ => new Color(0.94f, 0.96f, 1f)
            };
        }

        private static string ResultTitle(ProcedureType procedureType)
        {
            return procedureType switch
            {
                ProcedureType.XRay => "RONTGEN\nFILMI",
                ProcedureType.Ultrasound => "ULTRASON\nSONUCU",
                ProcedureType.Vaccine => "ASI\nTAMAM",
                ProcedureType.Medicine => "ILAC\nPLANI",
                ProcedureType.DeliverySupport => "DOGUM\nDESTEGI",
                ProcedureType.Treatment => "TEDAVI\nTAMAM",
                _ => "MUAYENE\nSONUCU"
            };
        }

        private static Material RuntimeMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            material.SetFloat("_Glossiness", 0.18f);
            return material;
        }

        private static void DestroyIfExists(GameObject target)
        {
            if (target != null)
            {
                Destroy(target);
            }
        }

        private void ApplyProcedurePose(ProcedureType procedureType, Transform station)
        {
            if (station != null)
            {
                Vector3 position = station.position + station.right * -0.85f + station.forward * -0.25f;
                position.y = transform.position.y;
                transform.position = position;
                transform.rotation = Quaternion.LookRotation(station.right, Vector3.up);
            }

            if (visualRoot == null)
            {
                return;
            }

            if (procedureType == ProcedureType.XRay || procedureType == ProcedureType.Ultrasound || procedureType == ProcedureType.Examination || procedureType == ProcedureType.DeliverySupport)
            {
                visualRoot.localRotation = Quaternion.Euler(80f, 0f, 0f);
                visualRoot.localPosition = new Vector3(0f, 0.55f, 0.05f);
            }
            else if (procedureType == ProcedureType.Vaccine || procedureType == ProcedureType.Medicine || procedureType == ProcedureType.Treatment)
            {
                visualRoot.localRotation = Quaternion.Euler(0f, 0f, 0f);
                visualRoot.localPosition = new Vector3(0f, 0.75f, 0f);
            }
        }

        private void RestoreProcedurePose()
        {
            if (visualRoot == null)
            {
                return;
            }

            visualRoot.localRotation = Quaternion.identity;
            visualRoot.localPosition = new Vector3(0f, 0.9f, 0f);
            visualRoot.localScale = visualBaseScale;
        }
    }
}
