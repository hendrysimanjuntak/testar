$(function () {
    Control.Init();
    TableSummary.Init();
    TableLog.Init();
    OnChange.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Search();
        ButtonOnClick.Reset();
    },
    Search: function () {
        $("#btnSearch").off("click").on("click", function () {
            if (!validateFilterForm()) return;
            TableSummary.Search();
        })
    },
    Reset: function () {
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
    }
}

var OnChange = {
    Init: function () {
        OnChange.SubmitDate();
    },
    SubmitDate: function () {
        $('#fStartSubmitDate, #fEndSubmitDate').on('change', function () {
            if ($('#fStartSubmitDate').val() && $('#fEndSubmitDate').val()) {
                $("#submitDateError").remove();
                $('#fStartSubmitDate, #fEndSubmitDate').removeClass("is-invalid");
            }
            validateDateRange($('#fStartSubmitDate'), $('#fEndSubmitDate'));
        });
    }
}

var Control = {
    Init: function () {

        Control.BindingStatus();

        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $("#fStartInvoicePeriod").on("changeDate", function (e) {
            if (!e.date) return;
            const minEndDate = new Date(e.date);
            minEndDate.setDate(minEndDate.getDate() + 1);
            $("#fEndInvoicePeriod").datepicker("clearDates").datepicker("setStartDate", minEndDate);
        });

        $("select").select2({ width: "100%" });

        $(document).on("click", "#btnAddRecon", function (e) {
            e.preventDefault();
            window.location.href = "/RevenueAssurance/FTTH/ReconcileTelkom/CreateRecon";
        });

        $(document).on("keyup change", ".required-field", function () {
            if ($(this).val()?.trim()) {
                $(this).removeClass("is-invalid");
            }
        });

        $(document).on("change", "#fStatus", function () {
            $(this).removeClass("is-invalid");
            $(this).data("select2")?.$selection.removeClass("is-invalid");
        });

        $(document).on("click", ".btnLog", function () {
            const id = $(this).data("id");
            if (!id) return;
            TableLog.Load(id);
        });

        $(document).on("click", ".btnDelete", function () {
            const dtRow = TableSummary.table.row($(this).closest("tr"));
            const rowData = dtRow.data();
            if (!rowData) return;

            const documentNumber = rowData.documentNumber;

            Swal.fire({
                title: "Are you sure want to delete<br>this Document Number?",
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
            }).then(async result => {
                if (!result.isConfirmed) return;

                try {
                    await apiCall(
                        "RA",
                        "/FTTH/ReconcileTelkom/DeleteRecon",
                        "POST",
                        {
                            ID: rowData.id,
                        }
                    );

                    Swal.fire({
                        icon: "success",
                        title: "Delete Successfully",
                        text: `Document Number ( ${documentNumber} ) successfully deleted`,
                        confirmButtonText: "OK",
                        customClass: {
                            confirmButton: "btn btn-success"
                        },
                        buttonsStyling: false
                    });

                    dtRow.remove().draw(false);

                } catch (err) {
                    Swal.fire("Error", err.message || "Delete failed", "error");
                }
            });
        });
    },
    BindingStatus: function () {
        apiCall("TBIGSYSDB01_TBGARSystem", "/mstRAFTTHStatus")
            .then(res => {
                const ddl = $("#fStatus");
                ddl.empty().append('<option value=""></option>');
                res.data.filter(x => [1, 2, 3].includes(x.mstRAFTTHStatusId)).forEach(x => {
                    ddl.append(`<option value="${x.descriptionStatus}">${x.descriptionStatus}</option>`);
                });
                ddl.val("").trigger("change");
                $("#fStatus").select2({ width: "100%", placeholder: "Select Status", allowClear: false });
            });
    },
    BindingParams: function () {
        return {
            SubmissionType: $("input[name='SubmissionType']:checked").val() || "OTC",
            DocumentNumber: $("#fDocumentNumber").val() || null,
            Status: $("#fStatus").val(),
            SubmittedDateFrom: toIsoDate($("#fStartSubmitDate").val()),
            SubmittedDateTo: toIsoDate($("#fEndSubmitDate").val()),
            InvoiceStartDate: toIsoDate($("#fStartInvoicePeriod").val()),
            InvoiceEndDate: toIsoDate($("#fEndInvoicePeriod").val())
        };
    }
};

