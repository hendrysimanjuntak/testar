let DetailData = null;
let isManualEditTotalAmount = false;

$(async function () {
    const url = new URL(window.location.href);
    const id = url.searchParams.get("id");
    const type = url.searchParams.get("type") || "create";

    if (!id) {
        showError("Invalid request");
        return;
    }

    applyDocumentUI(type);
    await loadDetail(id);

    $("#btnRecalculate").on("click", function () {
        if (isManualEditTotalAmount) return;
        recalculate();
    });

    $("#btnEditTotalAmount").on("click", function () {
        const input = $("#TotalAmount");
        const btn = $(this);
        const icon = btn.find("i");

        if (input.prop("readonly")) {
            isManualEditTotalAmount = true;
            input.prop("readonly", false);
            requestAnimationFrame(() => input.focus());

            icon.removeClass("bx-edit").addClass("bx-revision");

            btn.removeClass("btn-primary")
                .addClass("btn-light");
        } else {
            isManualEditTotalAmount = false;
            input.prop("readonly", true);

            icon.removeClass("bx-revision").addClass("bx-edit");

            btn.removeClass("btn-light")
                .addClass("btn-primary");
        }
    });



    $("#btnBackDetail").on("click", function (e) {
        e.preventDefault();
        window.location.href = "/RevenueAssurance/FTTH/MRCXL";
    });
});

async function loadDetail(id) {
    try {
        showPreloader();

        const res = await apiCall("RA", "/FTTH/MRCXL/Summary", "POST", { Id: id });
        const data = Array.isArray(res.data) && res.data.length ? res.data[0] : null;

        if (!data) {
            hidePreloader();
            showWarning("Data not found");
            return;
        }

        DetailData = data;
        bindHeader(data);
        bindEditable(data);
        calculateTotal();

        TableSummaryHomepass.Init();
        hidePreloader();
        loadHomepassDetail(data.soNumber);
    } catch {
        hidePreloader();
        showError("Failed to load detail");
    }
}

async function loadHomepassDetail(soNumber) {
    try {
        const res = await apiCall(
            "RA",
            "/FTTH/MRCXL/HomepassDetail",
            "POST",
            { SONumber: soNumber }
        );

        const list = Array.isArray(res.data) ? res.data : [];
        TableSummaryHomepass.BindData(list);
    } catch {
        showError("Failed to load homepass detail");
    }
}

var TableSummaryHomepass = {
    Init: function () {
        tblSummaryHomepass = $("#tblSummaryHomepass").DataTable({
            destroy: true,
            searching: true,
            ordering: false,
            paging: true,
            scrollX: true,
            autoWidth: false,
            data: [],
            columns: [
                { data: "homepassId", title: "Homepass ID" },
                { data: "clusterName", title: "Cluster Name" },
                { data: "regional", title: "Regional" },
                { data: "city", title: "City" },
                { data: "connectedDate", title: "Connected Date" },
                { data: "dismantledDate", title: "Dismantled Date" }
            ],
            columnDefs: [
                { targets: "_all", className: "text-center" }
            ],
            language: {
                emptyTable: "No Homepass data available"
            },
            dom:
                "<'row'<'col-md-6'l><'col-md-6 text-end'<'d-flex flex-column align-items-end'<'dt-buttons-wrap mb-2'B><f>>>>" +
                "r<'table-responsive-custom't>" +
                "<'row'<'col-md-5'i><'col-md-7 text-end'p>>",
            buttons: [
                {
                    extend: "copy",
                    className: "btn btn-secondary",
                    text: '<i class="bx bx-copy"></i> Copy'
                },
                {
                    className: "btn btn-success",
                    text: '<i class="bx bx-spreadsheet"></i> Excel',
                    action: function () {
                        TableSummaryHomepass.ExportExcel();
                    }
                },
                {
                    extend: "colvis",
                    className: "btn btn-info",
                    text: '<i class="bx bx-columns"></i> Column'
                }
            ]
        });
    },

    BindData: function (data) {
        if (!tblSummaryHomepass) return;
        tblSummaryHomepass.clear();
        tblSummaryHomepass.rows.add(data || []);
        tblSummaryHomepass.draw();
    },

    ExportExcel: async function () {
        try {
            if (!DetailData || !DetailData.id) {
                showError("Invalid detail data");
                return;
            }

            const blob = await apiCallBlob(
                "RA",
                "/FTTH/MRCXL/ExportExcelDetail",
                "POST",
                { Id: DetailData.id }
            );

            const url = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = "Homepass Summary.xlsx";
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(url);
        } catch {
            showError("Export Homepass failed");
        }
    }
};

