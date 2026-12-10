using System;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;


namespace PR2_Service
{
    internal class SystemMetricsProvider
    {
        // системные вызовы

        //структура для ЦПУ
        [StructLayout(LayoutKind.Sequential)]
        struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
            public ulong ToUInt64() => ((ulong)dwHighDateTime << 32) | dwLowDateTime;

        }

        // вызов сис функции для получения времени работы CPU
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetSystemTimes(
            out FILETIME lpIdleTime,
            out FILETIME lpKernelTime,
            out FILETIME lpUserTime);

        // пред замер
        private static ulong _prevIdle = 0;
        private static ulong _prevKernel = 0;
        private static ulong _prevUser = 0;

        public static double GetCpuUsage()
        {
            // вычисление процента загрузки ЦПУ
            if (!GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user))
                return 0;

            if (_prevKernel == 0)
            {
                _prevIdle = idle.ToUInt64();
                _prevKernel = kernel.ToUInt64();
                _prevUser = user.ToUInt64();
                return 0;
            }

            ulong deltaIdle = idle.ToUInt64() - _prevIdle;
            ulong deltaKernel = kernel.ToUInt64() - _prevKernel;
            ulong deltaUser = user.ToUInt64() - _prevUser;

            _prevIdle = idle.ToUInt64();
            _prevKernel = kernel.ToUInt64();
            _prevUser = user.ToUInt64();

            ulong totalTime = deltaKernel + deltaUser;

            if (totalTime == 0)
                return 0;

            double res = (1 - ((double)deltaIdle / totalTime)) * 100;

            return Math.Round(res, 1);

        }


        // структура для памяти
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }


        // сис вызов для парам памяти
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        public static double GetRamUsage()
        {
            // получение данных о занятой памяти
            MEMORYSTATUSEX memStatus = new MEMORYSTATUSEX();
            memStatus.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));

            if (GlobalMemoryStatusEx(ref memStatus))
            {
                return (double)memStatus.dwMemoryLoad;
            }
            return 0;
        }

        public static double GetDiskUsage()
        {
            // вычисление процента занятого места на диске
            try
            {
                var drives = DriveInfo.GetDrives().Where(d => d.IsReady && d.DriveType == DriveType.Fixed);

                if (!drives.Any()) return 0;

                long totalSize = 0;
                long totalFree = 0;

                foreach (var drive in drives)
                {
                    totalSize += drive.TotalSize;
                    totalFree += drive.TotalFreeSpace;
                }

                if (totalSize == 0) return 0;


                return Math.Round((totalSize - totalFree) / (double)totalSize * 100.0, 1);
            }
            catch { return 0; }
        }

        // сис вызов сети
        private static long _prevBytesReceived = 0;
        private static long _prevBytesSent = 0;
        private static DateTime _prevNetTime = DateTime.MinValue;

        public static (double RxKbps, double TxKbps) GetNetworkSpeed()
        {
            // вычисление скорости интернета    
            try
            {
                long currentRx = 0;
                long currentTx = 0;

                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up && ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    {
                        var stats = ni.GetIPv4Statistics();
                        currentRx += stats.BytesReceived;
                        currentTx += stats.BytesSent;
                    }
                }
                if (_prevNetTime == DateTime.MinValue)
                {
                    _prevBytesReceived = currentRx;
                    _prevBytesSent = currentTx;
                    _prevNetTime = DateTime.Now;
                    return (0, 0);
                }

                double secondPassed = (DateTime.Now - _prevNetTime).TotalSeconds;
                if (secondPassed < 0.1) return (0, 0);

                long deltaRx = currentRx - _prevBytesReceived;
                long deltaTx = currentTx - _prevBytesSent;

                _prevBytesReceived = currentRx;
                _prevBytesSent = currentTx;
                _prevNetTime = DateTime.Now;

                double rxKbps = Math.Round((deltaRx / 1024.0 / secondPassed), 1);
                double txKbps = Math.Round((deltaTx / 1024.0 / secondPassed), 1);

                return (rxKbps, txKbps);
            }

            catch { return (0, 0); }

        }

    }
}
