var Control = {};
var TableSummaryPO = {};

$(function () {
    Control.Init();
    TableSummary.Init();
    ButtonOnClick.Init();
    setTimeout(() => {
        TableSummary.LoadOnInit();
    }, 200);
});

var ButtonOnClick = {
    Init: function () {
        ButtonOnClick.Detail();
    },
    Detail: function () {
        $('#tblSummary').on('click', '.btnDetail', function () {
            const row = $("#tblSummary").DataTable()
                .row($(this).closest('tr'))
                .data();

            let type = "create";

            if (row.statusDescription === "Waiting Received By ARD") {
                type = "waiting";
            }
            else if (row.statusDescription === "Rejected By ARD") {
                type = "rejected";
            }
            else if (row.statusDescription === "-") {
                type = "create";
            }

            window.location.href =
                `/RevenueAssurance/FTTH/MRCXL/Detail?type=${type}&id=${row.id}`;
        });
    }
}

Control = {
    Init: function () {
        Control.InitDatepicker();
        Control.BindButton();
        Control.BindingDeploymentGroup();
        Control.BindingStatus();
    },

    InitDatepicker: function () {
        $('.datepicker').datepicker({
            format: "dd-M-yyyy",
            autoclose: true,
            todayHighlight: true,
            orientation: "bottom auto"
        }).css("cursor", "pointer");

        $("#StartPeriod").on("changeDate", function (e) {
            $("#EndPeriod").datepicker("setStartDate", e.date);
        });

        $("#EndPeriod").on("changeDate", function (e) {
            $("#StartPeriod").datepicker("setEndDate", e.date);
        });
    },

    BindingDeploymentGroup: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstDeploymentGroup");

            const $ddl = $("#DeploymentGroupId");

            $ddl.empty()
                .append('<option value=""></option>')
                .append('<option value="0">ALL</option>');

            response.data.forEach(({ deploymentGroupId, deploymentGroupName }) => {
                $ddl.append(`<option value="${deploymentGroupId}">${deploymentGroupName}</option>`);
            });

            $ddl.select2({
                placeholder: "Select Deployment Group",
                width: "80%"
            });

            $ddl.val(null).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Deployment Group");
        }
    },

    BindingStatus: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstRAFTTHStatus");

            const $ddl = $("#StatusID");

            $ddl.empty()
                .append('<option value=""></option>')
                .append('<option value="0">ALL</option>');

            response.data.forEach(({ mstRAFTTHStatusId, descriptionStatus }) => {
                $ddl.append(`<option value="${mstRAFTTHStatusId}">${descriptionStatus}</option>`);
            });

            $ddl.select2({
                placeholder: "Select Status",
                width: "80%"
            });


            $ddl.val(null).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Status");
        }
    },

    BindButton: function () {
        $("#btnSearch").off("click").on("click", function () {
            TableSummary.Search();
        });

        $("#btnReset").off("click").on("click", function () {
            $("#formFilter")[0].reset();

            $("#DeploymentGroupId").val("").trigger("change");
            $("#StatusID").val("").trigger("change");

            if ($.fn.DataTable.isDataTable("#tblSummary")) {
                $("#tblSummary").DataTable().clear().draw();
            }

            $("#summary").hide();
        });
    },

    BindingParams: function () {
        return {
            DeploymentGroupID: parseInt($("#DeploymentGroupId").val() || 0),
            StatusID: parseInt($("#StatusID").val() || 0),
            SONumber: $("#SONumber").val(),

            InvoiceStartDate: $("#StartPeriod").datepicker("getDate")
                ? $("#StartPeriod").datepicker("getDate").toISOString()
                : null,

            InvoiceEndDate: $("#EndPeriod").datepicker("getDate")
                ? $("#EndPeriod").datepicker("getDate").toISOString()
                : null
        };
    }

};

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            paging: true,
            scrollX: true,
            autoWidth: false,
            data: [],
            columns: [
                {
                    data: null,
                    title: "Detail",
                    render: function (data, type, row) {
                        let html = "";

                        if (row.statusDescription === "Waiting Received By ARD") {
                            html = `
                                <div class="d-flex justify-content-center">
                                    <button class="btn btn-sm btn-primary btnDetail"
                                            style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                            title="Detail"
                                            data-id="${row.id}">
                                        <i class="bx bx-show"></i>
                                    </button>
                                </div>`;
                        }
                        else if (row.statusDescription === "Rejected By ARD") {
                            html = `
                                <div class="d-flex justify-content-center">
                                    <button class="btn btn-sm btn-primary btnDetail"
                                            style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                            title="Edit"
                                            data-id="${row.id}">
                                        <i class="bx bx-edit"></i>
                                    </button>
                                </div>`;
                        }
                        else if (row.statusDescription === "-") {
                            html = `
                                <div class="d-flex justify-content-center">
                                    <button class="btn btn-sm btn-primary btnDetail"
                                            style="padding:2px 6px; font-size:12px; border-radius:4px;"
                                            title="Edit"
                                            data-id="${row.id}">
                                        <i class="bx bx-edit"></i>
                                    </button>
                                </div>`;
                        }

                        return html;
                    }
                },
                { data: "statusDescription", title: "Status" },
                { data: "soNumber", title: "SO Number" },
                { data: "deploymentBatch", title: "Deployment Batch" },
                { data: "term", title: "Term" },
                { data: "totalCluster", title: "Total Cluster" },
                { data: "totalHomepass", title: "Total Homepass" },
                { data: "totalConnected", title: "Total Home Connected" },
                { data: "startInvoiceDate", title: "Start Invoice Date" },
                { data: "endInvoiceDate", title: "End Invoice Date" },
                { data: "startLeaseDate", title: "Start Lease Date" },
                { data: "endLeaseDate", title: "End Lease Date" },
                {
                    data: "minimumCommitment",
                    title: "Minimum Commitment",
                    render: function (data) {
                        return formatPercent(data);
                    }
                },
                {
                    data: "percentageHomeConnected",
                    title: "% Home Connected",
                    render: function (data) {
                        return formatPercent(data);
                    }
                },
                {
                    data: "tiering2Limit",
                    title: "% Tiering 2 Limit",
                    render: function (data) {
                        return formatPercent(data);
                    }
                },
                {
                    data: "tiering1",
                    title: "% Tiering 1",
                    render: function (data) {
                        return formatPercent(data);
                    }
                },
                {
                    data: "tiering2",
                    title: "% Tiering 2",
                    render: function (data) {
                        return formatPercent(data);
                    }
                },

                {
                    data: "tiering1Amount",
                    title: "Tiering 1 Amount",
                    render: function (data) {
                        return formatUSNumber(data);
                    }
                },
                {
                    data: "tiering2Amount",
                    title: "Tiering 2 Amount",
                    render: function (data) {
                        return formatUSNumber(data);
                    }
                },
                {
                    data: "totalAmount",
                    title: "Total Amount",
                    render: function (data) {
                        return formatUSNumber(data);
                    }
                },
                { data: "submitDate", title: "Submit Date" },
                { data: "returnCategory", title: "Return Category" },
                { data: "remarks", title: "Remarks" }
            ],

            columnDefs: [
                {
                    targets: "_all",
                    className: "text-center"
                }
            ],
            language: { emptyTable: "No data available" },
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                {
                    extend: 'copy',
                    className: 'btn btn-secondary',
                    text: '<i class="bx bx-copy"></i> Copy'
                },
                {
                    className: 'btn btn-success',
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    action: function () {
                        TableSummary.ExportExcel();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'btn btn-info',
                    text: '<i class="bx bx-columns"></i> Column'
                }
            ]
        });
    },

    Search: async function () {
        try {
            toggleSearchLoading(true);

            const params = Control.BindingParams();
            const apiResponse = await apiCall(
                "RA",
                "/FTTH/MRCXL/Summary",
                "POST",
                params
            );

            const dataSource = Array.isArray(apiResponse)
                ? apiResponse
                : apiResponse.data;

            const table = $("#tblSummary").DataTable();

            table.clear();
            table.rows.add(dataSource);
            table.draw();

            $("#summary").show();
            $(".alert").hide();

        } catch (err) {
            alert("Error loading summary table");
        } finally {
            toggleSearchLoading(false);
        }
    },

    LoadOnInit: async function () {
        try {
            const params = {
                DeploymentGroupID: 0,
                StatusID: 0,
                SONumber: null,
                InvoiceStartDate: null,
                InvoiceEndDate: null
            };

            const apiResponse = await apiCall(
                "RA",
                "/FTTH/MRCXL/Summary",
                "POST",
                params
            );

            const dataSource = Array.isArray(apiResponse)
                ? apiResponse
                : apiResponse.data;

            const table = $("#tblSummary").DataTable();
            table.clear().rows.add(dataSource).draw();

            $("#summary").show();
        }
        catch (err) {
            console.error(err);
            alert("Error loading initial summary data");
        }
    },



    ExportExcel: async function () {
        try {
            const params = Control.BindingParams();
            const blob = await apiCallBlob(
                "RA",
                "/FTTH/MRCXL/ExportExcel",
                "POST",
                params
            );

            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Summary MRC RTI.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);

        } catch (error) {
            alert("Export failed");
        }
    }
};

function toggleSearchLoading(isLoading) {
    const btn = $("#btnSearch");

    btn.prop("disabled", isLoading);
    btn.find(".btn-text").toggleClass("d-none", isLoading);
    btn.find(".spinner-border").toggleClass("d-none", !isLoading);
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

function formatUSNumber(value) {
    if (value === null || value === undefined || value === "") return "-";

    return new Intl.NumberFormat('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(value);
}


function formatPercent(value) {
    if (value === null || value === undefined || value === "") return "-";

    return new Intl.NumberFormat('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(value);
}
