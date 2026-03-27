var chart;
var requestNumberLength;
$(async function () {
    await Control.Init();
});

var Control = {
    Init: async function () {
        await DDL.Init();
        this.Events();
        this.InitDatePicker();
        Chart.Init();
        OnChange.Init();
        this.WatchThemeChanges();
    },
    InitDatePicker: function () {
        $('#fStartDate, #fEndDate').datepicker({
            format: 'dd-M-yyyy',
            autoclose: true,
            todayHighlight: true,
            orientation: 'bottom'
        });

        const endDate = new Date();
        const startDate = new Date();
        startDate.setDate(startDate.getDate() - 100);

        $('#fEndDate').datepicker('setDate', endDate);
        $('#fStartDate').datepicker('setDate', startDate);
    },
    Events: function () {
        $('#btnReset').on('click', function () {
            $("#fReqStatus").val("").trigger("change");
            $("#fDirectorate").val("").trigger("change");
            Control.InitDatePicker();
            $("#cbxReqNumber").prop("checked", false);
            $('input[name="groupBy"][value="Department"]').prop('checked', true);
        });
        $('#btnSearch').on('click', async function () {
            await Transaction.Search();
        });
        $('#cbxReqNumber').on('change', function () {
            if ($(this).is(':checked')) {
                $('#fReqNumber').prop('disabled', false);
            } else {
                $('#fReqNumber').prop('disabled', true);
                $('#fReqNumber').val('').trigger('change');
            }
        });
        $('.btn-success').on('click', function () {
            const exportType = $(this).text().includes('Request Number') ? 'RequestNumber' : 'SONumber';
            Transaction.ExportExcel(exportType);
        });
    },
    WatchThemeChanges: function () {
        const observer = new MutationObserver(function (mutations) {
            Chart.ForceTextColors();
        });

        observer.observe(document.documentElement, {
            attributes: true,
            attributeFilter: ['data-bs-theme', 'data-theme', 'class', 'style'],
            subtree: false
        });

        observer.observe(document.body, {
            attributes: true,
            attributeFilter: ['class', 'data-theme', 'style'],
            subtree: false
        });

        const chartObserver = new MutationObserver(function (mutations) {
            Chart.ForceTextColors();
        });

        const chartContainer = document.getElementById('chartContainer');
        if (chartContainer) {
            chartObserver.observe(chartContainer, {
                childList: true,
                subtree: true
            });
        }

        setInterval(() => {
            Chart.ForceTextColors();
        }, 1000);
    }
};

var OnChange = {
    Init: function () {
        $('#fDirectorate').on('change', async function () {
            await DDL.RequestNumber();
            $("#cbxReqNumber").prop("checked", false);
        });
        $('#fReqStatus').on('change', async function () {
            await DDL.RequestNumber();
            $("#cbxReqNumber").prop("checked", false);
        });
        $('#fStartDate, #fEndDate').on('change', async function () {
            const startDate = $("#fStartDate").val();
            const endDate = $("#fEndDate").val();

            if (startDate && endDate) {
                await DDL.RequestNumber();
                $("#cbxReqNumber").prop("checked", false);
            }
        });
    }
}

