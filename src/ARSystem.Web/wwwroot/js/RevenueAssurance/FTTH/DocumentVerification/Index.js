let showAmount = false;
let uploadedFile = null;

$(function () {
    var url = new URL(window.location.href);
    var type = url.searchParams.get("type");

    if (type === "approved") {
        $("#SummarySection").show();
        $("#SummaryWaitingSection").hide();
    }
    else if (type === "waiting") {
        $("#SummarySection").hide();
        $("#SummaryWaitingSection").show();
    }

    Control.Init();
    TableSummary.Init();
    tblSummaryApproved.Init();
    tblSummaryWaiting.Init();
    TableLogApproval.Init();
    TableLogDocument.Init();
    $("#btnLog").on("click", async function () {
        const params = {
            SoNumber: DetailData.soNumber,
            CustomerWoId: DetailData.customerWOID
        };

        fillLogModal(DetailData);
        $("#mdlLog").modal("show");
        await TableLogApproval.Load(params);
        await TableLogDocument.Load(params);
    });

    $("#btnupload").on("click", function () {
        $('#fileInput').val('');
        $("#mdlUploadFile").modal("show");
    });

    dragDropHandler();

    $('#mdlLog').on('shown.bs.modal', function () {
        var table = $('#tbllogdocument').DataTable();

        setTimeout(function () {
            table.columns.adjust().draw();

            if (table.responsive && typeof table.responsive.recalc === "function") {
                table.responsive.recalc();
            }
        }, 200);
    });

    $('.datepicker').datepicker({
        format: "dd-M-yyyy",
        autoclose: true,
        todayHighlight: true,
        orientation: "bottom auto",
        templates: {
            leftArrow: '<i class="bx bx-chevron-left"></i>',
            rightArrow: '<i class="bx bx-chevron-right"></i>'
        }
    }).css("cursor", "pointer");


    $("#btnReject").on("click", function () {
        Checkbox.Check("reject");
    });

    $("#btnApprove").on("click", function () {
        Checkbox.Check("approve");
    });

    $("#btnSubmit").on("click", async function () {
        try {
            var s = Spinner.Create("#btnSubmit");
            const table = $("#tblSummaryWaiting").DataTable();
            const data = [];

            let totalOK = 0;
            let totalNOK = 0;

            table.rows().every(function () {

                const rowData = this.data();

                if (rowData.status === "OK") totalOK++;
                if (rowData.status === "NOK") totalNOK++;

                data.push({
                    Document: rowData.document,
                    Status: rowData.status,
                    Remarks: rowData.remarks || ""
                });

            });


            if (data.length === 0) {
                Swal.fire({
                    icon: 'warning',
                    title: 'Warning',
                    text: 'No data to submit',
                    confirmButtonColor: '#696cff'
                });
                return;
            }
            const invalidNOK = data.find(x => x.Status === "NOK" && !x.Remarks.trim());

            if (invalidNOK) {
                Swal.fire({
                    title: "Validation Error",
                    text: "Please fill the remarks if documents not OK",
                    icon: "warning",
                    confirmButtonColor: "#696cff"
                });
                return;
            }

            const isReject = totalNOK > 0;

            const confirm = await Swal.fire({
                title: "Are you sure want to Submit?",
                html: `
                <div class="text-center">
                    <p>Total items OK : ${totalOK}</p>
                    <p>Total items NOK : ${totalNOK}</p>
                    <p>The status will be ${isReject ? "Rejected" : "Approved"}</p>
                </div>
                `,
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Yes, Submit!",
                cancelButtonText: "Cancel",
                confirmButtonColor: "#696cff",
                cancelButtonColor: "#8592a3",
                reverseButtons: true
            });

            if (!confirm.isConfirmed) return;

            s.start();
            const payload = {
                SoNumber: DetailData.soNumber,
                CustomerWoId: DetailData.customerWOID,
                FinalAction: isReject ? "REJECT" : "APPROVE",
                Items: data
            };

            await apiCall("RA", "/FTTH/DocumentVerificationDetail/SubmitDetail", "POST", payload);

            await Swal.fire({
                title: `${isReject ? "Rejected" : "Approved"} successfully`,
                text: `SONumber ${DetailData.soNumber} has been ${isReject ? "Rejected" : "Approved"} successfully`,
                icon: "success",
                confirmButtonColor: "#28a745"
            });
            s.stop();
            window.location.href = "/RevenueAssurance/FTTH/DocumentVerification";

        } catch (err) {
            Swal.fire("Error", err.message || "Failed to submit", "error");
            s.stop();
        }
    });


    $("#btnDownloadTemplate").on("click", function () {
        window.location.href = "/RevenueAssurance/FTTH/DocumentVerification/DownloadTemplateSONumber";
    });
});

