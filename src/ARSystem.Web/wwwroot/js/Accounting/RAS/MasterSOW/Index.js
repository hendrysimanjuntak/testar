$(function () {
    Control.Init();
    Table.Init();
});


var Control = {
    Init: function () {
        Control.BindingTenantType();
        Control.BindingTenantTypeCategory();

        Table.Search();

        $("#btnReset").off("click").on("click", function () {
            Control.BindingTenantType();
            Control.BindingTenantTypeCategory();
        });

        $("#btnSearch").off("click").on("click", function () {
            Table.Search();
        });

        $('#tblSummary').off("click", ".btnEdit").on("click", ".btnEdit", function () {
            const Id = $(this).data("id");
            window.location.href = `/Accounting/RAS/MasterSOW/Edit?Id=${Id}`;
        });
    },
    BindingTenantType: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSOWTenant");

            $("#slTenantType").empty().append("<option></option>");

            response.data.forEach(({ tenantType }) => {
                $("#slTenantType").append(`<option value="${tenantType}">${tenantType}</option>`);
            });

            $("#slTenantType").select2({ placeholder: "Select Tenant Type", width: "100%" });
            $("#slTenantType").val(null).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Tenant Type");
        }
    },
    BindingTenantTypeCategory: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstSOWTenant");

            $("#slTenantTypeCategory").empty().append("<option></option>");

            const distinctCategories = [...new Set(response.data.map(x => x.tenantTypeCategory))];

            distinctCategories.forEach(category => {
                $("#slTenantTypeCategory").append(`<option value="${category}">${category}</option>`);
            });

            $("#slTenantTypeCategory").select2({ placeholder: "Select Tenant Type Category", width: "100%" });
            $("#slTenantTypeCategory").val(null).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Tenant Type Category");
        }
    },
    BindingParams: function () {
        const tenantType = $("#slTenantType").val();
        const tenantTypeCategory = $("#slTenantTypeCategory").val();

        return {
            tenantType: tenantType || "",
            tenantTypeCategory: tenantTypeCategory || ""
        };
    },
}

var Table = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            filter: true,
            order: false,
            data: []
        });
    },
    Search: async function () {
        try {
            const tableId = "#tblSummary";
            const params = Control.BindingParams();
            const queryParams = new URLSearchParams();

            if (params.tenantType) {
                queryParams.append("tenantType", btoa(params.tenantType));
            }
            if (params.tenantTypeCategory) {
                queryParams.append("tenantTypeCategory", btoa(params.tenantTypeCategory));
            }

            const queryString = queryParams.toString();
            const apiResponse = await apiCall("RAS", `/StopAccrue/MasterSOW/List${queryString ? "?" + queryString : ""}`, "POST", params);

            if ($.fn.DataTable.isDataTable(tableId)) {
                $(tableId).DataTable().clear().destroy();
            }

            var tblSummary = $(tableId).DataTable({
                orderCellsTop: true,
                deferRender: true,
                processing: true,
                serverSide: false,
                paging: true,
                filter: true,
                lengthMenu: [[10, 50, 100], ['10', '50', '100']],
                destroy: true,
                language: {
                    emptyTable: "No data available in table"
                },
                data: apiResponse.data || [],
                buttons: [
                    {
                        extend: 'copy',
                        className: 'btn btn-outline-secondary',
                        exportOptions: { columns: ':visible' },
                        text: '<i class="bx bx-copy"></i> Copy',
                        titleAttr: 'Copy'
                    },
                    {
                        text: '<i class="bx bx-file"></i> Excel',
                        titleAttr: 'Export to Excel',
                        className: 'btn btn-outline-primary',
                        action: function () {
                            Table.ExportExcel(params);
                        }
                    },
                    {
                        extend: 'colvis',
                        className: 'btn btn-outline-secondary',
                        text: '<i class="bx bx-columns"></i> Column',
                        titleAttr: 'Show / Hide Columns'
                    }
                ],
                columns: [
                    {
                        orderable: false,
                        data: null,
                        render: function (data, type, full) {
                            ; let id = full.Id || full.id;
                            if (!id) {
                                return "";
                            }
                            let encryptedId = btoa(id.toString());
                            return `<button class="btn btn-sm btn-primary btnEdit" data-id="${encryptedId}" title="Edit">
                <i class="bx bx-edit"></i>
            </button>`;
                        }

                    },
                    { data: "tenantType" },
                    { data: "tenantTypeCategory" },
                    { data: "chief" }
                ],
                columnDefs: [
                    { targets: [0, 1, 2, 3], className: "text-center" }
                ],
                dom:
                    "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                    "r<'table-scrollable't>" +
                    "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
                fnPreDrawCallback: function () { },
                fnDrawCallback: function () { },
                order: []
            });

        } catch (err) {
            console.error("Error loading summary table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const response = await fetch("/Accounting/RAS/MasterSOW/ExportExcel", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(params)
            });

            if (!response.ok) {
                const text = await response.text();
                try {
                    const json = JSON.parse(text);
                    alert(`Export failed: ${json?.details || json?.error || response.statusText}`);
                } catch {
                    alert("Export failed: " + text);
                }
                return;
            }

            const blob = await response.blob();
            const url = window.URL.createObjectURL(blob);

            const a = document.createElement("a");
            a.href = url;
            a.download = "Master_SOW.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
}