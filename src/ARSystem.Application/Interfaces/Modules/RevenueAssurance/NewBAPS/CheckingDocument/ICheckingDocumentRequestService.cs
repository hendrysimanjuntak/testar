using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.CheckingDocument;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.CheckingDocument
{
    public interface ICheckingDocumentRequestService
    {
        public Task<trxRALogActivity> Create(vmNewBapsCheckingDocument dataPost);
    }
}
