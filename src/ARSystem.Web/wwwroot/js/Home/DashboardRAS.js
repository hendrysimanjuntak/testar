$(async function () {
    DashboardRAS.Init();
})

var DashboardRAS = {
    Init: async function () {
        try {
            const response = await apiCall("RAS", `/StopAccrue/DashboardFPAA`);
            let dataArray = response.data;
            if (dataArray) {
                const dataMap = {};
                dataArray.forEach(item => {
                    if (item && item.type) {
                        dataMap[item.type] = item.value;
                    }
                });
                $("#txtFPRequestedMonth").text(dataMap["FPRequestedMonth"] ?? "0");
                $("#txtFPOnProcess").text(dataMap["FPOnProcess"] ?? "0");
                $("#txtFPFinished").text(dataMap["FPOnFinished"] ?? "0");
                $("#txtFPRequested").text(dataMap["FPRequested"] ?? "0");
            } 
        } catch (error) {
            Common.Alert.Error(error?.cause?.errors[0] || error);
        }
    }
}