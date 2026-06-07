using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class ClinicRoom : MonoBehaviour
    {
        [SerializeField] private RoomType roomType;
        [SerializeField] private Transform waitingPoint;
        [SerializeField] private int capacity = 1;

        public RoomType RoomType => roomType;
        public Transform WaitingPoint => waitingPoint != null ? waitingPoint : transform;
        public int Capacity => Mathf.Max(1, capacity);

        public void SetCapacity(int value)
        {
            capacity = Mathf.Max(1, value);
        }
    }
}
