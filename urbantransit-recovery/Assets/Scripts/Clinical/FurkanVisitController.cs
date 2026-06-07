using System.Collections.Generic;
using MidwifeClinic.Input;
using MidwifeClinic.UI;
using UnityEngine;
using UnityEngine.AI;

namespace MidwifeClinic.Clinical
{
    public sealed class FurkanVisitController : MonoBehaviour
    {
        [SerializeField] private Transform begum;
        [SerializeField] private Transform entrancePoint;
        [SerializeField] private Transform visitPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private GameObject furkanModelPrefab;
        [SerializeField] private ClinicHUD hud;
        [SerializeField] private float interactionDistance = 3f;
        [SerializeField] private float firstVisitDelay = 25f;
        [SerializeField] private float minVisitInterval = 85f;
        [SerializeField] private float maxVisitInterval = 140f;
        [SerializeField] private float walkSpeed = 2.15f;

        private readonly List<GameObject> kissEffects = new();
        private GameObject furkan;
        private Transform visualRoot;
        private TextMesh label;
        private NavMeshAgent agent;
        private Animator modelAnimator;
        private int walkingStateHash;
        private bool modelWalkingActive;
        private Patient helpTarget;
        private VisitState returnStateAfterHelp = VisitState.WalkingOut;
        private static readonly int PunchState = Animator.StringToHash("Base Layer.CombatPunch");
        private static readonly int KickState = Animator.StringToHash("Base Layer.CombatKick");
        private static readonly int PunchShortState = Animator.StringToHash("CombatPunch");
        private static readonly int KickShortState = Animator.StringToHash("CombatKick");
        private VisitState state = VisitState.Waiting;
        private float timer;
        private float nextVisitTime;
        private bool helpAttackStarted;
        private float helpAttackResolveAt;

        private enum VisitState
        {
            Waiting,
            WalkingIn,
            WaitingForChat,
            Kiss,
            HelpingBegum,
            WalkingOut
        }

        private void Start()
        {
            nextVisitTime = Time.time + firstVisitDelay;
        }

        private void Update()
        {
            switch (state)
            {
                case VisitState.Waiting:
                    if (Time.time >= nextVisitTime)
                    {
                        SpawnVisit();
                    }
                    break;
                case VisitState.WalkingIn:
                    TickWalk(visitPoint != null ? visitPoint.position : new Vector3(2.1f, 0f, 1.1f), VisitState.WaitingForChat);
                    break;
                case VisitState.WaitingForChat:
                    TickChatWait();
                    break;
                case VisitState.Kiss:
                    TickKiss();
                    break;
                case VisitState.HelpingBegum:
                    TickHelpBegum();
                    break;
                case VisitState.WalkingOut:
                    TickWalk(exitPoint != null ? exitPoint.position : EntrancePosition() + Vector3.back * 2f, VisitState.Waiting);
                    break;
            }

            TickKissEffects();
        }

        public bool RequestHelpAgainst(Patient patient)
        {
            if (patient == null || furkan == null || state == VisitState.Waiting)
            {
                return false;
            }

            helpTarget = patient;
            helpAttackStarted = false;
            helpAttackResolveAt = 0f;
            returnStateAfterHelp = state == VisitState.WalkingOut ? VisitState.WalkingOut : VisitState.WaitingForChat;
            state = VisitState.HelpingBegum;
            if (label != null)
            {
                label.text = "Furkan\nBegum'e yardima!";
            }

            SetDestination(patient.transform.position);
            hud?.ShowMessage("Furkan Begum'e yardima kosuyor.");
            return true;
        }

        private void SpawnVisit()
        {
            Vector3 spawn = EntrancePosition();
            furkan = new GameObject("Furkan Surprise Visit");
            furkan.transform.position = spawn;

            CreateFurkanVisual(furkan.transform);
            if (NavMesh.SamplePosition(spawn, out _, 3f, NavMesh.AllAreas))
            {
                agent = furkan.AddComponent<NavMeshAgent>();
                agent.speed = walkSpeed;
                agent.angularSpeed = 520f;
                agent.acceleration = 10f;
                agent.radius = 0.32f;
                agent.height = 1.75f;
                agent.stoppingDistance = 0.25f;
                agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            }

            state = VisitState.WalkingIn;
            SetDestination(visitPoint != null ? visitPoint.position : new Vector3(2.1f, 0f, 1.1f));
        }