var Control = {
    Init: function () {
        Control.BindingCustomer();
        Control.BindingStatus();

        $("#btnSearch").off("click").on("click", function () {
            TableSummary.Search();
        });
        $("#btnReset").off("click").on("click", function () {

            $("#formFilter")[0].reset();

            $("#Customer").val(null).trigger("change");
            $("#ApprovalStatus").val(null).trigger("change");

            $("#tblSummary").DataTable().clear().draw();
            $("#summary").hide();
            $(".alert").show();
        });

        $("select").select2({ width: "100%" });

        $("#btnBackDetailApproval").off("click").on("click", function () {
            window.location.href = "/RevenueAssurance/FTTH/DocumentVerification";
        });

        $("#btnBackDetailWaiting").off("click").on("click", function () {
            window.location.href = "/RevenueAssurance/FTTH/DocumentVerification";
        });

        $("#btnSubmitfile").on("click", async function () {

            if (!uploadedFile) {
                Swal.fire("Error", "Please upload Excel first!", "error");
                return;
            }

            const $btn = $(this);
            const $spinner = $btn.find(".spinner-border");
            const $text = $btn.find(".btn-text");

            $btn.prop("disabled", true);
            $spinner.removeClass("d-none");

            let formData = new FormData();
            formData.append("file", uploadedFile);

            try {
                const res = await apiCallForm(
                    "RA",
                    "/FTTH/DocumentVerification/ValidateExcel",
                    formData
                );

                if (res.data === undefined) {
                    PopUpInvalidSONumber();
                    return;
                }

                const soNumbers = (res.data || [])
                    .filter(x => !x.remarkMessage)
                    .map(x => x.soNumber);

                if (!soNumbers.length) {
                    Swal.fire("Invalid Data", "No valid SoNumber found", "error");
                    return;
                }

                const hasLetter = soNumbers.some(so => /[a-zA-Z]/.test(so));
                if (hasLetter) {
                    PopUpInvalidSONumber();
                    return;
                }

                window.ExcelSoNumbers = soNumbers;
                $("#soNumber").val(soNumbers.join(", "));
                $("#mdlUploadFile").modal("hide");

            } catch (err) {
                console.error("VALIDATE ERROR:", err);
            } finally {

                $spinner.addClass("d-none");
                $text.text("Submit");
                $btn.prop("disabled", false);
            }
        });


    },
    BindingCustomer: async function () {
        const ddl = $("#Customer");

        const data = [
            "XL",
            "TELKOM",
            "TELKOMSEL"
        ];

        ddl.empty()
            .append('<option value="" disabled hidden></option>')
            .append('<option value="ALL">All</option>');

        data.forEach(x => {
            ddl.append(`<option value="${x}">${x}</option>`);
        });

        ddl.select2({
            width: "100%",
            placeholder: "Select Customer",
            allowClear: true
        });

        ddl.val(null).trigger("change");
    },

    BindingStatus: function () {
        const ddl = $("#ApprovalStatus");

        const data = [
            "Waiting Approval",
            "Approved",
            "Rejected"
        ];

        ddl.empty()
            .append('<option value="" disabled hidden></option>')
            .append('<option value="">All</option>');

        data.forEach(x => {
            ddl.append(`<option value="${x}">${x}</option>`);
        });

        ddl.select2({
            dropdownParent: $("body"),
            width: "100%",
            placeholder: "Select Status",
            allowClear: true
        });

        ddl.val(null).trigger("change");
    },
    BindingParams: function () {
        return {
            Customer: $("#Customer").val() || null,
            ApprovalStatus: $("#ApprovalStatus").val() || null,
            SoNumber: $("#soNumber").val() || null,
            InstallationStatus: $("#InstallationStatus").val() || null,
            TbigWoId: $("#TbigWoId").val() || null,
            InstallationDate: $("#InstallationDate").val() || null,
            CustomerWoId: $("#CustomerWoId").val() || null,
            StartLeaseDate: $("#StartLeaseDate").val() || null,
            HomepassId: $("#HomepassId").val() || null,
            EndLeaseDate: $("#EndLeaseDate").val() || null,
            DeploymentBatch: $("#DeploymentBatch").val() || null
        };
    }
};

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            searching: false,
            ordering: false,
            scrollX: true,
            autoWidth: true,
            data: [],
            columns: [
                {
                    data: null,
                    title: `<input type="checkbox" id="checkAll">`,
                    className: "text-center",
                    defaultContent: "-"
                },
                { data: "detail", title: "Detail", defaultContent: "-" },
                { data: "customer", title: "Customer", defaultContent: "-" },
                { data: "soNumber", title: "So Number", defaultContent: "-" },
                { data: "homepassID", title: "Homepass ID", defaultContent: "-" },
                { data: "approvalStatus", title: "Approval Status", defaultContent: "-" },
                { data: "deploymentBatch", title: "Deployment Batch", defaultContent: "-" },
                { data: "customerWOID", title: "Customer WO ID", defaultContent: "-" },
                { data: "woid", title: "TBIG WO ID", defaultContent: "-" },
                { data: "installationStatus", title: "Installation Status", defaultContent: "-" },
                { data: "installationDate", title: "Installation Date", defaultContent: "-" },
                { data: "startLeaseDate", title: "Start Lease Date", defaultContent: "-" },
                {
                    data: null,
                    title: "End Lease Date",
                    defaultContent: "-",
                    render: function (data, type, row) {
                        return FormatDate(row.endLeaseDate || row.EndLeaseDate || null);
                    }
                }
            ],
            language: { emptyTable: "No data available" }
        });
    },
    Search: async function () {
        try {
            toggleSearchLoading(true);
            const params = Control.BindingParams();
            const apiResponse = await apiCall("RA", "/FTTH/DocumentVerification/Summary", "POST", params);

            if ($.fn.DataTable.isDataTable("#tblSummary")) {
                $("#tblSummary").DataTable().clear().destroy();
            }

            var dataSource = Array.isArray(apiResponse) ? apiResponse : apiResponse.data;

            var tblSummary = $("#tblSummary").DataTable({
                data: dataSource,

                columns: [
                    {
                        data: null,
                        title: `<input type="checkbox" id="checkAll" class="form-check-input">`,
                        className: "text-center",
                        orderable: false,
                        render: function (data, type, row, meta) {
                            return `<div class="form-check d-flex justify-content-center"><input type="checkbox" class="form-check-input chkRow" data-id="${row.soNumber}"></div>`;
                        }
                    },
                    {
                        data: null,
                        title: "Detail",
                        className: "text-center",
                        render: function (data, type, row) {
                            let encrypted = btoa(encodeURIComponent(JSON.stringify(row)));
                            if (row.approvalStatus === "Approved") {
                                return `<a href="/RevenueAssurance/FTTH/DocumentVerification/Detail?param=${encrypted}&type=approved" class="btn btn-sm btn-icon btn-primary">
                            <i class="bx bx-show"></i>
                        </a>`;
                            } else if (row.approvalStatus === "Waiting Approval") {
                                return `<a href="/RevenueAssurance/FTTH/DocumentVerification/Detail?param=${encrypted}&type=waiting" class="btn btn-sm btn-icon btn-primary">
                            <i class="bx bx-edit"></i>
                        </a>`;
                            } else {
                                return "";
                            }
                        }
                    },
                    { data: "customer", title: "Customer" },
                    { data: "soNumber", title: "So Number" },
                    { data: "homepassID", title: "Homepass ID" },
                    { data: "approvalStatus", title: "Approval Status" },
                    { data: "deploymentBatch", title: "Deployment Batch" },
                    { data: "customerWOID", title: "Customer WO ID" },
                    { data: "woid", title: "TBIG WO ID" },
                    { data: "installationStatus", title: "Installation Status" },
                    {
                        data: "installationDate",
                        title: "Installation Date",
                        render: function (data) {
                            return FormatDate(data);
                        }
                    },
                    {
                        data: "startLeaseDate",
                        title: "Start Lease Date",
                        render: function (data) {
                            return FormatDate(data);
                        }
                    },
                    {
                        data: "endLeaseDate",
                        title: "End Lease Date",
                        render: function (data) {
                            return FormatDate(data);
                        }
                    }
                ],
                initComplete: function () {
                    setTimeout(function () {
                        $('#tblSummary').DataTable().columns.adjust().draw();
                    }, 300);
                },
                drawCallback: function () {
                    $('#tblSummary').DataTable().columns.adjust();
                    $("#checkAll").prop('checked', false);
                },
                orderCellsTop: true,
                deferRender: true,
                processing: true,
                serverSide: false,
                paging: true,
                filter: true,
                scrollX: true,
                autoWidth: true,
                lengthMenu: [[10, 50, 100], ['10', '50', '100']],
                destroy: true,
                buttons: [
                    {
                        extend: 'copy',
                        className: 'btn btn-outline-secondary',
                        text: '<i class="bx bx-copy me-1"></i> Copy'
                    },
                    {
                        className: 'btn btn-outline-success',
                        text: '<i class="bx bx-spreadsheet me-1"></i> Excel',
                        action: function () {
                            TableSummary.ExportExcel();
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'btn btn-outline-info',
                        text: '<i class="bx bx-columns me-1"></i> Column'
                    }
                ],
                columnDefs: [
                    { targets: 0, width: "50px" },
                    { targets: 1, width: "60px" },
                    { targets: 2, width: "120px" },
                    { targets: 3, width: "120px" },
                    { targets: 4, width: "120px" },
                    { targets: 5, width: "130px" },
                    { targets: 6, width: "130px" },
                    { targets: 7, width: "180px" },
                    { targets: 8, width: "180px" },
                    { targets: 9, width: "140px" },
                    { targets: 10, width: "140px" },
                    { targets: 11, width: "140px" },
                    { targets: 12, width: "140px" }
                ],
                dom:
                    "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-responsive-custom't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

                language: { emptyTable: "No data available" },
            });
        } catch (err) {
            console.error("Error loading table:", err);
            Swal.fire({
                title: "Error",
                text: "Error loading summary table: " + (err.message || err),
                icon: "error",
                confirmButtonColor: "#696cff"
            });
        } finally {
            toggleSearchLoading(false);
        }
        $("#summary").show();
        $(".alert").hide();
    },
    ExportExcel: async function () {
        try {
            const params = Control.BindingParams();
            const blob = await apiCallBlob("RA", "/FTTH/DocumentVerification/ExportExcel", "POST", params);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary DocumentVerification.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            Swal.fire({
                title: "Error",
                text: "Export failed: " + error.message,
                icon: "error",
                confirmButtonColor: "#696cff"
            });
        }
    }
};

