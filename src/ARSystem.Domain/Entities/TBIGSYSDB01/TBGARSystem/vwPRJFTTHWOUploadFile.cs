using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("vwPRJFTTHWOUploadFile", Schema = "dbo")]
    public class vwPRJFTTHWOUploadFile
    {
        [Key]
        public int ID { get; set; }
        public string? UniqueID { get; set; }
        public string? FileName { get; set; }
        public string? APIStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}

