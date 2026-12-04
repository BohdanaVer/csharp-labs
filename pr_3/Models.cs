namespace pr_3;

public enum ShipmentStatus
{
    Created,
    InTransit,
    Arrived,
    Received
}

public interface IShipment
{
    string TrackingNumber { get; }
    decimal WeightKg { get; }
    ShipmentStatus Status { get; set; }
}

public class Parcel : IShipment
{
    public string TrackingNumber { get; }
    public decimal WeightKg { get; }
    public ShipmentStatus Status { get; set; }
    public string Recipient { get; }

    public Parcel(string trackingNumber, string recipient, decimal weightKg)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            throw new ArgumentException("Номер посилки не може бути порожнім.");
        }

        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Вага має бути додатною.");
        }

        TrackingNumber = trackingNumber.Trim().ToUpper();
        Recipient = recipient;
        WeightKg = weightKg;
        Status = ShipmentStatus.Created;
    }
}

public class Letter : IShipment
{
    public string TrackingNumber { get; }
    public decimal WeightKg { get; }
    public ShipmentStatus Status { get; set; }

    public Letter(string trackingNumber, decimal weightKg)
    {
        TrackingNumber = trackingNumber;
        WeightKg = weightKg;
        Status = ShipmentStatus.Created;
    }
}

public class StatusChangedEventArgs<T> : EventArgs
{
    public T Item { get; }
    public ShipmentStatus OldStatus { get; }
    public ShipmentStatus NewStatus { get; }

    public StatusChangedEventArgs(T item, ShipmentStatus oldStatus, ShipmentStatus newStatus)
    {
        Item = item;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}
