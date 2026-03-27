var NeedRevalidate = false;
var table = null;
var ParsedSONumbers = null;

$(function () {
    DetailPage.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.DownloadSO();
        ButtonOnClick.DownloadAttachment();
        ButtonOnClick.RemoveSONumber();
        ButtonOnClick.RemoveAttachment();
        ButtonOnClick.SubmitFileSO();
        ButtonOnClick.Validate();
        ButtonOnClick.ClearData();
        ButtonOnClick.Invalid();
        ButtonOnClick.Submit();
    },
    DownloadSO: function () {
        $("#btnDownloadSONumber").off("click").on("click", function () {
            downloadUrl(window.location.origin, DetailPage.Data.soNumberFilePath, true);
        });
    },
    DownloadAttachment: function () {
        $("#btnDownloadAttachment").off("click").on("click", function () {
            downloadUrl(window.location.origin, DetailPage.Data.attachmentFilePath, true);
        });
    },
    RemoveSONumber: function () {
        $("#btnRemoveSONumber").on("click", function () {
            $("#DocumentSONumber")
                .removeClass("d-flex")
                .addClass("d-none");

            $("#UploadSONumberWrapper").removeClass("d-none").show();
            $("#UploadSONumberWrapper").show();
            $("#txtUploadSONumber").val("");
            UploadSoNumber.File = null;
            NeedRevalidate = true;
            DetailPage.ToggleActionButton();
            TableSummaryRecon.Init();
            $("#tblSummaryRecon").DataTable().column(0).visible(true);
        });
    },
    RemoveAttachment: function () {
        $("#btnRemoveAttachment").on("click", function () {
            $("#divUploadAttachment")
                .removeClass("d-flex")
                .addClass("d-none");

            $("#UploadAttachmentWrapper").removeClass("d-none").show();
            $("#UploadAttachmentWrapper").show();
            $("#txtAttachment").val("");
            UploadAttachment.File = null;
        });
    },
    SubmitFileSO: function () {
        $("#btnSubmitfile").off("click").on("click", async function () {
            var s = Spinner.Create("#btnSubmitfile");
            if (!UploadSoNumber.File) {
                Swal.fire("Warning", "No file selected.", "warning");
                return;
            }
            s.start();
            const formData = new FormData();
            formData.append("file", UploadSoNumber.File);

            try {
                const res = await apiCall(
                    "RA",
                    "/FTTH/ReconcileTelkomCreateRecon/UploadSONumber",
                    "POST",
                    formData,
                    true
                );

                const first = res.data[0];
                if (first?.success == false) {
                    Swal.fire({
                        html: `
                                <div class="text-start">
                                    <h5 class="fw-bold mb-3">Validation</h5>
                                    <hr class="mt-0"/>
                                    <div style="background:#6c757d; color:white; padding:10px 15px; border-radius:4px 4px 0 0;">
                                        <strong>Invalid Data Detected</strong>
                                    </div>
                                    <div style="background:#e9ecef; padding:15px; border-radius:0 0 4px 4px;">
                                        <p class="mb-0">⚠️ ${first.message}</p>
                                    </div>
                                    <p class="mt-3 text-muted">Invalid data that are corrected will need to be submitted again using a new file.</p>
                                </div>
                            `,
                        showConfirmButton: false,
                        showCancelButton: true,
                        cancelButtonText: "Back",
                        customClass: {
                            cancelButton: 'swal-btn-light'
                        },
                    });
                    s.stop();
                }

                ParsedSONumbers = Array.isArray(res?.data) ? res.data : [];

                $("#txtUploadSONumber").val(UploadSoNumber.File.name).prop("readonly", true);
                $("#uploadSONumberError").addClass('d-none');
                $("#mdlUploadFile").modal("hide");

            } catch (err) {
                Swal.fire("Error", err.message || "Upload SO failed.", "error");
            }
            s.stop();
        });
    },
    Validate: function () {
        $("#btnValidate").off("click").on("click", function () {
            if (!validateParsley()) return;
            PreviewRecon();
        });
    },
    ClearData: function () {
        $("#btnClearData").on("click", function () {
            $("#DocumentSONumber")
                .removeClass("d-flex")
                .addClass("d-none");

            $("#UploadSONumberWrapper").removeClass("d-none").show();
            $("#UploadSONumberWrapper").show();
            $("#fileInput").val(null);
            $("#TemplateExcel").show();
            $("#AfterUploadView").hide();
            $("#txtUploadSONumber").val("");
            UploadSoNumber.File = null;
            ParsedSONumbers = null;
            TableSummaryRecon.Init();
        });
    },
    Invalid: function () {
        $(document).on("click", ".btnLogError", function () {
            debugger;
            const row = table.row($(this).closest("tr")).data();

            let msg = row.validationMessage || row.ValidationMessage;

            if (Array.isArray(msg)) {
                msg = msg.map((x, i) => `${i + 1}. ${x}`).join("\n");
            }

            if (!msg || msg.trim() === "") {
                msg = "Invalid data without detailed error message.";
            }

            $("#txtLogError").val(msg);

            const modalEl = document.getElementById("mdlLogError");
            const modal = new bootstrap.Modal(modalEl);
            modal.show();
        });
    },
    Submit: function () {
        $("#btnSubmit").off("click").on("click", async function () {
            const fields = [
                { input: '#txtRemarks', error: '#remarksError' }
            ];

            fields.forEach(({ input, error }) => {
                $(input).on('change', function () {
                    const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                    $(error).toggleClass('d-none', !!value);
                });
            });

            fields.forEach(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
            });

            const isValid = fields.every(({ input, error }) => {
                const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
                $(error).toggleClass('d-none', !!value);
                return !!value;
            });

            if (!isValid) {
                return;
            }
            const confirmResult = await Swal.fire({
                title: "Submit Valid Data Only",
                html: "Invalid data will not be included in this submission.<br>Do you want to continue without them?",
                icon: "warning",
                showCancelButton: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    confirmButton: 'swal-btn-primary',
                    cancelButton: 'swal-btn-light'
                },
                reverseButtons: true
            });

            if (!confirmResult.isConfirmed) return;

            let documentNumber = "";
            let submissionType = $("input[name='SubmissionType']:checked").val() || "OTC";
            let validRows = [];

            if (ParsedSONumbers != null) {
                documentNumber =
                    ParsedSONumbers?.[0]?.documentNumber ||
                    ParsedSONumbers?.[0]?.DocumentNumber ||
                    "";

                validRows = ParsedSONumbers.filter(x =>
                    (x.validationStatus || x.ValidationStatus || "").toUpperCase() === "VALID"
                );

                if (validRows.length === 0) {
                    Swal.fire("Warning", "No valid data to submit.", "warning");
                    return;
                }
            }

            const payload = {
                Header: {
                    id: DetailPage.Data.id,
                    documentNumber: documentNumber,
                    submissionType: submissionType,
                    mstRAFTTHStatusID: 1,
                    customerInvoiceID: $("#CustomerId").val(),
                    companyInvoiceID: $("#CompanyId").val(),
                    totalValidatedRow: validRows.length,
                    totalAmount: validRows.reduce((a, b) => a + Number(b.amount ?? b.Amount ?? 0), 0),
                    fileSONumber: UploadSoNumber.File?.name || null,
                    fileAttachment: UploadAttachment.File?.name || null,
                    uploadRemark: $("#txtRemarks").val() || null
                },
                Details: validRows.map(x => ({
                    documentNumber: x.documentNumber || x.DocumentNumber,
                    soNumber: x.soNumber || x.SONumber,

                    siteIDCustomer: x.siteIDCustomer || x.SiteIDCustomer,
                    siteNameCustomer: x.siteNameCustomer || x.SiteNameCustomer,

                    siro: Number(x.siro || x.Siro || 0),
                    term: Number(x.term || x.Term || 0),

                    startInvoiceDate: x.startInvoiceDate || x.StartInvoiceDate || null,
                    endInvoiceDate: x.endInvoiceDate || x.EndInvoiceDate || null,

                    startLeaseDate: x.startLeaseDate || x.StartLeaseDate || null,
                    endLeaseDate: x.endLeaseDate || x.EndLeaseDate || null,

                    baseLeaseDate: x.baseLeaseDate || x.BaseLeaseDate || null,

                    servicePrice: Number(x.servicePrice ?? x.ServicePrice ?? 0),
                    inflationAmount: Number(x.inflationAmount ?? x.InflationAmount ?? 0),
                    additionalAmount: Number(x.additionalAmount ?? x.AdditionalAmount ?? 0),
                    amount: Number(x.amount ?? x.Amount ?? 0),

                    validationStatus: x.validationStatus || x.ValidationStatus,
                    validationMessage: x.validationMessage || x.ValidationMessage
                }))
            };

            try {
                const formData = new FormData();

                formData.append("Header.ID", payload.Header.id);
                formData.append("Header.DocumentNumber", payload.Header.documentNumber);
                formData.append("Header.SubmissionType", payload.Header.submissionType);
                formData.append("Header.mstRAFTTHStatusID", payload.Header.mstRAFTTHStatusID);
                formData.append("Header.CustomerInvoiceID", payload.Header.customerInvoiceID);
                formData.append("Header.CompanyInvoiceID", payload.Header.companyInvoiceID);
                formData.append("Header.TotalValidatedRow", payload.Header.totalValidatedRow);
                formData.append("Header.TotalAmount", payload.Header.totalAmount);
                formData.append("Header.UploadRemark", payload.Header.uploadRemark);

                if (UploadSoNumber.File) formData.append("Header.FileSONumber", UploadSoNumber.File);
                if (UploadAttachment.File) formData.append("Header.FileAttachment", UploadAttachment.File);

                payload.Details.forEach((d, i) => {
                    formData.append(`Details[${i}].DocumentNumber`, d.documentNumber);
                    formData.append(`Details[${i}].SONumber`, d.soNumber);
                    formData.append(`Details[${i}].SiteIDCustomer`, d.siteIDCustomer);
                    formData.append(`Details[${i}].SiteNameCustomer`, d.siteNameCustomer);
                    formData.append(`Details[${i}].Siro`, d.siro);
                    formData.append(`Details[${i}].Term`, d.term);
                    formData.append(`Details[${i}].StartInvoiceDate`, d.startInvoiceDate);
                    formData.append(`Details[${i}].EndInvoiceDate`, d.endInvoiceDate);
                    formData.append(`Details[${i}].StartLeaseDate`, d.startLeaseDate);
                    formData.append(`Details[${i}].EndLeaseDate`, d.endLeaseDate);
                    //formData.append(`Details[${i}].BaseLeaseDate`, d.baseLeaseDate );
                    formData.append(`Details[${i}].ServicePrice`, d.servicePrice);
                    formData.append(`Details[${i}].InflationAmount`, d.inflationAmount);
                    formData.append(`Details[${i}].AdditionalAmount`, d.additionalAmount);
                    formData.append(`Details[${i}].Amount`, d.amount);
                    formData.append(`Details[${i}].ValidationStatus`, d.validationStatus);
                    formData.append(`Details[${i}].ValidationMessage`, d.validationMessage);
                });

                const response = await apiCall(
                    "RA",
                    "/FTTH/ReconcileTelkomCreateRecon/UpdateRecon",
                    "POST",
                    formData
                );

                Swal.fire({
                    icon: "success",
                    title: "Submit Successfully",
                    html: `${response.message}`,
                    confirmButtonText: "OK"
                }).then(() => {
                    window.location.href = "/RevenueAssurance/FTTH/ReconcileTelkom";
                });

            } catch (err) {
                Swal.fire("Error", err.message || "Submit failed", "error");
            }
        });
    }
}

