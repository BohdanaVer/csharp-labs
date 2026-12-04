namespace pr_3;

public class Tracker<T> where T : IShipment
{
    public const decimal StandardRatePerKg = 40m;

    private readonly List<T> _items = new();

    private Func<T, decimal>? _tariff;

    public event EventHandler<StatusChangedEventArgs<T>>? StatusChanged;

    public int Count => _items.Count;

    public bool HasTariff => _tariff is not null;

    public void Add(T item)
    {
        if (Find(item.TrackingNumber) is not null)
        {
            throw new InvalidOperationException($"Посилка з номером {item.TrackingNumber} вже існує.");
        }

        _items.Add(item);
    }

    public T? Find(string trackingNumber) =>
        _items.Find(x => string.Equals(x.TrackingNumber, trackingNumber.Trim(), StringComparison.OrdinalIgnoreCase));

    public bool AdvanceStatus(string trackingNumber)
    {
        T? item = Find(trackingNumber);

        if (item is null || item.Status == ShipmentStatus.Received)
        {
            return false;
        }

        ShipmentStatus oldStatus = item.Status;
        item.Status = (ShipmentStatus)((int)item.Status + 1);

        OnStatusChanged(new StatusChangedEventArgs<T>(item, oldStatus, item.Status));
        return true;
    }

    public decimal GetCost(T item) => _tariff?.Invoke(item) ?? item.WeightKg * StandardRatePerKg;

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    public void SetTariff(Func<T, decimal>? tariff) => _tariff = tariff;

    protected virtual void OnStatusChanged(StatusChangedEventArgs<T> e) => StatusChanged?.Invoke(this, e);
}