var DDL = {
    Init: async function () {
        await this.RequestStatus();
        await this.Directorate();
        await this.RequestNumber();
    },
    RequestStatus: async function () {
        try {
            const response = await apiCall("TBIGSYSDB01_TBGARSystem", "/mstStopAccrueStatus");
            const excludedIds = [1, 5, 7, 14, 15, 17, 18, 19];

            $('#fReqStatus').html('');
            $('#fReqStatus').append('<option value="" selected>All</option>');
            if (response && response.data) {
                response.data.forEach(({ id, status }) => {
                    if (!excludedIds.includes(id)) {
                        $("#fReqStatus").append(`<option value="${id}">${status}</option>`);
                    }
                });
            }
            $("#fReqStatus").select2();
            $('#fReqStatus').val("").trigger('change');
        } catch (e) {
            console.error(e)
        }
    },
    Directorate: async function () {
        try {
            const response = await apiCall("RAS", "/StopAccrue/Directorate");
            $('#fDirectorate').html('');
            if (response && response.data) {
                if (response.data.length === 1) {
                    const item = response.data[0];
                    $('#fDirectorate').append(`<option value="${item.directorateCode}" selected>${item.directorateName}</option>`);
                    $('#fDirectorate').select2({ placeholder: 'Select Directorate', disabled: true });
                }
                else {
                    $('#fDirectorate').append('<option></option>');
                    response.data.forEach(item => {
                        $('#fDirectorate').append(`<option value="${item.directorateCode}">${item.directorateName}</option>`);
                    });
                    $('#fDirectorate').select2({ placeholder: 'Select Directorate' });
                }
                $('#fDirectorate').trigger('change');
            }
        } catch (e) {
            console.error(e)
        }
    },
    RequestNumber: async function () {
        try {
            const directorateCode = $("#fDirectorate").val();
            const RequestStatus = $("#fReqStatus").val();
            const StartDate = $("#fStartDate").val();
            const EndDate = $("#fEndDate").val();

            const params = new URLSearchParams();
            if (directorateCode) {
                params.append("directorateCode", btoa(directorateCode));
            }
            if (RequestStatus) {
                params.append("RequestStatus", btoa(RequestStatus));
            }
            if (StartDate) {
                params.append("StartDate", btoa(unescape(encodeURIComponent(StartDate))));
            }
            if (EndDate) {
                params.append("EndDate", btoa(unescape(encodeURIComponent(EndDate))));
            }

            const queryString = params.toString();
            const response = await apiCall("RAS", `/Dashboard/Dashboard/GetRequestNumber${queryString ? "?" + queryString : ""}`);
            requestNumberLength = response.data.length;
            $('#fReqNumber').html('');
            $('#fReqNumber').append('<option></option>');
            if (response && response.data) {
                response.data.forEach(item => {
                    $('#fReqNumber').append(`<option value="${item.requestNumber}">${item.requestNumber}</option>`);
                });
            }
            $('#fReqNumber').select2({ placeholder: 'Select Request Number' });
            $('#fReqNumber').prop('disabled', true);
        } catch (e) {
            console.error(e)
        }
    }
};

var ThemeHelper = {
    isDarkMode: function () {
        const bodyBg = window.getComputedStyle(document.body).backgroundColor;
        const cardBg = window.getComputedStyle(document.querySelector('.card') || document.body).backgroundColor;

        const isDarkBg = (bgColor) => {
            const rgb = bgColor.match(/\d+/g);
            if (!rgb) return false;
            const brightness = (parseInt(rgb[0]) * 299 + parseInt(rgb[1]) * 587 + parseInt(rgb[2]) * 114) / 1000;
            return brightness < 128;
        };

        return isDarkBg(bodyBg) || isDarkBg(cardBg);
    },
    getChartColors: function () {
        const isDark = this.isDarkMode();
        return {
            textColor: isDark ? '#ffffff' : '#373d3f',
            gridColor: isDark ? '#444444' : '#e0e0e0',
            dataLabelColor: isDark ? '#ffffff' : '#304758',
            tooltipBg: isDark ? '#1a1a1a' : '#ffffff',
            tooltipColor: isDark ? '#ffffff' : '#373d3f'
        };
    }
};

