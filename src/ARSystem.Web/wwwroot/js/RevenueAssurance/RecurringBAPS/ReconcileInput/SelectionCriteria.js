var SelectHelper = {
    FormatDate: function (dateString) {
        if (!dateString) return '';

        const date = new Date(dateString);

        if (isNaN(date)) return '';

        const day = String(date.getUTCDate()).padStart(2, '0');
        const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
        const month = months[date.getUTCMonth()];
        const year = date.getUTCFullYear();

        return `${day}-${month}-${year}`;
    },
    FormatCurrency: function (value) {
        if (value === null || value === undefined || value === "") return "-";
        value = Number(value);
        if (isNaN(value)) return "-";

        return value.toLocaleString("id-ID", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }
}

var Control = {
    Init: async function () {
        Binding.Company();
        Binding.Customer();
        Binding.FilterYear();
        Binding.FilterProductType();
        Binding.FilterBAPSType();


        Binding.BAPSType();
        Binding.BAUKDateYear();
        Binding.SIRO();
        window.selectedSOData = null; 
        let selectedSO = null; 

        $(document).on("click", "#btnSearchSONumber", function () {
            const $panel = $("#pnlSelectCriteria");
            const $inputs = $panel.find('input[required], select[required], textarea[required], .select2-hidden-accessible')
                .not('#tbSONumberSelectSONumber');

            let allFilled = true;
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
                  <div style="text-align:left; font-weight:500; font-size:18px; display:flex; align-items:center; margin-bottom:10px;">
                      <i class="fa fa-database me-2"></i>
                      <span>Select SO Number</span>
                  </div>

                  <div class="table-responsive" style="margin-top:5px;">
                    <table id="tblSONumber" class="table table-bordered table-striped" style="width:100%; font-size:13px;">
                      <thead>
                        <tr>
                          <th style="width:60px;">Select</th>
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
                `,
                showConfirmButton: false,
                showCloseButton: true,
                width: "90%",
                didOpen: () => {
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
                        ajax: async (data, callback) => {
                            const swalContent = Swal.getPopup();
                            const loader = document.createElement("div");
                            loader.id = "swal-loader";
                            loader.innerHTML = `<div style="text-align:center; padding:20px;">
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
                                    Company: $("#ddlCompanySelectSONumber").val() || "",
                                    Customer: $("#ddlCustomerSelectSONumber").val() || "",
                                    Product: $("#ddlProductSelectSONumber").val() || null,
                                    BAPSType: $("#ddlBAPSTypeSelectSONumber").val() || null,
                                    SIRO: $("#ddlSIROSelectSONumber").val() || null,
                                    BAUKDateYear: BAUKDateYear,
                                };

                                const response = await apiCall(
                                    "NewBAPS",
                                    "/BapsValidation/Grid/GetGridListSONumber",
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
                        }
,

                        columns: [
                            {
                                data: "soNumber",
                                render: function (data, type, row) {
                                    const isSelected = row.soNumber === selectedSO;
                                    const icon = isSelected ? "fa-minus" : "fa-plus";
                                    const btnClass = isSelected ? "btn-danger" : "btn-primary";

                                     return `
                                    <button class="btn btn-sm ${btnClass} btn-select" data-so="${row.soNumber}" style="padding:2px 6px;">
                                        <i class="fa ${icon}"></i>
                                    </button>`;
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
                                    return SelectHelper.FormatDate(data);
                                }
                            },
                            { data: "mlaNumber" },
                            {
                                data: "baukDate",
                                render: function (data) {
                                    return SelectHelper.FormatDate(data);
                                }
                            },
                            { data: "poNumber" },
                            { data: "poInputDate" },
                            {
                                data: "poDate",
                                render: function (data) {
                                    return SelectHelper.FormatDate(data);
                                }
                            },
                            { data: "stipid", visible: false }
                        ],
                        drawCallback: function () {
                            $("#tblSONumber .btn-select").each(function () {
                                const so = $(this).data("so");
                                if (so === selectedSO) {
                                    $(this).removeClass("btn-primary").addClass("btn-danger");
                                    $(this).find("i").removeClass("fa-plus").addClass("fa-minus");
                                }
                            });
                        }
                    });
                  
                    $("#tblSONumber").off("click", ".btn-select").on("click", ".btn-select", function () {
                        const $btn = $(this);
                        const so = $btn.data("so");
                        const table = $("#tblSONumber").DataTable();
                        const rowData = table.row($btn.closest("tr")).data();

                        if (!selectedSO) {
                            selectedSO = so;
                            const bapsTypeID = $("#ddlBAPSTypeSelectSONumber").val();
                            const bapsType = $("#ddlBAPSTypeSelectSONumber").select2('data')[0]?.text || "";
                            const selectedCompanyID = $("#ddlCompanySelectSONumber").val(); ddlCustomerSelectSONumber
                            const selectedCustomerID = $("#ddlCustomerSelectSONumber").val().trim();
                            const sessionData = {
                                ...rowData,
                                bapsTypeID: bapsTypeID,
                                bapsType: bapsType,
                                stipID: rowData.stipid,
                                companyInvoiceID: selectedCompanyID,
                                customerInvoiceID: selectedCustomerID
                            };

                            sessionStorage.removeItem("selectedSOData");
                            sessionStorage.setItem("selectedSOData", JSON.stringify(sessionData));
                            window.selectedSOData = sessionData;

                            $btn.removeClass("btn-primary").addClass("btn-danger");
                            $btn.find("i").removeClass("fa-plus").addClass("fa-minus");

                            $("#tbSONumberSelectSONumber").val(so);

                            Swal.close();
                            return;
                        }

                        // Kalau klik lagi SO yang sama → unselect
                        if (selectedSO === so) {
                            selectedSO = null;
                            $("#tbSONumberSelectSONumber").val("");

                            $btn.removeClass("btn-danger").addClass("btn-primary");
                            $btn.find("i").removeClass("fa-minus").addClass("fa-plus");

                            sessionStorage.removeItem("selectedSOData");
                            window.selectedSOData = null;
                            return;
                        }

                        Swal.fire({
                            icon: "warning",
                            title: "Already Selected",
                            text: "Please unselect the previous SO Number first before selecting another.",
                            confirmButtonColor: "#3085d6",
                            allowOutsideClick: false,
                            allowEscapeKey: false,
                        });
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
            $companySelect.empty().append('<option value="">Select Company Invoice</option>');

            (ResponseAPI || []).forEach(company => {
                $companySelect.append(
                    `<option value="${company.companyAlias}">${company.companyName}</option>`
                );
            });

            if ($companySelect.data('select2')) $companySelect.select2('destroy');
            $companySelect.select2({ placeholder: "Select Company Invoice", width: "100%" });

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

            if ($customerSelect.data('select2')) $customerSelect.select2('destroy');
            $customerSelect.select2({ placeholder: "Select Customer", width: "100%" });
        }).catch(error => {
            console.error('Error loading customers:', error);
            alert(error);
        });
    },
    FilterYear: function () {
        const select = $("#ddlRecuringYear");
        select.empty().append("<option></option>");

        const currentYear = new Date().getFullYear();
        const startYear = currentYear - 3;
        const endYear = currentYear + 3;

        for (let year = startYear; year <= endYear; year++) {
            select.append(`<option value="${year}">${year}</option>`);
        }

        select.select2({
            placeholder: "Select Recurring Year",
            width: "100%"
        });
    },
    FilterBAPSType: async function () {
        API.GetBAPSTypeList().then(ResponseAPI => {
            $("#fsBAPSType").append("<option></option>");

            ResponseAPI.data.forEach(({ bapsType }) => {
                $("#fsBAPSType").append(`<option>${bapsType}</option>`);
            });

            $("#fsBAPSType").select2({
                placeholder: "Select BAPS Type",
                width: "100%"
            });
        }).catch(error => {
            alert(error);
        }).finally(() => {
        });
    },

    BAPSType: async function () {
        API.GetDdlBAPSType().then(ResponseAPI => {
            const $bapsTypeSelect = $('#ddlBAPSType');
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
    FilterProductType: async function () {
        API.GetProductTypeList().then(ResponseAPI => {
            $("#ddlProductType").append("<option></option>");

            ResponseAPI.data.forEach(({ product }) => {
                $("#ddlProductType").append(`<option>${product}</option>`);
            });

            $("#ddlProductType").select2({
                placeholder: "Select Product Type",
                width: "100%"
            });
        }).catch(error => {
            alert(error);
        }).finally(() => {

        });
    },

    //ProductType: async function () {
    //    API.GetDdlProduct().then(ResponseAPI => {
    //        const $productTypeSelect = $('#ddlProductSelectSONumber');
    //        $productTypeSelect.empty().append('<option value="">Select Product Type</option>');

    //        (ResponseAPI.data || []).forEach(product => {
    //            $productTypeSelect.append(
    //                `<option value="${product.productID}">${product.product}</option>`
    //            );
    //        });

    //        if ($productTypeSelect.data('select2')) $productTypeSelect.select2('destroy');
    //        $productTypeSelect.select2({ placeholder: "Select Product Type", width: "100%" });
    //    }).catch(error => {
    //        console.error('Error loading product types:', error);
    //        alert(error);
    //    });
    //},
    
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
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");
            let data = response.data;

            return data;
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetDdlCustomer: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    //GetDdlProduct: async function () {
    //    try {
    //        const response = await apiCall("TBIGSYSDB01_TBiGSys", "/mstProduct");
    //        return response
    //    } catch (error) {
    //        throw error.cause?.errors?.[0] ?? error.message;
    //    }
    //},

    GetDdlBAPSType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response
        } catch (error) {
            throw error.cause?.errors?.[0] ?? error.message;
        }
    },

    GetDdlSIRO: async function () {

    },

    GetDdlBAUKDateYear: async function () {
    },

    GetProductTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstProduct");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    },

    GetBAPSTypeList: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstBAPSType");
            return response;
        } catch (error) {
            throw error.cause.errors[0];
        }
    }
}

$(document).ready(function () {
    Control.Init();
});