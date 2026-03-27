using ARSystem.API.RevenueAssurance.Middleware;
using ARSystem.Application.Interfaces.Entities;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ARSystem.API.RevenueAssurance.Areas.NewBAPS.Controllers.CheckingDocument
{
    [Area("NewBAPS")]
    [SubArea("CheckingDocument")]
    [ApiController]
    [Route("api/[area]/[subarea]/[controller]")]
    public class DocumentListController : ControllerBase
    {
        private readonly IBaseService<vwNewBAPSCheckingDocumentList> _service;
        private readonly IWebHostEnvironment _env;

        public DocumentListController(IBaseService<vwNewBAPSCheckingDocumentList> service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        [HttpGet("{SONumber}/{SiteID}/{CustomerID}")]
        public async Task<IActionResult> GetDocumentList(string SONumber, string SiteID, string CustomerID)
        {
            Expression<Func<vwNewBAPSCheckingDocumentList, bool>>? customFilter = null;

            if (!string.IsNullOrEmpty(SONumber))
                customFilter = _service.CombineFiltersHelper(customFilter, f => f.SONumber == SONumber)!;

            if (!string.IsNullOrEmpty(SiteID))
                customFilter = _service.CombineFiltersHelper(customFilter, f => f.SiteID == SiteID)!;

            if (!string.IsNullOrEmpty(CustomerID))
                customFilter = _service.CombineFiltersHelper(customFilter, f => f.CustomerID == CustomerID)!;

            var result = await _service.GetListAsync(customFilter);

            return Ok(result);
        }

        [HttpGet("getDocumentSupport")]
        public async Task<IActionResult> GetDocSupport(string companyId, string siteId)
        {
            var list = new List<DocumentSupport>();
            try
            {
                string path = Path.Combine(_env.ContentRootPath, "X7xEa5B8gxpW5QCyrPm3", companyId, siteId);
                string[] filesPath = Directory.Exists(path) ? Directory.GetFiles(path) : new string[0];

                for (int i = 0; i < filesPath.Length; i++)
                {
                    string fileName = Path.GetFileName(filesPath[i]);
                    list.Add(new DocumentSupport { No = i + 1, DocumentName = fileName, UrlPath = $@"\{companyId}\{siteId}\{fileName}" });
                }

                return Ok(new { data = list, recordsTotal = filesPath.Length, recordsFiltered = filesPath.Length });
            }
            catch (Exception ex)
            {
                list.Add(new DocumentSupport
                {
                    ErrorType = 1,
                    ErrorMessage = ex.Message,
                    DocumentName = "",
                    No = 0
                });
                return Ok(new { data = list, recordsTotal = 0, recordsFiltered = 0 });
            }
        }
        public class DocumentSupport
        {
            public int No { get; set; }
            public string DocumentName { get; set; }
            public string UrlPath { get; set; }
            public int ErrorType { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