var tblSummaryApproved = {
    Init: function () {
        $("#tblSummaryApproved").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            scrollX: true,
            autoWidth: true,
            data: [],
            columns: [
                {
                    data: "Photo",
                    title: "Photo",
                    className: "text-center",
                    render: function (data) {
                        const src = data && data.trim() !== ""
                            ? data
                            : "/assets/images/NoImageAvailable.png";

                        return `
                            <img src="${src}"
                                 class="img-thumbnail imgThumbnail"
                                 data-src="${src}"
                                 style="max-width:200px; max-height:300px; cursor: zoom-in; object-fit:contain;"
                                 onerror="this.onerror=null;this.src='/assets/images/NoImageAvailable.png';" />
                        `;
                    }
                },
                { data: "document", title: "Document", defaultContent: "-" },
                { data: "status", title: "Status", defaultContent: "-" },
                { data: "remarks", title: "Remarks", defaultContent: "-" }
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                { extend: 'copy', className: 'btn btn-outline-secondary', text: '<i class="bx bx-copy me-1"></i> Copy' },
                { extend: 'excel', className: 'btn btn-outline-success', text: '<i class="bx bx-spreadsheet me-1"></i> Excel' },
                { extend: 'colvis', className: 'btn btn-outline-info', text: '<i class="bx bx-columns me-1"></i> Column' }
            ],
            language: { emptyTable: "No data available" },
            columnDefs: [
                { targets: 0, width: "300px" },
                { targets: 1, width: "280px" },
                { targets: 2, width: "150px" },
                { targets: 3, width: "350px" }
            ],
        });
    },
    Load: async function (params) {

        const res = await apiCall("RA", "/FTTH/DocumentVerificationDetail/LogApproval", "POST", params);
        const mapped = (res.data || []).map(x => ({
            Photo: x.DocumentPath || null,
            document: x.document,
            status: x.Status || "OK",
            remarks: x.Remarks || ""
        }));
        const table = $("#tblSummaryApproved").DataTable();
        table.clear().rows.add(mapped).draw();
    }
};

