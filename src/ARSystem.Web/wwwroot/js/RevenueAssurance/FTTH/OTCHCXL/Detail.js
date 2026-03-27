let DetailData = null;
var totalAmountUpdate = null;
let PendingAdjust = {
    connected: null,
    dismantle: null,
    hasChange: false
};


$(function () {
    loadParamFromUrl();
    control.Init();
    UploadHomepass.Init();
    UploadDocumentPO.Init();
    TableSummaryDetail.Init();
    DocumentPO.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.DownloadPO();
        ButtonOnClick.DownloadHomepass();
        ButtonOnClick.RemoveHomepass();
    },
    DownloadPO: function () {
        $("#btnDownloadPO").off("click").on("click", function () {
            downloadUrl(window.location.origin, DetailData.poFilePath, true);
        });
    },
    DownloadHomepass: function () {
        $("#btnDownloadHomepass").off("click").on("click", function () {
            downloadUrl(window.location.origin, DetailData.hpFilePath, true);
        });
    },
    RemoveHomepass: function () {
        $("#btnRemoveHomepass").off("click").on("click", async function () {
            const confirmResult = await Swal.fire({
                title: "Are you sure want to delete this PO",
                text: "You will not be able to undo this process",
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
            try {
                const payload = {
                    ID: DetailData.id
                };

                await apiCall("RA", "/FTTH/OTCHCXL/DeletePO", "POST", payload);

                Swal.fire({
                    icon: "success",
                    title: "Delete Successfully",
                    html: DetailData.poNumber + " successfully deleted",
                    confirmButtonText: "OK"
                }).then(() => {
                    window.location.href = "/RevenueAssurance/FTTH/OTCHCXL";
                });

            } catch (err) {
                Swal.fire("Error", "Failed to delete PO.", "error");
            }
        })
    }
}

var control = {
    Init: function () {

        $('.datepicker').datepicker({
            format: "dd-mm-yyyy",
            autoclose: true,
            todayHighlight: true
        });

        $('#StartPeriod, #EndPeriod').datepicker({
            format: "dd-mm-yyyy",
            autoclose: true,
            todayHighlight: true
        }).css('cursor', 'pointer');

        $("select").select2({ width: "100%" });

        $("#UploadHomepass").on("click", function (e) {
            e.preventDefault();
            $("#mdlUploadHomepass").modal("show");
        });

        $("#UploadDocumentPO").on("click", function (e) {
            e.preventDefault();
            $("#mdlUploadDocumentPO").modal("show");
        });

        const currencyInputs = "#TotalAmount, #NewConnectedPrice, #NewDismantlePrice";

        $(document).on("input", currencyInputs, function () {
            this.value = this.value.replace(/[^\d.]/g, "");
        });

        $(document).on("blur", currencyInputs, function () {
            this.value = formatCurrency(this.value);
        });

        $("#btnSaveAdjustAmount").on("click", function () {
            const connected = $("#NewConnectedPrice").val();
            const dismantle = $("#NewDismantlePrice").val();

            PendingAdjust.connected = connected ? parseFloat(connected.replace(/,/g, "")) : null;
            PendingAdjust.dismantle = dismantle ? parseFloat(dismantle.replace(/,/g, "")) : null;

            if (!PendingAdjust.connected && !PendingAdjust.dismantle) {
                Swal.fire("Info", "No adjustment to save.", "info");
                return;
            }

            const table = $("#tblSummary").DataTable();
            totalAmountUpdate = 0;

            table.rows().every(function () {
                let row = this.data();

                if (PendingAdjust.connected !== null) {
                    row.connectedPrice = PendingAdjust.connected;
                }

                if (PendingAdjust.dismantle !== null) {
                    row.dismantledPrice = PendingAdjust.dismantle;
                }

                totalAmountUpdate +=
                    (row.connectedPrice || 0) +
                    (row.dismantledPrice || 0);

                this.data(row);
            });

            table.draw(false);

            $("#TotalAmount").val(formatCurrency(totalAmountUpdate));

            bootstrap.Modal.getInstance(document.getElementById("mdlAdjustAmount")).hide();
        });

        $("#btnAdjustAmount").on("click", function () {
            $("#mdlAdjustAmount").modal("show");
        });

        $("#btnRemovePO").on("click", function () {
            $("#DocumentPOActions")
                .removeClass("d-flex")
                .addClass("d-none");

            $("#DocumentPOUpload").removeClass("d-none").show();
            $("#DocumentPOUpload").show();
            $("#UploadDocumentPO").val("");
            UploadDocumentPO.File = null;
        });

        $("#mdlAdjustAmount").on("hidden.bs.modal", function () {
            $("#NewConnectedPrice").val("");
            $("#NewDismantlePrice").val("");
        });

        $("#btnSaveDetail").on("click", async function () {
            const confirmResult = await Swal.fire({
                title: "Do you want to update the data?",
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

            try {
                const formData = new FormData();
                formData.append("HeaderID", DetailData.id);
                formData.append("ConnectedPrice", PendingAdjust.connected ?? -1);
                formData.append("DismantledPrice", PendingAdjust.dismantle ?? -1);
                formData.append("FileDocumentPO", DocumentPO.File);

                await apiCall(
                    "RA",
                    "/FTTH/OTCHCXLDetail/SaveDetail",
                    "POST",
                    formData
                );

                Swal.fire({
                    icon: "success",
                    title: "Update Successfully",
                    html: DetailData.poNumber + " successfully updated",
                    confirmButtonText: "OK"
                }).then(() => {
                    window.location.href = "/RevenueAssurance/FTTH/OTCHCXL";
                });

                PendingAdjust = {
                    connected: null,
                    dismantle: null,
                    hasChange: false
                };
            } catch (err) {
                Swal.fire(
                    "Error",
                    err.message || "Failed to update.",
                    "error"
                );
            }
        });


        $(document).on("click", "#btnBackDetail", function (e) {
            e.preventDefault();
            window.location.href = "/RevenueAssurance/FTTH/OTCHCXL";
        });

    }
};


var TableSummaryDetail = {
    Init: function () {
        this.Load();
    },
    Load: function () {
        if (!DetailData || !DetailData.poNumber) {
            console.warn("PO Number not found");
            return;
        }

        const params = {
            poNumber: DetailData.poNumber
        };

        apiCall("RA", "/FTTH/OTCHCXLDetail/DetailSummary", "POST", params)
            .then(res => {
                const dataSource = Array.isArray(res)
                    ? res
                    : (res.data || []);

                this.Render(dataSource);
            })
            .catch(err => {
                console.error("Load detail failed:", err);
                Swal.fire("Error", "Failed to load detail data", "error");
            });
    },
    Render: function (dataSource) {
        if ($.fn.DataTable.isDataTable("#tblSummary")) {
            $("#tblSummary").DataTable().clear().destroy();
        }

        $("#tblSummary").DataTable({
            data: dataSource || [],
            destroy: true,
            ordering: false,
            searching: true,
            paging: true,
            scrollX: true,
            autoWidth: false,
            fixedColumns: {
                leftColumns: 1
            },
            language: {
                emptyTable: "No detail data available"
            },
            buttons: [
                { extend: 'copy', className: 'ar-dt-button-copy', text: '<i class="fa-regular fa-clone"></i> Copy' },
                { extend: 'excel', className: 'ar-dt-button-excel', text: '<i class="fa-regular fa-file-excel"></i> Excel' },
                { extend: 'colvis', className: 'ar-dt-button-columns', text: '<i class="fa fa-columns"></i> Column' }
            ],
            columns: [
                { data: "homepassID", className: "text-center" },
                { data: "woid", className: "text-center" },
                { data: "soNumber", className: "text-center" },
                { data: "statusName", className: "text-center" },
                { data: "residenceName", className: "text-center" },
                { data: "provinceName", className: "text-center" },
                { data: "regionName", className: "text-center" },
                {
                    data: "connectedDate",
                    className: "text-center",
                    render: d => d ? moment(d).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "dismantledDate",
                    className: "text-center",
                    render: d => d ? moment(d).format("DD-MMM-YYYY") : "-"
                },
                {
                    data: "connectedPrice",
                    className: "text-center",
                    render: d => d != null ? formatCurrency(d) : "-"
                },
                {
                    data: "dismantledPrice",
                    className: "text-center",
                    render: d => d != null ? formatCurrency(d) : "-"
                }
            ],
            "columnDefs": [
                { 'targets': '_all', 'className': 'dt-center', 'visible': true },
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            initComplete: function () {
                setTimeout(() => {
                    $('#tblSummary').DataTable().columns.adjust().draw();
                }, 200);
            }
        });
    }
};

var UploadHomepass = {
    File: null,
    Init: function () {
        this.EventDragDrop();
        this.EventChoose();
        this.EventSubmit();
        this.EventCancel();
    },

    EventDragDrop: function () {
        let area = $("#uploadAreaHomepass");

        area.on("dragover", function (e) {
            e.preventDefault();
            $(this).addClass("border-primary");
        });

        area.on("dragleave", function () {
            $(this).removeClass("border-primary");
        });

        area.on("drop", (e) => {
            e.preventDefault();
            area.removeClass("border-primary");
            let file = e.originalEvent.dataTransfer.files[0];
            this.Validate(file);
        });
    },

    EventChoose: function () {
        $("#fileHomepassInput").on("change", (e) => {
            let file = e.target.files[0];
            this.Validate(file);
        });

        $("[for='fileHomepassInput']").on("click", function () {
            $("#fileHomepassInput").click();
        });
    },

    Validate: function (file) {
        if (!file) return;

        let allowed = ["xls", "xlsx"];
        let ext = file.name.split(".").pop().toLowerCase();

        if (!allowed.includes(ext)) {
            Swal.fire("Invalid File", "Only XLS or XLSX files are allowed.", "warning");
            return;
        }

        if (file.size > 2 * 1024 * 1024) {
            Swal.fire("File Too Large", "Maximum file size is 2 MB.", "warning");
            return;
        }

        this.File = file;

        $("#TemplateExcel").hide();
        $("#AfterUploadView").show();
        $("#fileName").text(file.name);
        $("#fileSize").text((file.size / 1024).toFixed(1) + " KB");

        let p = 0;
        let bar = $("#uploadProgress");
        bar.css("width", "0%");

        let interval = setInterval(function () {
            p += 10;
            bar.css("width", p + "%");
            if (p >= 100) clearInterval(interval);
        }, 80);
    },

    EventSubmit: function () {
        $("#mdlUploadHomepass #btnSubmitfile").on("click", () => {
            if (!this.File) {
                Swal.fire("Warning", "Please upload a file first.", "warning");
                return;
            }

            let dt = new DataTransfer();
            dt.items.add(this.File);
            $("#UploadHomepass")[0].files = dt.files;

            $("#mdlUploadHomepass").modal("hide");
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
        let area = $("#uploadAreaDocumentPO");

        area.on("dragover", function (e) {
            e.preventDefault();
            $(this).addClass("border-primary");
        });

        area.on("dragleave", function () {
            $(this).removeClass("border-primary");
        });

        area.on("drop", (e) => {
            e.preventDefault();
            area.removeClass("border-primary");
            let file = e.originalEvent.dataTransfer.files[0];
            this.Validate(file);
        });
    },
    EventChoose: function () {
        $("#fileDocumentPOInput").on("change", (e) => {
            let file = e.target.files[0];
            this.Validate(file);
        });

        $("[for='fileDocumentPOInput']").on("click", function () {
            $("#fileDocumentPOInput").click();
        });
    },
    Validate: function (file) {
        if (!file) return;

        let allowed = ["pdf", "zip", "rar", "xls", "xlsx"];
        let ext = file.name.split(".").pop().toLowerCase();

        if (!allowed.includes(ext)) {
            Swal.fire(
                "Invalid File",
                "Allowed formats: PDF, ZIP, RAR, XLS, XLSX.",
                "warning"
            );
            return;
        }

        if (file.size > 10 * 1024 * 1024) {
            Swal.fire(
                "File Too Large",
                "Maximum file size is 10 MB.",
                "warning"
            );
            return;
        }
        this.File = file;
    },
    EventSubmit: function () {
        $("#mdlUploadDocumentPO #btnSubmitfile").on("click", () => {
            if (!this.File) {
                Swal.fire("Warning", "Please upload a file first.", "warning");
                return;
            }

            let dt = new DataTransfer();
            dt.items.add(this.File);
            $("#UploadDocumentPO")[0].files = dt.files;

            $("#mdlUploadDocumentPO").modal("hide");
        });
    },

    EventCancel: function () {
        $("#mdlUploadDocumentPO #btnCancelfile").on("click", () => {
            this.File = null;
        });
    }
};

var DocumentPO = {
    File: null,
    Init: function () {
        this.BindRemove();
        this.BindUploadChange();
    },
    BindRemove: function () {
        $(document).on("click", "#btnRemovePO", function (e) {
            e.preventDefault();

            $("#DocumentPOActions")
                .removeClass("d-flex")
                .addClass("d-none");

            $("#DocumentPOUpload").show();
            $("#fileDocumentPO").val(null);

            DocumentPO.File = null;
        });
    },
    BindUploadChange: function () {
        $(document).on("change", "#fileDocumentPO", function () {
            const file = this.files[0];
            if (!file) return;

            const allowed = ["xls", "xlsx", "csv", "pdf"];
            const ext = file.name.split(".").pop().toLowerCase();

            if (!allowed.includes(ext)) {
                Swal.fire("Invalid file", "Allowed: XLS, XLSX, CSV, PDF", "warning");
                $(this).val(null);
                return;
            }

            if (file.size > 10 * 1024 * 1024) {
                Swal.fire("File too large", "Maximum size is 10MB", "warning");
                $(this).val(null);
                return;
            }

            DocumentPO.File = file;
        });
    }
};

function formatCurrency(value) {
    if (!value) return "0.00";

    value = value.toString().replace(/,/g, "").replace(/[^\d.]/g, "");

    let number = parseFloat(value);
    if (isNaN(number)) return "0.00";

    return number.toLocaleString("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

function loadParamFromUrl() {
    const url = new URL(window.location.href);
    const param = url.searchParams.get("param");

    if (!param) {
        Swal.fire("Error", "Invalid access (missing param)", "error");
        return;
    }

    try {
        DetailData = JSON.parse(decodeURIComponent(atob(param)));
        bindHeaderData(DetailData);
    } catch (e) {
        console.error(e);
        Swal.fire("Error", "Failed to read PO data", "error");
    }
}


function bindHeaderData(d) {
    $("#Company")
        .empty()
        .append(`<option value="${d.companyID}">${d.companyName}</option>`)
        .val(d.companyID)
        .trigger("change");
    $("#Customer")
        .empty()
        .append(`<option value="${d.customerID}">${d.customerID}</option>`)
        .val(d.customerID)
        .trigger("change");
    $("#Type").val(d.submissionType || "OTC");
    $("#TotalHomepass").val(d.totalHomepass || 0);
    $("#TotalAmount").val(formatCurrency(d.totalAmount));
    $("#PONumber").val(d.poNumber || "");
    $("#Remarks").val(d.uploadRemark || "");

    $("#StartPeriod").val(d.startInvoiceDate
        ? moment(d.startInvoiceDate).format("DD-MMM-YYYY")
        : "");

    $("#EndPeriod").val(d.endInvoiceDate
        ? moment(d.endInvoiceDate).format("DD-MMM-YYYY")
        : "");

    $("#PODate").val(d.createdDate
        ? moment(d.createdDate).format("DD-MMM-YYYY")
        : "");
}

