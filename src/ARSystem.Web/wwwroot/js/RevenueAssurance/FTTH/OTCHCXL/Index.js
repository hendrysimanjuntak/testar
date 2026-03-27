var spinnerSearch = Spinner.Create("#btnSearch");

$(function () {
    Control.Init();
    TableSummary.Init();
    OnChange.Init();
});

var OnChange = {
    Init: function () {
        OnChange.InvoicePeriod();
    },
    InvoicePeriod: function () {
        $('#fInvoiceStartDate, #fInvoiceEndDate').on('change', function () {
            if ($('#fInvoiceStartDate').val() && $('#fInvoiceEndDate').val()) {
                $("#InvoicePeriodError").remove();
                $('#fInvoiceStartDate, #fInvoiceEndDate').removeClass("is-invalid");
            }
            validateDateRange($('#fInvoiceStartDate'), $('#fInvoiceEndDate'));
        });
    }
}

var Control = {
    Init: function () {
        Control.BindingStatus();
        Control.BindingCategory();

        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $("#btnSearch").off("click").on("click", function () {
            if (!validateFilterForm()) return;
            spinnerSearch.start();
            TableSummary.Search();
        });

        $("#btnReset").off("click").on("click", function (e) {
            e.preventDefault();
            $("[id^='f']").each(function () {
                if ($(this).is('select')) {
                    $(this).val('').trigger('change');
                } else if ($(this).is(':checkbox') || $(this).is(':radio')) {
                    $(this).prop("checked", false);
                } else if ($(this).is('input')) {
                    $(this).val("");
                }
            });
            $("[id$='Error']").addClass('d-none');

            $("#tblSummary").DataTable().clear().draw();
        });


        $("#btnAddPO").on("click", function () {
            window.location.href = "/RevenueAssurance/FTTH/OTCHCXL/AddPO";
        });

        $(document).on("change", "#checkAll", function () {
            const isChecked = $(this).is(":checked");
            $(".chkRow").prop("checked", isChecked).trigger("change");
        });

        $(document).on("change", ".chkRow", function () {
            const total = $(".chkRow").length;
            const checked = $(".chkRow:checked").length;
            $("#checkAll").prop("checked", total === checked && total > 0);
        });

        $("select").select2({ width: "100%" });

        $(document).on("keyup change", ".required-field", function () {
            const val = $(this).val();
            if (val && val.toString().trim() !== "") {
                $(this).removeClass("is-invalid");
            }
        });

        $(document).on("click", ".btnDelete", async function () {
            const id = $(this).data("id");
            const poNumber = $(this).data("po");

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
                    ID: id
                };

                await apiCall("RA", "/FTTH/OTCHCXL/DeletePO", "POST", payload);

                Swal.fire({
                    icon: "success",
                    title: "Delete Successfully",
                    html: poNumber + " successfully deleted",
                    confirmButtonText: "OK"
                }).then(() => {
                    TableSummary.Search();
                });

            } catch (err) {
                Swal.fire("Error", "Failed to delete PO.", "error");
            }
        });
    },

    BindingStatus: function () {
        apiCall("TBIGSYSDB01_TBGARSystem", "/mstRAFTTHStatus")
            .then(res => {
                const ddl = $("#fStatus");
                ddl.empty().append('<option value=""></option>').append('<option value="ALL">All</option>');
                res.data.forEach(x => {
                    ddl.append(`<option value="${x.descriptionStatus}">${x.descriptionStatus}</option>`);
                });
                $("#fStatus").select2({ width: "100%", allowClear: true, placeholder: "Select Status" });
            });
    },

    BindingCategory: function () {
        apiCall("TBIGSYSDB01_TBGARSystem", "/mstRAFTTHBAPSReturnCategory")
            .then(res => {
                const ddl = $("#fCategory");
                ddl.empty().append('<option value="">Select Category</option>').append('<option value="ALL">All</option>');
                res.data.forEach(x => {
                    ddl.append(`<option value="${x.description}">${x.description}</option>`);
                });
                $("#fCategory").select2({ width: "100%", allowClear: true, placeholder: "Select Category" });
                ddl.val("").trigger("change");
            });
    },

    BindingParams: function () {
        return {
            PONumber: $("#fPONumber").val() || null,
            POStatus: $("#fStatus").val() || null,
            Category: $("#fCategory").val() || null,
            InvoiceStartDate: toIsoDate($("#fInvoiceStartDate").val()),
            InvoiceEndDate: toIsoDate($("#fInvoiceEndDate").val()),

            PODate: toIsoDate($("#fSubmitPODate").val())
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
            autoWidth: false,
            data: [],
            fixedColumns: {
                leftColumns: 4
            },
            columns: [
                {
                    data: null,
                    title: `<input type="checkbox" id="checkAll">`,
                    className: "text-center",
                    defaultContent: "-"
                },
                {
                    data: null,
                    title: "Action",
                    className: "text-center",
                    render: function (data, type, row) {
                        const encrypted = btoa(encodeURIComponent(JSON.stringify(row)));
                        const status = row.statusDescription;

                        const canEditDelete =
                            status === "PO Created" ||
                            status === "Rejected By ARD";

                        if (!canEditDelete) {
                            return "";
                        }
                        else {
                            return `
                                    <a href="/RevenueAssurance/FTTH/OTCHCXL/DetailPO?param=${encrypted}" class="btn btn-sm btn-primary me-1"><i class="bx bx-edit"></i></a>
                                    <button class="btn btn-sm btn-danger btnDelete" data-id="${row.id}" data-po="${row.poNumber}"><i class="bx bx-trash"></i></button>
                                `;
                        }
                    }
                },
                { data: "Status", title: "PO Status", defaultContent: "-" },
                { data: "PONumber", title: "PO Number", defaultContent: "-" },
                { data: "TotalHomepass", title: "Total Homepass", className: "text-center" },
                { data: "TotalConnected", title: "Total Connected", className: "text-center" },
                { data: "TotalDismantle", title: "Total Dismantle", className: "text-center" },
                {
                    data: "StartInvoiceDate",
                    title: "Start Invoice Date",
                    render: function (d) {
                        return d ? moment(d).format("DD-MMM-YYYY") : "-";
                    }
                },
                {
                    data: "EndInvoiceDate",
                    title: "End Invoice Date",
                    render: function (d) {
                        return d ? moment(d).format("DD-MMM-YYYY") : "-";
                    }
                },
                {
                    data: "TotalAmount",
                    title: "Total Amount",
                    className: "text-center",
                    render: function (d) {
                        return d
                            ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 })
                            : "-";
                    }
                },
                {
                    data: "ConnectedPrice",
                    title: "Connected Price",
                    className: "text-center",
                    render: function (d) {
                        return d
                            ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 })
                            : "-";
                    }
                },
                {
                    data: "DismantlePrice",
                    title: "Dismantle Price",
                    className: "text-center",
                    render: function (d) {
                        return d
                            ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 })
                            : "-";
                    }
                },
                {
                    data: "SubmitPODate",
                    title: "Submit PO Date",
                    render: function (d) {
                        return d
                            ? moment(d).format("DD-MMM-YYYY")
                            : "-";
                    }
                },
                { data: "Category", title: "Category", defaultContent: "-" },
                { data: "Remarks", title: "Remarks", defaultContent: "-" }
            ],
            buttons: [
                { extend: 'copy', className: 'btn btn-secondary', text: '<i class="bx bx-copy"></i> Copy', exportOptions: { columns: ':not(:nth-child(1)):not(:nth-child(2))' } },
                { extend: 'excel', className: 'btn btn-success', text: '<i class="bx bx-spreadsheet"></i> Excel', exportOptions: { columns: ':not(:nth-child(1)):not(:nth-child(2))' } },
                { extend: 'colvis', className: 'btn btn-info', text: '<i class="bx bx-columns"></i> Column' }
            ],
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin"
            },
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
        });
    },

    Search: function () {
        const params = Control.BindingParams();
        apiCall(
            "RA",
            "/FTTH/OTCHCXL/Summary",
            "POST",
            params
        )
            .then(function (res) {
                if ($.fn.DataTable.isDataTable("#tblSummary")) {
                    $("#tblSummary").DataTable().clear().destroy();
                }

                const dataSource = Array.isArray(res) ? res : res.data;

                $("#tblSummary").DataTable({
                    data: dataSource,
                    fixedColumns: {
                        leftColumns: 4
                    },
                    columns: [
                        {
                            data: null,
                            title: `<input type="checkbox" id="checkAll">`,
                            className: "text-center",
                            orderable: false,
                            render: () => `<input type="checkbox" class="chkRow">`
                        },
                        {
                            data: null,
                            title: "Action",
                            className: "text-center",
                            render: function (data, type, row) {
                                const encrypted = btoa(encodeURIComponent(JSON.stringify(row)));
                                const status = row.statusDescription;

                                const canEditDelete =
                                    status === "PO Created" ||
                                    status === "Rejected By ARD";

                                if (!canEditDelete) {
                                    return "";
                                }
                                else {
                                    return `
                                        <a href="/RevenueAssurance/FTTH/OTCHCXL/DetailPO?param=${encrypted}" class="btn btn-sm btn-primary me-1"><i class="fa fa-edit"></i></a>
                                        <button class="btn btn-sm btn-danger btnDelete" data-id="${row.id}" data-po="${row.poNumber}"><i class="fa fa-trash"></i></button>`;
                                }
                            }

                        },
                        { data: "statusDescription", title: "PO Status", defaultContent: "-" },
                        { data: "poNumber", title: "PO Number", defaultContent: "-" },
                        { data: "totalHomepass", title: "Total Homepass", className: "text-center" },
                        { data: "totalConnected", title: "Total Connected", className: "text-center" },
                        { data: "totalDismantled", title: "Total Dismantle", className: "text-center" },
                        {
                            data: "startInvoiceDate",
                            title: "Start Invoice Date",
                            render: d => d ? moment(d).format("DD-MMM-YYYY") : "-"
                        },
                        {
                            data: "endInvoiceDate",
                            title: "End Invoice Date",
                            render: d => d ? moment(d).format("DD-MMM-YYYY") : "-"
                        },
                        {
                            data: "totalAmount",
                            title: "Total Amount",
                            className: "text-center",
                            render: d => d ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 }) : "-"
                        },
                        {
                            data: "totalConnectedPrice",
                            title: "Connected Price",
                            className: "text-center",
                            render: d => d ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 }) : "-"
                        },
                        {
                            data: "totalDismantledPrice",
                            title: "Dismantle Price",
                            className: "text-center",
                            render: d => d ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 }) : "-"
                        },
                        {
                            data: "createdDate",
                            title: "Submit PO Date",
                            render: d => d ? moment(d).format("DD-MMM-YYYY") : "-"
                        },
                        { data: "returnCategory", title: "Category", defaultContent: "-" },
                        { data: "returnRemark", title: "Remarks", defaultContent: "-" }
                    ],

                    initComplete: function () {
                        setTimeout(function () {
                            $('#tblSummary').DataTable().columns.adjust().draw();
                        }, 200);
                    },

                    drawCallback: function () {
                        $('#tblSummary').DataTable().columns.adjust();
                        $("#checkAll").prop("checked", false);
                    },

                    paging: true,
                    processing: true,
                    scrollX: true,
                    destroy: true,
                    lengthMenu: [[10, 50, 100], ['10', '50', '100']],
                    language: { emptyTable: "Data not exist" },
                    dom:
                        "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                        "r<'table-responsive-custom't>" +
                        "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",

                    buttons: [
                        { extend: 'copy', className: 'ar-dt-button-copy', text: '<i class="fa-regular fa-clone"></i> Copy', exportOptions: { columns: ':not(:nth-child(1)):not(:nth-child(2))' } },
                        { extend: 'excel', className: 'ar-dt-button-excel', text: '<i class="fa-regular fa-file-excel"></i> Excel', exportOptions: { columns: ':not(:nth-child(1)):not(:nth-child(2))' } },
                        { extend: 'colvis', className: 'ar-dt-button-columns', text: '<i class="fa fa-columns"></i> Column' }
                    ]
                });

                $("#summary").show();
                $(".alert").hide();
            })
            .catch(function (err) {
                console.error("Error loading OTCHCXL summary:", err);
                alert("Error loading summary table");
            })
            .finally(() => {
                spinnerSearch.stop();
            })
    }
};

