using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARSystem.Domain.Enums.RevenueAssurance.ReconcilePKP
{
    public enum Module
    {
        Recurring_ReconcileInputTsel = 1,
        Recurring_ReconcileInputNonTsel = 2,
        ReconcilePkp_UploadDataCustomer = 3
    }

    public enum TemplateName
    {
        Template_Upload_Recurring_ReconcileInputTsel = 1,
        Template_Upload_Recurring_ReconcileInputNonTsel = 2,
        Template_Upload_ReconcilePKP = 3
    }

    public enum StatusProcess
    {
        Enqueued = 1,
        Processing = 2,
        Succeeded = 3,
        Failed = 4
    }

    public enum RowStatusProcess
    {
        NotProcessed = 1,
        Inserted = 2,
        Deleted = 3
    }

    public enum CompanyGroup
    {
        TBIG = 1,
        UMU = 2,
        PKP = 3,
    }

    public static class ValidationType
    {
        public const string FORMAT = "FORMAT";
        public const string COMPARE = "COMPARE";
        public const string EXIST = "EXIST";
        public const string DUPLICATE = "DUPLICATE";
    }

    public static class ColumnDataType
    {
        public const string STRING = "STRING";
        public const string NUMBER = "NUMBER";
        public const string DATE = "DATE";
        public const string BOOLEAN = "BOOLEAN";
        public const string INT = "INT";
    }


    public static class ModuleCode
    {
        public const string ReconcileInputTsel = "001";
        public const string ReconcileInputNonTsel = "002";
        public const string ReconcilePKP = "003";
    }

    public static class ProductCode
    {
        public const string ReconcileInputTsel = "RECTSEL";
        public const string ReconcileInputNonTsel = "RECNONTSEL";
        public const string ReconcilePKP = "RECPKP";
    }
}
