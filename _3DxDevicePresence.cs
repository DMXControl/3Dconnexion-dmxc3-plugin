using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace Lumos3DconnexionPlugin
{
    /// <summary>
    /// Finds out, whether a 3D mouse is connected. The 3DxWare driver opens its device also without a connected mouse,
    /// so the HID devices of Windows are searched for a multi-axis controller of 3Dconnexion instead.
    /// </summary>
    internal static class _3DxDevicePresence
    {
        // 3Dconnexion and the older devices, which were sold by Logitech
        private static readonly ushort[] VENDOR_IDS = { 0x256F, 0x046D };

        // Generic Desktop page, Multi-axis Controller
        private const ushort USAGE_PAGE_GENERIC_DESKTOP = 0x01;
        private const ushort USAGE_MULTI_AXIS_CONTROLLER = 0x08;

        private const uint RIM_TYPEHID = 2;
        private const uint RIDI_DEVICEINFO = 0x2000000B;

        /// <returns>true, if a 3D mouse (or its wireless receiver) is connected</returns>
        public static bool IsDeviceConnected()
        {
            uint deviceCount = 0;
            var listItemSize = (uint)Marshal.SizeOf(typeof(RawInputDeviceListItem));
            if (GetRawInputDeviceList(null, ref deviceCount, listItemSize) != 0 || deviceCount == 0)
                return false;

            var devices = new RawInputDeviceListItem[deviceCount];
            if (GetRawInputDeviceList(devices, ref deviceCount, listItemSize) == uint.MaxValue)
                return false;

            return devices.Take((int)deviceCount).Where(device => device.Type == RIM_TYPEHID).Any(device => IsMultiAxisController(device.Device));
        }

        private static bool IsMultiAxisController(IntPtr device)
        {
            var info = new RawInputDeviceInfo { Size = (uint)Marshal.SizeOf(typeof(RawInputDeviceInfo)) };
            var size = info.Size;
            if (GetRawInputDeviceInfo(device, RIDI_DEVICEINFO, ref info, ref size) == uint.MaxValue)
                return false;

            return (info.Hid.UsagePage == USAGE_PAGE_GENERIC_DESKTOP) && (info.Hid.Usage == USAGE_MULTI_AXIS_CONTROLLER)
                && VENDOR_IDS.Contains((ushort)info.Hid.VendorID);
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputDeviceList([Out] RawInputDeviceListItem[] devices, ref uint deviceCount, uint listItemSize);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputDeviceInfo(IntPtr device, uint command, ref RawInputDeviceInfo info, ref uint size);

        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputDeviceListItem
        {
            public IntPtr Device;
            public uint Type;
        }

        // RID_DEVICE_INFO: the union is as large as the keyboard information (6 DWORDs)
        [StructLayout(LayoutKind.Explicit, Size = 32)]
        private struct RawInputDeviceInfo
        {
            [FieldOffset(0)]
            public uint Size;

            [FieldOffset(4)]
            public uint Type;

            [FieldOffset(8)]
            public RawInputHidInfo Hid;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RawInputHidInfo
        {
            public uint VendorID;
            public uint ProductID;
            public uint VersionNumber;
            public ushort UsagePage;
            public ushort Usage;
        }
    }
}
