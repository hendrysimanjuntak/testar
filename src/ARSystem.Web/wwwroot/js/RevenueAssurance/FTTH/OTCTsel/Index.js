var tblLogOTCTsel = null;

$(function () {
    Control.Init();
    TableSummary.Init();
    TableLogOTCTsel.Init();
});

var Control = {
    Init: function () {

        Control.BindingStatus();

        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $("#InvoiceStartDate").on("changeDate", function (e) {
            if (!e.date) return;
            const minEndDate = new Date(e.date);
            minEndDate.setDate(minEndDate.getDate() + 1);
            $("#InvoiceEndDate").datepicker("clearDates").datepicker("setStartDate", minEndDate);
        });

        $("#filterStatus").select2({
            width: "100%",
            placeholder: "Select Status",
            allowClear: true
        });

        $("#btnSearch").on("click", function () {
            if (!validateFilterForm()) return;
            TableSummary.Search();
        });

        $("#btnReset").on("click", function () {
            $("#formFilter")[0].reset();
            $("#filterStatus").val(null).trigger("change");
            $("#InvoiceStartDate, #InvoiceEndDate").datepicker("clearDates");
            if ($.fn.DataTable.isDataTable("#tblSummary")) {
                $("#tblSummary").DataTable().clear().draw();
            }
        });

        $(document).on("click", ".btnLog", function () {
            const id = $(this).data("id");
            openLogModal(id);
        });

        $("#btnAddPO").on("click", function () {
            window.location.href = `/RevenueAssurance/FTTH/OTCTsel/CreateRecon`;
        });

        $(document).on("click", ".btnView", function () {
            const id = $(this).data("id");
            window.location.href = `/RevenueAssurance/FTTH/OTCTsel/Detail?requestNumber=${id}&mode=view`;
        });

        $(document).on("click", ".btnEdit", function () {
            const id = $(this).data("id");
            window.location.href = `/RevenueAssurance/FTTH/OTCTsel/Detail?requestNumber=${id}&mode=edit`;
        });

        $(document).on("keyup change", ".required-field", function () {
            if ($(this).val()?.trim()) {
                $(this).removeClass("is-invalid");
            }
        });
    },

    BindingStatus: function () {
        apiCall("TBIGSYSDB01_TBGARSystem", "/mstRAFTTHStatus")
            .then(res => {
                const ddl = $("#filterStatus");
                ddl.empty().append('<option value=""></option>');
                res.data.forEach(x => {
                    ddl.append(`<option value="${x.descriptionStatus}">${x.descriptionStatus}</option>`);
                });
                ddl.val("").trigger("change");
            });
    },

    BindingParams: function () {
        return {
            InvoiceStartDate: toIsoDate($("#InvoiceStartDate").val()),
            InvoiceEndDate: toIsoDate($("#InvoiceEndDate").val()),
            Status: $("#filterStatus").val(),
            RequestNumber: $("#RequestNumber").val()?.trim() || null
        };
    }
};

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            data: [],
            searching: true,
            ordering: false,
            paging: true,
            scrollX: true,
            autoWidth: false,
            dom:
                "<'row'<'col-md-6 d-flex justify-content-start'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
                { extend: "excel", className: "btn btn-success", text: '<i class="bx bx-spreadsheet"></i> Excel' },
                { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
            ],
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin."
            }
        });
    },

    Search: function () {
        const dummyData = [];

        if ($.fn.DataTable.isDataTable("#tblSummary")) {
            $("#tblSummary").DataTable().clear().destroy();
        }

        $("#tblSummary").DataTable({
            data: dummyData,
            searching: true,
            ordering: false,
            paging: true,
            scrollX: true,
            autoWidth: false,
            dom:
                "<'row'<'col-md-6 d-flex justify-content-start'><'col-md-6 d-flex justify-content-end'B>>" +
                "<'row'<'col-md-6'l><'col-md-6'f>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
                { extend: "excel", className: "btn btn-success", text: '<i class="bx bx-spreadsheet"></i> Excel' },
                { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
            ],
            columns: [
                {
                    data: null,
                    className: "text-center",
                    render: function (row) {
                        const status = (row.status || "").toLowerCase();
                        let action = '<div class="d-flex justify-content-center gap-2">';

                        if (status.includes("waiting")) {
                            action += `<button class="btn btn-sm btn-primary btnView" style="padding:2px 6px; font-size:12px; border-radius:4px;" data-id="${row.requestNumber}" title="Detail"><i class="bx bx-show"></i></button>`;
                        }

                        if (status.includes("reject")) {
                            action += `<button class="btn btn-sm btn-primary btnEdit" style="padding:2px 6px; font-size:12px; border-radius:4px;" data-id="${row.requestNumber}" title="Edit"><i class="bx bx-edit"></i></button>`;
                        }

                        action += `<button class="btn btn-sm btn-primary btnLog" style="padding:2px 6px; font-size:12px; border-radius:4px;" data-id="${row.requestNumber}" title="Log History"><i class="bx bx-history"></i></button>`;
                        action += '</div>';
                        return action;
                    }
                },
                { data: "status", className: "text-center" },
                { data: "requestNumber", className: "text-center" },
                { data: "companyInvoice", className: "text-center" },
                { data: "totalSONumber", className: "text-center" },
                {
                    data: "submittedDate",
                    className: "text-center",
                    render: d => moment(d).format("DD-MMM-YYYY")
                },
                { data: "submittedBy", className: "text-center" }
            ],
            destroy: true
        });

        $("#summary").show();
    }
};

async function openLogModal(headerID) {

    if (!$.fn.DataTable.isDataTable("#tblLogSummary")) {
        TableLogOTCTsel.Init();
    }

    try {

        await TableLogOTCTsel.Load({
            headerID: Number(headerID)
        });

        $("#mdlLogData").modal("show");

    } catch (err) {

        Swal.fire("Error", err.message || "Failed load log", "error");

    }
}

    $("#tblLogSummary").DataTable({
        data: dummyLogData,
        searching: true,
        ordering: true,
        paging: true,
        info: true,
        autoWidth: false,
        dom:
            "<'row'<'col-md-6 d-flex justify-content-start'><'col-md-6 d-flex justify-content-end'B>>" +
            "<'row'<'col-md-6'l><'col-md-6'f>>" +
            "r<'table-responsive-custom't>" +
            "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
        buttons: [
            { extend: "copy", className: "btn btn-secondary", text: '<i class="bx bx-copy"></i> Copy' },
            { extend: "excel", className: "btn btn-success", text: '<i class="bx bx-spreadsheet"></i> Excel' },
            { extend: "colvis", className: "btn btn-info", text: '<i class="bx bx-columns"></i> Column' }
        ],
        columns: [
            { data: "activity", className: "text-center" },
            { data: "remarks" },
            {
                data: "activityDate",
                className: "text-center",
                render: d => moment(d).format("DD-MMM-YYYY HH:mm")
            },
            { data: "activityOwner", className: "text-center" }
        ]
    });

        tblLogOTCTsel.clear().rows.add(data).draw();
    }


};




function toIsoDate(val) {
    if (!val) return null;
    const m = moment(val, "DD-MMM-YYYY", true);
    return m.isValid() ? m.format("YYYY-MM-DD") : null;
}

function validateFilterForm() {
    return true;
}
