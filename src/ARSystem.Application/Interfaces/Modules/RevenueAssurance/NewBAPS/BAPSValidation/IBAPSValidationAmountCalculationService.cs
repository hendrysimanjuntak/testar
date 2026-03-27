using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Application.Interfaces.Modules.RevenueAssurance.NewBAPS.BAPSValidation
{
    public interface IBAPSValidationAmountCalculationService
    {
        Task<Decimal> GetTotalAmount(string CustomerId, string StartDate, string EndDate, decimal InvoiceAmount, decimal ServiceAmount, decimal InstallationAmount, decimal DropFODistance, int ProductID, int STIPID, bool ProrateFormulation);
    }
}