        private void TickWalk(Vector3 destination, VisitState nextState)
        {
            if (furkan == null)
            {
                ScheduleNextVisit();
                return;
            }

            bool reached;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                SetModelWalking(true);
                if (!agent.hasPath && Vector3.Distance(agent.destination, destination) > 0.4f)
                {
                    SetDestination(destination);
                }

                reached = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.12f;
                if (agent.desiredVelocity.sqrMagnitude > 0.05f)
                {
                    furkan.transform.rotation = Quaternion.LookRotation(agent.desiredVelocity.normalized, Vector3.up);
                }
            }
            else
            {
                SetModelWalking(true);
                Vector3 flatTarget = new Vector3(destination.x, furkan.transform.position.y, destination.z);
                Vector3 direction = flatTarget - furkan.transform.position;
                reached = direction.sqrMagnitude <= 0.08f;
                if (!reached)
                {
                    Vector3 step = direction.normalized * walkSpeed * Time.deltaTime;
                    furkan.transform.position += step;
                    furkan.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }
            }

            if (modelAnimator == null)
            {
                AnimateWalkingVisual();
            }

            if (!reached)
            {
                return;
            }

            if (nextState == VisitState.Kiss)
            {
                BeginKiss();
            }
            else if (nextState == VisitState.WaitingForChat)
            {
                BeginChatWait();
            }
            else
            {
                Object.Destroy(furkan);
                furkan = null;
                ScheduleNextVisit();
            }
        }

        private void BeginChatWait()
        {
            state = VisitState.WaitingForChat;
            SetModelWalking(false);
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            FaceBegum();
            if (label != null)
            {
                label.text = RandomGreeting();
            }
        }

        private void TickChatWait()
        {
            if (furkan == null)
            {
                ScheduleNextVisit();
                return;
            }

            FaceBegum();
            bool inRange = begum != null && Vector3.Distance(begum.position, furkan.transform.position) <= interactionDistance;
            if (inRange)
            {
                hud?.ShowPrompt("Furkan ile konus: E");
            }

            if (inRange && (UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileInputBridge.ConsumeInteract()))
            {
                if (label != null)
                {
                    label.text = RandomKissLine();
                }

                hud?.ShowMessage("Furkan kisa bir moral molasi verdi.");
                BeginKiss();
            }
        }

        private void BeginKiss()
        {
            timer = 0f;
            state = VisitState.Kiss;
            SetModelWalking(false);
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            if (label != null)
            {
                label.text = string.IsNullOrEmpty(label.text) || label.text == "Furkan" ? RandomKissLine() : label.text;
            }

            SpawnKissEffect();
        }

        private void TickKiss()
        {
            if (furkan == null)
            {
                ScheduleNextVisit();
                return;
            }

            timer += Time.deltaTime;
            FaceBegum();

            if (visualRoot != null)
            {
                float lean = Mathf.Sin(Mathf.Clamp01(timer / 0.65f) * Mathf.PI) * 12f;
                visualRoot.localRotation = Quaternion.Euler(lean, 0f, 0f);
            }

            if (timer > 0.45f && timer < 0.52f)
            {
                SpawnKissEffect();
            }

            if (timer < 2.35f)
            {
                return;
            }

            if (visualRoot != null)
            {
                visualRoot.localRotation = Quaternion.identity;
            }

            if (label != null)
            {
                label.text = "Furkan";
            }

            state = VisitState.WalkingOut;
            SetDestination(exitPoint != null ? exitPoint.position : EntrancePosition() + Vector3.back * 2f);
        }

        private void TickHelpBegum()
        {
            if (furkan == null)
            {
                ScheduleNextVisit();
                return;
            }

            if (helpTarget == null || helpTarget.IsResolved)
            {
                helpAttackStarted = false;
                FinishHelp();
                return;
            }

            Vector3 destination = helpTarget.transform.position;
            bool reached;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                SetModelWalking(true);
                if (!agent.hasPath || Vector3.Distance(agent.destination, destination) > 0.55f)
                {
                    SetDestination(destination);
                }

                reached = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.28f;
                if (agent.desiredVelocity.sqrMagnitude > 0.05f)
                {
                    furkan.transform.rotation = Quaternion.LookRotation(agent.desiredVelocity.normalized, Vector3.up);
                }
            }
            else
            {
                SetModelWalking(true);
                Vector3 flatTarget = new Vector3(destination.x, furkan.transform.position.y, destination.z);
                Vector3 direction = flatTarget - furkan.transform.position;
                reached = direction.sqrMagnitude <= 0.7f;
                if (!reached)
                {
                    furkan.transform.position += direction.normalized * walkSpeed * 1.8f * Time.deltaTime;
                    furkan.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                }
            }

            if (!reached)
            {
                return;
            }

            if (helpAttackStarted)
            {
                if (Time.time < helpAttackResolveAt)
                {
                    FaceHelpTarget();
                    return;
                }

                helpTarget.ResolveAttackByFurkan(exitPoint);
                helpTarget = null;
                helpAttackStarted = false;
                hud?.ShowMessage("Furkan saldiran hastaya tekme tokat girip Begum'u korudu.");
                FinishHelp();
                return;
            }