var tblSummaryWaiting = {
    Init: function () {
        $("#tblSummaryWaiting").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            scrollX: true,
            autoWidth: true,
            data: [],
            columns: [
                {
                    data: "Photo",
                    title: "Photo",
                    className: "text-center",
                    render: function (data) {
                        const src = data && data.trim() !== ""
                            ? data
                            : "/assets/images/NoImageAvailable.png";

                        return `
                            <img src="${src}"
                                 class="img-thumbnail imgThumbnail"
                                 data-src="${src}"
                                 style="max-width:200px; max-height:300px; cursor: zoom-in; object-fit:contain;"
                                 onerror="this.onerror=null;this.src='/assets/images/NoImageAvailable.png';" />
                        `;
                    }
                },
                { data: "document", title: "Document", defaultContent: "-" },
                {
                    data: "status",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return `
                        <div class="form-check form-check-inline">
                            <input type="radio" name="status_${meta.row}" value="OK" class="form-check-input rdStatus" ${data === "OK" ? "checked" : ""}>
                            <label class="form-check-label">OK</label>
                        </div>
                        <div class="form-check form-check-inline">
                            <input type="radio" name="status_${meta.row}" value="NOK" class="form-check-input rdStatus" ${data === "NOK" ? "checked" : ""}>
                            <label class="form-check-label">NOK</label>
                        </div>
                    `;
                    }
                },
                {
                    data: "remarks",
                    title: "Remarks",
                    className: "text-center",
                    render: function (data, type, row, meta) {
                        return `
                            <textarea class="form-control txtRemarks"
                                      style="height: 300px; resize: vertical;"
                                      data-row="${meta.row}">${data || ""}</textarea>
                        `;
                    }
                }
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                { extend: 'copy', className: 'btn btn-outline-secondary', text: '<i class="bx bx-copy me-1"></i> Copy' },
                { extend: 'excel', className: 'btn btn-outline-success', text: '<i class="bx bx-spreadsheet me-1"></i> Excel' },
                { extend: 'colvis', className: 'btn btn-outline-info', text: '<i class="bx bx-columns me-1"></i> Column' }
            ],
            language: { emptyTable: "No data available" },
            columnDefs: [
                { targets: 0, width: "300px" },
                { targets: 1, width: "300px" },
                { targets: 2, width: "150px" },
                { targets: 3, width: "350px" }
            ],
        });
    },
    Load: async function (params) {

        const res = await apiCall("RA", "/FTTH/DocumentVerificationDetail/LogApproval", "POST", params);
        const mapped = (res.data || []).map(x => ({
            Photo: x.DocumentPath || null,
            document: x.document,
            status: x.Status || "OK",
            remarks: x.Remarks || ""
        }));
        const table = $("#tblSummaryWaiting").DataTable();
        table.clear().rows.add(mapped).draw();
    }
};


