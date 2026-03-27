using ARSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;
using System.Linq;

namespace ARSystem.Application.Helpers
{
    public  static class HostingHelper
    {
        public  static HostingEnvironmentType GetHostingEnvironment()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var isIIS = Environment.GetEnvironmentVariable("IIS_HTTPAUTH") != null;
                if (isIIS)
                {
                    return HostingEnvironmentType.WindowsIIS;
                }
                else
                {
                    return HostingEnvironmentType.WindowsKestrel;
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (File.Exists("/proc/1/cgroup"))
                {
                    var lines = File.ReadAllLines("/proc/1/cgroup");
                    if (lines.Any(l => l.Contains("docker") || l.Contains("kubepods")))
                        return HostingEnvironmentType.LinuxDocker;
                }
                return HostingEnvironmentType.Linux;
            }
            else
            {
                return HostingEnvironmentType.Unknown;
            }
        }
        public static string GetFolderPathByEnvironment(string baseFolder, string targetFolder)
        {
            var env = GetHostingEnvironment();
            string basePath = FileHelper.GetBasePath();

            string folderPath = env switch
            {
                HostingEnvironmentType.WindowsIIS => Path.Combine(basePath, baseFolder, targetFolder),
                HostingEnvironmentType.WindowsKestrel => Path.Combine(basePath, baseFolder, targetFolder),
                HostingEnvironmentType.Linux => Path.Combine(basePath, baseFolder, targetFolder),
                HostingEnvironmentType.LinuxDocker => Path.Combine(basePath, baseFolder, targetFolder),
                _ => Path.Combine(basePath, "Unknown", baseFolder, targetFolder),
            };

            try
            {
                Directory.CreateDirectory(folderPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to create folder '{folderPath}': {ex.Message}");
            }

            return folderPath;
        }


    }
}
