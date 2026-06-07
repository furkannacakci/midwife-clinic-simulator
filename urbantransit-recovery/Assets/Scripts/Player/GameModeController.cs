using MidwifeClinic.Input;
using MidwifeClinic.Player;
using UnityEngine;

namespace MidwifeClinic.Player
{
    public sealed class GameModeController : MonoBehaviour
    {
        [SerializeField] private Camera fpsCamera;
        [SerializeField] private Camera thirdPersonCamera;
        [SerializeField] private Camera dialogueCamera;
        [SerializeField] private FpsPlayerController playerController;
        [SerializeField] private Transform playerVisual;

        private bool explorationThirdPerson;
        private bool inDialogue;

        private void Awake()
        {
            SetExplorationMode();
        }

        private void Update()
        {
            if (inDialogue || (!UnityEngine.Input.GetKeyDown(KeyCode.G) && !MobileInputBridge.ConsumeToggleView()))
            {
                return;
            }

            explorationThirdPerson = !explorationThirdPerson;
            ApplyExplorationCamera();
        }

        public void SetExplorationMode()
        {
            inDialogue = false;

            if (dialogueCamera != null)
            {
                dialogueCamera.enabled = false;
            }

            playerController?.SetControlsEnabled(true);
            ApplyExplorationCamera();
        }

        public void SetDialogueMode(Transform patient)
        {
            inDialogue = true;

            if (fpsCamera != null)
            {
                fpsCamera.enabled = false;
            }

            if (thirdPersonCamera != null)
            {
                thirdPersonCamera.enabled = false;
            }

            if (dialogueCamera != null)
            {
                dialogueCamera.enabled = true;

                if (patient != null)
                {
                    Transform player = playerController != null ? playerController.transform : null;
                    Vector3 playerPosition = player != null ? player.position : patient.position + Vector3.right * 1.5f;
                    Vector3 midpoint = (patient.position + playerPosition) * 0.5f;
                    Vector3 side = Vector3.Cross(Vector3.up, (patient.position - playerPosition).normalized);
                    if (side.sqrMagnitude < 0.01f)
                    {
                        side = Vector3.back;
                    }

                    dialogueCamera.transform.position = midpoint + side.normalized * 3.1f + Vector3.up * 1.7f;
                    Vector3 lookPoint = midpoint + Vector3.up * 1.15f;
                    dialogueCamera.transform.LookAt(lookPoint);
                }
            }

            playerController?.SetControlsEnabled(false);
            SetPlayerVisualVisible(true);
        }

        public void SetPlayerVisual(Transform visual)
        {
            playerVisual = visual;
            SetPlayerVisualVisible(inDialogue || explorationThirdPerson);
        }

        private void ApplyExplorationCamera()
        {
            if (fpsCamera != null)
            {
                fpsCamera.enabled = !explorationThirdPerson;
            }

            if (thirdPersonCamera != null)
            {
                thirdPersonCamera.enabled = explorationThirdPerson;
            }

            SetPlayerVisualVisible(explorationThirdPerson);
        }

        private void SetPlayerVisualVisible(bool visible)
        {
            if (playerVisual != null)
            {
                playerVisual.gameObject.SetActive(visible);
            }
        }
    }
}
