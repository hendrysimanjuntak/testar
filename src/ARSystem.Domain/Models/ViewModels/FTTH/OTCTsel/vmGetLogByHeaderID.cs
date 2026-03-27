using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.StopAccrue;
using Microsoft.AspNetCore.Http;

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel
{
    public class vmGetLogByHeaderID
    {
        public int HeaderID { get; set; }
    }
}
