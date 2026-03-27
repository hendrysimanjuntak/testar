using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionToken
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class ActionTokenAuthorizeAttribute : AuthorizeAttribute
    {
        const string POLICY_PREFIX = "ActionToken";

        public ActionTokenAuthorizeAttribute(string actionToken)
        {
            // Policy name: “ActionToken:68c2…”
            Policy = $"{POLICY_PREFIX}:{actionToken}";
        }
    }
}