var DetailPage = {
    Data: null,
    Type: "Created",

    Init: async function () {
        this.ReadParam();
        this.InitControl();

        await Promise.all([
            BindingCompany.Init(),
            BindingOperator.Init()
        ]);

        this.BindDetail();
        this.ApplyPageMode();

        UploadSoNumber.Init();
        UploadAttachment.Init();

        TableSummaryRecon.Init();

        await TableSummaryRecon.LoadFromServer(this.Data.id);

        $("#BapsType").select2({
            width: "100%",
            minimumResultsForSearch: Infinity
        });
    },

    ReadParam: function () {
        const url = new URL(window.location.href);
        const param = url.searchParams.get("param");
        this.Type = url.searchParams.get("type") || "Created";

        if (!param) {
            Swal.fire("Error", "Invalid request", "error");
            throw "";
        }

        this.Data = JSON.parse(decodeURIComponent(atob(param)));
    },

    InitControl: function () {
        $(".datepicker")
            .css("cursor", "pointer")
            .datepicker({
                format: "dd-M-yyyy",
                autoclose: true,
                todayHighlight: true,
                orientation: "bottom auto"
            });

        $("#StartInvoiceDate").on("changeDate", function (e) {
            if (!e.date) return;
            const minEnd = new Date(e.date);
            minEnd.setDate(minEnd.getDate() + 1);
            $("#EndInvoiceDate")
                .datepicker("clearDates")
                .datepicker("setStartDate", minEnd);
        });

        $("#btnBack").on("click", function (e) {
            e.preventDefault();
            window.location.href = "/RevenueAssurance/FTTH/ReconcileTelkom";
        });
    },
    BindDetail: function () {
        const d = this.Data || {};

        const subType = d.submissionType;
        $("input[name='SubmissionType'][value='" + subType + "']").prop("checked", true);
        $("#CompanyId").val(d.companyInvoiceID).trigger("change");
        $("#RejectType").text(d.rejectType);
        $("#RejectCategoryValue").text(d.returnCategory);
        $("#RejectRemarks").text(d.returnRemark);
        $("#CustomerId").val("TELKOM");
        $("#txtRemarks").val(d.uploadRemark);
    },
    ApplyPageMode: function () {
        const isRejected = this.Type === "Rejected";

        $("input, select, textarea").prop("disabled", !isRejected);
        $(".datepicker").prop("disabled", !isRejected);

        $("select").each(function () {
            if ($(this).data("select2")) {
                $(this).prop("disabled", !isRejected).trigger("change.select2");
            }
        });

        $("#CustomerId").prop("disabled", true).trigger("change.select2");
        $("#BapsType").prop("disabled", true).trigger("change.select2");

        if (!isRejected) {
            $("#UploadSONumber, #Attachment").hide();
            $(".btn-danger").hide();
        }
        else {
            $("#btnRemoveSONumber, #btnRemoveAttachment").show();
            $("#btnSubmit").show();
        }

        $("#RejectCategory").toggle(isRejected);
        this.ToggleActionButton();
    },

    ToggleActionButton: function () {
        const isRejected = this.Type === "Rejected";

        if (!isRejected) {
            $("#btnClearData").hide();
            $("#btnValidate").hide();
            return;
        }

        if (NeedRevalidate) {
            $("#btnClearData").show();
            $("#btnValidate").show();
        } else {
            $("#btnClearData").hide();
            $("#btnValidate").hide();
        }
    }
};

