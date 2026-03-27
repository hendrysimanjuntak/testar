$(function () {
    const urlParams = new URLSearchParams(window.location.search);
    const encrypted = urlParams.get("param");
    const type = urlParams.get("type");

    if (!encrypted) {
        Swal.fire({
            title: "Error",
            text: "Missing parameter data!",
            icon: "error",
            confirmButtonColor: "#696cff"
        });
        return;
    }

    try {
        window.DetailData = JSON.parse(decodeURIComponent(atob(encrypted)));

        fillDetail(DetailData);

        handlePageType(type);

    } catch (err) {
        Swal.fire({
            title: "Error",
            text: "Failed to decode data!",
            icon: "error",
            confirmButtonColor: "#696cff"
        });
        console.error(err);
    }
});

function fillDetail(data) {
    $("#SONumberDetail").text(data.soNumber || "-");
    $("#CustomerWOIDDetail").text(data.customerWOID || "-");
    $("#TBIGWOIDDetail").text(data.woid || "-");
    $("#HomepassIDDetail").text(data.homepassID || "-");

    $("#StartLeaseDetail").text(FormatDate(data.startLeaseDate));
    $("#EndLeaseDetail").text(FormatDate(data.endLeaseDate));
    $("#ApprovalStatusDetail").html(getStatusBadge(data.approvalStatus));

}

function FormatDate(dateStr) {
    if (!dateStr) return "-";
    const d = new Date(dateStr);
    if (isNaN(d)) return "-";
    const year = d.getFullYear();
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

function getStatusBadge(status) {
    if (!status) return "-";
    if (status === "Approved") return `<span class="badge bg-label-success">Approved</span>`;
    if (status === "Waiting Approved") return `<span class="badge bg-label-warning">Waiting</span>`;
    if (status === "Rejected") return `<span class="badge bg-label-danger">Rejected</span>`;
    return `<span class="badge bg-label-secondary">${status}</span>`;
}

function handlePageType(type) {
    const params = {
        SoNumber: window.DetailData?.soNumber || null,
        CustomerWoId: window.DetailData?.customerWOID || null
    };

    $("#loadingOverlay").show();

    if (type === "approved") {
        $("#SummarySection").show();
        $("#btnBackDetailApproval").on("click", function () {
            window.location.href = "/RevenueAssurance/FTTH/DocumentVerification";
        });
        tblSummaryApproved.Load(params).finally(() => $("#loadingOverlay").hide());
    }
    else if (type === "waiting") {
        $("#SummaryWaitingSection").show();
        $("#btnBackDetailWaiting").on("click", function () {
            window.location.href = "/RevenueAssurance/FTTH/DocumentVerification";
        });
        tblSummaryWaiting.Load(params).finally(() => $("#loadingOverlay").hide());
    } else {
        $("#loadingOverlay").hide();
    }
}


function fillLogModal(data) {
    $("#SONumberLog").text(data.soNumber || "-");
    $("#CustomerWOIDLog").text(data.customerWOID || "-");
}

$("#btnLog").on("click", function () {
    fillLogModal(DetailData);
    $('#mdlLog').modal('show');

    const params = {
        SoNumber: DetailData.soNumber,
        CustomerWoId: DetailData.customerWOID
    };
    TableLogApproval.Load(params);
    TableLogDocument.Load(params);
});