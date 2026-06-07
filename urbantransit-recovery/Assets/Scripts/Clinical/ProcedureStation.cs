using MidwifeClinic.Input;
using MidwifeClinic.UI;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class ProcedureStation : MonoBehaviour
    {
        [SerializeField] private ProcedureType procedureType;
        [SerializeField] private RoomType roomType;
        [SerializeField] private float interactionDistance = 2.5f;
        [SerializeField] private float workDistance = 4f;
        [SerializeField] private ClinicHUD hud;

        private Patient nearbyPatient;
        private Transform player;
        private ClinicProgression progression;
        private ClinicRoomRegistry roomRegistry;

        private void Start()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            player = playerObject != null ? playerObject.transform : null;
            if (hud == null)
            {
                hud = FindObjectOfType<ClinicHUD>();
            }

            progression = FindObjectOfType<ClinicProgression>();
            roomRegistry = FindObjectOfType<ClinicRoomRegistry>();
        }

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            CompleteFinishedPatients();
            nearbyPatient = FindNearbyPatient();
            if (nearbyPatient != null)
            {
                string prompt = nearbyPatient.IsInProcedure
                    ? $"{procedureType} suruyor: %{Mathf.RoundToInt(nearbyPatient.ProcedureProgress01 * 100f)} - odada kal"
                    : $"{procedureType} baslat: E";
                hud?.ShowPrompt(prompt);
            }

            if (nearbyPatient != null && (UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileInputBridge.ConsumeInteract()))
            {
                ApplyProcedure(nearbyPatient);
            }

        }

        private Patient FindNearbyPatient()
        {
            Patient[] patients = FindObjectsOfType<Patient>();
            foreach (Patient patient in patients)
            {
                if (patient.IsResolved || patient.Case == null)
                {
                    continue;
                }

                if (patient.CurrentTargetRoom != roomType || (!patient.IsReadyForProcedure && !patient.IsInProcedure))
                {
                    continue;
                }

                float distance = Vector3.Distance(transform.position, patient.transform.position);
                if (distance <= interactionDistance)
                {
                    return patient;
                }
            }

            return null;
        }

        private void ApplyProcedure(Patient patient)
        {
            if (patient.IsInProcedure)
            {
                return;
            }

            if (patient.CurrentProcedure == procedureType)
            {
                float speed = progression != null ? progression.ProcedureSpeedMultiplier : 1f;
                float duration = patient.CurrentProcedureDuration / speed;
                patient.BeginProcedure(duration, procedureType, transform);
                hud?.ShowMessage($"{patient.Case.PatientName} icin {procedureType} basladi.");
            }
            else
            {
                hud?.ShowMessage(patient.Case.GetWrongChoiceHint());
            }
        }

        private void CompleteProcedure(Patient patient)
        {
            hud?.ShowResult(patient.CurrentResultMessage);
            roomRegistry?.ReleaseRoom(roomType, patient);

            if (patient.NeedsTreatmentFollowUp)
            {
                patient.BeginTreatmentFollowUp();
                bool sent = roomRegistry != null && roomRegistry.TrySendPatient(patient, RoomType.Treatment);
                hud?.ShowMessage(sent
                    ? $"{patient.Case.PatientName} sonucu tedavi gerektiriyor. Tedavi odasina yonlendirildi."
                    : $"{patient.Case.PatientName} sonucu tedavi gerektiriyor ama tedavi odasi yok.");
                return;
            }

            if (roomRegistry != null && roomRegistry.PaymentPoint != null)
            {
                int payment = patient.AdjustPaymentByPatience(patient.CurrentPayment);
                patient.SendToPayment(roomRegistry.PaymentPoint, roomRegistry.BuildPathToPayment(patient.transform.position), payment, patient.CurrentProcedure.ToString());
                hud?.ShowMessage($"{patient.Case.PatientName} odemeye bankoya donuyor.");
            }
            else
            {
                progression?.AddPayment(patient.AdjustPaymentByPatience(patient.CurrentPayment), patient.CurrentProcedure.ToString());
                patient.MarkResolved();
            }
        }

        private void CompleteFinishedPatients()
        {
            if (!CanProgressWithoutPlayer(procedureType) && (player == null || Vector3.Distance(player.position, transform.position) > workDistance))
            {
                return;
            }

            Patient[] patients = FindObjectsOfType<Patient>();
            foreach (Patient patient in patients)
            {
                if (patient.IsResolved || patient.Case == null)
                {
                    continue;
                }

                if (patient.CurrentTargetRoom == roomType && patient.IsInProcedure)
                {
                    bool done = patient.TickProcedure(Time.deltaTime);
                    if (done && patient.TryCompleteProcedure())
                    {
                        CompleteProcedure(patient);
                    }
                }
            }
        }

        private static bool CanProgressWithoutPlayer(ProcedureType type)
        {
            return type == ProcedureType.Ultrasound || type == ProcedureType.XRay;
        }
    }
}