var BindingCompany = {
    Init: async function () {
        try {
            const res = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            const $ddl = $("#CompanyId");

            $ddl.empty().append("<option></option>");
            (res.data || []).forEach(x => {
                $ddl.append(`<option value="${x.companyAlias}">${x.companyName}</option>`);
            });

            $ddl.select2({ placeholder: "Select Company", width: "100%" });
        } catch {
            Swal.fire("Error", "Failed to load Company Invoice", "error");
        }
    }
};

var BindingOperator = {
    Init: async function () {
        const $ddl = $("#CustomerId");

        $ddl.empty().append(`<option value="TELKOM" selected>TELKOM</option>`);
        $ddl.val("TELKOM").trigger("change");

        $ddl.select2({ width: "100%" });

        $ddl.prop("disabled", true);
    }
};

var UploadSoNumber = {
    File: null,

    Init: function () {
        $(document).on("click", "#btnSelectSoFile", function () {
            $("#mdlUploadFile").modal("show");
        });

        $(document).on("change", "#fileInput", function () {
            const file = this.files?.[0];
            if (!file) return;

            const ext = file.name.split(".").pop().toLowerCase();
            if (!["xls", "xlsx"].includes(ext)) {
                Swal.fire("Warning", "File harus XLS/XLSX", "warning");
                this.value = "";
                return;
            }

            UploadSoNumber.File = file;
            $("#fileName").text(file.name);
            $("#fileSize").text((file.size / 1024).toFixed(1) + " KB");
            $("#TemplateExcel").hide();
            $("#AfterUploadView").show();
        });

        $(document).on("click", "#btnSubmitfile", function () {
            if (!UploadSoNumber.File) {
                Swal.fire("Warning", "File belum dipilih", "warning");
                return;
            }

            $("#txtUploadSONumber").val(UploadSoNumber.File.name);
            $("#mdlUploadFile").modal("hide");
        });
    }
};

