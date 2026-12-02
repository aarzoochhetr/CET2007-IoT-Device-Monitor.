using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using IoTMonitorApp.Models;

namespace IoTMonitorApp.Persistence
{
    public sealed class DeviceRecordDto
    {
        public DeviceRecordDto() { }

        public string DeviceId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public DeviceStatus Status { get; set; }
        public DateTime RegisteredAt { get; set; }
        public DateTime LastSeen { get; set; }

        public static DeviceRecordDto FromModel(IoTDevice device)
        {
            if (device is null)
                throw new ArgumentNullException(nameof(device));

            return new DeviceRecordDto
            {
                DeviceId = device.DeviceId,
                Name = device.Name,
                IpAddress = device.IpAddress,
                Status = device.Status,
                RegisteredAt = device.RegisteredAt,
                LastSeen = device.LastSeen
            };
        }

        public IoTDevice ToModel()
        {
            if (!Enum.IsDefined(typeof(DeviceStatus), Status))
            {
                throw new InvalidDataException($"Invalid device status '{(int)Status}' for device '{DeviceId}'.");
            }

            try
            {
                return new IoTDevice(DeviceId, Name, IpAddress, Status, RegisteredAt, LastSeen);
            }
            catch (ArgumentException ex)
            {
                throw new InvalidDataException($"Invalid data in device record '{DeviceId}': {ex.Message}", ex);
            }
        }
    }

    public class DeviceFileService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _serializerOptions;

        public string FilePath => _filePath;

        public DeviceFileService(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            _filePath = filePath.Trim();
            _serializerOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public void SaveDevices(IEnumerable<IoTDevice> devices)
        {
            if (devices is null)
                throw new ArgumentNullException(nameof(devices));

            try
            {
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                List<DeviceRecordDto> records = devices
                    .Select(DeviceRecordDto.FromModel)
                    .ToList();

                string json = JsonSerializer.Serialize(records, _serializerOptions);
                File.WriteAllText(_filePath, json);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Access denied while writing to '{_filePath}'.", ex);
            }
            catch (IOException ex)
            {
                throw new IOException($"Failed to save devices to '{_filePath}': {ex.Message}", ex);
            }
        }

        public List<IoTDevice> LoadDevices()
        {
            if (!File.Exists(_filePath))
            {
                return new List<IoTDevice>();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<IoTDevice>();
                }

                List<DeviceRecordDto?>? records = JsonSerializer.Deserialize<List<DeviceRecordDto?>>(json, _serializerOptions);
                if (records is null)
                {
                    throw new InvalidDataException($"JSON root in '{_filePath}' deserialized to null.");
                }

                var loadedDevices = new List<IoTDevice>();
                var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                for (int i = 0; i < records.Count; i++)
                {
                    DeviceRecordDto? record = records[i];
                    if (record is null)
                    {
                        throw new InvalidDataException($"Device record at index {i} in '{_filePath}' is null.");
                    }

                    IoTDevice device = record.ToModel();
                    if (!seenIds.Add(device.DeviceId))
                    {
                        throw new InvalidDataException($"Duplicate device ID '{device.DeviceId}' found in '{_filePath}'.");
                    }

                    loadedDevices.Add(device);
                }

                return loadedDevices;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"Malformed JSON in '{_filePath}': {ex.Message}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Access denied while reading '{_filePath}'.", ex);
            }
            catch (InvalidDataException)
            {
                throw;
            }
            catch (IOException ex)
            {
                throw new IOException($"Failed to load devices from '{_filePath}': {ex.Message}", ex);
            }
        }
    }
}