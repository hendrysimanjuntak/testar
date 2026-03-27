using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Integration.SecureAccess.ActionToken
{
    public class ActionTokenRequirement : IAuthorizationRequirement
    {
        public string Token { get; }
        public ActionTokenRequirement(string token) => Token = token;
    }
}
