using MidwifeClinic.UI;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class ClinicProgression : MonoBehaviour
    {
        [SerializeField] private int money = 250;
        [SerializeField] private int staffLevel;
        [SerializeField] private int machineLevel;
        [SerializeField] private int roomLevel;
        [SerializeField] private int begumHealth = 100;
        [SerializeField] private int satisfaction = 75;
        [SerializeField] private ClinicHUD hud;

        public int Money => money;
        public int StaffLevel => staffLevel;
        public int MachineLevel => machineLevel;
        public int RoomLevel => roomLevel;
        public int BegumHealth => begumHealth;
        public int Satisfaction => satisfaction;
        public int StaffCost => 300 + staffLevel * 220;
        public int MachineCost => 420 + machineLevel * 300;
        public int RoomCost => 650 + roomLevel * 450;
        public float PatientArrivalMultiplier => 1f + staffLevel * 0.18f + roomLevel * 0.12f;
        public float ProcedureSpeedMultiplier => 1f + machineLevel * 0.25f + staffLevel * 0.08f;
        public float PatienceDrainMultiplier => Mathf.Max(0.35f, 1f - staffLevel * 0.08f - roomLevel * 0.06f);
        public int RoomCapacityBonus => Mathf.Clamp(roomLevel, 0, 3);

        private void Start()
        {
            if (hud == null)
            {
                hud = FindObjectOfType<ClinicHUD>();
            }

            hud?.SetMoney(money);
            hud?.SetUpgradeInfo(staffLevel, machineLevel, roomLevel);
            hud?.SetVitals(begumHealth, satisfaction, staffLevel);
            RefreshUpgradeVisuals();
        }

        public void AddPayment(int amount, string reason)
        {
            money += Mathf.Max(0, amount);
            AddSatisfaction(amount >= 180 ? 1 : 0);
            hud?.SetMoney(money);
            hud?.ShowMessage($"+{amount} TL: {reason}");
        }

        public void AddSatisfaction(int amount)
        {
            satisfaction = Mathf.Clamp(satisfaction + amount, 0, 100);
            hud?.SetVitals(begumHealth, satisfaction, staffLevel);
        }

        public void DamageBegum(int amount)
        {
            begumHealth = Mathf.Clamp(begumHealth - Mathf.Max(0, amount), 0, 100);
            hud?.SetVitals(begumHealth, satisfaction, staffLevel);
        }

        public bool TryBuyStaff()
        {
            return TryBuy(ref staffLevel, StaffCost, "Calisan alindi. Islemler hizlandi, hastalar daha gec sinirlenir.");
        }

        public bool TryBuyMachine()
        {
            return TryBuy(ref machineLevel, MachineCost, "Makine yukseltildi. Rontgen/ultrason sureleri kisaldi.");
        }

        public bool TryBuyRoom()
        {
            return TryBuy(ref roomLevel, RoomCost, "Oda kapasitesi artti. Ayni odada daha fazla hasta siraya alinabilir.");
        }

        private bool TryBuy(ref int level, int cost, string successMessage)
        {
            if (money < cost)
            {
                hud?.ShowMessage($"Yetersiz para. Gerekli: {cost} TL");
                return false;
            }

            money -= cost;
            level++;
            hud?.SetMoney(money);
            hud?.SetUpgradeInfo(staffLevel, machineLevel, roomLevel);
            hud?.SetVitals(begumHealth, satisfaction, staffLevel);
            RefreshUpgradeVisuals();
            hud?.ShowMessage(successMessage);
            return true;
        }

        private void RefreshUpgradeVisuals()
        {
            ClinicUpgradeableObject[] upgradeables = FindObjectsOfType<ClinicUpgradeableObject>();
            foreach (ClinicUpgradeableObject upgradeable in upgradeables)
            {
                upgradeable.ApplyLevels(roomLevel, machineLevel);
            }

            ClinicRoomRegistry registry = FindObjectOfType<ClinicRoomRegistry>();
            registry?.ApplyRoomLevel(roomLevel);
        }
    }
}
