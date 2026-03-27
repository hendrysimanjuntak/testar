using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.DTOs.FIN.BAPSReceiveFTTH
{
    public class trxBAPSReceiveFTTHDto
    {
        public List<long> trxFTTHReconHeaderID { get; set; }
        public bool IsReceive { get; set; }
        public int? mstPICATypeID { get; set; }
        public int? mstPICADetailID { get; set; }
        public string? Remarks { get; set; }
    }
}