            SetModelWalking(false);
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            FaceHelpTarget();
            PlayHelpHitAnimation();
            if (label != null)
            {
                label.text = "Furkan\nBegum'e kimse dokunamaz!";
            }

            helpAttackStarted = true;
            helpAttackResolveAt = Time.time + 0.85f;
            hud?.ShowMessage("Furkan yumruk/tekme ile araya girdi!");
        }

        private void PlayHelpHitAnimation()
        {
            if (modelAnimator == null || !modelAnimator.isActiveAndEnabled || modelAnimator.runtimeAnimatorController == null)
            {
                return;
            }

            modelWalkingActive = false;
            modelAnimator.speed = 1f;
            bool punch = Random.value > 0.5f;
            int state = ResolveAnimatorState(punch ? PunchState : KickState, punch ? PunchShortState : KickShortState);
            if (state != 0)
            {
                modelAnimator.Play(state, 0, 0f);
            }
        }

        private int ResolveAnimatorState(int fullPathHash, int shortNameHash)
        {
            if (modelAnimator == null || modelAnimator.runtimeAnimatorController == null)
            {
                return 0;
            }

            if (modelAnimator.HasState(0, fullPathHash))
            {
                return fullPathHash;
            }

            return modelAnimator.HasState(0, shortNameHash) ? shortNameHash : 0;
        }

        private void FaceHelpTarget()
        {
            if (furkan == null || helpTarget == null)
            {
                return;
            }

            Vector3 direction = helpTarget.transform.position - furkan.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f)
            {
                furkan.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        private void FinishHelp()
        {
            if (returnStateAfterHelp == VisitState.WaitingForChat)
            {
                BeginChatWait();
                return;
            }

            state = VisitState.WalkingOut;
            SetDestination(exitPoint != null ? exitPoint.position : EntrancePosition() + Vector3.back * 2f);
        }

        private void SetDestination(Vector3 destination)
        {
            if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            {
                return;
            }

            if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }
            else
            {
                agent.SetDestination(destination);
            }
        }

        private void FaceBegum()
        {
            if (furkan == null || begum == null)
            {
                return;
            }

            Vector3 direction = begum.position - furkan.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.01f)
            {
                furkan.transform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            }
        }

        private void AnimateWalkingVisual()
        {
            if (visualRoot == null)
            {
                return;
            }

            float bob = Mathf.Sin(Time.time * 10f) * 0.04f;
            visualRoot.localPosition = new Vector3(0f, bob, 0f);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 8f) * 2.5f);
        }

        private void CreateFurkanVisual(Transform parent)
        {
            modelAnimator = null;
            walkingStateHash = 0;
            modelWalkingActive = false;
            visualRoot = new GameObject("Furkan Visual").transform;
            visualRoot.SetParent(parent, false);
            visualRoot.localScale = Vector3.one * 0.95f;

            if (furkanModelPrefab != null)
            {
                GameObject instance = Object.Instantiate(furkanModelPrefab, visualRoot);
                instance.name = "Furkan Meshy Model";
                instance.SetActive(true);
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                instance.transform.localScale = Vector3.one;
                RemoveModelColliders(instance);
                modelAnimator = instance.GetComponentInChildren<Animator>(true);
                if (modelAnimator != null)
                {
                    modelAnimator.applyRootMotion = false;
                    modelAnimator.speed = 0f;
                    modelAnimator.Rebind();
                    modelAnimator.Update(0f);
                    walkingStateHash = modelAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash;
                }
            }
            else
            {
                CreateFallbackFurkanVisual(visualRoot);
            }

            CreateLabel(parent);
        }

        private void CreateFallbackFurkanVisual(Transform parent)
        {
            Material shirt = Material(new Color(0.08f, 0.18f, 0.28f));
            Material skin = Material(new Color(0.82f, 0.62f, 0.48f));
            Material pants = Material(new Color(0.07f, 0.08f, 0.1f));

            Primitive(PrimitiveType.Capsule, "Body", parent, new Vector3(0f, 0.92f, 0f), new Vector3(0.58f, 0.9f, 0.58f), shirt);
            Primitive(PrimitiveType.Sphere, "Head", parent, new Vector3(0f, 1.68f, 0f), new Vector3(0.42f, 0.42f, 0.42f), skin);
            Primitive(PrimitiveType.Cube, "Left Arm", parent, new Vector3(-0.42f, 1.05f, 0f), new Vector3(0.16f, 0.68f, 0.16f), shirt);
            Primitive(PrimitiveType.Cube, "Right Arm", parent, new Vector3(0.42f, 1.05f, 0f), new Vector3(0.16f, 0.68f, 0.16f), shirt);
            Primitive(PrimitiveType.Cube, "Left Leg", parent, new Vector3(-0.16f, 0.34f, 0f), new Vector3(0.18f, 0.68f, 0.18f), pants);
            Primitive(PrimitiveType.Cube, "Right Leg", parent, new Vector3(0.16f, 0.34f, 0f), new Vector3(0.18f, 0.68f, 0.18f), pants);
        }

        private void CreateLabel(Transform parent)
        {
            GameObject labelObject = new GameObject("Furkan Label");
            labelObject.transform.SetParent(parent, false);
            labelObject.transform.localPosition = new Vector3(0f, 2.35f, 0f);
            label = labelObject.AddComponent<TextMesh>();
            label.text = "Furkan";
            label.fontSize = 42;
            label.characterSize = 0.055f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = Color.white;
        }

        private static void RemoveModelColliders(GameObject instance)
        {
            Collider[] colliders = instance.GetComponentsInChildren<Collider>(true);
            foreach (Collider collider in colliders)
            {
                Object.Destroy(collider);
            }
        }

        private void SetModelWalking(bool walking)
        {
            if (modelAnimator == null || !modelAnimator.isActiveAndEnabled)
            {
                return;
            }

            if (modelWalkingActive == walking)
            {
                KeepModelWalkLooping();
                return;
            }

            modelWalkingActive = walking;
            if (walking)
            {
                modelAnimator.speed = 1f;
                if (walkingStateHash != 0)
                {
                    modelAnimator.Play(walkingStateHash, 0, 0f);
                }
                return;
            }

            modelAnimator.speed = 0f;
            modelAnimator.Rebind();
            modelAnimator.Update(0f);
            walkingStateHash = modelAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        }

        private void KeepModelWalkLooping()
        {
            if (!modelWalkingActive || modelAnimator == null || !modelAnimator.isActiveAndEnabled || walkingStateHash == 0)
            {
                return;
            }

            AnimatorStateInfo stateInfo = modelAnimator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.length > 0.01f && stateInfo.normalizedTime >= 0.98f)
            {
                modelAnimator.Play(walkingStateHash, 0, 0f);
            }
        }

        private static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().material = material;
            Object.Destroy(part.GetComponent<Collider>());
            return part;
        }

        private void SpawnKissEffect()
        {
            if (furkan == null)
            {
                return;
            }

            for (int i = 0; i < 4; i++)
            {
                GameObject heart = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                heart.name = "Kiss Effect";
                heart.transform.position = furkan.transform.position + Vector3.up * (1.55f + i * 0.08f) + furkan.transform.forward * 0.35f + furkan.transform.right * ((i - 1.5f) * 0.08f);
                heart.transform.localScale = Vector3.one * 0.08f;
                heart.GetComponent<Renderer>().material = Material(new Color(1f, 0.18f, 0.32f));
                Object.Destroy(heart.GetComponent<Collider>());
                kissEffects.Add(heart);
            }
        }

        private void TickKissEffects()
        {
            for (int i = kissEffects.Count - 1; i >= 0; i--)
            {
                GameObject effect = kissEffects[i];
                if (effect == null)
                {
                    kissEffects.RemoveAt(i);
                    continue;
                }

                effect.transform.position += Vector3.up * Time.deltaTime * 0.45f;
                effect.transform.localScale *= 1f + Time.deltaTime * 0.9f;
                Color color = effect.GetComponent<Renderer>().material.color;
                color.a -= Time.deltaTime * 0.75f;
                effect.GetComponent<Renderer>().material.color = color;

                if (color.a <= 0.05f)
                {
                    Object.Destroy(effect);
                    kissEffects.RemoveAt(i);
                }
            }
        }

        private void ScheduleNextVisit()
        {
            state = VisitState.Waiting;
            nextVisitTime = Time.time + Random.Range(minVisitInterval, maxVisitInterval);
        }

        private static string RandomGreeting()
        {
            string[] lines =
            {
                "Furkan\nSana bayiliyorum.",
                "Furkan\nKolay gelsin hatun.",
                "Furkan\nBir dakikalik moral molasi?",
                "Furkan\nCok guzel calisiyorsun.",
                "Furkan\nGunun en tatli ebesi burada."
            };

            return lines[Random.Range(0, lines.Length)];
        }

        private static string RandomKissLine()
        {
            string[] lines =
            {
                "Furkan\nSana bayiliyorum.",
                "Furkan\nOpucuk molasi.",
                "Furkan\nIyi ki varsin.",
                "Furkan\nHadi kolay gelsin hatun."
            };

            return lines[Random.Range(0, lines.Length)];
        }

        private Vector3 EntrancePosition()
        {
            return entrancePoint != null ? entrancePoint.position : new Vector3(0f, 0f, -15.2f);
        }

        private static Material Material(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            material.SetFloat("_Glossiness", 0.18f);
            return material;
        }
    }
}
