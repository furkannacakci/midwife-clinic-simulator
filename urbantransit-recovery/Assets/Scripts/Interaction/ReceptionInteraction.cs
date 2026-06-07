using MidwifeClinic.Clinical;
using MidwifeClinic.Input;
using MidwifeClinic.Player;
using MidwifeClinic.UI;
using UnityEngine;

namespace MidwifeClinic.Interaction
{
    public sealed class ReceptionInteraction : MonoBehaviour
    {
        [SerializeField] private float interactionDistance = 3f;
        [SerializeField] private PatientQueueManager queueManager;
        [SerializeField] private ClinicRoomRegistry roomRegistry;
        [SerializeField] private DialoguePanel dialoguePanel;
        [SerializeField] private GameModeController gameModeController;
        [SerializeField] private ClinicHUD hud;

        private Transform player;

        private void Start()
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            player = playerObject != null ? playerObject.transform : null;
        }

        private void Update()
        {
            Patient paymentPatient = FindPaymentPatient();
            if (paymentPatient != null && player != null)
            {
                bool paymentInRange = Vector3.Distance(player.position, transform.position) <= interactionDistance;
                if (paymentInRange)
                {
                    hud?.ShowPrompt($"{paymentPatient.Case.PatientName} odeme al: E");
                }

                if (paymentInRange && (UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileInputBridge.ConsumeInteract()))
                {
                    CollectPayment(paymentPatient);
                }
                return;
            }

            Patient patient = queueManager != null ? queueManager.CurrentReceptionPatient : null;
            if (player == null || patient == null)
            {
                return;
            }

            bool inRange = Vector3.Distance(player.position, transform.position) <= interactionDistance;
            if (inRange)
            {
                hud?.ShowPrompt("Hasta ile konus: E");
            }

            if (inRange && (UnityEngine.Input.GetKeyDown(KeyCode.E) || MobileInputBridge.ConsumeInteract()))
            {
                StartDialogue(patient);
            }
        }

        private void StartDialogue(Patient patient)
        {
            gameModeController?.SetDialogueMode(patient.transform);
            dialoguePanel.Open(patient, OnRoomSelected, CloseDialogue);
        }

        private void OnRoomSelected(Patient patient, RoomType roomType)
        {
            if (patient.CurrentTargetRoom == roomType)
            {
                bool sent = roomRegistry != null && roomRegistry.TrySendPatient(patient, roomType);
                hud?.ShowMessage(sent ? $"{patient.Case.PatientName} yonlendirildi: {roomType}" : "Bu oda sahnede bulunamadi.");
                CloseDialogue();
                return;
            }

            hud?.ShowMessage(patient.Case.GetWrongChoiceHint());
            patient.ApplyPatiencePenalty(18f, "Yanlis yonlendirme!");
            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            progression?.AddSatisfaction(-4);
        }

        private void CloseDialogue()
        {
            dialoguePanel.Close();
            gameModeController?.SetExplorationMode();
        }

        private Patient FindPaymentPatient()
        {
            Patient[] patients = FindObjectsOfType<Patient>();
            foreach (Patient patient in patients)
            {
                if (patient != null && patient.IsWaitingForPayment && !patient.IsResolved)
                {
                    return patient;
                }
            }

            return null;
        }

        private void CollectPayment(Patient patient)
        {
            ClinicProgression progression = FindObjectOfType<ClinicProgression>();
            string reason = patient.PendingPaymentReason;
            int amount = patient.CollectPayment();
            progression?.AddPayment(amount, reason);
            hud?.ShowMessage($"{patient.Case.PatientName} odedi ve cikisa gidiyor.");

            if (roomRegistry != null && roomRegistry.ExitPoint != null)
            {
                patient.SendToExit(roomRegistry.ExitPoint);
            }
            else
            {
                patient.MarkResolved();
            }
        }
    }
}
