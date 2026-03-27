var table = null;
var ParsedHomepassID = null;
var totalConnected = 0;
var totalDismantled = 0;
var totalConnectedPrice = 0;
var totalDismantledPrice = 0;
var CreatePO = [];

$(function () {
    control.Init();
    UploadHomepass.Init();
    UploadDocumentPO.Init();
    TableSummaryDetail.Init();
    DownloadTemplate.Init();
    ResetPage.Init();
    OnChange.Init();
});

var OnChange = {
    Init: function () {
        const fields = [
            { input: '#Type', error: '#submissionTypeError' },
            { input: '#UploadHomepassText', error: '#homepassError' }
        ];

        fields.forEach(({ input, error }) => {
            $(document).off('change', input).on('change', input, function () {
                const value = $(this).val();
                $(error).toggleClass('d-none', !!value);
            });
        });

        $(document).off('change', '#StartPeriod, #EndPeriod').on('change', '#StartPeriod, #EndPeriod', function () {
            const startVal = $('#StartPeriod').val();
            const endVal = $('#EndPeriod').val();
            $('#InvoicePeriodError').toggleClass('d-none', !!(startVal && endVal));
        });
    }
}

var control = {
    Init: function () {
        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $("#StartPeriod").on("changeDate", function (e) {
            if (!e.date) return;
            const minEndDate = new Date(e.date);
            minEndDate.setDate(minEndDate.getDate() + 2);
            $("#EndPeriod").datepicker("clearDates").datepicker("setStartDate", minEndDate);
        });

        $("select").select2({ width: "100%" });

        $("#btnUploadHomepass").on("click", function (e) {
            e.preventDefault();
            $("#mdlUploadHomepass").modal("show");
        });

        $("#UploadDocumentPO").on("click", function (e) {
            e.preventDefault();
            $("#mdlUploadDocumentPO").modal("show");
        });

        $("#TotalAmount").on("input", function () {
            let raw = this.value
                .replace(/,/g, "")
                .replace(/[^\d.]/g, "");

            if (!raw) {
                this.value = "";
                return;
            }

            let parts = raw.split(".");
            let intPart = parts[0];
            let decPart = parts[1] ? parts[1].substring(0, 2) : "";

            intPart = intPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

            this.value = decPart
                ? `${intPart}.${decPart}`
                : `${intPart}`;
        });

        $("#TotalAmount").on("blur", function () {
            let raw = this.value.replace(/,/g, "");

            if (!raw) return;

            let num = parseFloat(raw);

            if (isNaN(num)) {
                this.value = "";
                return;
            }

            this.value = num.toLocaleString("en-US", {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        });

        $("#btnValidate").off("click").on("click", async function () {
            const $btn = $(this);
            if (!validateParsley()) return;

            const req = {
                HomepassID: ParsedHomepassID,
                StartInvoiceDate: moment($("#StartPeriod").val(), "DD-MMM-YYYY").format("YYYY-MM-DD"),
                EndInvoiceDate: moment($("#EndPeriod").val(), "DD-MMM-YYYY").format("YYYY-MM-DD")
            };

            var s = Spinner.Create("#btnValidate");
            s.start();
            try {
                $btn.prop("disabled", true);
                table.clear().draw();
                $("#summaryPO").hide();

                const res = await apiCall(
                    "RA",
                    "/FTTH/OTCHCXLCreatePO/ValidatePO",
                    "POST",
                    req
                );

                if (!res.data) {
                    PopUpInvalidHomepass();
                    return;
                }

                let rows = [];
                if (!res?.data || res.data.length === 0) {
                    rows.push({
                        IsValid: false,
                        homepassID: Array.isArray(ParsedHomepassID)
                            ? ParsedHomepassID.join(", ")
                            : ParsedHomepassID,
                        WOID: "",
                        SONumber: "",
                        ConnectivityStatus: "",
                        ResidenceName: "",
                        ProvinceName: "",
                        RegionName: "",
                        ConnectedDate: "",
                        DismantledDate: "",
                        ConnectedPrice: "",
                        DismantledPrice: "",
                        RemarkMessage: "No eligible data found for this Homepass ID"
                    });
                } else {
                    rows = res.data.map(x => ({
                        IsValid: x.isValid === true,
                        homepassID: x.homepassID ?? "",
                        WOID: x.woid ?? "",
                        SONumber: x.soNumber ?? "",
                        ConnectivityStatus: x.connectivityStatus ?? "",
                        ResidenceName: x.residenceName ?? "",
                        ProvinceName: x.provinceName ?? "",
                        RegionName: x.regionName ?? "",
                        ConnectedDate: x.connectedDate ?? "",
                        DismantledDate: x.dismantledDate ?? "",
                        ConnectedPrice: x.connectedPrice ?? "",
                        DismantledPrice: x.dismantledPrice ?? "",
                        RemarkMessage: x.remarkMessage ?? ""
                    }));
                }

                rows.forEach(x => {
                    if (!x.IsValid) return;

                    if (x.ConnectedDate && x.ConnectedDate.toString().trim() !== "") {
                        totalConnected++;

                        const connectedPrice = parseFloat(
                            (x.ConnectedPrice || "0").toString().replace(/,/g, "")
                        ) || 0;

                        totalConnectedPrice += connectedPrice;
                    }

                    if (x.DismantledDate && x.DismantledDate.toString().trim() !== "") {
                        totalDismantled++;

                        const dismantledPrice = parseFloat(
                            (x.DismantledPrice || "0").toString().replace(/,/g, "")
                        ) || 0;

                        totalDismantledPrice += dismantledPrice;
                    }
                });

                const totalHomepass = rows.filter(x =>
                    x.homepassID && x.homepassID.trim() !== ""
                ).length;

                const totalAmount = rows
                    .filter(x => x.IsValid)
                    .reduce((sum, x) => {
                        const connected = parseFloat(x.ConnectedPrice) || 0;
                        const dismantled = parseFloat(x.DismantledPrice) || 0;
                        return sum + connected + dismantled;
                    }, 0);
                $("#TotalHomepass").val(totalHomepass);
                $("#TotalAmount").val(totalAmount).trigger("input").trigger("blur");
                $("#summaryPO").show();

                if (!$.fn.DataTable.isDataTable("#tblSummaryPO")) {
                    TableSummaryDetail.Init();
                }

                rows.sort((a, b) => {
                    return (a.IsValid === b.IsValid) ? 0 : a.IsValid ? 1 : -1;
                });
                table.clear().rows.add(rows).draw();

                setTimeout(() => {
                    table.columns.adjust().draw(false);
                }, 50);

            } catch (err) {
                PopUpInvalidHomepass();
            } finally {
                $btn.prop("disabled", false);
                s.stop();
            }
        });

        $(document).on("click", "#btnSubmitPO", async function () {
            const tableData = table.rows().data().toArray();
            const invalidRows = tableData.filter(x => x.IsValid !== true);

            if (invalidRows.length > 0) {
                Swal.fire({
                    icon: "warning",
                    title: "Cannot Submit PO",
                    html: `
                <div style="text-align:center">
                    <b>There are ${invalidRows.length} invalid data(s).</b><br/>
                    Please fix or remove invalid data before submitting.
                </div>
            `,
                    confirmButtonText: "OK",
                    confirmButtonColor: "#dc3545"
                });
                return;
            }

            const poNumber = $("#PONumber").val()?.trim();
            const totalHomepass = $("#TotalHomepass").val()?.trim();
            const poDate = $("#PODate").val()?.trim();
            const totalAmount = $("#TotalAmount").val()?.trim();
            const documentPO = $("#UploadDocumentPOInput")[0]?.files.length > 0;

            let errors = [];

            if (!poNumber) errors.push("PO Number");
            if (!totalHomepass) errors.push("Total Homepass");
            if (!poDate) errors.push("PO Date");
            if (!totalAmount) errors.push("Total Amount");
            if (!documentPO) errors.push("Document PO");

            if (errors.length > 0) {
                Swal.fire({
                    icon: "warning",
                    title: "Validation Error",
                    html: `
                <div style="text-align:center">
                    <b>Mandatory field(s) missing:</b>
                    <ul>
                        ${errors.map(e => `<li>${e}</li>`).join("")}
                    </ul>
                </div>
            `,
                    confirmButtonText: "OK",
                    confirmButtonColor: "#dc3545"
                });
                return;
            }

            const confirm = await Swal.fire({
                title: "Do you want to make PO with current information?",
                html: `<b>Total Homepass :</b> ${totalHomepass}`,
                icon: "warning",
                showCancelButton: true,
                reverseButtons: true,
                cancelButtonText: "Cancel",
                confirmButtonText: "Yes",
                customClass: {
                    cancelButton: "btn btn-light",
                    confirmButton: "btn btn-primary"
                },
                buttonsStyling: false
            });

            if (!confirm.isConfirmed) return;

            try {
                $("#btnSubmitPO").prop("disabled", true);
                const header = {
                    PONumber: poNumber,
                    PODate: moment(poDate, "DD-MMM-YYYY").format("YYYY-MM-DD"),
                    CustomerID: "XL",
                    CompanyID: "TB",
                    StartInvoiceDate: moment($("#StartPeriod").val(), "DD-MMM-YYYY").format("YYYY-MM-DD"),
                    EndInvoiceDate: moment($("#EndPeriod").val(), "DD-MMM-YYYY").format("YYYY-MM-DD"),
                    TotalHomepass: parseInt(totalHomepass),
                    TotalAmountCurrent: parseFloat(totalAmount.replace(/,/g, "")),
                    UploadRemark: $("#Remarks").val() || null,
                    TotalConnected: totalConnected,
                    TotalDismantled: totalDismantled,
                    TotalConnectedPrice: totalConnectedPrice,
                    TotalDismantledPrice: totalDismantledPrice,
                    FileDocumentPO: UploadDocumentPO.File,
                    FileHomepass: UploadHomepass.File
                };

                const details = table.rows().data().toArray()
                    .filter(x => x.IsValid === true)
                    .map(x => ({
                        SONumber: x.SONumber,
                        WOID: x.WOID,
                        Term: 0,
                        HomepassID: x.homepassID,
                        ConnectivityStatus: x.ConnectivityStatus,
                        RegionName: x.RegionName,
                        ProvinceName: x.ProvinceName,
                        ResidenceName: x.ResidenceName,
                        ConnectedDate: x.ConnectedDate || null,
                        DismantledDate: x.DismantledDate || null,
                        ConnectedPrice: parseFloat((x.ConnectedPrice || "0").toString().replace(/,/g, "")),
                        DismantledPrice: parseFloat((x.DismantledPrice || "0").toString().replace(/,/g, ""))
                    }));

                const formData = new FormData();
                formData.append("Header.PONumber", header.PONumber);
                formData.append("Header.PODate", header.PODate);
                formData.append("Header.CustomerID", header.CustomerID);
                formData.append("Header.CompanyID", header.CompanyID);
                formData.append("Header.StartInvoiceDate", header.StartInvoiceDate);
                formData.append("Header.EndInvoiceDate", header.EndInvoiceDate);
                formData.append("Header.TotalHomepass", header.TotalHomepass);
                formData.append("Header.TotalAmountCurrent", header.TotalAmountCurrent);
                formData.append("Header.TotalConnected", header.TotalConnected);
                formData.append("Header.TotalDismantled", header.TotalDismantled);
                formData.append("Header.TotalConnectedPrice", header.TotalConnectedPrice);
                formData.append("Header.TotalDismantledPrice", header.TotalDismantledPrice);
                formData.append("Header.UploadRemark", header.UploadRemark || "");
                formData.append("Header.FileDocumentPO", UploadDocumentPO.File);
                formData.append("Header.FileDocumentHP", UploadHomepass.File);

                details.forEach((d, i) => {
                    Object.keys(d).forEach(key => {
                        formData.append(`Details[${i}].${key}`, d[key] ?? "");
                    });
                });

                const ResponseApi = await apiCall("RA", "/FTTH/OTCHCXLCreatePO/SubmitPO", "POST", formData);
                let message = ResponseApi.message;
                let htmlMessage = `${message}`;

                Swal.fire({
                    icon: "success",
                    title: "Submit Successfully",
                    html: htmlMessage,
                    confirmButtonText: "OK"
                }).then(() => {
                    window.location.href = "/RevenueAssurance/FTTH/OTCHCXL";
                });

            } catch (err) {
                Swal.fire("Error", err.message || "Submit PO failed", "error");
            } finally {
                $("#btnSubmitPO").prop("disabled", false);
            }
        });

        $("#TotalHomepass").on("input", function () {
            this.value = this.value.replace(/[^\d]/g, "");
        });

        $("#btnBackPO").on("click", function (e) {
            e.preventDefault();
            window.location.href = "/RevenueAssurance/FTTH/OTCHCXL";
        });
    }
};

var TableSummaryDetail = {
    Init: function () {
        table = $("#tblSummaryPO").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            scrollX: true,
            scrollCollapse: true,
            autoWidth: false,
            fixedColumns: {
                leftColumns: 2
            },
            data: [],
            columns: [
                {
                    data: "IsValid",
                    className: "text-center align-middle",
                    render: function (data) {
                        return data
                            ? `<button class="btn btn-sm btn-valid-custom" disabled>Valid</button>`
                            : `<button class="btn btn-sm btn-danger btnLogError">Invalid</button>`;
                    }
                },
                { data: "homepassID", },
                { data: "WOID", },
                { data: "SONumber", },
                { data: "ConnectivityStatus", },
                { data: "ResidenceName", },
                { data: "ProvinceName", },
                { data: "RegionName", },
                { data: "ConnectedDate", render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                { data: "DismantledDate", render: data => data ? moment(data).format("DD-MMM-YYYY") : "-" },
                {
                    data: "ConnectedPrice", render: function (data) {
                        return formatAmount(data);
                    }
                },
                {
                    data: "DismantledPrice", render: function (data) {
                        return formatAmount(data);
                    }
                }
            ],

            dom:
                "<'row'<'col-md-6 d-flex justify-content-start filter-radio'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",

            buttons: [
                { extend: 'copy', className: 'btn btn-secondary', text: '<i class="bx bx-copy"></i> Copy' },
                { extend: 'excel', className: 'btn btn-success', text: '<i class="bx bx-spreadsheet"></i> Excel' },
                { extend: 'colvis', className: 'btn btn-info', text: '<i class="bx bx-columns"></i> Column' }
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
                emptyTable: "No data available",
                paginate: {
                    next: '<i class="bx bx-chevron-right"></i>',
                    previous: '<i class="bx bx-chevron-left"></i>'
                }
            }
        });
    }
};


$(document).on("change", "input[name='rdStatus']", function () {
    const val = $(this).val();
    $.fn.dataTable.ext.search = [];
    if (val !== "all") {
        $.fn.dataTable.ext.search.push(function (settings, data, dataIndex) {
            const row = table.row(dataIndex).data();
            return val === "valid" ? row.IsValid : !row.IsValid;
        });
    }
    table.draw();
});

$(document).on("click", ".btnLogError", function () {
    const row = table.row($(this).closest("tr")).data();

    $("#txtLogError").val(
        row.RemarkMessage || "Invalid data."
    );

    $("#mdlLogError").modal("show");
});


var UploadHomepass = {
    File: null,
    Init: function () {
        this.EventDragDrop();
        this.EventChoose();
        this.EventSubmit();
        this.EventCancel();
    },
    EventDragDrop: function () {
        let area = $("#uploadArea");
        area.on("dragover", e => { e.preventDefault(); area.addClass("border-primary"); });
        area.on("dragleave", () => area.removeClass("border-primary"));
        area.on("drop", e => {
            e.preventDefault();
            area.removeClass("border-primary");
            this.Validate(e.originalEvent.dataTransfer.files[0]);
        });
    },
    EventChoose: function () {
        $("#fileHomepassInput").on("change", e => this.Validate(e.target.files[0]));
    },
    Validate: function (file) {
        if (!file) return;
        let ext = file.name.split(".").pop().toLowerCase();
        if (!["xls", "xlsx"].includes(ext)) return Swal.fire("Invalid File", "Only XLS or XLSX files are allowed.", "error");
        if (file.size > 2 * 1024 * 1024) return Swal.fire("File Too Large", "Maximum file size is 2 MB.", "error");
        this.File = file;
        $("#TemplateExcel").hide();
        $("#AfterUploadView").show();
        $("#fileName").text(file.name);
        $("#fileSize").text((file.size / 1024 / 1024).toFixed(2) + " MB");
    },
    EventSubmit: function () {
        $("#mdlUploadHomepass #btnSubmitfile")
            .off("click")
            .on("click", async function () {

                if (!UploadHomepass.File) {
                    Swal.fire("Warning", "No file selected.", "warning");
                    return;
                }
                var s = Spinner.Create("#btnSubmitfile");
                s.start();
                const formData = new FormData();
                formData.append("file", UploadHomepass.File);

                try {
                    const res = await apiCall(
                        "RA",
                        "/FTTH/OTCHCXLCreatePO/UploadHomepass",
                        "POST",
                        formData
                    );

                    if (Array.isArray(res?.data) && res.data.length > 0) {
                        ParsedHomepassID = res.data
                            .map(x => x.homepassID)
                            .filter(Boolean)
                            .map(x => x.trim());
                    } else {
                        ParsedHomepassID = [];
                    }

                    $("#UploadHomepassText")
                        .val(UploadHomepass.File.name)
                        .prop("readonly", true)
                        .trigger("change");

                    $("#TemplateExcel").show();
                    $("#AfterUploadView").hide();

                    $("#mdlUploadHomepass").modal("hide");

                } catch (err) {
                    Swal.fire(
                        "Error",
                        err.message || "Failed to upload Homepass file.",
                        "error"
                    );
                }
                s.stop();
            });
    },
    EventCancel: function () {
        $("#mdlUploadHomepass #btnCancelfile").on("click", () => {
            this.File = null;
            $("#TemplateExcel").show();
            $("#AfterUploadView").hide();
        });
    }
};

var UploadDocumentPO = {
    File: null,
    Init: function () {
        this.EventDragDrop();
        this.EventChoose();
        this.EventSubmit();
        this.EventCancel();
    },
    EventDragDrop: function () {
        let area = $("#DocumentPOuploadArea");
        area.on("dragover", e => { e.preventDefault(); area.addClass("border-primary"); });
        area.on("dragleave", () => area.removeClass("border-primary"));
        area.on("drop", e => {
            e.preventDefault();
            area.removeClass("border-primary");
            this.Validate(e.originalEvent.dataTransfer.files[0]);
        });
    },
    EventChoose: function () {
        $("#UploadDocumentPO_Modal").on("change", e => this.Validate(e.target.files[0]));
    },
    Validate: function (file) {
        if (!file) return;
        let ext = file.name.split(".").pop().toLowerCase();
        if (!["pdf", "zip", "rar", "xls", "xlsx"].includes(ext)) return;
        if (file.size > 10 * 1024 * 1024) return;
        this.File = file;
        $("#DocumentPOUploadView").show();
        $("#fileIconDocumentPO").html(getFileIconHtml(file.name));
        $("#DocumentPOfileName").text(file.name);
        $("#DocumentPOfileSize").text((file.size / 1024 / 1024).toFixed(2) + " MB");
    },
    EventSubmit: function () {
        $("#mdlUploadDocumentPO #btnbtnDocumentPoSubmitfile").on("click", () => {
            if (!UploadDocumentPO.File) {
                Swal.fire("Warning", "No file selected.", "warning");
                return;
            }

            const dt = new DataTransfer();
            dt.items.add(UploadDocumentPO.File);

            $("#UploadDocumentPOInput")[0].files = dt.files;
            $("#UploadDocumentPOText").val(UploadDocumentPO.File.name);

            $("#mdlUploadDocumentPO").modal("hide");
        });

    },
    EventCancel: function () {
        $("#mdlUploadDocumentPO #DocumentPObtnCancelfile").on("click", () => {
            this.File = null;
            $("#DocumentPOUploadView").hide();
            $("#DocumentPOfileName").text("");
            $("#DocumentPOfileSize").text("");
        });
    }
};

var DownloadTemplate = {
    Init: function () {
        this.EventDownload();
    },

    EventDownload: function () {
        $(document).on("click", "#btnDownloadTemplate", async function () {
            try {
                const blob = await apiCallBlob(
                    "RA",
                    "/FTTH/OTCHCXLCreatePO/DownloadTemplate",
                    "GET"
                );

                const url = window.URL.createObjectURL(blob);
                const a = document.createElement("a");
                a.href = url;
                a.download = "Template_Upload_PO.xlsx";
                document.body.appendChild(a);
                a.click();
                a.remove();
                window.URL.revokeObjectURL(url);
            } catch (error) {
                Swal.fire("Error", "Download template gagal", "error");
            }
        });
    }
};



var ResetPage = {
    Init: function () {
        this.EventReset();
    },
    EventReset: function () {
        $(document).on("click", "#btnReset", function () {
            $("#formFilter")[0].reset();
            $("#formSummary")[0].reset();
            $("#UploadHomepass").val("");
            $("#fileHomepassInput").val("");
            $("#UploadDocumentPO").val("");
            $("#UploadDocumentPO_Modal").val("");
            $("#TemplateExcel").show();
            $("#AfterUploadView").hide();
            $("#fileName").text("");
            $("#fileSize").text("");
            $("#UploadDocumentPOInput").val("");
            $("#DocumentPOUploadView").hide();
            $("#DocumentPOfileName").text("");
            $("#DocumentPOfileSize").text("");
            $("#fileIconDocumentPO").html("");
            if (typeof UploadHomepass !== "undefined") UploadHomepass.File = null;
            if (typeof UploadDocumentPO !== "undefined") UploadDocumentPO.File = null;
            if ($.fn.DataTable.isDataTable("#tblSummaryPO")) {
                $("#tblSummaryPO").DataTable().clear().draw();
            }
            $("#summaryPO").hide();
            ParsedHomepassID = null;
            $("html, body").animate({ scrollTop: 0 }, "fast");
        });
    }
};

function getFileIconHtml(fileName) {
    let ext = fileName.split(".").pop().toLowerCase();
    if (ext === "pdf") return `<i class="fa fa-file-pdf text-danger" style="font-size:30px;"></i>`;
    if (ext === "xls" || ext === "xlsx") return `<i class="fa fa-file-excel text-success" style="font-size:30px;"></i>`;
    if (ext === "zip" || ext === "rar") return `<i class="fa fa-file-archive text-warning" style="font-size:30px;"></i>`;
    return `<i class="fa fa-file text-secondary" style="font-size:30px;"></i>`;
}


async function apiCallBlob(apiType, endpoint, method = 'GET', data = null) {
    if (typeof API_URLS === 'undefined') {
        throw new Error('undefined');
    }

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) {
        throw new Error("Tipe API tidak valid:" + apiType);
    }

    const fullUrl = baseUrl + endpoint;
    const upperCaseMethod = method.toUpperCase();

    const headers = {};
    const config = {
        method: upperCaseMethod,
        headers: headers,
        credentials: 'include'
    };

    if (upperCaseMethod !== 'GET') {
        if (data && data instanceof FormData) {
            config.body = data;
        } else if (data) {
            headers['Content-Type'] = 'application/json';
            config.body = JSON.stringify(data);
        }
    }

    try {
        const response = await fetch(fullUrl, config);
        if (!response.ok) {
            throw new Error(`HTTP error! Status: ${response.status}`);
        }
        return await response.blob();
    } catch (error) {
        console.error("API call (blob) ke " + fullUrl + " gagal: " + error.message);
        throw error;
    }
}

