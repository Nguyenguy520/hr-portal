namespace HRPortal.Domain.Enums;

public enum AssetType
{
    Laptop = 0,
    Desktop = 1,
    Mobile = 2,
    Tablet = 3,
    Monitor = 4,
    Keyboard = 5,
    Mouse = 6,
    Headset = 7,
    Printer = 8,
    Other = 99
}

public enum AssetStatus
{
    Available = 0,
    Assigned = 1,
    InRepair = 2,
    Retired = 3,
    Lost = 4,
    Damaged = 5
}
