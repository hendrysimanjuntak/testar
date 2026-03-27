using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Interfaces
{
    public interface ITenantAwareEntity
    {
        int? MstCompanyGroupID { get; set; }
        int? MstCompanyID { get; set; } // Gunakan int? karena nullable
    }
}
