using ARSystem.Application.DTOs.FIN.PrintInvoice;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Application.DTOs.FIN.TowerSAP
{
    public class trxTowerSAPDto
    {
        public long? ID { get; set; }
        public long? trxInvoiceID { get; set; }
        public string? ReturnTo { get; set; }
        public string? Remarks { get; set; }
    }
}
