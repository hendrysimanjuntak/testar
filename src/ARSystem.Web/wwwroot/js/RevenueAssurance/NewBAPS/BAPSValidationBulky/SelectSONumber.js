let isAllSOSelected = false;
let currentSONumberFilter = {};
let selectedSOList = [];
let selectedCriteria = [];
let totalSONumber = null;
let detailSelectedSONumber = []

function addDetailSO(row) {
    if (!detailSelectedSONumber.some(x => x.soNumber === row.soNumber)) {
        detailSelectedSONumber.push({
            soNumber: row.soNumber,
            siteName: row.siteName
        });
    }
}

function removeDetailSO(soNumber) {
    detailSelectedSONumber = detailSelectedSONumber.filter(
        x => x.soNumber !== soNumber
    );
}

var Control = {
    Init: async function () {
        Binding.Company();
        Binding.Customer();
        Binding.ProductType();
        Binding.BAPSType();
        Binding.BAUKDateYear();
        Binding.SIRO();
        window.selectedSOData = null;

        $(document).on("click", "#btnSearchSONumber", function () {

            let allFilled = true;
            const $panel = $("#pnlSelectSONumber");
            const $inputs = $panel.find('input[required], select[required], textarea[required], .select2-hidden-accessible')
                .not('#tbSONumberSelectSONumber');
            $inputs.each(function () {
                const $input = $(this);
                let value = $input.val();

                if ($input.hasClass('select2-hidden-accessible')) {
                    const selectedData = $input.select2('data');
                    value = (selectedData && selectedData.length > 0) ? selectedData[0].id : "";
                }

                if (!value || (typeof value === "string" && value.trim() === "")) {
                    allFilled = false;
                    return false;
                }
            });

            if (!allFilled) {
                Swal.fire({
                    icon: "warning",
                    title: "Incomplete Filter",
                    text: "All filters must be filled before performing the search.",
                    confirmButtonColor: "#3085d6",
                });
                return;
            }

            Swal.fire({
                html: `
                  <div class="table-responsive" style="margin-top:5px;">
                    <table id="tblSONumber" class="table table-bordered table-striped" style="width:100%; font-size:13px;">
                      <thead>
                        <tr>
                         <th style="width:60px; text-align:center;">
                                <input
                                    type="checkbox"
                                    id="chkAllSO"
                                    style="width:16px; height:16px; cursor:pointer;"
                                />
                            </th>
                          <th>SONumber</th>
                          <th>Customer</th>
                          <th>Site ID</th>
                          <th>Site Name</th>
                          <th>Site ID Customer</th>
                          <th>Site Name Customer</th>
                          <th>Company ID</th>
                          <th>Company Name</th>
                          <th>SIRO</th>
                          <th>STIP Number</th>
                          <th>STIP Category</th>
                          <th>Product Type</th>
                          <th>MLA Date</th>
                          <th>MLA Number</th>
                          <th>BAUK Date</th>
                          <th>PO Number</th>
                          <th>PO Input Date</th>
                          <th>PO Date</th>
                        </tr>
                      </thead>
                      <tbody></tbody>
                    </table>
                  </div>
                  <div class="form-actions text-center">
                    <button type="button" id="btnBackSelectSONumber" class="btn btn-light btnPrev">
                        Back
                    </button>
                    <button type="button" id="btnAddSelectSONumber" class="btn btn-primary">
                        Add
                    </button>
                  </div>
                `,
                showConfirmButton: false,
                showCloseButton: false,
                width: "90%",
                didOpen: () => {
                    currentSONumberFilter = {
                        Company: $("#ddlCompanySelectSONumber").val() || "",
                        Customer: $("#ddlCustomerSelectSONumber").val() || "",
                        Product: $("#ddlProductSelectSONumber").val() || null,
                        BAPSType: $("#ddlBAPSTypeSelectSONumber").val() || null,
                        SIRO: $("#ddlSIROSelectSONumber").val() || null,
                        BAUKDateYear: $("#dpBAUKDateYearSelectSONumber").val(),
                    };
                    const table = $("#tblSONumber").DataTable({
                        autoWidth: false,
                        scrollX: true,
                        scrollCollapse: true,
                        processing: false,
                        serverSide: true,
                        paging: true,
                        searching: true,
                        deferRender: true,
                        pageLength: 10,
                        destroy: true,
                        order: [],
                        initComplete: function (settings, json) {
                            $('#chkAllSO').prop('checked', isAllSOSelected);
                        },
                        drawCallback: function (settings) {
                            const $currentPageCheckboxes = $('.chk-so');

                            if (isAllSOSelected) {
                                $currentPageCheckboxes.prop('checked', true);
                            } else {
                                table.rows({ page: 'current' }).nodes().to$().find('.chk-so').each(function () {
                                    const so = $(this).data('so');
                                    const isSelected = selectedSOList.some(x => x.soNumber === so);
                                    $(this).prop('checked', isSelected);
                                });
                            }

                            const allCheckedOnPage = $currentPageCheckboxes.length > 0 && $currentPageCheckboxes.filter(':checked').length === $currentPageCheckboxes.length;

                            $('#chkAllSO').prop('checked', isAllSOSelected || (allCheckedOnPage && selectedSOList.length > 0));
                        },
                        ajax: async (data, callback) => {
                            const swalContent = Swal.getPopup();
                            const loader = document.createElement("div");
                            loader.id = "swal-loader";
                            loader.innerHTML =
                                `<div style="text-align:center; padding:20px;">
                                    <i class="fa fa-spinner fa-spin fa-2x"></i><br/>
                                    <span>Loading data...</span>
                                </div>`;
                            swalContent.appendChild(loader);

                            try {
                                const BAUKDateYear = $("#dpBAUKDateYearSelectSONumber").val();
                                const payload = {
                                    draw: data.draw,
                                    start: data.start,
                                    length: data.length,
                                    search: {
                                        value: data.search?.value || "",
                                        regex: data.search?.regex ?? false
                                    },
                                    order: data.order?.map(o => ({
                                        column: o.column,
                                        dir: o.dir
                                    })) || [],
                                    columns: data.columns?.map(c => ({
                                        data: c.data,
                                        name: c.name,
                                        searchable: c.searchable,
                                        orderable: c.orderable,
                                        search: {
                                            value: c.search?.value || "",
                                            regex: c.search?.regex ?? false
                                        }
                                    })) || [],
                                    Company: currentSONumberFilter.Company,
                                    Customer: currentSONumberFilter.Customer,
                                    Product: currentSONumberFilter.Product,
                                    BAPSType: currentSONumberFilter.BAPSType,
                                    SIRO: currentSONumberFilter.SIRO,
                                    BAUKDateYear: currentSONumberFilter.BAUKDateYear,
                                };

                                const response = await apiCall(
                                    "NewBAPS",
                                    "/BAPSValidationBulky/Grid/GetGridListSONumber",
                                    "POST",
                                    payload
                                );

                                const result = response.data || {};
                                callback({
                                    draw: result.draw ?? data.draw,
                                    recordsTotal: result.recordsTotal ?? 0,
                                    recordsFiltered: result.recordsFiltered ?? 0,
                                    data: result.data ?? []
                                });

                            } catch (error) {
                                console.error("API Error:", error);
                                callback({ draw: data.draw, recordsTotal: 0, recordsFiltered: 0, data: [] });
                            } finally {
                                $("#swal-loader").remove();
                            }
                        },

                        columns: [
                            {
                                data: "soNumber",
                                render: function (data, type, row) {
                                    const isSelected = selectedSOList.some(x => x.soNumber === row.soNumber) || isAllSOSelected;

                                    return `
                                        <input 
                                            type="checkbox" 
                                            class="chk-so"
                                            data-so="${row.soNumber}"
                                            data-row='${JSON.stringify(row).replace(/"/g, "&quot;")}'
                                            ${isSelected ? "checked" : ""}
                                            style="width:16px; height:16px; cursor:pointer;"
                                        />
                                    `;
                                },
                                orderable: false,
                                searchable: false
                            },

                            { data: "soNumber" },
                            { data: "customerID" },
                            { data: "siteID" },
                            { data: "siteName" },
                            { data: "siteIDCustomer" },
                            { data: "siteNameCustomer" },
                            { data: "companyID" },
                            { data: "companyName" },
                            { data: "siro" },
                            { data: "stipNumber" },
                            { data: "stipCategory" },
                            { data: "product" },
                            {
                                data: "mlaDate",
                                render: function (data) {
                                    return Common.Format.ConvertJSONDate(data);
                                }
                            },
                            { data: "mlaNumber" },
                            {
                                data: "baukDate",
                                render: function (data) {
                                    return Common.Format.ConvertJSONDate(data);
                                }
                            },
                            { data: "poNumber" },
                            {
                                data: "poInputDate",
                                render: function (data) {
                                    return Common.Format.ConvertJSONDate(data);
                                }
                            },
                            {
                                data: "poDate",
                                render: function (data) {
                                    return Common.Format.ConvertJSONDate(data);
                                }
                            },
                            { data: "stipid", visible: false }
                        ]
                    });

                    const $tableBody = $(table.table().body());

                    $(document).off("change", "#chkAllSO");
                    $tableBody.off("change", ".chk-so");

                    const propertyMapping = [
                        "soNumber",
                        "siro",
                        "bapsTypeID",
                        "productID",
                        "siteID",
                        "siteIDCustomer",
                        "stipid"
                    ];

                    function pickAllowed(data) {
                        const result = {};
                        propertyMapping.forEach(key => {
                            if (data[key] !== undefined) {
                                result[key] = data[key];
                            }
                        });
                        return result;
                    }

                    // ============================================
                    // SELECT ALL
                    // ============================================
                    $(document).on("change", "#chkAllSO", function () {
                        const checked = this.checked;

                        isAllSOSelected = checked;

                        selectedSOList = [];
                        detailSelectedSONumber = [];

                        $("#tblSONumber .chk-so").prop("checked", checked);

                        if (checked) {
                            selectedCriteria = [currentSONumberFilter];
                        } else {
                            selectedCriteria = [];
                        }
                    });


                    // ============================================
                    // ROW CHECKBOX
                    // ============================================
                    $('#tblSONumber').on('change', '.chk-so', function () {
                        const so = $(this).data('so');
                        const rowData = $(this).data('row');
                        const picked = pickAllowed(rowData);

                        if (isAllSOSelected) {

                        }

                        isAllSOSelected = false;
                        selectedCriteria = [];
                        $('#chkAllSO').prop('checked', false);

                        if (this.checked) {

                            if (!selectedSOList.some(x => x.soNumber === so)) {
                                selectedSOList.push(picked);
                                addDetailSO(rowData);
                            }
                        } else {
                            selectedSOList = selectedSOList.filter(x => x.soNumber !== so);
                            removeDetailSO(so);
                        }
                    });

                    // ============================================
                    // BUTTON: BACK
                    // ============================================
                    $(document).on("click", "#btnBackSelectSONumber", function () {
                        Swal.close();
                    });

                    // ============================================
                    // BUTTON: ADD
                    // ============================================
                    $(document).on("click", "#btnAddSelectSONumber", async function () {

                        let finalSelectedCount = 0;

                        if (isAllSOSelected) {

                            const loadingSwal = Swal.fire({
                                title: "Processing...",
                                text: "Fetching all SO Numbers...",
                                allowOutsideClick: false,
                                didOpen: () => Swal.showLoading()
                            });

                            try {
                                const payload = {
                                    draw: 1,
                                    start: 0,
                                    length: 999999,
                                    search: { value: "", regex: false },
                                    order: [],
                                    columns: [],
                                    ...currentSONumberFilter
                                };

                                const response = await apiCall(
                                    "NewBAPS",
                                    "/BAPSValidationBulky/Grid/GetListAllSONumbers",
                                    "POST",
                                    payload
                                );

                                const allSOList = response.data?.data || [];

                                selectedSOList = [];
                                detailSelectedSONumber = [];

                                allSOList.forEach(row => {
                                    selectedSOList.push({
                                        soNumber: row.soNumber,
                                        siro: row.siro,
                                        bapsTypeID: row.bapsTypeID,
                                        productID: row.productID,
                                        siteID: row.siteID,
                                        siteIDCustomer: row.siteIDCustomer,
                                        stipid: row.stipid
                                    });

                                    detailSelectedSONumber.push({
                                        soNumber: row.soNumber,
                                        siteName: row.siteName
                                    });
                                });

                                finalSelectedCount = selectedSOList.length;

                            } catch (err) {
                                Swal.fire("Error", "Failed to fetch all SO Number", "error");
                                return;
                            } finally {
                                Swal.close();
                            }

                            window.selectedSOData = currentSONumberFilter;

                        } else {

                            if (selectedSOList.length === 0) {
                                return Swal.fire("Warning", "You must select at least one SO Number.", "warning");
                            }

                            finalSelectedCount = selectedSOList.length;
                            window.selectedSOData = selectedSOList;
                        }

                        totalSONumber = finalSelectedCount;
                        $("#tbSONumberSelectSONumber").val(`${finalSelectedCount} SONumber selected`);
                        Swal.close();
                    });

                }
            });

        });
    }
}