function normalizeDate(val) {
    if (!val || val.trim() === "") return null;
    return val;
}



function toIsoDate(datepickerVal) {
    if (!datepickerVal || datepickerVal.trim() === "") return null;

    const m = moment(datepickerVal, "DD-MMM-YYYY", true);
    if (!m.isValid()) return null;

    return m.format("YYYY-MM-DD");
}

function validateFilterForm() {
    //$(".required-field").removeClass("is-invalid");

    //const $start = $("#fInvoiceStartDate");
    //const $end = $("#fInvoiceEndDate");

    //$start.removeClass("is-invalid");
    //$end.removeClass("is-invalid");
    //$("#InvoicePeriodError").remove();

    //if (!$start.val() || !$end.val()) {
    //    $start
    //        .closest('.col-md-8')
    //        .append('<span id="InvoicePeriodError" class="text-danger">Please input Invoice Period range!</span>');
    //}

    const fields = [
        //{ input: '#fPONumber', error: '#poNumberError' },
        { input: '#fStatus', error: '#statusError' },
        { input: '#fSubmitPODate', error: '#submitPODateError' }
    ];

    fields.forEach(({ input, error }) => {
        $(input).on('change', function () {
            const value = input.includes('f') ? $(this).val().trim() : $(this).val();
            $(error).toggleClass('d-none', !!value);
        });
    });

    fields.forEach(({ input, error }) => {
        const value = input.includes('f') ? $(input).val().trim() : $(input).val();
        $(error).toggleClass('d-none', !!value);
    });

    const isValid = fields.every(({ input, error }) => {
        const value = input.includes('f') ? $(input).val().trim() : $(input).val();
        $(error).toggleClass('d-none', !!value);
        return !!value;
    });

    if (!isValid) {
        return;
    }
    return true;
}

function validateDateRange(fromInput, toInput) {
    const fromDate = new Date($(fromInput).val());
    const toDate = new Date($(toInput).val());
    const diffTime = Math.abs(toDate - fromDate);
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));

    if (fromDate > toDate) {
        Swal.fire({
            icon: 'warning',
            title: 'Invalid range date',
            text: 'End Date must not be less than the Start Date.'
        });
        $(toInput).val("");
        return false;
    }
    if (diffDays > 30) {
        Swal.fire({
            icon: 'warning',
            title: 'Out of range',
            text: 'Invoice Period range cannot exceed 30 days'
        });
        $(toInput).val("");

        return false;
    }
    return true;
}