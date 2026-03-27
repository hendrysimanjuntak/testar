using ARSystem.API.Master.Controllers;
using ARSystem.API.Master.Middleware;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ARSystem.API.Master.Areas.TBIGSYSDB01.Controllers.TBGARSystem
{
    [ApiController]
    [Area("TBIGSYSDB01")]
    [SubArea("TBGARSystem")]
    public class logRABulkTransactionReconcilePKPValidationValueController(IlogRABulkTransactionReconcilePKPValidationValueService IlogRABulkTransactionReconcilePKPValidationValueService) : GeneralController<IlogRABulkTransactionReconcilePKPValidationValueService, logRABulkTransactionReconcilePKPValidationValue>(IlogRABulkTransactionReconcilePKPValidationValueService)
    {
    }
}
