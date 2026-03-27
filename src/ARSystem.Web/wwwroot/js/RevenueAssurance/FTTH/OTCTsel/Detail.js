$(function () {
    Detail.Init();
});

function getQueryParam(name) {
    return new URLSearchParams(window.location.search).get(name);
}

function formatCurrency(val) {
    if (val === null || val === undefined || val === "") return "0.00";
    return Number(val).toLocaleString("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

function isFormValid() {
    let isValid = true;

    const remarks = $("#Remarks").val()?.trim() || "";
    const length = remarks.length;
    const max = 255;

    const fileInput = $("#fileInput")[0];
    const hasFile = fileInput && fileInput.files && fileInput.files.length > 0;

    $(".textarea-wrapper").removeClass("invalid");
    $("#RemarksError").addClass("d-none").text("");
    $("#InputRekonsiliasi").removeClass("border border-danger rounded");

    if (!remarks) {
        $(".textarea-wrapper").addClass("invalid");
        $("#RemarksError").removeClass("d-none").text("Remarks is required");
        isValid = false;
    } else if (length > max) {
        $(".textarea-wrapper").addClass("invalid");
        $("#RemarksError")
            .removeClass("d-none")
            .text(`the maximum character limit is ${max}. The number of character entered is ${length}`);
        isValid = false;
    }

    if (!hasFile) {
        $("#InputRekonsiliasi").addClass("border border-danger rounded");
        isValid = false;
    }

    return isValid;
}

var Detail = {

    Init: function () {

        const mode = (getQueryParam("mode") || "view").toLowerCase();

        Detail.LoadHeader();
        Detail.LoadDetailTable(mode);

        if (mode === "view") {
            Detail.ShowWaitingMode();
        } else if (mode === "edit") {
            Detail.ShowRejectMode();
        }

        $("#btnBackDetail").on("click", function (e) {
            e.preventDefault();
            window.location.href = "/Finance/ARD/OTCTsel";
        });

        $("#btnsClearDetail").on("click", function () {
            if ($.fn.DataTable.isDataTable("#tblSummaryDetail")) {
                $("#tblSummaryDetail").DataTable().clear().draw();
            }
        });

        $("#btnsDeleteDetail").on("click", function () {
            Swal.fire({
                title: "Are you sure?",
                text: "This data will be deleted permanently.",
                icon: "warning",
                showCancelButton: true,
                confirmButtonColor: "#d33",
                confirmButtonText: "Yes, delete it",
                cancelButtonText: "Cancel"
            }).then((result) => {
                if (result.isConfirmed) {
                    Swal.fire("Deleted!", "The data has been deleted.", "success");
                    window.location.href = "/Finance/ARD/OTCTsel";
                }
            });
        });

        $("#btnsSubmitDetail").on("click", function (e) {

            e.preventDefault();

            if (!isFormValid()) return;

            Swal.fire({
                title: "Submit Data?",
                text: "Please make sure all data is correct.",
                icon: "question",
                showCancelButton: true,
                confirmButtonText: "Submit",
                cancelButtonText: "Cancel"
            }).then((result) => {
                if (result.isConfirmed) {
                    Swal.fire("Submitted!", "Your data has been submitted successfully.", "success");
                    window.location.href = "/Finance/ARD/OTCTsel";
                }
            });

        });

    },

    ShowWaitingMode: function () {
        $("#DetailView").show();
        $("#DetailReject").hide();
        $("#DetailUploadFile").hide();
        $("#summaryDetail hr").hide();
        $("#Remarks").closest("form").hide();

        $("#btnsSubmitDetail").hide();
        $("#btnsDeleteDetail").hide();
        $("#btnsClearDetail").hide();
    },

    ShowRejectMode: function () {
        $("#DetailView").hide();
        $("#DetailReject").show();
        $("#DetailUploadFile").show();
        $("#summaryDetail hr").show();
        $("#Remarks").closest("form").show();

        $("#btnsSubmitDetail").show();
        $("#btnsDeleteDetail").show();
        $("#btnsClearDetail").show();
    },

    LoadHeader: function () {

        const dummyHeader = {
            requestNumber: getQueryParam("requestNumber") || "REQ-001",
            remarks: "Initial submit",
            submittedDate: "2026-01-15",
            submittedBy: "Admin",
            rejectType: "Validation",
            rejectCategory: "SONumber",
            rejectRemarks: "Mismatch SONumber"
        };

        $("#RequestNumberDetail").text(dummyHeader.requestNumber);
        $("#RemarksDetail").text(dummyHeader.remarks);
        $("#SubmittedDateDetail").text(moment(dummyHeader.submittedDate).format("DD-MMM-YYYY"));
        $("#SubmittedByDetail").text(dummyHeader.submittedBy);
        $("#RejectType").text(dummyHeader.rejectType);
        $("#RejectCategoryValue").text(dummyHeader.rejectCategory);
        $("#RejectRemarks").text(dummyHeader.rejectRemarks);
    },

    LoadDetailTable: function (mode) {

        $.fn.dataTable.ext.errMode = 'none';

        const dummyDetail = [
            {
                soNumber: "SO-001",
                companyInvoice: "TELKOMSEL",
                siteIdCustomer: "SITE-001",
                siteNameCustomer: "SITE NAME 1",
                siro: "0",
                term: 1,
                documentNumber: "DOC-001",
                startInvoiceDate: "2026-01-01",
                endInvoiceDate: "2026-01-31",
                startLeaseDate: "2026-01-01",
                endLeaseDate: "2026-01-31",
                baseLeasePrice: 1000000,
                salesFee: 50000,
                marketingFee: 25000,
                managementFee: 10000,
                deductionAmount: 0,
                penaltyAmount: 0,
                totalAmount: 1065000
            }
        ];

        $("#tblSummaryDetail").DataTable({

            destroy: true,
            data: dummyDetail,

            searching: true,
            ordering: true,
            paging: true,
            scrollX: true,
            autoWidth: true,

            columnDefs: [
                {
                    targets: 0,
                    visible: mode !== "view"
                },
                {
                    targets: "_all",
                    className: "text-center"
                }
            ],

            columns: [
                {
                    data: null,
                    render: function () {
                        return `
                        <div class="d-flex justify-content-center gap-1">
                            <button class="btn btn-sm btn-danger btnRowDelete" style="padding:2px 6px; font-size:12px; border-radius:4px;" title="Delete">
                                <i class="bx bx-trash"></i>
                            </button>
                            <button class="btn btn-sm btn-primary btnRowEdit" style="padding:2px 6px; font-size:12px; border-radius:4px;" title="Edit">
                                <i class="bx bx-edit"></i>
                            </button>
                        </div>
                        `;
                    }
                },
                { data: "soNumber" },
                { data: "companyInvoice" },
                { data: "siteIdCustomer" },
                { data: "siteNameCustomer" },
                { data: "siro" },
                { data: "term" },
                { data: "documentNumber" },

                { data: "startInvoiceDate", render: d => moment(d).format("DD-MMM-YYYY") },
                { data: "endInvoiceDate", render: d => moment(d).format("DD-MMM-YYYY") },
                { data: "startLeaseDate", render: d => moment(d).format("DD-MMM-YYYY") },
                { data: "endLeaseDate", render: d => moment(d).format("DD-MMM-YYYY") },

                { data: "baseLeasePrice", render: d => formatCurrency(d) },
                { data: "salesFee", render: d => formatCurrency(d) },
                { data: "marketingFee", render: d => formatCurrency(d) },
                { data: "managementFee", render: d => formatCurrency(d) },
                { data: "deductionAmount", render: d => formatCurrency(d) },
                { data: "penaltyAmount", render: d => formatCurrency(d) },
                { data: "totalAmount", render: d => formatCurrency(d) }
            ],

            dom:
                "<'row'<'col-md-6 d-flex justify-content-start'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",

            buttons: [
                { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
                { extend: "excel", className: "btn btn-success", text: '<i class="bx bx-spreadsheet"></i> Excel' },
                { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
            ]

        });

    }


};
