using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public enum UpgradeVisualType
    {
        Room,
        Machine
    }

    public sealed class ClinicUpgradeableObject : MonoBehaviour
    {
        [SerializeField] private UpgradeVisualType visualType;
        [SerializeField] private float scalePerLevel = 0.12f;
        private Vector3 baseScale;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        public void ApplyLevels(int roomLevel, int machineLevel)
        {
            int level = visualType == UpgradeVisualType.Room ? roomLevel : machineLevel;
            transform.localScale = baseScale * (1f + level * scalePerLevel);
        }

        public void Configure(UpgradeVisualType type, float perLevel)
        {
            visualType = type;
            scalePerLevel = perLevel;
            baseScale = transform.localScale;
        }
    }
}
