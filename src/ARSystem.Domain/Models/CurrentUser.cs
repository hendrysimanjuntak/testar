using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Models
{
    public class CurrentUser
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string EmployeeID { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string PositionCode { get; set; }
        public string PositionName { get; set; }
        public string JobTitleCode { get; set; }
        public string JobTitleName { get; set; }
        public string Superior { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string DivisionCode { get; set; }
        public string DivisionName { get; set; }
        public string DirectorateCode { get; set; }
        public string DirectorateName { get; set; }
        public string Avatar { get; set; }
        public string UserToken { get; set; }
    }
}
