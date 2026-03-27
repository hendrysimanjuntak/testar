using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using ARSystem.Domain.Interfaces;

namespace ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem
{
    [Table("mstPICADetail", Schema = "dbo")]
    public class mstPICADetail : IAuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int ID { get; set; }

            public string Description { get; set; } = string.Empty;

            public int? mstPICATypeID { get; set; }

            public bool? IsActive { get; set; }

            public string? CreatedBy { get; set; }

            public DateTime? CreatedDate { get; set; }

            public string? UpdatedBy { get; set; }

            public DateTime? UpdatedDate { get; set; }


    }
}
