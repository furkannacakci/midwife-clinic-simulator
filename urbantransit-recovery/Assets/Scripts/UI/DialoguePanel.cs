using System;
using MidwifeClinic.Clinical;
using UnityEngine;
using UnityEngine.UI;

namespace MidwifeClinic.UI
{
    public sealed class DialoguePanel : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text patientNameText;
        [SerializeField] private Text complaintText;
        [SerializeField] private Button examinationButton;
        [SerializeField] private Button ultrasoundButton;
        [SerializeField] private Button xrayButton;
        [SerializeField] private Button vaccinationButton;
        [SerializeField] private Button pharmacyButton;
        [SerializeField] private Button deliveryButton;
        [SerializeField] private Button closeButton;

        private Patient currentPatient;
        private Action<Patient, RoomType> roomSelected;
        private Action closed;
        private bool buttonsWired;

        private void Awake()
        {
            WireButtonsOnce();
        }

        private void Start()
        {
            Close();
        }

        public void InitializeClosed()
        {
            WireButtonsOnce();
            Close();
        }

        private void WireButtonsOnce()
        {
            if (buttonsWired)
            {
                return;
            }

            if (examinationButton == null || ultrasoundButton == null || xrayButton == null ||
                vaccinationButton == null || pharmacyButton == null || deliveryButton == null || closeButton == null)
            {
                return;
            }

            WireButton(examinationButton, RoomType.Examination);
            WireButton(ultrasoundButton, RoomType.Ultrasound);
            WireButton(xrayButton, RoomType.XRay);
            WireButton(vaccinationButton, RoomType.Vaccination);
            WireButton(pharmacyButton, RoomType.Pharmacy);
            WireButton(deliveryButton, RoomType.Delivery);
            closeButton?.onClick.AddListener(() => closed?.Invoke());
            buttonsWired = true;
        }

        public void Open(Patient patient, Action<Patient, RoomType> onRoomSelected, Action onClosed)
        {
            WireButtonsOnce();
            currentPatient = patient;
            roomSelected = onRoomSelected;
            closed = onClosed;

            if (patientNameText != null)
            {
                patientNameText.text = patient.Case.PatientName;
            }

            if (complaintText != null)
            {
                complaintText.text = patient.Case.Complaint;
            }

            if (root != null)
            {
                root.SetActive(true);
            }
        }

        public void Close()
        {
            if (root != null)
            {
                root.SetActive(false);
            }

            currentPatient = null;
            roomSelected = null;
            closed = null;
        }

        private void WireButton(Button button, RoomType roomType)
        {
            if (buttonsWired)
            {
                return;
            }

            button?.onClick.AddListener(() =>
            {
                if (currentPatient != null)
                {
                    roomSelected?.Invoke(currentPatient, roomType);
                }
            });
        }
    }
}
