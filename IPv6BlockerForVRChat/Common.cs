using System.Diagnostics;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace IPv6BlockerForVRChat
{
    internal class Common
    {
        /// <summary>
        /// 2000::/3 に属する IPv6 アドレスが割り当てられているかを判定する。
        /// </summary>
        public static bool IsIPv6Enabled()
        {
            var ipv6Enabled = false;
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT IPAddress FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True");
                using var adapters = searcher.Get();
                foreach (ManagementObject adapter in adapters)
                {
                    using (adapter)
                    {
                        if (adapter["IPAddress"] is not string[] ipAddresses)
                        {
                            continue;
                        }

                        foreach (var ipAddress in ipAddresses)
                        {
                            if (!IPAddress.TryParse(ipAddress, out var address) ||
                                address.AddressFamily != AddressFamily.InterNetworkV6)
                            {
                                continue;
                            }

                            var addressBytes = address.GetAddressBytes();
                            if ((addressBytes[0] & 0xE0) == 0x20)
                            {
                                ipv6Enabled = true;
                                return ipv6Enabled;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is ManagementException or UnauthorizedAccessException or COMException)
            {
                ipv6Enabled = false;
            }
            return ipv6Enabled;
        }

        /// <summary>
        /// VRC起動確認
        /// </summary>
        public static bool IsVRCRunning()
        {
            if (Process.GetProcessesByName("VRChat").Length == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