var Chart = {
    Init: function () {
        const colors = ThemeHelper.getChartColors();

        const options = {
            chart: {
                type: 'bar',
                height: 'auto',
                background: 'transparent',
                foreColor: colors.textColor,
                toolbar: {
                    show: true,
                    tools: {
                        download: true,
                        selection: false,
                        zoom: false,
                        zoomin: false,
                        zoomout: false,
                        pan: false,
                        reset: false
                    }
                }
            },
            theme: {
                mode: ThemeHelper.isDarkMode() ? 'dark' : 'light'
            },
            plotOptions: {
                bar: {
                    horizontal: true,
                    borderRadius: 4,
                    barHeight: '70%',
                    dataLabels: {
                        position: 'top'
                    }
                }
            },
            dataLabels: {
                enabled: true,
                offsetX: 30,
                style: {
                    fontSize: '12px',
                    colors: [colors.dataLabelColor],
                    fontWeight: 'bold'
                }
            },
            series: [],
            xaxis: {
                categories: [],
                title: {
                    text: 'Days',
                    style: {
                        fontSize: '14px',
                        fontWeight: 'bold',
                        color: colors.textColor
                    }
                },
                labels: {
                    formatter: function (val) {
                        return val + 'D';
                    },
                    style: {
                        colors: [colors.textColor],
                        fontSize: '12px'
                    }
                }
            },
            yaxis: {
                labels: {
                    style: {
                        fontSize: '12px',
                        colors: [colors.textColor]
                    },
                    maxWidth: 350,
                    offsetX: 0
                }
            },
            colors: ['#4285F4'],
            grid: {
                borderColor: colors.gridColor,
                xaxis: {
                    lines: {
                        show: true
                    }
                },
                padding: {
                    left: 20,
                    right: 30
                }
            },
            tooltip: {
                theme: ThemeHelper.isDarkMode() ? 'dark' : 'light',
                y: {
                    formatter: function (val) {
                        return val + ' days';
                    }
                }
            }
        };

        chart = new ApexCharts(document.querySelector("#chartContainer"), options);
        chart.render();

        setTimeout(() => {
            this.ForceTextColors();
        }, 300);
    },

    Update: function (data, groupBy) {
        if (!chart) {
            this.Init();
        }
        let categories = [];
        let values = [];
        let chartTitle = '';

        if (groupBy === 'Detail') {
            chartTitle = 'Aging Leadtime Detail Case';
            categories = data.map(item => item.detailName);
            values = data.map(item => item.total);
        } else {
            chartTitle = 'Aging Leadtime per-Department';
            const excludedIds = [1, 5, 7, 14, 15, 17, 18, 19];
            const filteredData = data.filter(item => !excludedIds.includes(item.statusID));
            categories = filteredData.map(item => item.statusName);
            values = filteredData.map(item => item.leadTime);
        }

        const dynamicHeight = Math.max(600, categories.length * 50);
        const colors = ThemeHelper.getChartColors();

        chart.updateOptions({
            chart: {
                height: dynamicHeight,
                background: 'transparent',
                foreColor: colors.textColor
            },
            theme: {
                mode: ThemeHelper.isDarkMode() ? 'dark' : 'light'
            },
            xaxis: {
                categories: categories,
                title: {
                    style: {
                        color: colors.textColor
                    }
                },
                labels: {
                    style: {
                        colors: [colors.textColor]
                    }
                }
            },
            yaxis: {
                labels: {
                    style: {
                        colors: [colors.textColor]
                    }
                }
            },
            dataLabels: {
                style: {
                    colors: [colors.dataLabelColor]
                }
            },
            grid: {
                borderColor: colors.gridColor
            },
            tooltip: {
                theme: ThemeHelper.isDarkMode() ? 'dark' : 'light'
            }
        });

        chart.updateSeries([{
            name: 'Leadtime',
            data: values
        }]);

        $('.caption-subject').text(chartTitle);
        const average = values.length > 0 ? Math.round(values.reduce((a, b) => a + b, 0) / values.length) : 0;
        $('.bg-warning h2').text(average);

        setTimeout(() => {
            this.ForceTextColors();
        }, 300);
    },

    UpdateTheme: function () {
        if (!chart) return;

        const colors = ThemeHelper.getChartColors();

        chart.updateOptions({
            chart: {
                foreColor: colors.textColor
            },
            theme: {
                mode: ThemeHelper.isDarkMode() ? 'dark' : 'light'
            },
            xaxis: {
                title: {
                    style: {
                        color: colors.textColor
                    }
                },
                labels: {
                    style: {
                        colors: [colors.textColor]
                    }
                }
            },
            yaxis: {
                labels: {
                    style: {
                        colors: [colors.textColor]
                    }
                }
            },
            dataLabels: {
                style: {
                    colors: [colors.dataLabelColor]
                }
            },
            grid: {
                borderColor: colors.gridColor
            },
            tooltip: {
                theme: ThemeHelper.isDarkMode() ? 'dark' : 'light'
            }
        });

        this.ForceTextColors();
    },

    ForceTextColors: function () {
        const colors = ThemeHelper.getChartColors();
        const textColor = colors.textColor;

        $('#chartContainer text').each(function () {
            $(this).attr('fill', textColor);
            $(this).css('fill', textColor);
        });

        $('#chartContainer .apexcharts-text').each(function () {
            $(this).attr('fill', textColor);
            $(this).css('fill', textColor);
        });

        $('#chartContainer .apexcharts-yaxis-label').each(function () {
            $(this).attr('fill', textColor);
            $(this).css('fill', textColor);
        });

        $('#chartContainer .apexcharts-xaxis-label').each(function () {
            $(this).attr('fill', textColor);
            $(this).css('fill', textColor);
        });

        $('#chartContainer .apexcharts-datalabel').each(function () {
            $(this).attr('fill', textColor);
            $(this).css('fill', textColor);
        });

        $('#chartContainer tspan').each(function () {
            $(this).css('fill', textColor);
        });
    }
};