function validateParsley() {
    const $start = $("#StartPeriod");
    const $end = $("#EndPeriod");

    $start.removeClass("is-invalid");
    $end.removeClass("is-invalid");
    $("#InvoicePeriodError").remove();

    let hasError = false;

    if (!$start.val() || !$end.val()) {
        hasError = true;

        $start
            .closest('.col-md-8')
            .append('<span id="InvoicePeriodError" class="text-danger">Please input Invoice Period range!</span>');
    }
    else {
        const startDate = new Date($start.val());
        const endDate = new Date($end.val());

        if (startDate > endDate) {
            hasError = true;

            $start
                .closest('.col-md-8')
                .append('<span id="InvoicePeriodError" class="text-danger">Start date must be earlier than end date!</span>');
        }
    }

    const fields = [
        { input: '#Type', error: '#submissionTypeError' },
        { input: '#UploadHomepassText', error: '#homepassError' }
    ];

    fields.forEach(({ input, error }) => {
        const value = $(input).val();
        const isValid = !!value;

        $(error).toggleClass('d-none', isValid);

        if (!isValid) {
            hasError = true;
        }
    });

    if (hasError) {
        return false;
    }

    return true;
}
function formatAmount(data) {
    if (data == null || data == "") return "Rp 0.00";
    return "Rp " + parseFloat(data)
        .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function PopUpInvalidHomepass() {
    Swal.fire({
        icon: "warning",
        title: "File Upload Failed",
        html: "Only the Homepass ID column is allowed.<br>Please remove any additional columns.",
        confirmButtonText: "OK",
        customClass: {
            confirmButton: 'swal-btn-primary',
        },
    });
}