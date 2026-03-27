var table = null;
var ParsedSONumbers = null;

$(function () {
    Control.Init();
    Control.BindingCompany();
    Control.BindingOperator();
    Control.BindingBapsType();
    UploadSoNumber.Init();
    UploadAttachment.Init();
    TableSummaryRecon.Init();
    ResetPage.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Back();
        ButtonOnClick.Validate();
        ButtonOnClick.Submit();
    },
    Back: function () {
        $("#btnBack").on("click", function (e) {
            e.preventDefault();
            window.location.href = "/RevenueAssurance/FTTH/ReconcileTelkom";
        });
    },
    Validate: function () {
        $("#btnValidateRecon").off("click").on("click", function () {
            if (!validateParsley()) return;
            PreviewRecon();
        });
    },
    Submit: function () {
        $("#btnSubmitRecon").off("click").on("click", async function () {
            const fields = [
                { input: '#txtAttachment', error: '#attachmentError' },
                { input: '#txtRemarks', error: '#remarksError' }
            ];

            fields.forEach(({ input, error }) => {
                $(input).on('change', function () {
                    const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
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

            const documentNumber =
                ParsedSONumbers?.[0]?.documentNumber ||
                ParsedSONumbers?.[0]?.DocumentNumber ||
                "";

            const submissionType =
                $("input[name='SubmissionType']:checked").val() || "OTC";

            const validRows = ParsedSONumbers.filter(x =>
                (x.validationStatus || x.ValidationStatus || "").toUpperCase() === "VALID"
            );

            if (validRows.length === 0) {
                Swal.fire("Warning", "No valid data to submit.", "warning");
                return;
            }

            const payload = {
                Header: {
                    documentNumber: documentNumber,
                    submissionType: submissionType,
                    mstRAFTTHStatusID: 1,
                    customerInvoiceID: $("#ddlCustomerInvoice").val(),
                    companyInvoiceID: $("#ddlCompanyInvoice").val(),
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

                formData.append("Header.DocumentNumber", payload.Header.documentNumber );
                formData.append("Header.SubmissionType", payload.Header.submissionType );
                formData.append("Header.mstRAFTTHStatusID", payload.Header.mstRAFTTHStatusID );
                formData.append("Header.CustomerInvoiceID", payload.Header.customerInvoiceID );
                formData.append("Header.CompanyInvoiceID", payload.Header.companyInvoiceID );
                formData.append("Header.TotalValidatedRow", payload.Header.totalValidatedRow );
                formData.append("Header.TotalAmount", payload.Header.totalAmount );
                formData.append("Header.UploadRemark", payload.Header.uploadRemark );

                if (UploadSoNumber.File) formData.append("Header.FileSONumber", UploadSoNumber.File);
                if (UploadAttachment.File) formData.append("Header.FileAttachment", UploadAttachment.File);

                payload.Details.forEach((d, i) => {
                    formData.append(`Details[${i}].DocumentNumber`, d.documentNumber );
                    formData.append(`Details[${i}].SONumber`, d.soNumber );
                    formData.append(`Details[${i}].SiteIDCustomer`, d.siteIDCustomer );
                    formData.append(`Details[${i}].SiteNameCustomer`, d.siteNameCustomer );
                    formData.append(`Details[${i}].Siro`, d.siro );
                    formData.append(`Details[${i}].Term`, d.term );
                    formData.append(`Details[${i}].StartInvoiceDate`, d.startInvoiceDate );
                    formData.append(`Details[${i}].EndInvoiceDate`, d.endInvoiceDate );
                    formData.append(`Details[${i}].StartLeaseDate`, d.startLeaseDate );
                    formData.append(`Details[${i}].EndLeaseDate`, d.endLeaseDate );
                    //formData.append(`Details[${i}].BaseLeaseDate`, d.baseLeaseDate );
                    formData.append(`Details[${i}].ServicePrice`, d.servicePrice );
                    formData.append(`Details[${i}].InflationAmount`, d.inflationAmount );
                    formData.append(`Details[${i}].AdditionalAmount`, d.additionalAmount );
                    formData.append(`Details[${i}].Amount`, d.amount );
                    formData.append(`Details[${i}].ValidationStatus`, d.validationStatus );
                    formData.append(`Details[${i}].ValidationMessage`, d.validationMessage );
                });

                const response = await apiCall(
                    "RA",
                    "/FTTH/ReconcileTelkomCreateRecon/SubmitRecon",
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

        $("#fileName").text(file.name);
        $("#fileSize").text((file.size / 1024).toFixed(1) + " KB");
        $("#txtUploadSONumber").val(file.name);

        $("#AfterUploadView").fadeIn(200);

    },
    EventSubmit: function () {
        const self = this;

        $("#btnSubmitfile").off("click").on("click", async function () {
            var s = Spinner.Create("#btnSubmitfile");
            if (!self.File) {
                Swal.fire("Warning", "No file selected.", "warning");
                return;
            }
            s.start();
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

                $("#txtUploadSONumber").val(self.File.name).prop("readonly", true);
                $("#uploadSONumberError").addClass('d-none');
                $("#mdlUploadSONumber").modal("hide");

            } catch (err) {
                Swal.fire("Error", err.message || "Upload SO failed.", "error");
            }
            s.stop();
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
        $("#fileSONumberInput").val(null);
        $("#txtUploadSONumber").val(null);

        $("#AfterUploadView").hide();
        $("#TemplateExcel").show();
        $("#uploadAreaSONumber").show();
    },
    EventResetIcon: function () {
        const self = this;
        $(document).on("click", "#btnResetSoUpload", function () {
            self.ResetUI();
        });
    },
};

var UploadAttachment = {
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
        $(document).on("click", "#btnSelectAttachment", function () {
            $("#mdlUploadAttachment").modal("show");
        });
    },

    EventDragDrop: function () {
        const area = $("#uploadAreaAttachment");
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

        $("#fileAttachmentInput").on("change", function (e) {
            const file = e.target.files[0];
            self.Validate(file);
        });
    },

    Validate: function (file) {
        if (!file) return;

        const ext = file.name.split(".").pop().toLowerCase();

        // validasi tipe
        if (!["pdf", "zip"].includes(ext)) {
            Swal.fire("Invalid File", "Only PDF or ZIP files are allowed.", "error");
            return;
        }

        // validasi size
        if (file.size > 10 * 1024 * 1024) {
            Swal.fire("File Too Large", "Maximum file size is 10 MB.", "error");
            return;
        }

        this.File = file;

        $("#uploadAreaAttachment").hide();

        $("#fileNameAttachment").text(file.name);
        $("#fileSizeAttachment").text((file.size / 1024).toFixed(1) + " KB");

        let iconClass = "fa-file";
        let colorClass = "text-secondary";

        if (ext === "pdf") {
            iconClass = "fa-file-pdf";
            colorClass = "text-danger";
        }
        else if (ext === "zip") {
            iconClass = "fa-file-zipper";
            colorClass = "text-warning";
        }

        $("#attachmentIcon")
            .removeClass()
            .addClass(`fa ${iconClass} ${colorClass}`)
            .css("font-size", "30px");

        $("#txtAttachment").val(file.name);
        $("#AfterUploadViewAttachment").fadeIn(200);
    },


    EventSubmit: function () {
        const self = this;

        $("#btnSubmitAttachment")
            .off("click")
            .on("click", function () {

                if (!self.File) {
                    Swal.fire("Warning", "No file selected.", "warning");
                    return;
                }

                const dt = new DataTransfer();
                dt.items.add(self.File);
                $("#fileAttachmentInput")[0].files = dt.files;
                $("#attachmentError").addClass('d-none');

                $("#mdlUploadAttachment").modal("hide");
            });
    },

    EventCancel: function () {
        const self = this;

        $("#btnBackAttachment").on("click", function () {
            self.ResetUI();
        });
    },

    ResetUI: function () {
        this.File = null;
        $("#fileAttachmentInput").val("");
        $("#txtAttachment").val("");

        $("#AfterUploadViewAttachment").hide();
        $("#uploadAreaAttachment").show();
    },

    EventResetIcon: function () {
        const self = this;

        $(document).on("click", "#btnResetAttachmentUpload", function () {
            self.ResetUI();
        });
    }
};

var TableSummaryRecon = {
    Init: function () {
        if ($.fn.DataTable.isDataTable("#tblSummaryRecon")) {
            table = $("#tblSummaryRecon").DataTable();
            return;
        }

        table = $("#tblSummaryRecon").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            scrollX: true,
            scrollCollapse: true,
            autoWidth: false,
            deferRender: true,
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
                { data: "documentNumber", className: "text-center align-middle" },
                { data: "soNumber", className: "text-center align-middle" },
                { data: "siteIDCustomer", className: "text-center align-middle" },
                { data: "siteNameCustomer", className: "text-center align-middle" },
                { data: "siro", className: "text-center align-middle" },
                { data: "term", className: "text-center align-middle" },

                {
                    data: "startInvoiceDate",
                    className: "text-center align-middle",
                    render: function (d) {
                        if (!d) return "";
                        return moment(d).format("DD-MMM-YYYY");
                    }
                },
                {
                    data: "endInvoiceDate",
                    className: "text-center align-middle",
                    render: function (d) {
                        if (!d) return "";
                        return moment(d).format("DD-MMM-YYYY");
                    }
                },
                {
                    data: "startLeaseDate",
                    className: "text-center align-middle",
                    render: function (d) {
                        if (!d) return "";
                        return moment(d).format("DD-MMM-YYYY");
                    }
                },
                {
                    data: "endLeaseDate",
                    className: "text-center align-middle",
                    render: function (d) {
                        if (!d) return "";
                        return moment(d).format("DD-MMM-YYYY");
                    }
                },
                {
                    data: "baseLeasePrice",
                    className: "text-center align-middle",
                    render: function (d) {
                        return (d ?? 0).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },

                {
                    data: "servicePrice",
                    className: "text-center align-middle",
                    render: function (d) {
                        return (d ?? 0).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: "inflationAmount",
                    className: "text-center align-middle",
                    render: function (d) {
                        return (d ?? 0).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: "additionalAmount",
                    className: "text-center align-middle",
                    render: function (d) {
                        return (d ?? 0).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                },
                {
                    data: "amount",
                    className: "text-center align-middle",
                    render: function (d) {
                        return (d ?? 0).toLocaleString("en-US", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
                    }
                }
            ],

            dom:
                "<'row'<'col-md-6 d-flex justify-content-start filter-radio'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",

            buttons: [
                { extend: 'copy', className: 'ar-dt-button-copy', text: '<i class="fa-regular fa-clone"></i> Copy' },
                { extend: 'excel', className: 'ar-dt-button-excel', text: '<i class="fa-regular fa-file-excel"></i> Excel' },
                { extend: 'colvis', className: 'ar-dt-button-columns', text: '<i class="fa fa-columns"></i> Column' }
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

                this.api().columns.adjust();
            },

            drawCallback: function () {
                this.api().columns.adjust();
            },

            language: {
                emptyTable: "No data available"
            }
        });
    }
};

async function PreviewRecon() {
    if (!ParsedSONumbers || ParsedSONumbers.length === 0) {
        Swal.fire("Warning", "No data to preview", "warning");
        return;
    }
    var s = Spinner.Create("#btnValidateRecon");
    s.start();
    const payload = ParsedSONumbers.map(x => ({
        ID: 0,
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

        $("#btnSubmitRecon").prop("disabled", false);

    } catch (err) {
        Swal.fire("Error", err.message || "Preview failed", "error");
    }
    s.stop();
}

$("#btnExportExcel").on("click", async function () {
    if (!ParsedSONumbers || ParsedSONumbers.length === 0) {
        Swal.fire("Warning", "No data to export", "warning");
        return;
    }

    try {
        const blob = await apiCall(
            "RA",
            "/FTTH/ReconcileTelkomCreateRecon/ExportExcel",
            "POST",
            ParsedSONumbers,
            false,
            "blob"
        );

        const url = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = "Recon_Preview.xlsx";
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(url);

    } catch (err) {
        Swal.fire("Error", "Export failed", "error");
    }
});

$(document).on("click", "#btnDownloadTemplate", async function () {
    try {
        const url = normalizedApiUrls["ra"] + "/FTTH/ReconcileTelkomCreateRecon/DownloadTemplate";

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
        a.download = "Recon_Template.xlsx";
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(downloadUrl);
    } catch (err) {
        console.error("Download template error:", err);
        Swal.fire("Error", "Download template failed", "error");
    }
});

var ResetPage = {
    Init: function () {
        $("#btnClearData").on("click", function () {

            if (table) {
                table.clear().draw();
            }

            ParsedSONumbers = null;

            $("#summaryRecon").hide();

            UploadSoNumber.File = null;
            $("#txtUploadSONumber").val("");
            $("#fileSONumberInput").val("");
            $("#AfterUploadView").hide();
            $("#uploadAreaSONumber").show();

            UploadAttachment.File = null;
            $("#txtAttachment").val("");
            $("#fileAttachmentInput").val("");
            $("#AfterUploadViewAttachment").hide();
            $("#uploadAreaAttachment").show();

            $("#txtRemarks").val("");
            $("#DocumentNumber").val("");
            $("#StartInvoiceDate").val("");
            $("#EndInvoiceDate").val("");
            $("#StartLeaseDate").val("");
            $("#EndLeaseDate").val("");

            $("input[name='rdStatus'][value='all']").prop("checked", true);
            $.fn.dataTable.ext.search = [];

            $("#btnValidateRecon").prop("disabled", true);
            $("#btnSubmitRecon").prop("disabled", true);

            $("#txtLogError").val("");

        });
    }
};

var Control = {
    Init: function () {
        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");
    },
    BindingCompany: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany/GetCompanyList");
            $("#ddlCompanyInvoice").empty().append("<option></option>");
            (response.data || []).forEach(x => {
                $("#ddlCompanyInvoice").append(`<option value="${x.companyAlias}">${x.companyName}</option>`);
            });
            $("#ddlCompanyInvoice").select2({ placeholder: "Select Company", width: "100%" });
        } catch {
            Swal.fire("Error", "Failed To Load Company", "error");
        }
    },
    BindingOperator: function () {
        $("#ddlCustomerInvoice")
            .empty()
            .append(`<option value="TELKOM" selected>TELKOM</option>`)
            .select2({ width: "100%" })
            .prop("disabled", true);
    },
    BindingBapsType: function () {
        $("#ddlBAPSType")
            .empty()
            .append(`<option value="FTTH" selected>FTTH</option>`)
            .select2({ width: "100%" })
            .prop("disabled", true);
    }
};

$(document).on("change", "input[name='rdStatus']", function () {
    const val = $(this).val();
    $.fn.dataTable.ext.search = [];

    if (val !== "all") {
        $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
            const row = table.row(dataIndex).data();
            const isValid = (row.validationStatus || "").toUpperCase() === "VALID";
            return val === "valid" ? isValid : !isValid;
        });
    }

    table.draw();
});

$(document).on("click", ".btnLogError", function () {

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

function toIsoDate(val) {
    if (!val) return null;

    const m = moment(val, "DD-MMM-YYYY", true);

    return m.isValid()
        ? m.format("YYYY-MM-DD")
        : null;
}

function validateParsley() {
    const fields = [
        { input: '#ddlCompanyInvoice', error: '#companyInvoiceError' },
        { input: '#fileSONumberInput', error: '#uploadSONumberError' },
    ];

    fields.forEach(({ input, error }) => {
        $(input).on('change', function () {
            const value = input.includes('txt') ? $(this).val().trim() : $(this).val();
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