var TableSummary = {
    table: null,
    Init: function () {
        this.table = $("#tblSummary").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            paging: true,
            processing: true,
            scrollX: true,
            autoWidth: true,
            data: [],
            fixedColumns: {
                leftColumns: 3
            },
            columns: [
                {
                    data: null,
                    className: "text-center",
                    render: function (data, type, row) {
                        const encrypted = btoa(encodeURIComponent(JSON.stringify(row)));
                        const status = row.status;

                        const isRejected = status === "Rejected by ARD";
                        const pageType = isRejected ? "Rejected" : "Created";
                        const icon = isRejected ? "bx-edit" : "bx-show";

                        let html = `
                            <div class="d-flex justify-content-center gap-2">
                                <a href="/RevenueAssurance/FTTH/ReconcileTelkom/Detail?type=${pageType}&param=${encrypted}"
                                   class="btn btn-sm btn-primary"
                                   style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                   title="Detail">
                                    <i class="bx ${icon}"></i>
                                </a>

                                <button class="btn btn-sm btn-primary btnLog"
                                        style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                        data-id="${row.id}"
                                        title="Log History">
                                    <i class="bx bx-history"></i>
                                </button>
                        `;

                        if (isRejected) {
                            html += `
                                <button class="btn btn-sm btn-danger btnDelete"
                                        style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                        data-id="${row.documentNumber}"
                                        title="Delete">
                                    <i class="bx bx-trash"></i>
                                </button>
                            `;
                        }

                        html += `</div>`;
                        return html;
                    }
                },
                { data: "status", className: "text-center", defaultContent: "-" },
                { data: "documentNumber", className: "text-center", defaultContent: "-" },
                { data: "submissionType", className: "text-center", defaultContent: "-" },
                { data: "startInvoiceDate", render: d => d ? moment(d).format("DD-MMM-YYYY") : "-" },
                { data: "endInvoiceDate", render: d => d ? moment(d).format("DD-MMM-YYYY") : "-" },
                { data: "startLeaseDate", render: d => d ? moment(d).format("DD-MMM-YYYY") : "-" },
                { data: "endLeaseDate", render: d => d ? moment(d).format("DD-MMM-YYYY") : "-" },
                {
                    data: "totalAmount",
                    className: "text-end",
                    render: d => d ? d.toLocaleString("id-ID", { minimumFractionDigits: 2 }) : "0.00"
                },
                { data: "submittedDate", render: d => d ? moment(d).format("DD-MMM-YYYY") : "-" },
                { data: "returnCategory", className: "text-center", defaultContent: "-" }
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-sm btn-outline-secondary',
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    exportOptions: { columns: ':not(:nth-child(1))' }
                },
                {
                    extend: 'excel',
                    className: 'btn btn-sm btn-outline-success',
                    text: '<i class="bx bx-spreadsheet me-1"></i> Excel',
                    exportOptions: { columns: ':not(:nth-child(1))' }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-sm btn-outline-info',
                    text: '<i class="bx bx-columns me-1"></i> Column'
                }
            ],
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
            }
        });
    },
    Search: function () {
        toggleSearchLoading(true);

        apiCall("RA", "/FTTH/ReconcileTelkom/Summary", "POST", Control.BindingParams())
            .then(res => {
                const data = Array.isArray(res) ? res : (res?.data ?? []);

                if (!data.length) {
                    this.table.settings()[0].oLanguage.sEmptyTable = "Data not exist";
                } else {
                    this.table.settings()[0].oLanguage.sEmptyTable = "No data available. Please fill in the criteria and click the search button to begin.";
                }
                this.table.clear().rows.add(data).draw();
                $("#summary").show();
            })
            .catch(() => Swal.fire("Error", "Failed to load data", "error"))
            .finally(() => toggleSearchLoading(false));
    }
};

var TableLog = {
    table: null,
    Init: function () {
        this.table = $("#tblLogSummary").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            paging: true,
            processing: false,
            autoWidth: false,
            data: [],
            columns: [
                { data: "activity", className: "text-center", defaultContent: "-" },
                { data: "remarks", className: "text-center", defaultContent: "-" },
                {
                    data: "activityDate",
                    className: "text-center",
                    render: d => d ? moment(d).format("DD-MMM-YYYY HH:mm") : "-"
                },
                { data: "activityOwner", className: "text-center", defaultContent: "-" }
            ],
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-sm btn-outline-secondary',
                    text: '<i class="bx bx-copy me-1"></i> Copy'
                },
                {
                    extend: 'excel',
                    className: 'btn btn-sm btn-outline-success',
                    text: '<i class="bx bx-spreadsheet me-1"></i> Excel'
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-sm btn-outline-info',
                    text: '<i class="bx bx-columns me-1"></i> Column'
                }
            ],
            language: {
                emptyTable: "No log data available"
            }
        });
    },
    Load: function (id) {
        if (!this.table) this.Init();
        this.table.clear().draw();

        $("#mdlLogData").modal("show");

        apiCall("RA", "/FTTH/ReconcileTelkom/GetLog", "POST", { id: id })
            .then(res => {
                const data = Array.isArray(res) ? res : res.data;
                this.table.clear().rows.add(data).draw();
            })
            .catch(() => {
                Swal.fire("Error", "Failed to load log data", "error");
            });
    }
};

function toggleSearchLoading(isLoading) {
    $("#btnSearch").prop("disabled", isLoading);
}

function toIsoDate(val) {
    if (!val) return null;
    const m = moment(val, "DD-MMM-YYYY", true);
    return m.isValid() ? m.format("YYYY-MM-DD") : null;
}

function validateFilterForm() {
    $(".required-field").removeClass("is-invalid");

    const $start = $("#fStartSubmitDate");
    const $end = $("#fEndSubmitDate");

    $start.removeClass("is-invalid");
    $end.removeClass("is-invalid");
    $("#submitDateError").remove();

    if (!$start.val() || !$end.val()) {
        $start
            .closest('.col-md-8')
            .append('<span id="submitDateError" class="text-danger">Please input submit date range!</span>');
    }

    const fields = [
        { input: '#fStatus', error: '#statusError' }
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