// ==============================
// 🔹 Helper Functions
// ==============================
let connectionId = null;

const Helper = {

    setSummary: function (id, value) {
        const el = document.getElementById(id);
        if (!el) return;

        if (typeof value === "string" && value.includes("<")) {
            el.innerHTML = value;
        } else {
            el.textContent = value ?? "-";
        }
    },

    formatDate: function (dateStr) {
        if (!dateStr) return "-";
        const date = new Date(dateStr);
        if (isNaN(date)) return dateStr;

        return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;
    },

    formatToApiDate: function (dateStr) {
        if (!dateStr) return null;

        const months = {
            Jan: "01", Feb: "02", Mar: "03", Apr: "04", May: "05", Jun: "06",
            Jul: "07", Aug: "08", Sep: "09", Oct: "10", Nov: "11", Dec: "12"
        };

        const parts = dateStr.split("-");
        if (parts.length !== 3) return null;

        const [day, mon, year] = parts;
        const fullYear = year.length === 2 ? "20" + year : year;

        return `${fullYear}-${months[mon]}-${day.padStart(2, "0")}`;
    },

    cleanCurrency: function (value) {
        if (!value) return null;

        let cleaned = value.toString().replace(/,/g, '');
        if (cleaned.includes('.')) cleaned = cleaned.split('.')[0];

        const num = parseFloat(cleaned);
        return isNaN(num) ? null : num;
    }
};


// ==============================
// 🔹 Binding
// ==============================
const BindingSummary = {
    bindSummaryData: function (data) {

        const mapping = {
            // BAPS Information
            summaryStartLeaseDate: Common.Format.ConvertJSONDate(data.startLeaseDate),
            summaryEndLeaseDate: Common.Format.ConvertJSONDate(data.endLeaseDate),
            summaryBAPSDate: Common.Format.ConvertJSONDate(data.bapsDate),

            summaryTotalSONumber: `
                <a href="javascript:void(0)"
                   id="lnkTotalSO"
                   class="text-primary fw-bold text-decoration-underline">
                   ${totalSONumber}
                </a>`,

            summaryBAPSNo: data.bapsNo,
            summaryDocumentBAPS: data.documentBAPS?.name ?? DocumentBAPSName,
            summaryRemark: data.remark,

            // First Invoice
            summaryInvoiceTermType: data.invoiceTermTypeText,
            summaryCustomerInvoice: data.customerInvoice,
            summaryCompanyInvoice: data.companyInvoiceText,
            summaryEndFirstInvoice: Common.Format.ConvertJSONDate(data.endFirstInvoice),
            summaryStartFirstInvoice: Common.Format.ConvertJSONDate(data.startFirstInvoice),
            summaryBaseLeasePrice: data.baseLeasePrice,
            summaryBaseLeaseCurrency: data.baseLeaseCurrency,
            summaryServicePrice: data.servicePrice,
            summaryServiceCurrency: data.serviceCurrency,
            summaryTotalAmount: data.totalAmount
        };

        Object.entries(mapping)
            .forEach(([id, value]) => Helper.setSummary(id, value));
    }
};

// ==============================
// 🔹 Detail SO Modal
// ==============================
function showDetailSOModal() {

    if (!detailSelectedSONumber || detailSelectedSONumber.length === 0) {
        Swal.fire("Info", "Tidak ada data SO", "info");
        return;
    }

    if ($.fn.DataTable.isDataTable("#tblDetailSO")) {
        $("#tblDetailSO").DataTable().clear().destroy();
    }

    $("#tblDetailSO").DataTable({
        data: detailSelectedSONumber,
        paging: true,
        searching: false,
        info: false,
        ordering: false,
        columns: [
            {
                data: null,
                render: (_, __, ___, meta) => meta.row + 1
            },
            { data: "soNumber" },
            { data: "siteName" }
        ]
    });

    $("#modalDetailSO").modal("show");
}