var TableLogApproval = {
    Init: function () {
        tblLogApproval = $("#tbllogapproval").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            scrollX: true,
            autoWidth: true,
            data: [],

            columns: [
                {
                    data: null,
                    title: "View",
                    className: "text-center",
                    render: function (data, type, row) {
                        return `
                        <button class="btn btn-sm btn-icon btn-primary btnViewImage" 
                            data-file="${row.document}">
                            <i class="bx bx-show"></i>
                        </button>
                    `;
                    }
                },
                { data: "document", title: "Document Name", defaultContent: "-" },
                { data: "status", title: "Status", defaultContent: "-", className: "text-center" },
                {
                    data: "createdDate",
                    title: "Created Date",
                    className: "text-center",
                    render: function (data) {
                        return FormatDateTime(data);
                    }
                },
                { data: "createdBy", title: "Created By", defaultContent: "-", className: "text-center" },
                {
                    data: "updatedDate",
                    title: "Updated Date",
                    className: "text-center",
                    render: function (data) {
                        return FormatDateTime(data);
                    }
                },
                { data: "updateBy", title: "Updated By", defaultContent: "-", className: "text-center" }
            ],

            buttons: [
                { extend: 'copy', className: 'btn btn-outline-secondary', text: '<i class="bx bx-copy me-1"></i> Copy' },
                { extend: 'excel', className: 'btn btn-outline-success', text: '<i class="bx bx-spreadsheet me-1"></i> Excel' },
                { extend: 'colvis', className: 'btn btn-outline-info', text: '<i class="bx bx-columns me-1"></i> Column' }
            ],

            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            language: { emptyTable: "No data available" },
            columnDefs: [
                { targets: 0, width: "80px" },
                { targets: 1, width: "300px" },
                { targets: 2, width: "150px" },
                { targets: 3, width: "150px" },
                { targets: 4, width: "180px" },
                { targets: 5, width: "150px" },
                { targets: 6, width: "180px" }
            ],

        });
    },
    Load: async function (params) {

        const res = await apiCall("RA", "/FTTH/DocumentVerificationDetail/LogApproval", "POST", params);

        tblLogApproval.clear().rows.add(res.data || []).draw();
    },
    ExportExcel: async function () {
        try {
            const params = Control.BindingParams();
            const blob = await apiCallBlob("RA", "/FTTH/DocumentVerificationDetail/ExportLogExcel", "POST", params);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Log Approval Document Verification.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            Swal.fire({
                title: "Error",
                text: "Export failed: " + error.message,
                icon: "error",
                confirmButtonColor: "#696cff"
            });
        }
    }
};

