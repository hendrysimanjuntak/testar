const Helper = {
    DecisionType: async function () {
        try {
            const decisionList = [
                { id: "Hold", text: "Hold" },
                { id: "Approve", text: "Approve" },
                { id: "Reject", text: "Reject" }
            ];

            const $ddl = $("#ddlDecision");
            $ddl.empty().append("<option></option>");

            decisionList.forEach(item => {
                $ddl.append(`<option value="${item.id}">${item.text}</option>`);
            });

            $ddl.select2({
                placeholder: "Select Decision",
                width: "100%"
            });

            // 🔥 TRIGGER UTAMA DI SINI
            $ddl.off("change.decision").on("change.decision", async function () {
                const decision = $(this).val();

                if (decision === 'Hold') {
                    $('#holdSection').slideDown(200);
                    // 🔥 CALL DATABASE
                    await Helper.BindDepartment();
                    setTimeout(() => {
                        $('#smartwizard').smartWizard("fixHeight");
                    }, 50);

                } else {
                    $('#holdSection').slideUp(200);

                    Helper.ResetDepartment();
                }
            });

        } catch (e) {
            console.error(e);
        }
    },

    Getdatabefore: function () {
        
        const data = ReconcileWizard.step1;

        if (!data) {
            console.warn('⚠️ Step 1 data not found');
            return;
        }

        // === Render ke table ===
        $('#tdCompanyInvoice').text(data.company ?? '-');
        $('#tdCustomerInvoice').text(data.customer ?? '-');
        $('#tdRecurringYear').text(data.year ?? '-');
        $('#tdProductType').text(data.productType ?? '-');

        $('#tdBAPSType').text(data.bapsType ?? '-');
        $('#tdBatch').text(data.batch ?? '-');
    },
    BindDepartment: async function () {
        try {
            
            const $ddlDept = $("#ddlDepartment");
            $ddlDept.empty().append("<option></option>");

            const response = await ApiSummary.Departement();
            
            response.data.forEach(({ id, departmentName }) => {
                $ddlDept.append(
                    `<option value="${id}">${departmentName}</option>`
                );
            });

            $ddlDept.select2({
                placeholder: "Select Departmentt",
                width: "100%"
            });

        } catch (e) {
            console.error("LoadDepartment error:", e);
        }
    },
    ResetDepartment: function () {
        const $ddl = $("#ddlDepartment");
        $ddl.val(null).trigger("change");
        $ddl.prop("disabled", true).empty().append("<option></option>");
    }
}

//const Helper = {
//    getFormDataFromStorage: function () {
//        const stored = sessionStorage.getItem("FormData");
//        if (!stored) {
//            console.warn("⚠️ FormData not found in sessionStorage.");
//            return null;
//        }
//        try {
//            return JSON.parse(stored);
//        } catch (error) {
//            console.error("❌ Failed to parse FormData:", error);
//            return null;
//        }
//    },

//    setSummary: function (id, value) {
//        const el = document.getElementById(id);
//        if (el) el.textContent = value ?? "-";
//    },

//    formatDate: function (dateStr) {
//        if (!dateStr) return "-";
//        const date = new Date(dateStr);
//        return isNaN(date)
//            ? dateStr
//            : date.toLocaleDateString("en-GB", {
//                day: "2-digit",
//                month: "short",
//                year: "numeric",
//            });
//    },
//    formatToApiDate: function (dateStr) {
//        if (!dateStr) return null;

//        // Contoh input: "18-Nov-25"
//        const months = {
//            Jan: "01", Feb: "02", Mar: "03", Apr: "04", May: "05", Jun: "06",
//            Jul: "07", Aug: "08", Sep: "09", Oct: "10", Nov: "11", Dec: "12"
//        };

//        const parts = dateStr.split("-");
//        if (parts.length !== 3) return null;

//        const [day, mon, year] = parts;

//        const fullYear = year.length === 2 ? "20" + year : year; // "25" → "2025"

//        return `${fullYear}-${months[mon]}-${day.padStart(2, "0")}`;
//    },

//};