async function recalculate() {
    if (isManualEditTotalAmount) return;

    const payload = {
        Id: DetailData.id,
        SONumber: DetailData.soNumber,
        Term: DetailData.term,
        DGName: DetailData.dgName,
        TotalConnected: parseFloat($("#TotalConnected").val().replace(/,/g, "")) || 0,
        TotalRevoke: parseFloat($("#TotalRevoke").val().replace(/,/g, "")) || 0
    };

    const res = await apiCall("RA", "/FTTH/MRCXL/Recalculate", "POST", payload);

    if (!res || !res.data) return;

    const d = res.data;

    $("#TotalAmount").val(formatUS(d.totalAmount));

    $("#Tier1AmountDetail").text(formatUS(d.tier1Amount));
    $("#Tier2AmountDetail").text(formatUS(d.tier2Amount));
}


function calculateTotal() {
    if (isManualEditTotalAmount) return;
    $("#TotalAmount").val(formatUS(DetailData.totalAmount));
}

function applyDocumentUI(type) {
    $("#DocumentRESlip").hide().removeClass("d-flex");
    $("#InputRESlip").hide();
    $("#btnRemoveRESlip").hide();

    $("#DocumentRekonsiliasi").hide().removeClass("d-flex");
    $("#InputRekonsiliasi").hide();
    $("#btnRemoveRekonsiliasi").hide();

    $("#rowbtnrecalculate").hide();
    $("#btnRecalculate").prop("disabled", true);

    $("#btnEditTotalAmount")
        .addClass("d-none")
        .prop("disabled", true);

    $("#TotalAmount").prop("readonly", true);

    setInputEditable(false);

    if (type === "create") {
        $("#InputRESlip").show();
        $("#InputRekonsiliasi").show();

        $("#rowbtnrecalculate").show();
        $("#btnRecalculate").prop("disabled", false);

        $("#TotalAmount").prop("readonly", false);

        setInputEditable(true);
    }

    if (type === "rejected") {
        $("#DocumentRESlip").show().addClass("d-flex");
        $("#btnRemoveRESlip").show();

        $("#DocumentRekonsiliasi").show().addClass("d-flex");
        $("#btnRemoveRekonsiliasi").show();

        $("#rowbtnrecalculate").show();
        $("#btnRecalculate").hide();

        $("#btnEditTotalAmount")
            .removeClass("d-none btn-light")
            .addClass("btn-primary")
            .prop("disabled", false)
            .find("i")
            .removeClass("fa-rotate-left")
            .addClass("fa-edit");

        setInputEditable(false);
    }

    if (type === "waiting") {
        $("#DocumentRESlip").show().addClass("d-flex");
        $("#DocumentRekonsiliasi").show().addClass("d-flex");

        $("#btnsSubmitDetail").hide();
        $("#btnRecalculate").hide();

        setInputEditable(false);
    }
}


function bindHeader(d) {
    $("#SONumberDetail").text(d.soNumber);
    $("#DeploymentGroupDetail").text(d.dgName);
    $("#TermDetail").text(d.term);
    $("#Tier1UpperLimitDetail").text(formatUS(d.tiering2Limit));
    $("#Tier1BasePriceDetail").text(formatUS(d.tiering1BasePrice));
    $("#Tier1MultiplierDetail").text(Number(d.tiering1).toFixed(2));
    $("#Tier1AmountDetail").text(formatUS(d.tiering1Amount));
    $("#Tier2BasePriceDetail").text(formatUS(d.tiering2BasePrice));
    $("#Tier2MultiplierDetail").text(Number(d.tiering2).toFixed(2));
    $("#Tier2AmountDetail").text(formatUS(d.tiering2Amount));
    $("#MinimumCommitterDetail").text(Number(d.minimumCommitment).toFixed(2));
    $("#HomeConnectedPercentDetail").text(Number(d.percentageHomeConnected).toFixed(2));
}

function bindEditable(d) {
    $("#TotalHomepass").val(d.totalHomepass);
    $("#TotalConnected").val(d.totalConnected);
    $("#TotalRevoke").val(0);
    $("#TotalDismantle").val(0);
    $("#ReSlipNumber").val(d.RESlipNumber);
}

function formatUS(val) {
    if (val === null || val === undefined) return "-";
    return new Intl.NumberFormat("en-US", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(val);
}

function showPreloader() {
    $("#preloader").show();
}

function hidePreloader() {
    $("#preloader").fadeOut();
}

function showError(msg) {
    Swal.fire("Error", msg, "error");
}

function showWarning(msg) {
    Swal.fire("Warning", msg, "warning");
}

function setInputEditable(isEditable) {
    $("#TotalHomepass").prop("readonly", !isEditable);
    $("#TotalConnected").prop("readonly", !isEditable);
    $("#TotalRevoke").prop("readonly", !isEditable);
    $("#TotalDismantle").prop("readonly", !isEditable);
    $("#ReSlipNumber").prop("readonly", !isEditable);
}