var TableLogDocument = {
    Init: function () {
        tblLogDocument = $("#tbllogdocument").DataTable({
            destroy: true,
            responsive: true,
            searching: true,
            ordering: false,
            scrollX: true,
            autoWidth: true,
            data: [],

            columns: [
                {
                    data: null,
                    title: "View",
                    className: "text-center",
                    render: function (data, type, row) {
                        return `
                        <button class="btn btn-sm btn-icon btn-primary btnViewImage" 
                            data-file="${row.document}">
                            <i class="bx bx-show"></i>
                        </button>
                    `;
                    }
                },
                { data: "document", title: "Document Name", defaultContent: "-" },
                { data: "integrationStatus", title: "Integration Status", defaultContent: "-", className: "text-center" },
                {
                    data: "createdDate",
                    title: "Created Date",
                    className: "text-center",
                    render: function (data) {
                        return FormatDateTime(data);
                    }
                },
                { data: "createdBy", title: "Created By", defaultContent: "-", className: "text-center" }
            ],

            buttons: [
                { extend: 'copy', className: 'btn btn-outline-secondary', text: '<i class="bx bx-copy me-1"></i> Copy' },
                { extend: 'excel', className: 'btn btn-outline-success', text: '<i class="bx bx-spreadsheet me-1"></i> Excel' },
                { extend: 'colvis', className: 'btn btn-outline-info', text: '<i class="bx bx-columns me-1"></i> Column' }
            ],

            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",

            language: { emptyTable: "No data available" },
            columnDefs: [
                { targets: 0, width: "80px" },
                { targets: 1, width: "250px" },
                { targets: 2, width: "180px" },
                { targets: 3, width: "150px" },
                { targets: 4, width: "180px" }
            ],

        });
    },
    Load: async function (params) {

        const res = await apiCall("RA", "/FTTH/DocumentVerificationDetail/LogDocument", "POST", params);

        tblLogDocument.clear().rows.add(res.data || []).draw();
    },
    ExportExcel: async function () {
        try {
            const params = Control.BindingParams();
            const blob = await apiCallBlob("RA", "/FTTH/DocumentVerificationDetail/ExportLogExcel", "POST", params);
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Log Document Document Verification.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            Swal.fire({
                title: "Error",
                text: "Export failed: " + error.message,
                icon: "error",
                confirmButtonColor: "#696cff"
            });
        }
    }
};

