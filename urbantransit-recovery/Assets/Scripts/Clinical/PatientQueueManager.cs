using System.Collections.Generic;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    public sealed class PatientQueueManager : MonoBehaviour
    {
        [SerializeField] private CaseCatalog caseCatalog;
        [SerializeField] private Patient patientPrefab;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform receptionPoint;
        [SerializeField] private List<Transform> receptionQueuePoints = new();
        [SerializeField] private float spawnInterval = 10f;
        [SerializeField] private int maxActivePatients = 5;

        private readonly List<Patient> activePatients = new();
        private float nextSpawnAt;
        private ClinicProgression progression;

        public Patient CurrentReceptionPatient
        {
            get
            {
                foreach (Patient patient in activePatients)
                {
                    if (patient != null && patient.IsWaitingAtReception && !patient.IsResolved)
                    {
                        return patient;
                    }
                }

                return null;
            }
        }

        private void Start()
        {
            progression = FindObjectOfType<ClinicProgression>();
            SpawnPatient();
            nextSpawnAt = Time.time + CurrentSpawnInterval;
        }

        private void Update()
        {
            activePatients.RemoveAll(patient => patient == null || patient.IsResolved);
            UpdateReceptionQueuePositions();

            if (Time.time >= nextSpawnAt && activePatients.Count < CurrentMaxPatients)
            {
                SpawnPatient();
                nextSpawnAt = Time.time + CurrentSpawnInterval;
            }
        }

        private float CurrentSpawnInterval
        {
            get
            {
                float multiplier = progression != null ? progression.PatientArrivalMultiplier : 1f;
                return Mathf.Max(2.5f, spawnInterval / multiplier);
            }
        }

        private int CurrentMaxPatients => maxActivePatients + (progression != null ? progression.RoomLevel : 0);

        public void SpawnPatient()
        {
            if (caseCatalog == null || patientPrefab == null || spawnPoint == null || receptionPoint == null)
            {
                Debug.LogWarning("PatientQueueManager eksik referanslarla calisamaz.");
                return;
            }

            ClinicalCase clinicalCase = caseCatalog.GetRandomCase();
            if (clinicalCase == null)
            {
                Debug.LogWarning("CaseCatalog icinde hasta vakasi yok.");
                return;
            }

            Transform queuePoint = GetQueuePoint(CountReceptionPatients());
            Patient patient = Instantiate(patientPrefab, spawnPoint.position, spawnPoint.rotation);
            patient.gameObject.SetActive(true);
            patient.Initialize(clinicalCase, queuePoint);
            activePatients.Add(patient);
        }

        private void UpdateReceptionQueuePositions()
        {
            int queueIndex = 0;
            foreach (Patient patient in activePatients)
            {
                if (patient == null || patient.IsResolved)
                {
                    continue;
                }

                if (patient.State == PatientState.WalkingToReception || patient.State == PatientState.WaitingAtReception)
                {
                    Transform queuePoint = GetQueuePoint(queueIndex);
                    if (patient.Destination != queuePoint)
                    {
                        patient.SetReceptionDestination(queuePoint);
                    }
                    queueIndex++;
                }
            }
        }

        private Transform GetQueuePoint(int index)
        {
            if (receptionQueuePoints != null && receptionQueuePoints.Count > 0)
            {
                return receptionQueuePoints[Mathf.Clamp(index, 0, receptionQueuePoints.Count - 1)];
            }

            return receptionPoint;
        }

        private int CountReceptionPatients()
        {
            int count = 0;
            foreach (Patient patient in activePatients)
            {
                if (patient == null || patient.IsResolved)
                {
                    continue;
                }

                if (patient.State == PatientState.WalkingToReception || patient.State == PatientState.WaitingAtReception)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