//// ==============================
//// 🔹 Binding
//// ==============================
//const BindingSummary = {
//    bindSummaryData: function (data) {
//        const mapping = {
//            // Tenant Information
//            summarySONumber: data.SONumber,
//            summaryCompanyID: data.CompanyName,
//            summaryCustomerID: data.CustomerID,
//            summaryProduct: data.ProductName,
//            summarySiteIDTBG: data.SiteIDTBG,
//            summarySiteName: data.SiteName,
//            summarySTIPCategory: data.STIPCategory,

//            // BAPS Information
//            summaryBAPSType: data.BAPSType,
//            summaryPowerType: data.PowerType,
//            summarySIRO: data.SIRO,
///*            summaryPKSSignDate: Helper.formatDate(data.PKSSignDate),*/
//            summaryStartLeaseDate: Helper.formatDate(data.StartLeaseDate),
//            summaryStartFreeRent: Helper.formatDate(data.StartFreeRent),
//            summaryBAPSDate: Helper.formatDate(data.BAPSDate),
//            summaryDocumentBAPS: data.DocumentBAPS,
//            summarySiteIDCustomer: data.SiteIDCustomer,
//            summarySiteNameCustomer: data.SiteNameCustomer,
//            summaryRemark: data.Remark,
//            summaryEndLeaseDate: Helper.formatDate(data.EndLeaseDate),
//            summaryEndFreeRent: Helper.formatDate(data.EndFreeRent),
//            summaryBAPSNo: data.BAPSNo,

//            // First Invoice
//            summaryInvoiceTermType: data.InvoiceTermType,
//            summaryOANumber: data.OANumber,
//            summaryCompanyInvoice: data.CompanyInvoice,
//            summaryCustomerInvoice: data.CustomerInvoice,
//            summaryStartFirstInvoice: Helper.formatDate(data.StartFirstInvoice),
//            summaryEndFirstInvoice: Helper.formatDate(data.EndFirstInvoice),
//            summaryBaseLeaseCurrency: data.BaseLeaseCurrency,
//            summaryBaseLeasePrice: data.BaseLeasePrice,
//            summaryServiceCurrency: data.ServiceCurrency,
//            summaryServicePrice: data.ServicePrice,
//            summaryBaseLeasePriceFO: data.BaseLeasePriceFO,
//            summaryTotalAmount: data.TotalAmount,
//            summaryCustomTotalAmount: data.CustomTotalAmount,
//        };

//        Object.entries(mapping).forEach(([id, value]) => Helper.setSummary(id, value));
//    }
//};

//// ==============================
//// 🔹 API
//// ==============================
//const APISummary = {
//    CheckAmountApproval: async function (params) {
//        try {
//            const response = await apiCall(
//                "NewBAPS",
//                "/BapsValidation/BAPSValidationRequest/CheckAmoutApproval",
//                "POST",
//                params
//            );
//            return response;
//        } catch (error) {
//            throw error.cause?.errors?.[0] ?? error.message;
//        }
//    },
//    Create: async function (params) {
//        try {
//            const response = await apiCall(
//                "NewBAPS",
//                "/BapsValidation/BAPSValidationRequest/CreateBAPS",
//                "POST",
//                params
//            );
//            return response;
//        } catch (error) {
//            throw error.cause?.errors?.[0] ?? error.message;
//        }
//    },
//    Update: async function (params) {
//        try {
//            const response = await apiCall(
//                "NewBAPS",
//                "/BapsValidation/BAPSValidationRequest/UpdateBAPS",
//                "POST",
//                params
//            );
//            return response;
//        } catch (error) {
//            throw error.cause?.errors?.[0] ?? error.message;
//        }
//    },
//};

//const Transaction = {

//    init: function (formData) {

//        //$("#btnSubmit").off("click").on("click", async function () {
//        //    try {
//        //        const totalAmount = parseFloat($("#tbDetailTotalAmountForm").val().replace(/,/g, '').trim()) || 0;
//        //        const customAmount = parseFloat($("#tbCustomTotalAmountForm").val().replace(/,/g, '').trim()) || 0;

//        //        const isAmountApproval = totalAmount !== customAmount;


//        //        // =====================================================
//        //        // 🔥 Build payload untuk API
//        //        // =====================================================
//        //        const payload = {
//        //            SONumber: formData.SONumber,
//        //            siro: formData.SIRO,
//        //            mstBapsTypeID: formData.BAPSTypeID,
//        //            isSplitBill: formData.isSplitBill,
//        //            isAmountApproval: isAmountApproval,
//        //            trxARSONumberGroupID: formData.TrxARSONumberGroupID ?? null,

