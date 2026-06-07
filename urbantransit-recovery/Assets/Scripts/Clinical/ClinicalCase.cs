using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    [Serializable]
    public sealed class ClinicalCase
    {
        [SerializeField] private string caseId;
        [SerializeField] private string patientName;
        [SerializeField] private PatientGender gender;
        [SerializeField, TextArea(2, 4)] private string complaint;
        [SerializeField] private RoomType targetRoom;
        [SerializeField] private ProcedureType requiredProcedure;
        [SerializeField] private float procedureDuration = 4f;
        [SerializeField] private int payment = 120;
        [SerializeField, TextArea(2, 4)] private string successMessage;
        [SerializeField, TextArea(2, 4)] private string resultMessage;
        [SerializeField] private bool needsTreatmentAfterResult;
        [SerializeField] private float treatmentDuration = 5f;
        [SerializeField] private int treatmentPayment = 180;
        [SerializeField, TextArea(2, 4)] private string treatmentResultMessage;
        [SerializeField] private List<string> wrongChoiceHints = new();

        public string CaseId => caseId;
        public string PatientName => patientName;
        public PatientGender Gender => gender;
        public string Complaint => complaint;
        public RoomType TargetRoom => targetRoom;
        public ProcedureType RequiredProcedure => requiredProcedure;
        public float ProcedureDuration => procedureDuration;
        public int Payment => payment;
        public string SuccessMessage => successMessage;
        public string ResultMessage => string.IsNullOrWhiteSpace(resultMessage) ? successMessage : resultMessage;
        public bool NeedsTreatmentAfterResult => needsTreatmentAfterResult;
        public float TreatmentDuration => treatmentDuration;
        public int TreatmentPayment => treatmentPayment;
        public string TreatmentResultMessage => string.IsNullOrWhiteSpace(treatmentResultMessage)
            ? "Tedavi tamamlandi. Hasta taburcu edilebilir."
            : treatmentResultMessage;
        public IReadOnlyList<string> WrongChoiceHints => wrongChoiceHints;

        public ClinicalCase(
            string caseId,
            string patientName,
            string complaint,
            RoomType targetRoom,
            ProcedureType requiredProcedure,
            string successMessage)
        {
            this.caseId = caseId;
            this.patientName = patientName;
            this.complaint = complaint;
            this.targetRoom = targetRoom;
            this.requiredProcedure = requiredProcedure;
            this.successMessage = successMessage;
        }

        public ClinicalCase(
            string caseId,
            string patientName,
            PatientGender gender,
            string complaint,
            RoomType targetRoom,
            ProcedureType requiredProcedure,
            float procedureDuration,
            int payment,
            string successMessage,
            string resultMessage,
            bool needsTreatmentAfterResult = false,
            float treatmentDuration = 5f,
            int treatmentPayment = 180,
            string treatmentResultMessage = "")
        {
            this.caseId = caseId;
            this.patientName = patientName;
            this.gender = gender;
            this.complaint = complaint;
            this.targetRoom = targetRoom;
            this.requiredProcedure = requiredProcedure;
            this.procedureDuration = procedureDuration;
            this.payment = payment;
            this.successMessage = successMessage;
            this.resultMessage = resultMessage;
            this.needsTreatmentAfterResult = needsTreatmentAfterResult;
            this.treatmentDuration = treatmentDuration;
            this.treatmentPayment = treatmentPayment;
            this.treatmentResultMessage = treatmentResultMessage;
        }

        public string GetWrongChoiceHint()
        {
            if (wrongChoiceHints == null || wrongChoiceHints.Count == 0)
            {
                return "Bu yonlendirme hastanin sikayetine tam uymuyor. Sikayeti tekrar dinleyip daha uygun odayi sec.";
            }

            return wrongChoiceHints[UnityEngine.Random.Range(0, wrongChoiceHints.Count)];
        }
    }
}
