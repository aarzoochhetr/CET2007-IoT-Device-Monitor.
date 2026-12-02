using System;
using System.Collections.Generic;
using System.Linq;
using IoTMonitorApp.Models;

namespace IoTMonitorApp.Managers
{
    public class DeviceManager
    {
        private readonly List<IoTDevice> _devices = new();

        // Display the number of registered devices
        public int DeviceCount => _devices.Count;

        // Check whether a device ID already exists
        public bool DeviceExists(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
                return false;

            return _devices.Any(device =>
                device.DeviceId.Equals(
                    deviceId.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Check whether an IP address is already assigned
        public bool IpAddressExists(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            return _devices.Any(device =>
                device.IpAddress.Equals(
                    ipAddress.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Register a new device: rejects null, prevents duplicates, returns success flag
        public bool RegisterDevice(IoTDevice? device)
        {
            if (device is null)
                return false;

            if (DeviceExists(device.DeviceId) || IpAddressExists(device.IpAddress))
                return false;

            _devices.Add(device);
            return true;
        }

        // Update a device's status if found; returns true on success, false if not found
        public bool UpdateDeviceStatus(string deviceId, DeviceStatus newStatus)
        {
            IoTDevice? device = FindDevice(deviceId);
            if (device is null)
                return false;

            device.Status = newStatus;
            device.MarkSeen();
            return true;
        }

        // Sort a copy of registered devices by Name (A-Z) using Bubble Sort
        public List<IoTDevice> SortDevicesByNameBubbleSort()
        {
            List<IoTDevice> sortedDevices = new List<IoTDevice>(_devices);
            int count = sortedDevices.Count;

            for (int pass = 0; pass < count - 1; pass++)
            {
                bool swapped = false;

                for (int i = 0; i < count - pass - 1; i++)
                {
                    if (string.Compare(
                        sortedDevices[i].Name,
                        sortedDevices[i + 1].Name,
                        StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        IoTDevice temp = sortedDevices[i];
                        sortedDevices[i] = sortedDevices[i + 1];
                        sortedDevices[i + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }

            return sortedDevices;
        }

        // Find a device using its ID
        public IoTDevice? FindDevice(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
                return null;

            return _devices.FirstOrDefault(device =>
                device.DeviceId.Equals(
                    deviceId.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Return all registered devices
        public IReadOnlyList<IoTDevice> GetAllDevices()
        {
            return _devices.AsReadOnly();
        }

        // Display all devices
        public void DisplayAllDevices()
        {
            if (_devices.Count == 0)
            {
                Console.WriteLine("No devices registered.");
                return;
            }

            foreach (IoTDevice device in _devices)
            {
                Console.WriteLine(device.DescribeStatus());
            }
        }
    }
}