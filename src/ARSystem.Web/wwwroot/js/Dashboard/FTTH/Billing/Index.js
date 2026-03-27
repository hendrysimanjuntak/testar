let showAmount = false;

$(function () {
    Control.Init();
    TableSummary.Init();

    Statistic.Search();
    TableSummary.Search(false);
});


var Control = {
    Init: function () {
        Control.BindingCompany();
        Control.BindingOperator();
        Control.BindingDatePicker();
        Control.BindingToggleSwitch();

        $("#btnReset").off("click").on("click", function () {
            Control.BindingDatePicker();
            Control.BindingCompany();

            $("#OperatorId").val("").trigger('change');
            $('#amountToggle').prop('checked', true);
        });

        $("#btnSearch").off("click").on("click", function () {
                Statistic.Search();
                TableSummary.Search(showAmount);
        });
    },
    BindingCompany: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstCompany");

            $("#CompanyId").empty().append("<option></option>");

            response.data.forEach(({ id, companyName }) => {
                $("#CompanyId").append(`<option value="${id}">${companyName}</option>`);
            });

            $("#CompanyId").select2({ placeholder: "Select Company", width: "80%" });
            $("#CompanyId").val(1).trigger("change");

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Company");
        } finally {
            $("#CompanyId").prop("disabled", true);
        }
    },
    BindingOperator: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstOperator");

            $("#OperatorId").empty().append("<option></option>");

            response.data.forEach(({ operatorId, operator }) => {
                $("#OperatorId").append(`<option value="${operatorId}">${operator}</option>`);
            });

            $("#OperatorId").select2({ placeholder: "Select Operator", width: "80%" });

        } catch (error) {
            alert(error?.cause?.errors?.[0] || "Failed To Load Operator");
        } finally {
            $("#OperatorId").prop("disabled", false);
        }
    },
    BindingDatePicker: function () {
        const now = new Date();
        const nextYear = new Date(now.getFullYear() + 1, now.getMonth(), 1);

        const formatMonthYear = (date) => {
            const month = String(date.getMonth() + 1).padStart(2, '0');
            const year = date.getFullYear();
            return `${month}-${year}`;
        };

        $("#StartPeriod").val(formatMonthYear(now));
        $("#EndPeriod").val(formatMonthYear(nextYear));

        $("#StartPeriod, #EndPeriod").datepicker({
            format: "mm-yyyy",
            startView: "months",
            minViewMode: "months",
            autoclose: true
        });
    },
    BindingParams: function () {
        const operator = $("#OperatorId").val();
        const startPeriod = $("#StartPeriod").val();
        const endPeriod = $("#EndPeriod").val();

        return {
            vStartPeriod: startPeriod || "",
            vEndPeriod: endPeriod || "",
            vOperator: operator && operator !== "string" ? operator : "",
        };

    },
    BindingToggleSwitch: function () {
        const toggle = document.getElementById('toggleAmount');

        showAmount = toggle.checked;
        TableSummary.Search(showAmount);
        toggle.addEventListener('change', async function () {
            showAmount = this.checked;
            await TableSummary.Search(showAmount);
        });
    }

}

var Statistic = {
    Search: async function () {
        try {
            const params = Control.BindingParams();
            const response = await apiCall("Dashboard", "/FTTH/Billing/Statistic", "POST", params);

            if (!response) {
                return;
            }

            const summary = response ?? {};
            const data = summary.data[0] ?? {};

            const formatID = (value) => {
                return (value ?? 0).toLocaleString('id-ID');
            };

            $('#MRC').text(formatID(data.mrc));
            $('#OTC').text(formatID(data.otc));
            $('#HCInstallation').text(formatID(data.hcInstallation));
            $('#HCUninstallation').text(formatID(data.hcUninstallation));
            $('#Percentage').text(data.percentage ?? 0);
        } catch (err) {
            alert(err.message || "Something went wrong");
        }
    },
}

var TableSummary = {
    Init: function () {
        $("#tblSummary").DataTable({
            destroy: true,
            filter: true,
            order: false,
            data: []
        });
    },
    Search: async function (showAmount) {
        try {
            const params = Control.BindingParams();
            params.showAmount = showAmount;

            const tableId = "#tblSummary";

            if ($.fn.DataTable.isDataTable('#tblSummary')) {
                $('#tblSummary').DataTable().clear().destroy();
            }

            CreateTable({
                apiType: "Dashboard",
                endpoint: "/FTTH/Billing/Summary",
                tableId: tableId,
                columns: ColumnBuilder([
                        { data: "customer", title: "Customer" },
                        {
                            data: "homepassDone", title: "Homepass Done", type: "number",
                            render: data => parseFloat(data || 0).toLocaleString('id-ID')
                        },
                        {
                            data: "homeconnectedSubmit", title: "Submit", type: "number",
                            render: data => parseFloat(data || 0).toLocaleString('id-ID')
                        },
                        {
                            data: "homeconnectedWaiting", title: "Waiting", type: "number",
                            render: data => parseFloat(data || 0).toLocaleString('id-ID')
                        },
                        {
                            data: "homeconnectedReject", title: "Reject", type: "number",
                            render: data => parseFloat(data || 0).toLocaleString('id-ID')
                        },
                        {
                            data: "total", title: "Total", type: "number",
                            render: data => parseFloat(data || 0).toLocaleString('id-ID')
                        },
                        {
                            data: "percentage",
                            title: "Percentage",
                            render: function (data) {
                                return `${parseFloat(data || 0).toFixed(2)}%`;
                            }
                        }
                ]),
                filter: () => ({ ...params }),
                order: [],
                footerCallback: function (row, data, start, end, display) {
                    const api = this.api();

                    const parseNumber = i =>
                        typeof i === 'string'
                            ? parseFloat(i.replace(/[\%,]/g, '').replace('.', '').replace(',', '.')) || 0
                            : typeof i === 'number'
                                ? i
                                : 0;

                    const sumCols = [1, 2, 3, 4, 5];
                    sumCols.forEach(idx => {
                        const total = api
                            .column(idx)
                            .data()
                            .reduce((a, b) => parseNumber(a) + parseNumber(b), 0);

                        $(api.column(idx).footer()).html(total.toLocaleString('id-ID'));
                    });

                    const percentages = api.column(6).data().map(p => parseNumber(p));
                    const avgPercent = percentages.length > 0
                        ? (percentages.reduce((a, b) => a + b, 0) / percentages.length)
                        : 0;

                    $(api.column(6).footer()).html(`${avgPercent.toFixed(2)}%`);
                },
                excelCall: () => TableSummary.ExportExcel(params)
            });

        } catch (err) {
            console.error("Error loading summary table:", err);
            alert("Error loading summary table: " + (err.message || err));
        }
    },
    ExportExcel: async function (params) {
        try {
            const response = await fetch("/Dashboard/FTTH/Billing/ExportExcelBilling", {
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
            a.download = "Billing_Daily_Monitoring.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch (error) {
            alert("Export failed: " + error.message);
        }
    }
};

var Helper = {
    formatDateToLocalISO: function (input) {
        const parsedDate = new Date(Date.parse(input));
        return parsedDate.toISOString();
    }
}