var table = null;
var ParsedSONumbers = null;
var editingRowIndex = null;

var UploadSoNumber = {
    File: null,

    Init: function () {
        this.EventOpen();
        this.EventDragDrop();
        this.EventChoose();
        this.EventSubmit();
        this.EventCancel();
        this.EventResetIcon();
    },

    EventOpen: function () {
        $(document).on("click", "#btnSelectSoFile", function () {
            $("#mdlUploadSONumber").modal("show");
        });
    },

    EventDragDrop: function () {
        const area = $("#uploadAreaSONumber");
        const self = this;

        area.on("dragover", function (e) {
            e.preventDefault();
            $(this).addClass("border-primary");
        });

        area.on("dragleave", function () {
            $(this).removeClass("border-primary");
        });

        area.on("drop", function (e) {
            e.preventDefault();
            $(this).removeClass("border-primary");
            const file = e.originalEvent.dataTransfer.files[0];
            self.Validate(file);
        });
    },

    EventChoose: function () {
        const self = this;

        $("#fileSONumberInput").on("change", function (e) {
            const file = e.target.files[0];
            self.Validate(file);
        });
    },

    Validate: function (file) {
        if (!file) return;

        const ext = file.name.split(".").pop().toLowerCase();

        if (!["xls", "xlsx"].includes(ext)) {
            Swal.fire("Invalid File", "Only XLS or XLSX files are allowed.", "error");
            return;
        }

        if (file.size > 2 * 1024 * 1024) {
            Swal.fire("File Too Large", "Maximum file size is 2 MB.", "error");
            return;
        }

        this.File = file;

        $("#uploadAreaSONumber").hide();
        $("#TemplateExcel").hide();

        $("#fileName").text(file.name);
        $("#fileSize").text((file.size / 1024).toFixed(1) + " KB");

        $("#AfterUploadView").fadeIn(200);
    },

    EventSubmit: function () {
        const self = this;

        $("#btnSubmitfile").off("click").on("click", async function () {

            if (!self.File) {
                Swal.fire("Warning", "No file selected.", "warning");
                return;
            }

            const formData = new FormData();
            formData.append("file", self.File);

            try {
                const res = await apiCall(
                    "RA",
                    "/FTTH/ReconcileTelkomCreateRecon/UploadSONumber",
                    "POST",
                    formData,
                    true
                );

                ParsedSONumbers = Array.isArray(res?.data) ? res.data : [];

                $("#SoFileText").val(self.File.name).prop("readonly", true);

                self.ResetUI();
                $("#mdlUploadSONumber").modal("hide");

                $("#btnValidateRecon").prop("disabled", false);

            } catch (err) {
                Swal.fire("Error", err.message || "Upload SO failed.", "error");
            }
        });
    },

    EventCancel: function () {
        const self = this;

        $("#btnBackfile").on("click", function () {
            self.ResetUI();
        });
    },

    ResetUI: function () {
        this.File = null;
        $("#fileSONumberInput").val("");
        $("#AfterUploadView").hide();
        $("#TemplateExcel").show();
        $("#uploadAreaSONumber").show();
    },

    EventResetIcon: function () {
        const self = this;

        $(document).on("click", "#btnResetSoUpload", function () {
            self.ResetUI();
        });
    }
};

