using MidwifeClinic.Input;
using MidwifeClinic.UI;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class UpgradeCounter : MonoBehaviour
    {
        [SerializeField] private float interactionDistance = 2.5f;
        [SerializeField] private ClinicHUD hud;
        private ClinicProgression progression;
        private Transform player;

        private void Start()
        {
            progression = FindObjectOfType<ClinicProgression>();
            hud = hud == null ? FindObjectOfType<ClinicHUD>() : hud;
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            player = playerObject != null ? playerObject.transform : null;
        }

        private void Update()
        {
            if (player == null || progression == null)
            {
                return;
            }

            if (Vector3.Distance(player.position, transform.position) > interactionDistance)
            {
                return;
            }

            hud?.ShowPrompt($"Upgrade: 1 Calisan {progression.StaffCost}TL | 2 Makine {progression.MachineCost}TL | 3 Oda {progression.RoomCost}TL");
            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha1) || MobileInputBridge.ConsumeUpgradeStaff())
            {
                progression.TryBuyStaff();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha2) || MobileInputBridge.ConsumeUpgradeMachine())
            {
                progression.TryBuyMachine();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha3) || MobileInputBridge.ConsumeUpgradeRoom())
            {
                progression.TryBuyRoom();
            }
        }
    }
}