var Binding = {
    Company: async function () {
        var companyGroup = $('#companyGroupSelect option:selected');
        var companyText = companyGroup.text();

        API.GetDdlCompany().then(ResponseAPI => {
            const $companySelect = $('#ddlCompanySelectSONumber');
            $companySelect.empty().append('<option value="">Select Company</option>');

            (ResponseAPI || []).forEach(company => {
                $companySelect.append(
                    `<option value="${company.companyAlias}">${company.companyName}</option>`
                );
            });

            if ($companySelect.data('select2')) $companySelect.select2('destroy');
            $companySelect.select2({ placeholder: "Select Company", width: "100%" });

            if (companyText === "UMU" || companyText === "PKP") {
                $companySelect.attr("required", true);
            } else {
                $companySelect.removeAttr("required");
            }

        }).catch(error => {
            console.error('Error loading companies:', error);
            alert(error);
        });
    },
    Customer: async function () {
        API.GetDdlCustomer().then(ResponseAPI => {
            const $customerSelect = $('#ddlCustomerSelectSONumber');
            $customerSelect.empty().append('<option value="">Select Customer</option>');

            (ResponseAPI.data || []).forEach(customer => {
                $customerSelect.append(
                    `<option value="${customer.operatorId}">${customer.operator}</option>`
                );
            });

            $customerSelect.val("TELKOM").trigger('change');

            $customerSelect.prop('disabled', true);

            if ($customerSelect.data('select2')) $customerSelect.select2('destroy');
            $customerSelect.select2({ placeholder: "Select Customer", width: "100%" });
        }).catch(error => {
            console.error('Error loading customers:', error);
            alert(error);
        });
    },
    ProductType: async function () {
        API.GetDdlProduct().then(ResponseAPI => {
            const $productTypeSelect = $('#ddlProductSelectSONumber');
            $productTypeSelect.empty().append('<option value="">Select Product Type</option>');

            (ResponseAPI.data || []).forEach(product => {
                $productTypeSelect.append(
                    `<option value="${product.productID}">${product.product}</option>`
                );
            });

            if ($productTypeSelect.data('select2')) $productTypeSelect.select2('destroy');
            $productTypeSelect.select2({ placeholder: "Select Product Type", width: "100%" });
        }).catch(error => {
            console.error('Error loading product types:', error);
            alert(error);
        });
    },
    BAPSType: async function () {
        API.GetDdlBAPSType().then(ResponseAPI => {
            const $bapsTypeSelect = $('#ddlBAPSTypeSelectSONumber');
            $bapsTypeSelect.empty().append('<option value="">Select BAPS Type</option>');

            (ResponseAPI.data || []).forEach(baps => {
                $bapsTypeSelect.append(
                    `<option value="${baps.id}">${baps.bapsType}</option>`
                );
            });

            if ($bapsTypeSelect.data('select2')) $bapsTypeSelect.select2('destroy');
            $bapsTypeSelect.select2({ placeholder: "Select BAPS Type", width: "100%" });
        }).catch(error => {
            console.error('Error loading BAPS types:', error);
            alert(error);
        });
    },
    BAUKDateYear: async function () {
        const $yearInput = $('#dpBAUKDateYearSelectSONumber');
        const currentYear = new Date().getFullYear();

        $yearInput.val(currentYear);

        $yearInput.on("input", function () {
            let val = $(this).val().replace(/\D/g, "");
            if (val.length > 4) val = val.slice(0, 4);
            $(this).val(val);
        });
    },
    SIRO: async function () {
        const SIRO = $('#ddlSIROSelectSONumber');

        SIRO.select2({
            placeholder: 'Select SIRO',
            allowClear: true,
            width: '100%',
            data: [
                { id: '', text: '' },
                { id: '0', text: '0' },
                { id: '1', text: '1' },
                { id: '2', text: '2' },
                { id: '3', text: '3' },
                { id: '4', text: '4' },
                { id: '5', text: '5' }
            ]
        });

    }
}

var API = {
    GetDdlCompany: async function () {
        try {
            const orderBy = encodeURIComponent("companyName asc");

            const response = await apiCall(
                "TBIGSYSDB01_TBGARSystem",
                `/mstCompany?orderBy=${orderBy}`
            );
            let data = response.data;

            return data;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetDdlCustomer: async function () {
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

    GetDdlProduct: async function () {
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
    }
}

$(document).ready(function () {
    Control.Init();
});