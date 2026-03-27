var TableRequestDetail;
var TableHistory;
let StatusID = 0;
$(async function () {
    await Control.Init();
    $(".btnBack").off("click").on("click", function () {
        window.location.href = "/Accounting/RAS/StopAccrue";
    });
});

var Control = {
    Init: async function () {
        Select2.Init();
        Table.Init();
        await this.DataPreparation.DetailData();
        Binding.History();
        Binding.Threshold();
    },
    DataPreparation: {
        DetailData: async function () {
            try {
                const trxStopAccrueID = $("#trxStopAccrueID").val();
                const apiResponse = await apiCall("RAS", `/StopAccrue/Detail/${trxStopAccrueID}`);
                this.LoadSummary(apiResponse.data);
                StatusID = apiResponse.data[0].statusID;
                let submissionTypeID = apiResponse.data[0].submissionTypeID;
                if (submissionTypeID == "1") {
                    TableRequestDetail.column(16).visible(false);
                    TableRequestDetail.column(17).visible(false);
                } else if (submissionTypeID == "2") {
                    TableRequestDetail.column(15).visible(false);
                    TableRequestDetail.column(17).visible(false);
                } else {
                    TableRequestDetail.column(15).visible(false);
                    TableRequestDetail.column(16).visible(false);
                }
                TableRequestDetail.clear().rows.add(apiResponse.data).draw();
            } catch (error) {
                Common.Alert.Error(error?.cause?.errors[0] || error);
            } finally {
            }
        },
        HistoryData: async function () {
            try {
                const apiResponse = await apiCall("RAS", "/StopAccrue/Request/SubmitRequest");
                TableHistory.clear().rows.add(apiResponse.data).draw();
            } catch (error) {
                Common.Alert.Error(error.cause.errors[0] || error);
            }
        },
        LoadSummary: function (data) {
            let SONumberCount = 0;
            let revenueAmount = 0;
            let adjustmentRevenue = 0;
            let capexAmount = 0;
            let compensationAmount = 0;
            data.forEach(item => {
                SONumberCount++;
                revenueAmount += Number(item.revenueAmount) || 0;
                adjustmentRevenue += Number(item.adjustmentRevenue) || 0;
                capexAmount += Number(item.capexAmount) || 0;
                compensationAmount += Number(item.compensationAmount) || 0;
            });
            $("#sumRequestNumber").text(data[0].requestNumber);
            $("#sumSubmissionType").text(data[0].submissionType);
            $("#sumSONumbCount").text(SONumberCount)
            $("#sumRevenueAmount").text(`Rp. ${Common.Format.FormatCurrency(revenueAmount)}`);
            $("#sumAdjustmentRevenue").text(`Rp. ${Common.Format.FormatCurrency(adjustmentRevenue)}`);
            $("#sumCapexAmount").text(`Rp. ${Common.Format.FormatCurrency(capexAmount)}`);
            $("#sumCompensationAmount").text(`Rp. ${Common.Format.FormatCurrency(compensationAmount)}`);
            $("#txtRemainingLeadTime").text(data[0].remainingLT);
            $("#txtRemainingApproval").text(data[0].remainingApproval);
        },
        Load: function () {
            this.DetailData();
            this.HistoryData();
        },

    }
}
var Table = {
    Init: function () {
        TableRequestDetail = $("#tblRequestDetail").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "paging": true,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        Table.ExportExcelDetail();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                {
                    data: null,
                    orderable: false,
                    render: function (data, type, full) {
                        var strReturn = "";
                        strReturn = `<button class="btn btn-sm btn-primary btnDownloadAttachment" title="Download Attachment">
                                        <i class="fa-solid fa-download"></i>
                                     </button>`;
                        return strReturn;
                    }
                },
                { data: "soNumber" },
                { data: "siteID" },
                { data: "siteName" },
                { data: "company" },
                { data: "customer" },
                { data: "product" },
                {
                    data: "rfiDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                { data: "categoryCase" },
                { data: "detailCase" },
                { data: "caseRemarks" },
                { data: "riskMitigation" },
                { data: "activityPlan" },
                { data: "picDivision" },
                {
                    data: "activityOwnerName"
                },
                {
                    data: "sacEffectiveDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "hacEndEffectiveDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "adjEndEffectiveDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "endBapsDate", render: function (data) {
                        return Common.Format.ConvertJSONDate(data);
                    }
                },
                {
                    data: "revenueAmount", render: function (data) {
                        return Common.Format.FormatCurrencyToMillion(data);
                    }
                },
                {
                    data: "adjustmentRevenue", render: function (data) {
                        return Common.Format.FormatCurrencyToMillion(data);
                    }
                },
                {
                    data: "capexAmount", render: function (data) {
                        return Common.Format.FormatCurrencyToMillion(data);
                    }
                },
                {
                    data: "compensationAmount", render: function (data) {
                        return Common.Format.FormatCurrencyToMillion(data);
                    }
                }

            ],
            "columnDefs": [
                { "targets": [0, 1, 2, 4, 5, 6, 7, 8, 9, 13, 14, 15, 16, 17, 18], "className": "text-center" },
                { "targets": [19, 20, 21, 22], "className": "text-end" },
            ]
        });

        TableHistory = $("#tblHistoryActivity").DataTable({
            "serverSide": false,
            "filter": true,
            "destroy": true,
            "async": false,
            "paging": true,
            "order": [[4, "desc"]],
            "ordering": false,
            "lengthMenu": [[5, 10, 25, 50], ['5', '10', '25', '50']],
            "buttons": [
                {
                    extend: 'copy',
                    className: 'ar-dt-button-copy',
                    exportOptions: { columns: ':visible' },
                    text: '<i class="fa-regular fa-clone"></i> Copy',
                    titleAttr: 'Copy'
                },
                {
                    text: '<i class="fa-regular fa-file-excel"></i> Excel',
                    titleAttr: 'Export to Excel',
                    className: 'ar-dt-button-excel',
                    action: function (e, dt, node, config) {
                        Table.ExportExcelHistory();
                    }
                },
                {
                    extend: 'colvis',
                    className: 'ar-dt-button-columns',
                    text: '<i class="fa fa-columns"></i> Column',
                    titleAttr: 'Show / Hide Columns'
                }
            ],
            "dom": "<'row'<'col-md-6 col-sm-12'l><'col-md-6 col-sm-12 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-scrollable't>" +
                "<'row'<'col-md-5 col-sm-12'i><'col-md-7 col-sm-12 text-end'p>>",
            "columns": [
                { data: "activity" },
                { data: "status" },
                { data: "approvalRemarks" },
                {
                    data: null,
                    render: function (data, type, row) {
                        return `${row.createdName} (${row.createdBy})`;
                    }
                },
                {
                    data: "createdDate", render: function (data) {
                        return Common.Format.ConvertJSONDateTime(data);
                    }
                }
            ],
            "columnDefs": [
                { "targets": [0, 1, 3, 4], "className": "text-center" },
                { "targets": [2], "className": "text-start" }
            ]
        });
        this.Events();
    },
    Events: function () {
        $('#tblRequestDetail tbody').off("click", ".btnDownloadAttachment").on("click", ".btnDownloadAttachment", function () {
            let table = $('#tblRequestDetail').DataTable();
            let rowData = table.row($(this).closest('tr')).data();
            var filePath = rowData.filePath;
            window.open(apiStorage("RAS", filePath), '_blank');
        });
    },
    ExportExcelDetail: function () {
        const trxStopAccrueID = $("#trxStopAccrueID").val();

        const params = new URLSearchParams();
        if (trxStopAccrueID) {
            params.append("trxStopAccrueID", btoa(trxStopAccrueID));
        }

        const queryString = params.toString();
        window.open(`/Accounting/RAS/StopAccrue/ExportExcelDetail?${queryString}`, '_blank');

    },
    ExportExcelHistory: function () {
        const trxStopAccrueID = $("#trxStopAccrueID").val();

        const params = new URLSearchParams();
        if (trxStopAccrueID) {
            params.append("trxStopAccrueID", btoa(trxStopAccrueID));
        }

        const queryString = params.toString();
        window.open(`/Accounting/RAS/StopAccrue/ExportExcelHistory?${queryString}`, '_blank');


    },
}
var Binding = {
    Decision: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", `/mstStopAccrueApprovalDecision/Status/${StatusID}`);
            $("#Decision").append("<option></option>");
            response.data.forEach(({ decision }) => {
                $("#Decision").append(`<option value="${decision.toLowerCase()}">${decision}</option>`);
            });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    },
    History: async function () {
        try {
            const trxStopAccrueID = $("#trxStopAccrueID").val();
            const response = await apiCall("RAS", `/StopAccrue/GridActivity/${trxStopAccrueID}`);
            TableHistory.clear().rows.add(response.data).draw();
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    },
    Threshold: async function () {
        try {
            const response = await apiCall("RAS", `/StopAccrue/DashboardAmount`);
            const data = response.data[0];
            if (data) {
                $("#txtThreshold").text(`Rp. ${Common.Format.FormatCurrency(data.threshold)}`);
                $("#txtRemaining").text(`Rp. ${Common.Format.FormatCurrency(data.remaining)}`);
            } else {
                $("#txtThreshold").text(`Rp. ${Common.Format.FormatCurrency()}`);
                $("#txtRemaining").text(`Rp. ${Common.Format.FormatCurrency()}`);
            }

            let threshold = data.threshold;
            let remaining = data.remaining;
            let result = threshold - remaining
            let percent = 100 - (result / threshold * 100);

            $("#txtRemainingThreshold").text(percent.toFixed(2) + ' %');

        } catch (error) {
            Common.Alert.Error(error.message);
        }
    }
}

var Select2 = {
    Init: function () {
        $("#Decision").select2({ placeholder: "Select Status", width: "style" });
    }
}
var Transaction = {
    SubmitApproval: async function () {
        let data = this.SetData();
        var spinner = Spinner.Create("#btnSave");
        spinner.start();
        try {
            const response = await apiCall("RAS", "/StopAccrue/Approval/SubmitRequest", "POST", data);
            Common.Alert.Success(response.message, function () {
                window.location.href = "/Accounting/RAS/StopAccrue/Approval";
            });
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        } finally {
            spinner.stop();
        }
    },
    SetData: function () {
        var param = {
            trxStopAccrueID: $("#trxStopAccrueID").val(),
            mstStopAccrueStatusID: StatusID,
            Decision: $("#Decision").val(),
            ApprovalRemarks: $("#ApprovalRemarks").val()
        }
        return param;
    }
}
