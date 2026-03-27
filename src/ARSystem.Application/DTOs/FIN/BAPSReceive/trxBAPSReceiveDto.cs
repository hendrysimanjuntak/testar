using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.DTOs.FIN.BAPSReceive
{
    public class trxBAPSReceiveDto
    {
        public List<long> logARActivityID { get; set; }
        public List<tempBAPSReceiveProcess> ListValidationID { get; set; }
        public bool IsReceive { get; set; }
        public int? mstPICATypeID { get; set; }
        public int? mstPICADetailID { get; set; }
        public string? Remarks { get; set; }
    }
}
