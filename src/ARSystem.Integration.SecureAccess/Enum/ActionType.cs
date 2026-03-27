using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.Enum
{
    public enum ActionType
    {
        ReadList,
        ReadSingle,
        Create,
        Update,
        BulkCreate,
        BulkUpdate,
        Upsert,
        Sync
    }
}