var Transaction = {
    Search: async function () {
        const directorateCode = $("#fDirectorate").val();
        const RequestStatus = $("#fReqStatus").val();
        const StartDate = $("#fStartDate").val();
        const EndDate = $("#fEndDate").val();
        const reqNumber = $("#fReqNumber").val();
        const groupBy = $('input[name="groupBy"]:checked').val();

        if (!StartDate || !EndDate) {
            Common.Alert.Warning('Please select submission date range');
            return;
        }

        if ($("#cbxReqNumber").prop("checked")) {
            if (!reqNumber) {
                Common.Alert.Warning("Please select Request Number when checkbox is checked.");
                return;
            }
        }

        const params = new URLSearchParams();
        if (directorateCode) {
            params.append("directorateCode", btoa(directorateCode));
        }
        if (RequestStatus) {
            params.append("RequestStatus", btoa(RequestStatus));
        }
        if (StartDate) {
            params.append("StartDate", btoa(unescape(encodeURIComponent(StartDate))));
        }
        if (EndDate) {
            params.append("EndDate", btoa(unescape(encodeURIComponent(EndDate))));
        }
        if (reqNumber) {
            params.append("RequestNumber", btoa(reqNumber));
        }
        if (groupBy) {
            params.append("GroupBy", btoa(groupBy));
        }
        const queryString = params.toString();

        try {
            const response = await apiCall("RAS", `/Dashboard/Dashboard${queryString ? "?" + queryString : ""}`);
            if (response && response.data) {
                Chart.Update(response.data, groupBy);
            }
        } catch (error) {
            console.error('Error fetching dashboard data:', error);
            Common.Alert.Error('Failed to load dashboard data');
        } finally {
        }
    },

    ExportExcel: function (type) {
        const startDate = $('#fStartDate').val();
        const endDate = $('#fEndDate').val();
        const requestStatus = $('#fReqStatus').val();

        if (!startDate || !endDate) {
            Common.Alert.Warning('Please perform search first before exporting');
            return;
        }

        const params = new URLSearchParams({
            startDate: startDate,
            endDate: endDate,
            requestStatus: requestStatus,
            directorate: $('#fDirectorate').val() || '',
            requestNumber: $('#cbxReqNumber').is(':checked') ? $('#fReqNumber').val() || '' : '',
            exportType: type
        });

        const exportUrl = `/Dashboard/StopAccrue/FPAA/ExportExcel?${params.toString()}`;
        window.open(exportUrl, '_blank');
    }
};