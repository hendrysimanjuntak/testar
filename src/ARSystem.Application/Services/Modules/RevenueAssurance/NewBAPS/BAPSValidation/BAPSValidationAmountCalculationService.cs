using ARSystem.Application.Interfaces;
using ARSystem.Application.Interfaces.Entities.TBIGSYSDB01.TBGARSystem;
using ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation;
using ARSystem.Domain.Enums;
using ARSystem.Domain.Models;
using ARSystem.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Services.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public class BAPSValidationAmountCalculationService : IBAPSValidationAmountCalculationService
    {
        private readonly IUnitOfWorkFactory _unitOfWorkFactory;
        private readonly CurrentUser _user;
        public BAPSValidationAmountCalculationService(
            IUnitOfWorkFactory unitOfWorkFactory,
            IApplicationContext applicationContext
        )
        {
            _unitOfWorkFactory = unitOfWorkFactory;
            _user = applicationContext.User;
        }
        public async Task<decimal> GetTotalAmount(
            string CustomerId,
            string StartDate,
            string EndDate,
            decimal InvoiceAmount,
            decimal ServiceAmount,
            decimal InstallationAmount,
            decimal DropFODistance,
            int ProductID,
            int STIPID,
            bool ProrateFormulation)
        {
            using (var uow = _unitOfWorkFactory.Create(ConnectionStringKey.TBIGSYSDB01_TBGARSystem))
            {
                var parameters = new[]
                {
                    new SqlParameter("@f_User", _user.UserId ?? (object)DBNull.Value),
                    new SqlParameter("@f_CustomerID", CustomerId ?? (object)DBNull.Value),
                    new SqlParameter("@f_StartDate", StartDate ?? (object)DBNull.Value),
                    new SqlParameter("@f_EndDate", EndDate ?? (object)DBNull.Value),
                    new SqlParameter("@f_BaseLeasePrice", InvoiceAmount),
                    new SqlParameter("@f_OMPrice", ServiceAmount),
                    new SqlParameter("@f_InstallationAmount", InstallationAmount),
                    new SqlParameter("@f_DropFODistance", DropFODistance),
                    new SqlParameter("@f_ProductID", ProductID),
                    new SqlParameter("@f_STIPID", STIPID),
                    new SqlParameter("@f_ProrateFormulation", ProrateFormulation),
                };

               var dt = await uow.GetRepository<object>()
                                  .ExecuteStoredProcedureToDataTableAsync("uspRACalculateProRateAmount", parameters);

                if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("RESULT"))
                {
                    var val = dt.Rows[0]["RESULT"];
                    return (val == DBNull.Value) ? 0m : Convert.ToDecimal(val);
                }
            }

            return 0m;
        }

    }
}
