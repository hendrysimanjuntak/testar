using ARSystem.Domain.Models.Datatables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Interfaces
{
    public interface IParamSearch
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public DataTablesSearch Search { get; set; }
        public string? CompanyID { get; set; }
        public string? OperatorID { get; set; }
        public int? Year { get; set; }
    }
}
