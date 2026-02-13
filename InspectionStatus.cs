using System;

namespace VehicleInspection.InspectionStatus
{
    public enum InspectionStatus
    {
        New = 1,
        InProgress = 2,
        ReadyForCheck = 3,
        Corrected = 4,
        NoDefect = 5
    }
}
