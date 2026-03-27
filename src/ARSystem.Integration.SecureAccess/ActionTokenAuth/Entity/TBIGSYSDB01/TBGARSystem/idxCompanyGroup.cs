using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionTokenAuth
{
    public static partial class ActionTokenConst
    {
        // idxCompanyGroupController inherits GeneralController<…>
        public const string idxCompanyGroup_Get_GET = "68c2…-view-guid…";
        public const string idxCompanyGroup_GetById_GET = "68c2…-detail-guid…";
        public const string idxCompanyGroup_Post_POST = "68c2…-create-guid…";
        public const string idxCompanyGroup_Put_PUT = "68c2…-update-guid…";
        public const string idxCompanyGroup_bulk_POST = "68c2…-bulkcreate-guid…";
        // …dan seterusnya untuk setiap GeneralController child.
    }
}