// ==============================
// 🔹 API
// ==============================
const APISummary = {
    Create: async function (params) {
        try {
            const response = await apiCall(
                "NewBAPS",
                "/BAPSValidationBulky/BAPSValidationBulkyRequest/CreateBAPSBulky",
                "POST", 
                params
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    Update: async function (params) {
        try {
            const response = await apiCall(
                "NewBAPS",
                "/BAPSValidationBulky/BAPSValidationBulkyRequest/UpdateBAPSBulky",
                "POST",
                params
            );
            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
};

const Transaction = {
    Init: function (data) {

        $("#btnSubmit").off("click").on("click", async function () {
            const dtForm = data?.formData || data || {};
            try {
                //if (!connectionId) {
                //    console.warn("SignalR ConnectionId is not available.");
                //}

                //if (!selectedSOList || selectedSOList.length === 0) {
                //    Swal.fire({
                //        icon: "warning",
                //        title: "Warning",
                //        text: "Please select at least one SO for the Bulky BAPS process.", 
                //    });
                //    return;
                //}
                const documentFile = document.getElementById("fiDetailUploadDocument").files[0] ?? null;

                const criteriaMap = {};
                selectedCriteria.forEach(item => {
                    criteriaMap[item.key] = item.value;
                });

                const SODatasPayload = selectedSOList.map(so => ({
                    SONumber: so.soNumber || "",
                    SiteID: so.siteID || "",
                    SiteIDCustomer: so.siteIDCustomer || "",
                    SiteNameCustomer: so.siteNameCustomer || "",
                    STIPID: parseInt(so.stipid) || 0,
                }));

                const DetailPayload = {
                    BAPSNo: dtForm.bapsNo || "",
                    Remark: dtForm.remark || "",
                    StartLeaseDate: Helper.formatToApiDate(dtForm.startLeaseDate),
                    EndLeaseDate: Helper.formatToApiDate(dtForm.endLeaseDate),
                    BAPSDate: Helper.formatToApiDate(dtForm.bapsDate),
                    InvoiceTermTypeID: parseInt(dtForm.invoiceTermTypeValue) || 0,
                    CompanyInvoiceID: dtForm.companyInvoiceValue || "",
                    CustomerInvoiceID: dtForm.customerInvoice || "",
                    FirstInvoiceStartDate: Helper.formatToApiDate(dtForm.startFirstInvoice),
                    FirstInvoiceEndDate: Helper.formatToApiDate(dtForm.endFirstInvoice),
                    BaseLeaseCurrency: dtForm.baseLeaseCurrency || "",
                    ServiceCurrency: dtForm.serviceCurrency || "",
                    BaseLeasePrice: Helper.cleanCurrency(dtForm.baseLeasePrice),
                    ServicePrice: Helper.cleanCurrency(dtForm.servicePrice),
                    TotalAmount: Helper.cleanCurrency(dtForm.totalAmount),
                };

                const formData = new FormData();

                formData.append("CompanyID", criteriaMap.Company || '');
                formData.append("CustomerID", criteriaMap.Customer || '');
                formData.append("ProductID", parseInt(criteriaMap.ProductType) || 0);
                formData.append("BAPSTypeID", parseInt(criteriaMap.BAPSType) || 0);
                formData.append("SIRO", parseInt(criteriaMap.SIRO) || 0);
                if (trxARSONumberGroupID) {
                    formData.append("trxARSONumberGroupID", parseInt(trxARSONumberGroupID));
                }

                formData.append("SODatasJson", JSON.stringify(SODatasPayload));
                formData.append("DetailJson", JSON.stringify(DetailPayload));
                formData.append("SODatas", "");
                formData.append("Detail", "");

                if (documentFile) {
                    formData.append("DocumentBAPS", documentFile);
                } else {
                    formData.append("DocumentBAPS", null);
                }

                let response;

                if (trxARSONumberGroupID) {
                    response = await APISummary.Update(formData);
                } else {
                    response = await APISummary.Create(formData);
                }

                if (response && response.statusCode === 200) {
                    Swal.fire({
                        icon: "success",
                        title: "Success",
                        text: trxARSONumberGroupID ?
                            "BAPS updated sucessfully!" :
                            "Bulky BAPS request successfully sent. Validation is running in the background. You will receive a notification.",
                        confirmButtonText: "OK"
                    }).then(() => {
                        window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidationBulky/index";
                    });

                } else {
                    Swal.fire({
                        icon: "error",
                        title: "Error",
                        text: response?.message || "Failed to Submit BAPS."
                    });
                }

            } catch (error) {
                console.error(error.message);

            }

        });
    }
};



// ==============================
// 🔹 Controller
// ==============================
const SummaryControll = (() => {
    return {
        Init() {
            BindingSummary.bindSummaryData(dtForm);
            Transaction.Init(dtForm);

            $(document)
                .off("click", "#lnkTotalSO")
                .on("click", "#lnkTotalSO", showDetailSOModal);
        }
    };
})();


