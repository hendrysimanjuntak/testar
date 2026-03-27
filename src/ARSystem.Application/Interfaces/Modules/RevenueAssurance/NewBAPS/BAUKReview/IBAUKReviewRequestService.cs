using ARSystem.Domain.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Domain.Models.ViewModels.BAUKReview;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAUKReview
{
    public interface IBAUKReviewRequestService
    {
        public Task<logARActivity> Create(vmNewBapsBAUKReview dataPost);
    }
}
