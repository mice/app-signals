using System;

public enum SimpleEventID : int
{
    [SignalPayload]
    InventoryOpened = 0,

    [SignalPayload(typeof(int), typeof(int))]
    ItemUsed = 1,

    [SignalPayload(typeof(int))]
    ItemPickedUp = 2,

    [SignalPayload(typeof(string), typeof(int), typeof(bool))]
    ItemCrafted = 3,
}