var Checkbox = {
    Check: async function (actionType) {
        try {

            const selected = this.GetSelectedSoNumbers();

            const table = $("#tblSummary").DataTable();
            const totalAll = table.rows().count();

            if (selected.length === 0) {
                Swal.fire({
                    title: "Warning",
                    text: "Please select at least one data.",
                    icon: "warning",
                    confirmButtonColor: "#696cff"
                });
                return;
            }

            const invalidRows = [];

            table.rows().every(function () {

                const rowNode = this.node();
                const checkbox = $(rowNode).find(".chkRow");

                if (checkbox.prop("checked")) {

                    const rowData = this.data();

                    if (rowData.approvalStatus !== "Waiting Approval") {
                        invalidRows.push(rowData.soNumber);
                    }

                }

            });

            if (invalidRows.length > 0) {
                Swal.fire(
                    "Validation Error",
                    "Only Waiting Approval data can be processed.",
                    "warning"
                );
                return;
            }

            const isApprove = actionType === "approve";
            const btn = isApprove ? "#btnApprove" : "#btnReject";
            var s = Spinner.Create(btn);

            const title = isApprove
                ? "Are you sure want to Approve?"
                : "Are you sure want to Reject?";

            const description = isApprove
                ? `Total SO Number Approve : <b>${selected.length}</b>`
                : `Total SO Number Reject : <b>${selected.length}</b>`;

            const confirm = await Swal.fire({
                title: title,
                html: description,
                icon: "warning",
                showCancelButton: true,
                confirmButtonText: "Yes",
                cancelButtonText: "Cancel",
                confirmButtonColor: "#696cff",
                cancelButtonColor: "#8592a3",
                reverseButtons: true
            });

            if (!confirm.isConfirmed) return;
            s.start();

            const payload = {
                action: actionType,
                soNumbers: selected
            };

            await apiCall("RA", "/FTTH/DocumentVerification/ApproveReject", "POST", payload);
            await Swal.fire({
                title: "Success",
                text: `${selected.length} SO Number successfully ${isApprove ? "approved" : "rejected"}.`,
                icon: "success",
                confirmButtonText: "OK",
                confirmButtonColor: "#696cff"
            });
            s.stop();
            TableSummary.Search();

        } catch (error) {
            Swal.fire({
                title: "Error",
                text: error?.message || "Failed to process approval",
                icon: "error",
                confirmButtonColor: "#696cff"
            });
            s.stop();
        }
    },

    GetSelectedSoNumbers: function () {

        const table = $("#tblSummary").DataTable();
        const selected = [];

        table.rows().every(function () {

            const rowNode = this.node();
            const checkbox = $(rowNode).find(".chkRow");

            if (checkbox.prop("checked")) {
                selected.push(String(checkbox.data("id")));
            }

        });

        return selected;
    }
};


$(document).on("change", "input[name='fStatus']", function () {
    var val = $(this).val();
    var table = $("#tblSummaryWaiting").DataTable();

    table.rows({ search: 'applied' }).every(function () {

        const rowData = this.data();
        rowData.status = val;
        this.data(rowData);
        this.invalidate();

        const rowNode = this.node();
        $(rowNode).find(`input[value='${val}']`).prop("checked", true);

    });

});



$(document).on('change', '#checkAll', function () {

    const table = $("#tblSummary").DataTable();
    const isChecked = $(this).prop("checked");

    table.rows().every(function () {

        const rowData = this.data();
        const rowNode = this.node();

        if (rowData.approvalStatus === "Waiting Approval") {
            $(rowNode).find(".chkRow").prop("checked", isChecked);
        }

    });

});


$(document).on("input", ".txtRemarks", function () {

    const table = $("#tblSummaryWaiting").DataTable();
    const row = table.row($(this).closest("tr"));

    const rowData = row.data();
    rowData.remarks = $(this).val();

    row.data(rowData).invalidate();

});


$(document).on("change", ".chkRow", function () {

    const table = $("#tblSummary").DataTable();

    const totalAll = table.rows().count();
    const totalChecked = $(".chkRow:checked").length;

    $("#checkAll").prop("checked", totalAll === totalChecked);

});

$(document).on("change", ".rdStatus", function () {

    const table = $("#tblSummaryWaiting").DataTable();
    const row = table.row($(this).closest("tr"));

    const rowData = row.data();
    rowData.status = $(this).val();

    row.data(rowData).invalidate();

});



$(document).on("click", ".imgThumbnail", function () {
    const src = $(this).data("src");

    $("#imgPreviewModal")
        .attr("src", src)
        .off("error")
        .on("error", function () {
            $(this).attr("src", "/assets/images/NoImageAvailable.png");
        });

    $("#mdlBackdrop").modal("show");
});


function GetCheckedRows() {
    let selected = [];
    $(".chkRow:checked").each(function () {
        selected.push($(this).data("id"));
    });
    return selected;
}

