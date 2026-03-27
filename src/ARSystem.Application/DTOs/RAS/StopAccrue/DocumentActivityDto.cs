namespace ARSystem.Application.DTOs.RAS.StopAccrue
{
    public class DocumentActivityDto
    {
        public DocumentActivityDetailDto? Submitted { get; set; }
        public DocumentActivityDetailDto? Reviewed { get; set; }
        public List<DocumentActivityDetailDto>? PICs { get; set; }
        public DocumentActivityDetailDto? Recommended { get; set; }
        public DocumentActivityDetailDto? ResolvedAsset { get; set; }
        public DocumentActivityDetailDto? ResolvedAcc { get; set; }
        public DocumentActivityDetailDto? ResolvedFin { get; set; }
    }
}
