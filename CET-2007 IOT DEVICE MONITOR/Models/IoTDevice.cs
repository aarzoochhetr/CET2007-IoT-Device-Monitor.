using System.Net;

namespace IoTMonitorApp.Models;

public enum DeviceStatus
{
    Online = 1,
    Offline = 2,
    Maintenance = 3
}

public abstract class NetworkNode
{
    public string DeviceId { get; protected set; } = string.Empty;
    public DateTime RegisteredAt { get; init; }

    protected NetworkNode(DateTime registeredAt)
    {
        RegisteredAt = registeredAt == default
            ? DateTime.UtcNow
            : DateTime.SpecifyKind(registeredAt, DateTimeKind.Utc);
    }

    public abstract string DescribeStatus();
}

public sealed class IoTDevice : NetworkNode
{
    private string _name = string.Empty;
    private string _ipAddress = string.Empty;
    private DeviceStatus _status;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Device name cannot be empty.", nameof(Name));
            _name = value.Trim();
        }
    }

    public string IpAddress
    {
        get => _ipAddress;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !IPAddress.TryParse(value.Trim(), out _))
                throw new ArgumentException("A valid IPv4 or IPv6 address is required.", nameof(IpAddress));
            _ipAddress = value.Trim();
        }
    }

    public DeviceStatus Status
    {
        get => _status;
        set
        {
            if (!Enum.IsDefined(typeof(DeviceStatus), value))
                throw new ArgumentException("Invalid device status value.", nameof(Status));
            _status = value;
        }
    }

    public DateTime LastSeen { get; private set; }

    public IoTDevice(string deviceId, string name, string ipAddress, DeviceStatus status = DeviceStatus.Online)
        : this(deviceId, name, ipAddress, status, DateTime.UtcNow, DateTime.UtcNow)
    {
    }

    public IoTDevice(
        string deviceId,
        string name,
        string ipAddress,
        DeviceStatus status,
        DateTime registeredAt,
        DateTime lastSeen)
        : base(registeredAt)
    {
        if (string.IsNullOrWhiteSpace(deviceId))
            throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));

        DeviceId = deviceId.Trim().ToUpperInvariant();
        Name = name;
        IpAddress = ipAddress;
        Status = status;
        LastSeen = lastSeen == default
            ? DateTime.UtcNow
            : DateTime.SpecifyKind(lastSeen, DateTimeKind.Utc);
    }

    public void MarkSeen()
    {
        LastSeen = DateTime.UtcNow;
    }

    public override string DescribeStatus()
    {
        return $"[{DeviceId}] {Name} | IP: {IpAddress} | Status: {Status} | Last Seen (UTC): {LastSeen:yyyy-MM-dd HH:mm}";
    }
}