function dragDropHandler() {
    let uploadArea = $("#uploadArea");
    let fileInput = $("#fileInput");

    uploadArea.on("dragover", function (e) {
        e.preventDefault();
        uploadArea.addClass("bg-light border-primary");
    });

    uploadArea.on("dragleave", function (e) {
        e.preventDefault();
        uploadArea.removeClass("bg-light border-primary");
    });

    uploadArea.on("drop", function (e) {
        e.preventDefault();
        uploadArea.removeClass("bg-light border-primary");
        let file = e.originalEvent.dataTransfer.files[0];
        uploadedFile = file;
        fileInput[0].files = e.originalEvent.dataTransfer.files;
        handleFileUpload(file);
    });

    fileInput.on("change", function () {
        let file = this.files[0];
        handleFileUpload(file);
    });
}

async function handleFileUpload(file) {
    if (!file) return;

    uploadedFile = file;

    const allowedExtensions = ["xls", "xlsx"];
    const fileExt = file.name.split('.').pop().toLowerCase();

    if (!allowedExtensions.includes(fileExt)) {
        return Swal.fire({
            title: "Invalid File",
            text: "Only XLS/XLSX allowed!",
            icon: "error",
            confirmButtonColor: "#696cff"
        });
    }

    if (file.size > 2 * 1024 * 1024) {
        return Swal.fire({
            title: "Too Large",
            text: "Max 2 MB allowed!",
            icon: "error",
            confirmButtonColor: "#696cff"
        });
    }

    // UI Setup
    $("#TemplateExcel").hide();
    $("#AfterUploadView").show();
    $("#fileName").text(file.name);
    $("#fileSize").text((file.size / 1024 / 1024).toFixed(2) + " MB");

    let formData = new FormData();
    formData.append("fileExcel", file);

}

function FormatDate(dateStr) {
    if (!dateStr) return "-";
    const d = new Date(dateStr);
    if (isNaN(d)) return "-";

    const day = String(d.getDate()).padStart(2, '0');

    const monthNames = [
        "Jan", "Feb", "Mar", "Apr", "May", "Jun",
        "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
    ];

    const month = monthNames[d.getMonth()];
    const year = d.getFullYear();

    return `${day}-${month}-${year}`;
}

function FormatDateTime(dateStr) {
    if (!dateStr) return "-";

    const d = new Date(dateStr);
    if (isNaN(d)) return "-";

    const day = String(d.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
}



async function apiCallForm(apiType, endpoint, formData) {
    if (typeof API_URLS === "undefined") throw new Error("API_URLS undefined");

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) throw new Error("Invalid API type: " + apiType);

    const fullUrl = baseUrl + endpoint;

    try {
        const response = await fetch(fullUrl, {
            method: "POST",
            body: formData,
            credentials: "include"
        });

        return await response.json();
    }
    catch (err) {
        console.error("Upload API failed:", err);
        throw err;
    }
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

function toggleSearchLoading(isLoading) {
    if (isLoading) {
        $("#loadingOverlay").show();
    } else {
        $("#loadingOverlay").hide();
    }
}



$(document).on("click", ".btnViewImage", function () {
    $("#imgPreviewModal")
        .attr("src", "/assets/images/NoImageAvailable.png")
        .off("error")
        .on("error", function () {
            $(this).attr("src", "/assets/images/NoImageAvailable.png");
        });

    $("#mdlBackdrop").modal("show");
});

function convertToISO(dateStr) {

    if (!dateStr) return null;

    const months = {
        Jan: "01", Feb: "02", Mar: "03", Apr: "04",
        May: "05", Jun: "06", Jul: "07", Aug: "08",
        Sep: "09", Oct: "10", Nov: "11", Dec: "12"
    };

    const parts = dateStr.split("-");
    if (parts.length !== 3) return null;

    const day = parts[0];
    const month = months[parts[1]];
    const year = parts[2];

    if (!month) return null;

    return `${year}-${month}-${day}`;
}

function PopUpInvalidSONumber() {
    Swal.fire({
        icon: "warning",
        title: "File Upload Failed",
        html: "Only the SONumber column is allowed.<br>Please remove any additional rows or columns.",
        showCancelButton: true,
        confirmButtonText: "Retry",
        cancelButtonText: "Cancel",
        customClass: {
            confirmButton: 'swal-btn-primary',
            cancelButton: 'swal-btn-light'
        },
        reverseButtons: true
    });
}