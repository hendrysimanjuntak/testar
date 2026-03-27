const Control = {
    initialized: false,

    Init() {
        if (this.initialized) return;
        this.initialized = true;

        Binding.Customer();
        Binding.Company();
        Binding.ProductType();
        Binding.StatusCreateBAPS();
        Binding.BAPSType();
        Search.Init();

        const tabs = document.querySelectorAll('#nav-tab .nav-link');

        const updateActiveClasses = () =>
            tabs.forEach(t =>
                t.classList.toggle('bg-primary', t.classList.contains('active')) ||
                t.classList.toggle('text-white', t.classList.contains('active'))
            );

        updateActiveClasses();

        tabs.forEach(tab => {
            tab.removeEventListener('shown.bs.tab', updateActiveClasses);
            tab.addEventListener('shown.bs.tab', updateActiveClasses);
        });

        // init datepicker
        $('#dpSubmitCheckingDocument').datepicker({
            format: 'yyyy-mm-dd',
            autoclose: true,
            todayHighlight: true
        });

        const syncCalendarHighlight = ($container, date) => {
            $container.find('.datepicker-days td.active').removeClass('active');
            if (!date) return;

            const target = +new Date(date.getFullYear(), date.getMonth(), date.getDate());

            $container.find('.datepicker-days td').each(function () {
                const d = $(this).attr('data-date');
                if (d && parseInt(d, 10) === target) {
                    $(this).addClass('active');
                    return false;
                }
            });
        };

        $('#dpSubmitCheckingDocument').on('changeDate', function () {
            const picker = $(this).data('datepicker')?.picker;
            const $cal = picker ? $(picker) : $('.datepicker');

            const start = $('#startDate').datepicker('getDate');
            const end = $('#endDate').datepicker('getDate');

            if (!start || !end) return syncCalendarHighlight($cal, start || end);

            const diffDays = Math.round((end - start) / 86400000);

            if (diffDays > 7) {
                const newEnd = new Date(start);
                newEnd.setDate(start.getDate() + 7);
                $('#endDate').datepicker('setDate', newEnd);
                syncCalendarHighlight($cal, newEnd);
            } else {
                syncCalendarHighlight($cal, end);
            }
        });

        $('#btnCreateBAPS').on('click', () =>
            (window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidationBulky/CreateBAPS")
        );

        Form.BackRecord();
    }
};


const Helper = {
    FormatDate(dateString) {
        if (!dateString) return "-";

        const dt = new Date(dateString);
        if (isNaN(dt)) return "-";

        const y = dt.getFullYear();
        const m = String(dt.getMonth() + 1).padStart(2, "0");
        const d = String(dt.getDate()).padStart(2, "0");

        return `${y}-${m}-${d}`;
    },

    FormatCurrency(value) {
        if (value == null || value === "") return "-";

        const num = Number(value);
        if (isNaN(num)) return "-";

        return num.toLocaleString("id-ID", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }
};


const Binding = {
    Customer: async () => {
        try {
            const response = await API.GetddlCustomer();
            const $customerSelect = $('#ddlCustomer');

            $customerSelect
                .empty()
                .append(`<option value="">Select Customer</option>`);

            (response?.data ?? []).forEach(c =>
                $customerSelect.append(
                    `<option value="${c.operatorId}">${c.operator}</option>`
                )
            );

            $customerSelect.val("TELKOM").trigger('change');

            $customerSelect.prop('disabled', true);

            if ($customerSelect.data('select2')) $customerSelect.select2('destroy');
            $customerSelect.select2({ placeholder: "Select Customer", width: "100%" });

        } catch (error) {
            console.error('Error loading customers:', error);
            alert(error);
        }
    },

    Company: async () => {
        try {
            const companyText = $('#companyGroupSelect option:selected').text();
            const response = await API.GetddlCompany();
            const $companySelect = $('#ddlCompany');

            $companySelect
                .empty()
                .append(`<option value="">Select Company</option>`);

            (response ?? []).forEach(item =>
                $companySelect.append(
                    `<option value="${item.companyAlias}">${item.companyName}</option>`
                )
            );

            if ($companySelect.data('select2')) $companySelect.select2('destroy');
            $companySelect.select2({ placeholder: "Select Company", width: "100%" });

            if (["UMU", "PKP"].includes(companyText)) {
                $companySelect.attr("required", true);
            } else {
                $companySelect.removeAttr("required");
            }

        } catch (error) {
            console.error('Error loading companies:', error);
            alert(error);
        }
    },

    ProductType: async () => {
        try {
            const response = await API.GetddlProduct();
            const $productTypeSelect = $('#ddlProductType');

            $productTypeSelect
                .empty()
                .append(`<option value="">Select Product Type</option>`);

            (response?.data ?? []).forEach(p =>
                $productTypeSelect.append(
                    `<option value="${p.productID}">${p.product}</option>`
                )
            );

            if ($productTypeSelect.data('select2')) $productTypeSelect.select2('destroy');
            $productTypeSelect.select2({ placeholder: "Select Product Type", width: "100%" });

        } catch (error) {
            console.error('Error loading product types:', error);
            alert(error);
        }
    },

    StatusCreateBAPS: async () => {
        try {
            const response = await API.GetDdlStatusCreateBAPS();
            const $statusSelect = $('#ddlStatusCreateBAPS');

            $statusSelect
                .empty()
                .append(`<option value="">Select Status Create BAPS</option>`);

            (response?.data ?? []).forEach(s =>
                $statusSelect.append(
                    `<option value="${s.key}">${s.value}</option>`
                )
            );

            if ($statusSelect.data('select2')) $statusSelect.select2('destroy');
            $statusSelect.select2({ placeholder: "Select Status Create BAPS", width: "100%" });

        } catch (error) {
            console.error('Error loading Status Create BAPS:', error);
            alert(error);
        }
    },

    BAPSType: async () => {
        try {
            const response = await API.GetDdlBAPSType();
            const $bapsType = $('#ddlBAPSType');

            $bapsType
                .empty()
                .append(`<option value="">Select BAPSType</option>`);

            (response?.data ?? []).forEach(item =>
                $bapsType.append(
                    `<option value="${item.id}">${item.bapsType}</option>`
                )
            );

            if ($bapsType.data('select2')) $bapsType.select2('destroy');
            $bapsType.select2({ placeholder: "Select BAPSType", width: "100%" });

        } catch (error) {
            console.error('Error loading Select BAPSType:', error);
            alert(error);
        }
    }
};


var Search = {
    _lastSearchTs: 0,
    _debounceMs: 400,
    Init: function () {

        $('#formSearch').parsley({
            errorsContainer: function (field) {
                if (field.$element.hasClass('select2')) {
                    return field.$element.parent();
                }
                if (field.$element.attr('id') === 'dateRangeValidator') {
                    return $('#errorSubmitDoc');
                }
                return field.$element.parent();
            }
        });

        $('#formSearch').on('change keyup', 'input, select, textarea', function () {
            $(this).parsley().validate();
        });

        $('#startDate, #endDate').on('change keyup', function () {
            var start = $('#startDate').val();
            var end = $('#endDate').val();

            if (start !== "" && end !== "") {
                $('#dateRangeValidator')
                    .val("ok")
                    .removeAttr("data-parsley-required")
                    .trigger('input');
            } else {
                $('#dateRangeValidator')
                    .val("")
                    .attr("data-parsley-required", "true")
                    .attr("data-parsley-required-message", "Submit Checking Document is required")
                    .trigger('input');
            }
        });

        // Button Search
        $('#btSearch').off('click.searchBtn').on('click.searchBtn', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();

            if (!window._searchSpinner) {
                window._searchSpinner = Spinner.Create(this);
            }
            window._searchSpinner.start();

            try {
                var form = $('#formSearch').parsley();

                if (!form.validate()) {
                    if (window._searchSpinner) {
                        window._searchSpinner.stop();
                        window._searchSpinner = null;
                    }
                    return false;
                }

                Search.onSearchClick();
                return false;

            } catch (err) {
                console.error('Error saat load data:', err);

                Swal.fire({
                    icon: 'error',
                    title: 'Oops...',
                    text: 'Terjadi kesalahan saat memuat data!'
                });

                if (window._searchSpinner) {
                    window._searchSpinner.stop();
                    window._searchSpinner = null;
                }
            }
        });

        $('#btReset')
            .off('click.resetBtn')
            .on('click.resetBtn', function (e) {
                e.preventDefault();
                Search.onResetClick();
                $('#formSearch')[0].reset();

                $('#formSearch').parsley().reset();

                $('#formSearch').find('.parsley-errors-list').removeClass('filled').empty();

                $('#formSearch').find('select.select2').val('').trigger('change.select2');

                $('#dpSubmitCheckingDocument').parsley().reset();

                return false;
            });
    },


    onSearchClick: function () {
        Table.allowLoad = true;
        Table.LoadData();
    },

    onResetClick: function () {
        $('#formSearch')[0].reset();

        $('#ddlCustomer').val(null).trigger('change');
        $('#ddlCompany').val(null).trigger('change');
        $('#ddlProductType').val(null).trigger('change');
        $('#ddlBAPSType').val(null).trigger('change');
        $('#ddlStatusCreateBAPS').val(null).trigger('change');
        $('#startDate').val(null).trigger('change');
        $('#endDate').val(null).trigger('change');
        $('#tbSONumber').val(null).trigger('change');

        if (typeof Table !== 'undefined' && Table.dataTable) {
            Table.dataTable.ajax.reload(null, false);
        }
    }
};

var API = {
    GetDdlBAPSType: async function () {
        try {
            const orderBy = encodeURIComponent("operator asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstBAPSType?orderBy=${orderBy}`
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetddlCustomer: async function () {
        try {
            const orderBy = encodeURIComponent("operator asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstOperator?orderBy=${orderBy}`
            );

            return response;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlCompany: async function () {
        try {
            const orderBy = encodeURIComponent("companyName asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstCompany?orderBy=${orderBy}`
            );

            return response.data;

        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetddlProduct: async function () {
        try {
            const orderBy = encodeURIComponent("product asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBiGSys",
                `/mstProduct?orderBy=${orderBy}`
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDetailBySONumberGroup: async function (trxARSONumberGroupID) {
        try {
            const response = await apiCall("NewBAPS", `/BAPSValidationBulky/BAPSValidationBulkyDetail/GetDetailBySONumberGroupID?trxARSONumberGroupID=${trxARSONumberGroupID}`, "POST");
            console.log(response)
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetDdlStatusCreateBAPS: async function () {
        try {
            const response = await apiCall("NewBAPS", `/BapsValidation/BAPSValidationDropDown/GetDdlStatusCreateBAPS`, "GET");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    GetLogActivity: async function (soNumber, trxARSONumberGroupID) {
        try {
            const response = await apiCall(
                "NewBAPS",
                `/LogActivity/LogActivity?SONumber=${soNumber}&trxARSONumberGroupID=${trxARSONumberGroupID}`,
                "GET"
            );
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },
    ExportExcel: async function () {
        try {
            const params = new URLSearchParams({
                customer: $("#ddlCustomer").val() || "",
                siteIDCompany: $("#tbSiteIDCompany").val() || "",
                soNumber: $("#tbSONumber").val() || "",
                companyAlias: $("#ddlCompany").val() || "",
                productType: $("#ddlProductType").val() || "",
                bapsTypeId: $("#ddlBAPSType").val() || null,
                startDate: $("#startDate").val() || null,
                endDate: $("#endDate").val() || null,
                status: $("#ddlStatusCreateBAPS").val() || null
            });
            const url = `/RevenueAssurance/NewBAPS/BAPSValidationBulky/ExportExcelBAPSValidationBulky?${params.toString()}`;

            window.open(url, "_blank");

        } catch (error) {
            console.error("Export Excel Error:", error);
            alert(error?.message || "Gagal export Excel");
        }
    }
}

var Form = {
    EditRecord: function (row) {
        const payload = {
            soNumber: row.soNumber,
            trxARSONumberGroupID: row.trxARSONumberGroupID,
            status: row.status
        };

        const encrypted = CryptoJS.AES.encrypt(JSON.stringify(payload), "SECRET_KEY").toString();
        window.location.href = "/RevenueAssurance/NewBAPS/BAPSValidationBulky/CreateBAPS?e=" + encodeURIComponent(encrypted) + "#step-2";
    },

    BackRecord: function () {
        $("#request-detail-validation-section").hide();
        $("#request-detail-ready-section").hide();
        $("#filter-section").show();
    }
};

var Table = {
    dataTable: null,
    allowLoad: false,
    Init: function () {
        if (this.dataTable) {
            this.dataTable.clear().draw();
            return;
        }

        this.dataTable = $('#tblData').DataTable({
            autoWidth: false,
            scrollX: true,
            scrollCollapse: true,
            fixedHeader: true,
            orderCellsTop: true,
            deferRender: true,
            processing: true,
            serverSide: true,
            paging: true,
            data: [],
            searching: false,
            autoWidth: true,
            lengthMenu: [[10, 50, 100, -1], ['10', '50', '100', 'All']],
            pageLength: 10,
            responsive: false,
            deferLoading: 0,
            language: {
                emptyTable: "No data available. Please fill in the criteria and click the search button to begin.",
                processing: "Loading data..."
            },
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-outline-secondary btn-sm',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="bx bx-copy me-1"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="bx bx-file me-1"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'btn btn-outline-success btn-sm',
                    action: function () {
                        API.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-outline-primary btn-sm',
                    text: '<i class="bx bx-columns me-1"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            dom:
                "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            ajax: async (data, callback) => {
                if (!Table.allowLoad) {
                    return callback({
                        draw: data.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                }
                try {
                    if (!window._searchSpinner) {
                        window._searchSpinner = Spinner.Create(this);
                    }
                    window._searchSpinner.start();
                    let payload = {
                        draw: data.draw,
                        start: data.start,
                        length: data.length,
                        search: data.search,
                        order: data.order.map(o => ({ column: o.column, dir: o.dir })),
                        customer: $("#ddlCustomer").val() || "",
                        siteIDCompany: $("#tbSiteIDCompany").val() || "",
                        soNumber: $("#tbSONumber").val() || "",
                        companyAlias: $("#ddlCompany").val() || "",
                        productType: $("#ddlProductType").val() || "",
                        bapsTypeId: $("#ddlBAPSType").val() || null,
                        startDate: $("#startDate").val() || null,
                        endDate: $("#endDate").val() || null,
                        status: $("#ddlStatusCreateBAPS").val() || null
                    };

                    const response = await apiCall("NewBAPS", "/BAPSValidationBulky/Grid", "POST", payload);

                    callback({
                        draw: response.data.draw || data.draw,
                        recordsTotal: response.data.recordsTotal || 0,
                        recordsFiltered: response.data.recordsFiltered || 0,
                        data: response.data.data || []
                    });
                } catch (error) {
                    callback({
                        draw: data.draw,
                        recordsTotal: 0,
                        recordsFiltered: 0,
                        data: []
                    });
                } finally {
                    if (window._searchSpinner) {
                        window._searchSpinner.stop();
                        window._searchSpinner = null;
                    }
                }
            },

            columns: [
                { data: "trxARSONumberGroupID", visible: false },
                { data: "status", visible: false },
                {
                    data: null,
                    className: "text-center",
                    render: (data, type, row, meta) => meta.row + 1
                },
                {
                    data: null,
                    className: 'text-center',
                    render: function (data, type, row, meta) {
                        return `
                        <div class="d-flex gap-1">
                            <button type="button"
                                class="btn btn-primary btn-xs btn-view"
                                title="View"
                                data-id="${row.soNumber}">
                                <i class="fa fa-eye"></i>
                            </button>

                            <button type="button"
                                class="btn btn-primary btn-xs btn-history"
                                title="History"
                                data-id="${row.soNumber}">
                                <i class="fa fa-history"></i>
                            </button>

                            ${row.status == 7 ? `
                                <button type="button" 
                                    class="btn btn-primary btn-xs btn-edit"
                                    title="Edit"
                                    data-id="${row.soNumber}">
                                    <i class="fa fa-edit"></i>
                                </button>
                            ` : ``}
                        </div>
                    `;
                    }
                },
                { data: "soNumber" },
                { data: "customer" },
                { data: "siteID" },
                { data: "siteName" },
                { data: "siteIDCustomer" },
                { data: "siteNameCustomer" },
                { data: "companyAlias" },
                { data: "companyName" },
                { data: "siro" },
                { data: "bapsType" },
                { data: "stipNumber" },
                { data: "stipCategory" },
                { data: "product" },
                { data: "mlaDate" },
                { data: "mlaNumber" },
                {
                    data: "baukDate",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { data: "poNumber" },
                {
                    data: "poDate",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "checkingDocumentDate",
                    render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { data: "statusCreateBAPS" },
            ]
        });

        $(document).off("click", ".btn-edit").on("click", ".btn-edit", function () {
            const id = $(this).data("id");
            const table = $("#tblData").DataTable();
            const rowData = table.row($(this).closest("tr")).data();
            if (rowData) {
                Form.EditRecord(rowData);
            }
        });

        $(document).off("click", ".btn-history").on("click", ".btn-history", async function () {
            const table = $("#tblData").DataTable();
            const rowData = table.row($(this).closest("tr")).data();
            var response = await API.GetLogActivity(rowData.soNumber, rowData.trxARSONumberGroupID);

            let html = `
                <div class="card m-0">
                    <header class="card-header bg-primary text-white">
                        <div class="caption">
                            <i class="fa fa-filter"></i>
                            <span class="caption-subject">Log History</span>
                        </div>
                    </header>

                    <div class="card-body pt-2">
                        <div class="d-flex align-items-center mb-3">
                            <select class="form-select form-select-sm w-auto me-2">
                                <option selected>10</option>
                                <option>25</option>
                                <option>50</option>
                            </select>
                            <span class="text-muted small">Rows per page</span>
                        </div>

                        <!-- Tambahkan wrapper scroll di sini -->
                        <div class="table-responsive" style="overflow-x:auto; max-height:60vh;">
                            <table class="table table-bordered align-middle mb-0 text-nowrap">
                                <thead class="table-light">
                                    <tr class="text-center">
                                        <th>Activity</th>
                                        <th>Date</th>
                                        <th>Updated By</th>
                                        <th>Remark</th>
                                    </tr>
                                </thead>
                                <tbody>
            `;

            response.data.forEach(item => {
                html += `
                    <tr>
                        <td>${item.activity}</td>
                        <td>${Common.Format.ConvertJSONDate(item.createdDate)}</td >
                        <td>${item.createdBy}</td>
                        <td>${item.remark}</td>
                    </tr>
                `;
            });

            html += `
                                </tbody>
                            </table>
                        </div>

                        <div class="modal-footer d-flex justify-content-center mt-3 p-0 mb-3">
                            <button type="button" class="btn btn-light text-dark btn-sm" id="btnBackHistory">Back</button>
                        </div>
                    </div>
                </div>
            `;

            Swal.fire({
                html: html,
                width: '70%',
                showConfirmButton: false,
                background: 'transparent',
                showCloseButton: false,
                customClass: {
                    popup: 'p-0 border-0 shadow-none swal2-no-padding',
                    container: 'swal2-no-background'
                },
                didOpen: () => {
                    $(".swal2-html-container").css({
                        "padding": "0",
                        "margin": "0",
                        "text-align": "left"
                    });

                    $(".swal2-popup").css({
                        "overflow": "visible"
                    });

                    $("#btnBackHistory").on("click", function () {
                        Swal.close();
                    });
                }
            });
        });


        $(document).off("click", ".btn-view").on("click", ".btn-view", async function () {
            const table = $("#tblData").DataTable();
            const rowData = table.row($(this).closest("tr")).data();

            var response = await API.GetDetailBySONumberGroup(rowData.trxARSONumberGroupID);

            let data = response.data;
            if (response) {
                Swal.fire({
                    width: '80%',
                    showConfirmButton: false,
                    customClass: {
                        popup: 'text-start'
                    },
                    didOpen: () => {
                        const popup = Swal.getPopup();
                        popup.innerHTML = `
                            <section id="tenant-information-section">
                                <div class="card">
                                    <header class="card-header bg-primary text-white">
                                        <div class="caption">
                                            <i class="fa fa-info-circle"></i>
                                            <span class="caption-subject">Detail Data SONumber</span>
                                        </div>
                                    </header>
                                   <header class="card-header">
                                        <div class="caption">
                                            <strong class="caption-subject">Tenant Information</strong>
                                        </div>
                                    </header>
                                    <div class="card-body">
                                        <table class="table table-bordered" style="width:100%">
                                            <tbody>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">SO Number</th>
                                                    <td width="35%" id="summarySONumber">${data.soNumber || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Site ID TBG</th>
                                                    <td width="35%" id="summarySiteIDTBG">${data.siteIDTBG || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Company Name</th>
                                                    <td width="35%" id="summaryCompanyID">${data.companyName || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Site Name</th>
                                                    <td width="35%" id="summarySiteName">${data.siteName || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Customer ID</th>
                                                    <td width="35%" id="summaryCustomerID">${data.customerID || '-'}</td>
                                                    <th width="15%" class="th-light-grey">STIP Category</th>
                                                    <td width="35%" id="summarySTIPCategory">${data.stipCategory || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">ProductType</th>
                                                    <td width="35%" id="summaryProduct">${data.productType || '-'}</td>
                                                    <th width="15%"></th>
                                                    <td width="35%"></td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                    <header class="card-header">
                                        <div class="caption">
                                            <strong class="caption-subject">BAPS Information</strong>
                                        </div>
                                    </header>

                                    <div class="card-body">
                                        <table class="table table-bordered" style="width:100%">
                                            <tbody>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">BAPS Type</th>
                                                    <td width="35%" id="summaryBAPSType">${data.bapsType || '-'}</td>
                                                    <th width="15%" class="th-light-grey">SIRO</th>
                                                    <td width="35%" id="summarySIRO">${data.siro}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Site ID Customer</th>
                                                    <td width="35%" id="summarySiteIDCustomer">${data.siteIDCustomer || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Site Name Customer</th>
                                                    <td width="35%" id="summarySiteNameCustomer">${data.customerSiteName || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Start Lease Date</th>
                                                    <td width="35%" id="summaryStartLeaseDate">${Common.Format.ConvertJSONDate(data.startLeaseDate || '-')}</td>
                                                    <th width="15%" class="th-light-grey">End Lease Date</th>
                                                    <td width="35%" id="summaryEndLeaseDate">${Common.Format.ConvertJSONDate(data.endLeaseDate || '-')}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">BAPS Date</th>
                                                    <td width="35%" id="summaryBAPSDate">${Common.Format.ConvertJSONDate(data.bapsDate || '-')}</td>
                                                    <th width="15%" class="th-light-grey">BAPS No</th>
                                                    <td width="35%" id="summaryBAPSNo">${data.bapsNumber || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Document BAPS</th>
                                                    <td width="35%" id="summaryDocumentBAPS">${data.documentBAPS || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Remark</th>
                                                    <td width="35%" id="summaryRemark">${data.remark || '-'}</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                    <header class="card-header">
                                        <div class="caption">
                                            <strong class="caption-subject">First Invoice</strong>
                                        </div>
                                    </header>
                                    <div class="card-body">
                                        <table class="table table-bordered" style="width:100%">
                                            <tbody>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Invoice Term Type</th>
                                                    <td width="35%" id="summaryInvoiceTermType">${data.invoiceTermType || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Customer Invoice</th>
                                                    <td width="35%" id="summaryCustomerInvoice">${data.customerInvoiceID || '-'}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">Company Invoice</th>
                                                    <td width="35%" id="summaryCompanyInvoice">${data.mstCompanyInvoiceID || '-'}</td>
                                                    <th width="15%" class="th-light-grey">First Invoice End Date</th>
                                                    <td width="35%" id="summaryFirstInvoiceEndDate">${Common.Format.ConvertJSONDate(data.firstInvoiceEndDate || '-')}</td>
                                                </tr>
                                                <tr>
                                                    <th width="15%" class="th-light-grey">First Invoice Start Date</th>
                                                    <td width="35%" id="summaryFirstInvoiceStartDate">${Common.Format.ConvertJSONDate(data.firstInvoiceStartDate || '-')}</td>
                                                    <th width="15%" class="th-light-grey">Base Lease Price</th>
                                                    <td width="35%" id="summaryBaseLeasePrice">${Helper.FormatCurrency(data.baseLeasePrice || '-')}</td>
                                                </tr>
                                                <tr>
                                                     <th width="15%" class="th-light-grey">Base Lease Currency</th>
                                                    <td width="35%" id="summaryBaseLeaseCurrency">${data.baseLeaseCurrency || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Service Price</th>
                                                    <td width="35%" id="summaryServicePrice">${Helper.FormatCurrency(data.servicePrice || '-')}</td>
                                                </tr>
                                                <tr>
                                                     <th width="15%" class="th-light-grey">Service Currency</th>
                                                    <td width="35%" id="summaryServiceCurrency">${data.serviceCurrency || '-'}</td>
                                                    <th width="15%" class="th-light-grey">Total Amount</th>
                                                    <td width="35%" id="summaryTotalAmount">${Helper.FormatCurrency(data.totalAmount || '-')}</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </div>

                                    <!-- ✅ Footer tombol Back -->
                                    <div class="text-center mt-3 mb-2">
                                        <button id="btnBackPopup" class="btn btn-light btn-sm">Back</button>
                                    </div>
                                </div>
                    </section >
                `;

                        popup.querySelector("#btnBackPopup").addEventListener("click", function () {
                            Swal.close();
                        });
                    }
                });
            }
        });
    },
    LoadData: function () {
        if (!this.dataTable) {
            this.Init();
            this.dataTable.ajax.reload(null, true);
        } else {
            this.dataTable.ajax.reload(null, true);
        }
    }
};

$(document).ready(function () {
    $('#search-banner').show();
    Table.LoadData();
    Control.Init();
});
