using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Enums
{
    public enum HostingEnvironmentType
    {
        Unknown = 0,
        WindowsIIS = 1,
        WindowsKestrel = 2,
        Linux = 3,
        LinuxDocker = 4
    }
}
