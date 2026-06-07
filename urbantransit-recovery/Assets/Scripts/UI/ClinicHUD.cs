using UnityEngine;
using UnityEngine.UI;

namespace MidwifeClinic.UI
{
    public sealed class ClinicHUD : MonoBehaviour
    {
        [SerializeField] private Text promptText;
        [SerializeField] private Text messageText;
        [SerializeField] private Text resultText;
        [SerializeField] private Text moneyText;
        [SerializeField] private Text upgradeText;
        [SerializeField] private Text vitalsText;
        [SerializeField] private float messageDuration = 4f;

        private float messageUntil;
        private float resultUntil;
        private float promptUntil;

        private void Update()
        {
            if (promptText != null && Time.time > promptUntil)
            {
                promptText.text = string.Empty;
            }

            if (messageText != null && Time.time > messageUntil)
            {
                messageText.text = string.Empty;
            }

            if (resultText != null && Time.time > resultUntil)
            {
                resultText.text = string.Empty;
            }
        }

        public void ShowPrompt(string text)
        {
            if (promptText == null)
            {
                return;
            }

            promptText.text = text;
            promptUntil = Time.time + 0.2f;
        }

        public void ShowMessage(string text)
        {
            if (messageText == null)
            {
                return;
            }

            messageText.text = text;
            messageUntil = Time.time + messageDuration;
        }

        public void ShowResult(string text)
        {
            if (resultText == null)
            {
                ShowMessage(text);
                return;
            }

            resultText.text = text;
            resultUntil = Time.time + messageDuration * 2f;
        }

        public void SetMoney(int amount)
        {
            if (moneyText != null)
            {
                moneyText.text = $"Para: {amount} TL";
            }
        }

        public void SetUpgradeInfo(int staffLevel, int machineLevel, int roomLevel)
        {
            if (upgradeText != null)
            {
                upgradeText.text = $"Calisan {staffLevel} | Makine {machineLevel} | Oda {roomLevel}";
            }
        }

        public void SetVitals(int health, int satisfaction, int staffLevel)
        {
            if (vitalsText != null)
            {
                vitalsText.text = $"Can: {health}% | Memnuniyet: {satisfaction}% | Calisan: {staffLevel}";
            }
        }
    }
}