//        //            bapsHeader: {
//        //                productID: formData.ProductID,
//        //                customerID: formData.CustomerID,
//        //                companyID: formData.CompanyID,
//        //            },

//        //            bapsInformation: {
//        //                bapsNumber: formData.BAPSNo,
//        //                siteIDCustomer: formData.SiteIDCustomer,
//        //                siteNameCustomer: formData.SiteNameCustomer,
//        //                mstBAPSPowerTypeID: formData.PowerTypeID,
//        //                stipID: formData.STIPID,
//        //                siteID: formData.SiteIDTBG,
//        //                bapsDate: Helper.formatToApiDate(formData.BAPSDate),
//        //                startFreeRent: Helper.formatToApiDate(formData.StartFreeRent),
//        //                endFreeRent: Helper.formatToApiDate(formData.EndFreeRent),
//        //                startLeaseDate: Helper.formatToApiDate(formData.StartLeaseDate),
//        //                endLeaseDate: Helper.formatToApiDate(formData.EndLeaseDate),
//        //                remark: formData.Remark
//        //            },

//        //            firstInvoice: {
//        //                mstRAInvoiceTermTypeID: formData.InvoiceTermTypeID,
//        //                mstCompanyInvoiceID: formData.CompanyInvoiceID,
//        //                mstCustomerInvoiceID: formData.CustomerInvoiceID,
//        //                firstInvoiceStartDate: Helper.formatToApiDate(formData.StartFirstInvoice),
//        //                firstInvoiceEndDate: Helper.formatToApiDate(formData.EndFirstInvoice),
//        //                requestNumberBasic: formData.RequestNumberBasic,
//        //                requestNumberOM: formData.RequestNumberOM,
//        //                oaSignDate: Helper.formatToApiDate(formData.OASignDate),
//        //                oaNumber: formData.OANumber,
//        //                baseLeaseCurrency: formData.BaseLeaseCurrency,
//        //                baseLeasePrice: formData.BaseLeasePrice,
//        //                baseLeasePriceFO: formData.BaseLeasePriceFO,
//        //                distanceCommercial: formData.DistanceCommercial,
//        //                serviceCurrency: formData.ServiceCurrency,
//        //                servicePrice: formData.ServicePrice,
//        //                installationFee: formData.InstallationFee,
//        //                installationAmount: formData.InstallationAmount,
//        //                prorateFormulation: formData.ProrateFormulation,
//        //                totalAmount: formData.TotalAmount,
//        //                customTotalAmount: formData.CustomTotalAmount,
//        //                baseLeaseFOCurrency: formData.BaseLeaseFOCurrency
//        //            },

//        //            // FILE
//        //            DocumentBAPS: document.getElementById("fiDetailUploadDocument").files[0] ?? null
//        //        };

//        //        console.log("Selected file:", document.getElementById("fiDetailUploadDocument").files[0]);


//        //        console.log('payload', payload)

//        //        let response;

//        //        // =====================================================
//        //        // 🔥 MODE UPDATE → kirim JSON biasa
//        //        // =====================================================
//        //        if (formData.TrxARSONumberGroupID) {
//        //            const fd = Transaction.JSONToFormDataBAPS(payload);
//        //            response = await APISummary.Update(fd);
//        //        }

//        //        // =====================================================
//        //        // 🔥 MODE CREATE → kirim FormData
//        //        // =====================================================
//        //        else {
//        //            const fd = Transaction.JSONToFormDataBAPS(payload);

//        //            response = await APISummary.Create(fd);
//        //        }

//        //        if (response && response.statusCode === 200) {
//        //            Swal.fire({
//        //                icon: "success",
//        //                title: "Success",
//        //                text: formData.TrxARSONumberGroupID ?
//        //                    "BAPS updated successfully!" :
//        //                    "BAPS created successfully!",
//        //                confirmButtonText: "OK"
//        //            }).then(() => {
//        //                window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidation/index";
//        //            });

//        //        } else {
//        //            Swal.fire({
//        //                icon: "error",
//        //                title: "Error",
//        //                text: response?.message || "Failed to Submit BAPS."
//        //            });
//        //        }