var UploadAttachment = {
    File: null,

    Init: function () {
        $(document).on("click", "#btnSelectAttachment", function () {
            $("#Attachment").trigger("click");
        });

        $(document).on("change", "#Attachment", function () {
            const file = this.files?.[0];
            if (!file) return;

            const ext = file.name.split(".").pop().toLowerCase();
            if (ext !== "pdf") {
                Swal.fire("Warning", "Attachment harus PDF", "warning");
                this.value = "";
                return;
            }

            UploadAttachment.File = file;
            $("#txtAttachment").val(file.name);
        });
    }
};

var TableSummaryRecon = {
    Init: function () {
        if ($.fn.DataTable.isDataTable('#tblSummaryRecon')) {
            $('#tblSummaryRecon').DataTable().destroy();
        }
        table = $("#tblSummaryRecon").DataTable({
            searching: true,
            ordering: false,
            paging: true,
            scrollX: true,
            autoWidth: true,
            data: [],
            columns: [
                {
                    data: "validationStatus",
                    width: "100px",
                    className: "text-center align-middle",
                    render: function (data) {
                        const isValid = (data || "").toUpperCase() === "VALID";
                        return isValid
                            ? `<button class="btn btn-sm btn-valid-custom" disabled>Valid</button>`
                            : `<button class="btn btn-sm btn-danger btnLogError">Invalid</button>`;
                    }
                },
                { data: "documentNumber", className: "text-center", defaultContent: "-" },
                { data: "soNumber", className: "text-center", defaultContent: "-" },
                { data: "siteIDCustomer", className: "text-center", defaultContent: "-" },
                { data: "siteNameCustomer", defaultContent: "-" },
                { data: "siro", className: "text-center", defaultContent: "-" },
                { data: "term", className: "text-center", defaultContent: "-" },
                { data: "startInvoiceDate", className: "text-center", render: renderDate },
                { data: "endInvoiceDate", className: "text-center", render: renderDate },
                { data: "startLeaseDate", className: "text-center", render: renderDate },
                { data: "endLeaseDate", className: "text-center", render: renderDate },
                { data: "baseLeaseDate", className: "text-center", render: renderDate },
                { data: "servicePrice", className: "text-end", render: renderAmount },
                { data: "inflationAmount", className: "text-end", render: renderAmount },
                { data: "additionalAmount", className: "text-end", render: renderAmount },
                { data: "amount", className: "text-end", render: renderAmount }
            ],
            columnDefs: [
                { targets: 0, visible: false }
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
                {
                    extend: "excel",
                    className: "btn btn-success",
                    text: '<i class="bx bx-spreadsheet"></i> Excel'
                },
                { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
            ],
            language: { emptyTable: "No data available" }
        });
        if (NeedRevalidate) {
            table.column(0).visible(true);
        }
    },
    BindData: function (data) {
        if (!table) return;
        table.clear().rows.add(Array.isArray(data) ? data : []).draw();
        $("#summaryRecon").fadeIn();
    },
    LoadFromServer: async function (id) {
        if (!id) {
            this.BindData([]);
            return;
        }

        try {
            const res = await apiCall(
                "RA",
                "/FTTH/ReconcileTelkomDetail/DetailSummary",
                "POST",
                { ID: id }
            );

            const data = Array.isArray(res) ? res : (res?.data || []);
            this.BindData(data);
        } catch (err) {
            this.BindData([]);
            Swal.fire("Error", err.message || "Failed to load detail data", "error");
        }
    }
};

function renderDate(val) {
    return val ? moment(val).format("DD-MMM-YYYY") : "";
}

function renderAmount(val) {
    if (val === null || val === undefined || val === "") return "";
    const n = Number(val);
    return isNaN(n)
        ? ""
        : n.toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function formatDate(val) {
    return val ? moment(val).format("DD-MMM-YYYY") : "";
}

function validateParsley() {
    const fields = [
        { input: '#fileInput', error: '#uploadSONumberError' }
    ];

    fields.forEach(({ input, error }) => {
        $(input).on('change', function () {
            const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
            $(error).toggleClass('d-none', !!value);
        });
    });

    fields.forEach(({ input, error }) => {
        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
        $(error).toggleClass('d-none', !!value);
    });

    const isValid = fields.every(({ input, error }) => {
        const value = input.includes('txt') ? $(input).val().trim() : $(input).val();
        $(error).toggleClass('d-none', !!value);
        return !!value;
    });

    if (!isValid) {
        return;
    }
    return true;
}


async function PreviewRecon() {
    if (!ParsedSONumbers || ParsedSONumbers.length === 0) {
        Swal.fire("Warning", "No data to preview", "warning");
        return;
    }
    var s = Spinner.Create("#btnValidate");
    s.start();
    debugger;
    const payload = ParsedSONumbers.map(x => ({
        ID: DetailPage.Data.id ?? 0,
        ValidationStatus: x.ValidationStatus || x.validationStatus || "PENDING",
        ValidationMessage: x.ValidationMessage || x.validationMessage || null,
        DocumentNumber: x.DocumentNumber || x.documentNumber || "",
        SONumber: x.SONumber || x.soNumber || "",
        SiteIDCustomer: x.SiteIDCustomer || x.siteIDCustomer || "",
        SiteNameCustomer: x.SiteNameCustomer || x.siteNameCustomer || "",
        Siro: x.Siro || x.siro || "",
        Term: Number(x.Term || x.term || 0),
        StartInvoiceDate: x.StartInvoiceDate || x.startInvoiceDate || null,
        EndInvoiceDate: x.EndInvoiceDate || x.endInvoiceDate || null,
        StartLeaseDate: x.StartLeaseDate || x.startLeaseDate || null,
        EndLeaseDate: x.EndLeaseDate || x.endLeaseDate || null,
        //BaseLeaseDate: x.BaseLeaseDate || x.baseLeaseDate || null,
        ServicePrice: x.ServicePrice ?? x.servicePrice ?? 0,
        InflationAmount: x.InflationAmount ?? x.inflationAmount ?? 0,
        AdditionalAmount: x.AdditionalAmount ?? x.additionalAmount ?? 0,
        Amount: x.Amount ?? x.amount ?? 0
    }));

    try {
        const res = await apiCall(
            "RA",
            "/FTTH/ReconcileTelkomCreateRecon/PreviewRecon",
            "POST",
            payload
        );

        const data = res?.data || [];

        $("#summaryRecon").show();

        setTimeout(() => {
            table.clear();
            table.rows.add(data);
            table.columns.adjust().draw();
        }, 50);

        ParsedSONumbers = data;

        $("#btnSubmit").prop("disabled", false);

    } catch (err) {
        Swal.fire("Error", err.message || "Preview failed", "error");
    }
    s.stop();
}