using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Enums
{
    public enum BackgroundJobStatus
    {
        /// <summary>Job baru saja dimasukkan ke queue, menunggu dieksekusi</summary>
        Queued = 0,

        /// <summary>Job sedang berjalan</summary>
        Running = 1,

        /// <summary>Job selesai sukses</summary>
        Completed = 2,

        /// <summary>Job dibatalkan (cancel)</summary>
        Canceled = 3,

        /// <summary>Job gagal karena exception</summary>
        Failed = 4
    }
}