//        //    } catch (err) {
//        //        console.error("❌ Error Submit BAPS:", err);
//        //        Swal.fire({
//        //            icon: "error",
//        //            title: "Error",
//        //            text: "Failed to Submit BAPS."
//        //        });
//        //    }
//        //});
//    },

//    // =====================================================
//    // 🔥 Helper FormData KHUSUS BAPS
//    // =====================================================
//    //JSONToFormDataBAPS: function (data) {
//    //    let fd = new FormData();

//    //    // --- top-level ---
//    //    fd.append("SONumber", data.soNumber);
//    //    fd.append("SIRO", data.siro);
//    //    fd.append("MstBapsTypeID", data.mstBapsTypeID);
//    //    fd.append("IsSplitBill", data.isSplitBill);
//    //    fd.append("IsAmountApproval", data.isAmountApproval);
//    //    fd.append("trxARSONumberGroupID", data.trxARSONumberGroupID ?? "");

//    //    // --- BAPSHeader ---
//    //    if (data.bapsHeader) {
//    //        fd.append("BAPSHeader.ProductID", data.bapsHeader.productID ?? "");
//    //        fd.append("BAPSHeader.CustomerID", data.bapsHeader.customerID ?? "");
//    //        fd.append("BAPSHeader.CompanyID", data.bapsHeader.companyID ?? "");
//    //    }

//    //    // --- BAPSInformation ---
//    //    if (data.bapsInformation) {
//    //        for (const key in data.bapsInformation) {
//    //            fd.append(`BAPSInformation.${key}`, data.bapsInformation[key] ?? "");
//    //        }
//    //    }

//    //    // --- FirstInvoice ---
//    //    if (data.firstInvoice) {
//    //        for (const key in data.firstInvoice) {
//    //            fd.append(`FirstInvoice.${key}`, data.firstInvoice[key] ?? "");
//    //        }
//    //    }

//    //    // --- File ---
//    //    if (data.DocumentBAPS instanceof File) {
//    //        fd.append("DocumentBAPS", data.DocumentBAPS);
//    //    }

//    //    return fd;
//    //}
//};



//// ==============================
//// 🔹 Controller
//// ==============================
//const SummaryControll = {
//    formData: null,

//    init: function () {
//        this.formData = Helper.getFormDataFromStorage();
//        if (!this.formData) return;

//        BindingSummary.bindSummaryData(this.formData);
//        Transaction.init(this.formData);
//    }
//};

//// ==============================
//// 🔹 Init
//// ==============================
//$(document).ready(function () {
//    //SummaryControll.init();

//    $('#ddlDecision').on('change', function () {
//        
//        const decision = $(this).val();

//        if (decision === 'Hold') {
//            $('#holdSection').slideDown(200);
//        } else {
//            $('#holdSection').slideUp(200);

//            // Optional: reset value jika bukan Hold
//            $('#holdSection')
//                .find('select, input')
//                .val('')
//                .trigger('change');
//        }
//    });

//});

var BindingSummary = {

    OnDecisionChange: async function (decision) {
        

        if (decision === "Hold") {
            
            await Helper.BindDepartment();
        } else {
            Helper.ResetDepartment();
        }
    }
};



var TableSummaryRI = {

    Init: function () {
        
        Helper.DecisionType();
        Helper.Getdatabefore();
        //Binding.Init();

        //this.renderStep1Summary();
    },

    renderStep1Summary: function () {
        
        const data = ReconcileWizard.step1;

        if (!data) {
            console.warn('⚠️ Step 1 data not found');
            return;
        }

        // === Render ke table ===
        $('#tdCompanyInvoice').text(data.company ?? '-');
        $('#tdCustomerInvoice').text(data.customer ?? '-');
        $('#tdRecurringYear').text(data.year ?? '-');
        $('#tdProductType').text(data.productType ?? '-');

        $('#tdBAPSType').text(data.bapsType ?? '-');
        $('#tdBatch').text(data.batch ?? '-');
    }
};

var ApiSummary = {
    Departement: async function () {
        try {
            //const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstDepartment");
            return response;
            
        } catch (error) {
            throw error.cause.errors[0];
        }
    }

}