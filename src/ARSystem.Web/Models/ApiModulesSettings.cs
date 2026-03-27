namespace ARSystem.Web.Models
{
    public class ApiModulesSettings
    {
        public string BaseUrl { get; set; }
        public string TBIGSYSDB01_TBGARSystem { get; set; }
        public string TBIGSYSDB01_TBiGSys { get; set; }
        public string RA { get; set; }
        public string RAS { get; set; }
        public string RecNonTsel { get; set; }
        public string RecTsel { get; set; }
        public string Dashboard { get; set; }
        public string ARD { get; set; }
        public string ARR { get; set; }
        public string NewBAPS { get; set; }
        public string tbigsysdoc { get; set; }
        //public string SignalRUrl { get; set; }
        public List<string> SignalRUrls { get; set; }
    }
}
