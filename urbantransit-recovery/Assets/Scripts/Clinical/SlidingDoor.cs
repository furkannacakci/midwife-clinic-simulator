using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class SlidingDoor : MonoBehaviour
    {
        [SerializeField] private float openOffsetX = 0.8f;
        [SerializeField] private float openDistance = 3.2f;
        [SerializeField] private float speed = 3.5f;

        private Vector3 closedPosition;
        private Vector3 openPosition;

        public void Configure(float offsetX)
        {
            openOffsetX = offsetX;
        }

        private void Start()
        {
            closedPosition = transform.position;
            openPosition = closedPosition + new Vector3(openOffsetX, 0f, 0f);
        }

        private void Update()
        {
            Patient nearest = FindNearestPatient();
            bool shouldOpen = IsPlayerNear() || (nearest != null && Vector3.Distance(nearest.transform.position, transform.position) <= openDistance);
            Vector3 target = shouldOpen ? openPosition : closedPosition;
            transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * speed);
        }

        private bool IsPlayerNear()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            return player != null && Vector3.Distance(player.transform.position, transform.position) <= openDistance;
        }

        private Patient FindNearestPatient()
        {
            Patient[] patients = FindObjectsOfType<Patient>();
            Patient nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (Patient patient in patients)
            {
                if (patient.IsResolved)
                {
                    continue;
                }

                float distance = Vector3.Distance(patient.transform.position, transform.position);
                if (distance < nearestDistance)
                {
                    nearest = patient;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }
    }

    public sealed class HingedDoor : MonoBehaviour
    {
        [SerializeField] private float openAngle = 78f;
        [SerializeField] private float openDistance = 2.6f;
        [SerializeField] private float speed = 5f;

        private Quaternion closedRotation;
        private Quaternion openRotation;

        public void Configure(float angle, float distance)
        {
            openAngle = angle;
            openDistance = distance;
        }

        private void Start()
        {
            closedRotation = transform.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        }

        private void Update()
        {
            bool shouldOpen = IsPlayerNear() || IsPatientNear();
            Quaternion target = shouldOpen ? openRotation : closedRotation;
            transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * speed);
        }

        private bool IsPlayerNear()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            return player != null && Vector3.Distance(player.transform.position, transform.position) <= openDistance;
        }

        private bool IsPatientNear()
        {
            Patient[] patients = FindObjectsOfType<Patient>();
            foreach (Patient patient in patients)
            {
                if (patient != null && !patient.IsResolved && Vector3.Distance(patient.transform.position, transform.position) <= openDistance)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
