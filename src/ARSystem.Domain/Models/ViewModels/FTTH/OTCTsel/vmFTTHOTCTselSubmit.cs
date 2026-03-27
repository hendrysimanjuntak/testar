using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;

namespace ARSystem.Domain.Models.ViewModels.FTTH.OTCTsel
{
    public class vmFTTHOTCTselSubmit
    {
        public trxFTTHOTCTselHeader Header { get; set; }
        public List<trxFTTHOTCTselDetail> Details { get; set; }
    }

}

