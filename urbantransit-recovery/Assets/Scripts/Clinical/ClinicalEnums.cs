namespace MidwifeClinic.Clinical
{
    public enum RoomType
    {
        Reception,
        Examination,
        Ultrasound,
        XRay,
        Vaccination,
        Pharmacy,
        Delivery,
        Treatment
    }

    public enum ProcedureType
    {
        Examination,
        Ultrasound,
        XRay,
        Vaccine,
        Medicine,
        DeliverySupport,
        Treatment
    }

    public enum PatientGender
    {
        Female,
        Male
    }

    public enum PatientState
    {
        WalkingToReception,
        WaitingAtReception,
        WalkingToWaitingArea,
        WaitingForRoom,
        WalkingToRoom,
        WaitingForProcedure,
        InProcedure,
        WaitingForDischarge,
        WalkingToPayment,
        WaitingForPayment,
        WalkingToExit,
        Complaining,
        AttackingBegum,
        Neutralized,
        Discharged
    }
}