var CurrencyEdit = {

    fields: [
        "#BaseLeasePrice",
        "#SalesFee",
        "#MarketingFee",
        "#ManagementFee",
        "#DeductionAmount",
        "#PenaltyAmount"
    ],

    Init: function () {
        this.BindFocus();
        this.BindBlur();
        this.BindInput();
        this.CalculateTotal();
    },

    BindFocus: function () {
        $(document).on("focus", CurrencyEdit.fields.join(","), function () {
            let val = $(this).val();
            if (!val) return;
            val = val.replace(/,/g, "").replace(".00", "");
            if (val === "0") val = "";
            $(this).val(val);
        });
    },

    BindBlur: function () {
        $(document).on("blur", CurrencyEdit.fields.join(","), function () {
            let val = $(this).val();
            if (!val) {
                $(this).val("0.00");
                CurrencyEdit.CalculateTotal();
                return;
            }
            let num = CurrencyEdit.Parse(val);
            $(this).val(CurrencyEdit.Format(num));
            CurrencyEdit.CalculateTotal();
        });
    },

    BindInput: function () {
        $(document).on("input", CurrencyEdit.fields.join(","), function () {
            CurrencyEdit.CalculateTotal();
        });
    },

    Parse: function (val) {
        if (!val) return 0;
        return parseFloat(val.toString().replace(/,/g, "")) || 0;
    },

    Format: function (num) {
        return Number(num || 0).toLocaleString("en-US", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    },

    GetVal: function (selector) {
        return CurrencyEdit.Parse($(selector).val() || "0");
    },

    CalculateTotal: function () {
        const total =
            CurrencyEdit.GetVal("#BaseLeasePrice") +
            CurrencyEdit.GetVal("#SalesFee") +
            CurrencyEdit.GetVal("#MarketingFee") +
            CurrencyEdit.GetVal("#ManagementFee") -
            CurrencyEdit.GetVal("#DeductionAmount") -
            CurrencyEdit.GetVal("#PenaltyAmount");

        $("#TotalAmount").val(CurrencyEdit.Format(total));
    }
};

var UploadAttachment = {

    File: null,

    Init: function () {
        this.EventOpen();
        this.EventChoose();
        this.EventReset();
    },

    EventOpen: function () {

        $(document).on("click", "#btnSelectAttachment", function () {
            $("#fileAttachmentInput").trigger("click");
        });

    },

    EventChoose: function () {

        const self = this;

        $("#fileAttachmentInput").on("change", function (e) {

            const file = e.target.files[0];

            self.Validate(file);

        });

    },

    Validate: function (file) {

        if (!file) return;

        const ext = file.name.split(".").pop().toLowerCase();

        if (ext !== "pdf") {
            Swal.fire("Invalid File", "Only PDF files are allowed.", "error");
            this.ResetUI();
            return;
        }

        if (file.size > 4 * 1024 * 1024) {
            Swal.fire("File Too Large", "Maximum file size is 4 MB.", "error");
            this.ResetUI();
            return;
        }

        this.File = file;

        $("#AttachmentFileText").val(file.name);

    },

    ResetUI: function () {

        this.File = null;
        $("#fileAttachmentInput").val("");
        $("#AttachmentFileText").val("");

    },

    EventReset: function () {

        const self = this;

        $(document).on("click", "#btnResetAttachmentUpload", function () {
            self.ResetUI();
        });

    }

};


var TableSummaryRecon = {
    BindStatusFilter: function () {

        $(document).off("change", "input[name='rdStatus']");

        $(document).on("change", "input[name='rdStatus']", function () {

            if (!table) return;

            const val = $(this).val();

            table.search("");

            if (val === "all") {
                table.column(1).search("").draw();
            }
            else if (val === "valid") {
                table.column(1).search("^VALID$", true, false).draw();
            }
            else if (val === "invalid") {
                table.column(1).search("^INVALID$", true, false).draw();
            }

        });

    },
    Init: function () {

        if ($.fn.DataTable.isDataTable("#tblSummaryRecon")) {
            table = $("#tblSummaryRecon").DataTable();
            return;
        }

        table = $("#tblSummaryRecon").DataTable({
            destroy: true,
            searching: true,
            ordering: true,
            scrollX: true,
            scrollCollapse: true,
            autoWidth: true,
            deferRender: true,
            data: [],
            columns: [
                {
                    data: null,
                    width: "120px",
                    className: "text-center align-middle",
                    orderable: false,
                    render: function () {
                        return `
                            <div class="d-flex justify-content-center gap-1">
                                <button class="btn btn-sm btn-danger btnDeleteRow" style="padding:2px 6px; font-size:12px; border-radius:4px;" title="Delete">
                                    <i class="bx bx-trash"></i>
                                </button>
                                <button class="btn btn-sm btn-primary btnEditRow" style="padding:2px 6px; font-size:12px; border-radius:4px;" title="Edit">
                                    <i class="bx bx-edit"></i>
                                </button>
                            </div>
                        `;
                    }
                },
                {
                    data: "validationStatus",
                    width: "120px",
                    className: "text-center align-middle",
                    render: function (data) {
                        const isValid = (data || "").toUpperCase() === "VALID";

                        return isValid
                            ? `<button class="btn btn-sm btn-valid-custom btn-validation-status" disabled>Valid</button>`
                            : `<button class="btn btn-sm btn-danger btn-validation-status btnLogError">Invalid</button>`;
                    }
                },
                { data: "soNumber", className: "text-center align-middle" },
                { data: "companyInvoice", className: "text-center align-middle" },
                { data: "siteIDCustomer", className: "text-center align-middle" },
                { data: "siteNameCustomer", className: "text-center align-middle" },
                { data: "siro", className: "text-center align-middle" },
                { data: "term", className: "text-center align-middle" },
                { data: "documentNumber", className: "text-center align-middle" },

                { data: "startInvoiceDate", className: "text-center align-middle", render: d => formatDate(d) },
                { data: "endInvoiceDate", className: "text-center align-middle", render: d => formatDate(d) },
                { data: "startLeaseDate", className: "text-center align-middle", render: d => formatDate(d) },
                { data: "endLeaseDate", className: "text-center align-middle", render: d => formatDate(d) },

                { data: "baseLeasePrice", className: "text-center align-middle", render: formatCurrency },
                { data: "salesFee", className: "text-center align-middle", render: formatCurrency },
                { data: "marketingFee", className: "text-center align-middle", render: formatCurrency },
                { data: "managementFee", className: "text-center align-middle", render: formatCurrency },
                { data: "deductionAmount", className: "text-center align-middle", render: formatCurrency },
                { data: "penaltyAmount", className: "text-center align-middle", render: formatCurrency },
                { data: "amount", className: "text-center align-middle", render: formatCurrency }
            ],

            dom:
                "<'row'<'col-md-6 d-flex justify-content-start filter-radio'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",

            buttons: [
                { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
                { extend: "excel", className: "btn btn-success", text: '<i class="bx bx-spreadsheet"></i> Excel' },
                { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
            ],

            initComplete: function () {

                $(".filter-radio").html(`
                    <div id="statusFilterBar" class="d-flex align-items-center gap-4 ms-2">
                        <div class="form-check form-check-inline">
                            <input class="form-check-input" type="radio" name="rdStatus" value="all" checked>
                            <label class="form-check-label">All</label>
                        </div>
                        <div class="form-check form-check-inline">
                            <input class="form-check-input" type="radio" name="rdStatus" value="valid">
                            <label class="form-check-label">Valid</label>
                        </div>
                        <div class="form-check form-check-inline">
                            <input class="form-check-input" type="radio" name="rdStatus" value="invalid">
                            <label class="form-check-label">Invalid</label>
                        </div>
                    </div>
                `);

                TableSummaryRecon.BindStatusFilter();

                this.api().columns.adjust();
            },


            drawCallback: function () {
                this.api().columns.adjust();
            },

        });
    }
};


var RemarksControl = {

    max: 255,

    Init: function () {
        this.BindInput();
        this.BindBlur();
    },

    BindInput: function () {

        const self = this;

        $(document).on("input", "#Remarks", function () {

            const val = $(this).val() || "";
            const len = val.length;

            if (len > self.max) {

                $("#RemarksError")
                    .removeClass("d-none")
                    .text(`the maximum character limit is ${self.max}. The number of character entered is ${len}`);

                $(this).addClass("is-invalid");

            } else {

                $("#RemarksError")
                    .addClass("d-none")
                    .text("");

                $(this).removeClass("is-invalid");

            }

        });

    },

    BindBlur: function () {

        const self = this;

        $(document).on("blur", "#Remarks", function () {

            const val = $(this).val() || "";
            const len = val.length;

            if (len > self.max) {

                $("#RemarksError")
                    .removeClass("d-none")
                    .text(`the maximum character limit is ${self.max}. The number of character entered is ${len}`);

                $(this).addClass("is-invalid");

            }

        });

    },

    IsValid: function () {

        const val = $("#Remarks").val() || "";
        const len = val.length;

        if (len > this.max) {

            $("#RemarksError")
                .removeClass("d-none")
                .text(`the maximum character limit is ${this.max}. The number of character entered is ${len}`);

            $("#Remarks").addClass("is-invalid");

            return false;
        }

        return true;

    }

};


var DateEditControl = {

    Init: function () {

        DateEditControl.BindDatePicker();
        DateEditControl.BindValidation();

    },

    BindDatePicker: function () {

        $("#editDataSection .datepicker").datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $(document).on("click", "#editDataSection .datepicker", function () {
            $(this).datepicker("show");
        });

    },

    BindValidation: function () {

        $("#StartInvoiceDate").on("changeDate", function (e) {

            if (!e.date) return;

            const start = new Date(e.date);

            const endInput = $("#EndInvoiceDate");

            const endVal = endInput.val();

            if (endVal) {

                const end = moment(endVal, "DD-MMM-YYYY").toDate();

                if (start > end) {
                    endInput.val("");
                }

            }

            endInput.datepicker("setStartDate", start);

        });

        $("#EndInvoiceDate").on("changeDate", function (e) {

            if (!e.date) return;

            const end = new Date(e.date);

            const startInput = $("#StartInvoiceDate");

            const startVal = startInput.val();

            if (startVal) {

                const start = moment(startVal, "DD-MMM-YYYY").toDate();

                if (end < start) {
                    startInput.val("");
                }

            }

            startInput.datepicker("setEndDate", end);

        });

        $("#StartLeaseDate").on("changeDate", function (e) {

            if (!e.date) return;

            const start = new Date(e.date);

            const endInput = $("#EndLeaseDate");

            const endVal = endInput.val();

            if (endVal) {

                const end = moment(endVal, "DD-MMM-YYYY").toDate();

                if (start > end) {
                    endInput.val("");
                }

            }

            endInput.datepicker("setStartDate", start);

        });

        $("#EndLeaseDate").on("changeDate", function (e) {

            if (!e.date) return;

            const end = new Date(e.date);

            const startInput = $("#StartLeaseDate");

            const startVal = startInput.val();

            if (startVal) {

                const start = moment(startVal, "DD-MMM-YYYY").toDate();

                if (end < start) {
                    startInput.val("");
                }

            }

            startInput.datepicker("setEndDate", end);

        });

    }

};


$(document).on("click", "#btnBack", function (e) {
    e.preventDefault();
    window.location.href = "/RevenueAssurance/FTTH/OTCTsel";
});

$(document).on("click", "#btnClearData", function () {

    if (table) table.clear().draw();

    ParsedSONumbers = null;
    editingRowIndex = null;

    $("#summaryRecon").hide();
    $("#editDataSection").hide();
    $("#formRecon").show();

    UploadSoNumber.File = null;
    $("#SoFileText").val("");
    $("#fileSONumberInput").val("");
    $("#AfterUploadView").hide();
    $("#TemplateExcel").show();
    $("#uploadAreaSONumber").show();

    UploadAttachment.File = null;
    $("#AttachmentFileText").val("");
    $("#fileAttachmentInput").val("");
    $("#AfterUploadViewAttachment").hide();
    $("#uploadAreaAttachment").show();

    $("#Remarks").val("");

    $("#btnValidateRecon").prop("disabled", true);
    $("#btnSubmitRecon").prop("disabled", true);

});

$(document).on("click", ".btnEditRow", function () {

    const tr = $(this).closest("tr");
    const row = table.row(tr);
    const data = row.data();

    editingRowIndex = row.index();

    bindEditForm(data);

    $("#formRecon").hide();
    $("#summaryRecon").hide();

    $("#editDataSection").fadeIn(200);

});

$(document).on("click", "#btnSave", function () {

    if (editingRowIndex === null) return;

    const old = table.row(editingRowIndex).data();

    const updated = {
        ...old,
        soNumber: $("#SONumber").val(),
        companyInvoice: $("#CompanyInvoice").val(),
        siteIDCustomer: $("#SiteIDCustomer").val(),
        siteNameCustomer: $("#SiteNameCustomer").val(),
        siro: $("#Siro").val(),
        term: Number($("#Term").val()),
        documentNumber: $("#DocumentNumber").val(),
        startInvoiceDate: $("#StartInvoiceDate").val(),
        endInvoiceDate: $("#EndInvoiceDate").val(),
        startLeaseDate: $("#StartLeaseDate").val(),
        endLeaseDate: $("#EndLeaseDate").val(),
        baseLeasePrice: CurrencyEdit.Parse($("#BaseLeasePrice").val()),
        salesFee: CurrencyEdit.Parse($("#SalesFee").val()),
        marketingFee: CurrencyEdit.Parse($("#MarketingFee").val()),
        managementFee: CurrencyEdit.Parse($("#ManagementFee").val()),
        deductionAmount: CurrencyEdit.Parse($("#DeductionAmount").val()),
        penaltyAmount: CurrencyEdit.Parse($("#PenaltyAmount").val()),
        amount: CurrencyEdit.Parse($("#TotalAmount").val())
    };

    table.row(editingRowIndex).data(updated);

    setTimeout(() => {
        table.columns.adjust();
        table.draw(false);
    }, 50);

    ParsedSONumbers = table.rows().data().toArray();

    editingRowIndex = null;

    $("#editDataSection").hide();
    $("#summaryRecon").fadeIn(200);
    $("#formRecon").fadeIn(200);

});

function bindEditForm(d) {

    $("#SONumber").val(d.soNumber);
    $("#CompanyInvoice").val(d.companyInvoice);
    $("#SiteIDCustomer").val(d.siteIDCustomer);
    $("#SiteNameCustomer").val(d.siteNameCustomer);
    $("#Siro").val(d.siro);
    $("#Term").val(d.term);
    $("#DocumentNumber").val(d.documentNumber);

    $("#StartInvoiceDate").val(formatDate(d.startInvoiceDate));
    $("#EndInvoiceDate").val(formatDate(d.endInvoiceDate));
    $("#StartLeaseDate").val(formatDate(d.startLeaseDate));
    $("#EndLeaseDate").val(formatDate(d.endLeaseDate));

    $("#BaseLeasePrice").val(formatCurrency(d.baseLeasePrice));
    $("#SalesFee").val(formatCurrency(d.salesFee));
    $("#MarketingFee").val(formatCurrency(d.marketingFee));
    $("#ManagementFee").val(formatCurrency(d.managementFee));
    $("#DeductionAmount").val(formatCurrency(d.deductionAmount));
    $("#PenaltyAmount").val(formatCurrency(d.penaltyAmount));
    $("#TotalAmount").val(formatCurrency(d.amount));

}

$(document).on("click", ".btnDeleteRow", function () {

    const btn = $(this);
    btn.prop("disabled", true);

    const row = table.row(btn.closest("tr"));
    row.remove().draw(false);

});

$(function () {
    UploadSoNumber.Init();
    UploadAttachment.Init();
    TableSummaryRecon.Init();
    CurrencyEdit.Init();
    RemarksControl.Init();
    DateEditControl.Init();
    LoadDummyReconData();
});

function formatDate(val) {
    if (!val) return "";
    const d = new Date(val);
    if (isNaN(d)) return "";
    return moment(d).format("DD-MMM-YYYY");
}

function formatCurrency(val) {
    if (val === null || val === undefined || val === "") return "0.00";
    const num = Number(val);
    if (isNaN(num)) return "0.00";
    return num.toLocaleString("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

function LoadDummyReconData() {

    const dummy = [
        {
            validationStatus: "VALID",
            soNumber: "251114248271",
            companyInvoice: "TBE",
            siteIDCustomer: "SITE001",
            siteNameCustomer: "Jakarta Barat",
            siro: "0",
            term: 1,
            documentNumber: "DOC001",
            startInvoiceDate: "2026-01-01",
            endInvoiceDate: "2026-01-31",
            startLeaseDate: "2026-01-01",
            endLeaseDate: "2026-12-31",
            baseLeasePrice: 1000000,
            salesFee: 100000,
            marketingFee: 50000,
            managementFee: 25000,
            deductionAmount: 0,
            penaltyAmount: 0,
            amount: 1175000
        },
        {
            validationStatus: "INVALID",
            soNumber: "251114248271",
            companyInvoice: "TBE",
            siteIDCustomer: "SITE001",
            siteNameCustomer: "Jakarta Barat",
            siro: "0",
            term: 1,
            documentNumber: "DOC001",
            startInvoiceDate: "2026-01-01",
            endInvoiceDate: "2026-01-31",
            startLeaseDate: "2026-01-01",
            endLeaseDate: "2026-12-31",
            baseLeasePrice: 1000000,
            salesFee: 100000,
            marketingFee: 50000,
            managementFee: 25000,
            deductionAmount: 0,
            penaltyAmount: 0,
            amount: 1175000
        }
    ];

    $("#summaryRecon").show();

    table.clear();
    table.rows.add(dummy);
    table.draw();

    ParsedSONumbers = dummy;
}

$(document).on("click", "#btnDownloadTemplate", async function () {
    try {
        const url = normalizedApiUrls["ra"] + "/FTTH/OTCTselCreateRecon/DownloadTemplate";
        const res = await fetch(url, {
            method: "GET",
            credentials: "include"
        });

        if (!res.ok) {
            throw new Error("HTTP " + res.status);
        }
        const blob = await res.blob();

        const downloadUrl = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = downloadUrl;
        a.download = "Template_upload_sonumb_reconcile_otc_tsel.xlsx";
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(downloadUrl);

    } catch (err) {
        Swal.fire("Error", "Download template failed", "error");
    }
});

$(document).on("click", ".btnLogError", function () {

    const tr = $(this).closest("tr");
    const row = table.row(tr);
    const data = row.data();

    const message =
        data?.logError ||
        data?.validationMessage ||
        data?.validationRemarks ||
        "No validation message available.";

    $("#validationMessageText").text(message);

    $("#mdlInvalidValidation").modal("show");

});

$(document).on("click", "#btnCopyLogError", function () {

    const text = $("#validationMessageText").text().trim();

    navigator.clipboard.writeText(text).then(() => {
        Swal.fire({
            icon: "success",
            title: "Copied",
            text: "Validation message copied",
            timer: 1000,
            showConfirmButton: false
        });
    });

});

$(document).on("click", "#btnBackEdit", function () {

    editingRowIndex = null;

    $("#editDataSection").hide();
    $("#summaryRecon").fadeIn(200);
    $("#formRecon").fadeIn(200);

});

$(document).on("click", "#btnSubmitRecon", function () {

    if (!UploadAttachment.File) {
        Swal.fire("Warning", "Attachment is required.", "warning");
        return;
    }

    const remarks = ($("#Remarks").val() || "").trim();

    if (!remarks) {
        $("#Remarks").addClass("is-invalid");
        $("#RemarksError")
            .removeClass("d-none")
            .text("Remarks is required");

        Swal.fire("Warning", "Remarks is required.", "warning");
        return;
    }

    if (!RemarksControl.IsValid()) {
        Swal.fire("Warning", "Remarks is invalid.", "warning");
        return;
    }

    if (!table || table.rows().count() === 0) {
        Swal.fire("Warning", "No data available.", "warning");
        return;
    }

    const data = table.rows().data().toArray();

    const invalidRows = data.filter(x =>
        (x.validationStatus || "").toUpperCase() !== "VALID"
    );

    if (invalidRows.length > 0) {
        Swal.fire({
            icon: "error",
            title: "Invalid Data Found",
            text: "There are invalid rows in the table. Please fix or remove them before submit."
        });
        return;
    }

    Swal.fire({
        icon: "success",
        title: "Ready to Submit",
        text: "All validation passed.",
        timer: 1200,
        showConfirmButton: false
    });

});




