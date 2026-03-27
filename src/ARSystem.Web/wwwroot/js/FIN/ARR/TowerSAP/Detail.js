var HeaderID = $("#headerID").val();

$(function () {
    LoadData.Init();
    ButtonOnClick.Init();
});

var ButtonOnClick = {
    Init: function () {
        $('#btnDownloadReceipt').on('click', function () {
            //window.open(apiStorage("ARD", filePath), '_blank');
        });
    }
}

var LoadData = {
    Init: async function () {
        const response = await API.GetData();
        const data = response.data[0];

        $("#txtCompanyInvoice").text(data.companyInvoice);
        $("#txtCustomerInvoice").text(data.customerInvoice);
        $("#txtInvoiceNumber").text(data.invoiceNumber);
        $("#txtPaidDate").text(formatDate(data.paidDate));
        $("#txtReceiptDate").text(formatDate(data.receiptDate));
        $("#txtPICInternal").text(data.picInternal);
        $("#txtPaymentBank").text(data.paymentBank);
        $("#txtDocumentPaymentNo").text(data.documentPaymentNo);
        $("#txtCompanyCode").text(data.companyCode);
        $("#txtDocumentPaymentNo").text(data.documentPaymentNo);
        $("#txtBankName").text(data.bankName);
        $("#txtBankAccountNumber").text(data.bankAccountNumber);
        $("#txtCurrency").text(data.currency);
        $("#txtPaymentDate").text(formatDate(data.paymentDate));
        $("#txtTotalPayment").text(formatAmount(data.totalPayment));
        $("#txtDescription").text(data.description);
        $("#txtARCurrency").text(data.currency);
        $("#txtSubTotal").text(formatAmount(data.subTotal));
        $("#txtDPPAmount").text(formatAmount(data.dppAmount));
        $("#txtVAT").text(formatAmount(data.vat));
        $("#txtIncludePPH").text(formatAmount(data.includePPH));
        $("#txtPPFAmount").text(formatAmount(data.ppfAmount));
        $("#txtPenaltyAfterTax").text(formatAmount(data.penaltyAfterTaxAmount));
        $("#txtDetailAmount").text(formatAmount(data.detailAmount));
        $("#txtPartialPaid").text(formatAmount(data.partialPaid));
        $("#txtBalanceInvoice").text(formatAmount(data.balanceInvoice));
        $("#txtTotalInvoiceIncludeTax").text(formatAmount(data.totalInvoiceIncludeTax));
        $("#txtPaidAmount").text(formatAmount(data.paidAmount));
        $("#txtRounding").text(formatAmount(data.rounding));
        $("#txtWAPU").text(formatAmount(data.wapu));
        $("#txtRTGS").text(formatAmount(data.rtgs));
        $("#txtPenaltyAmount").text(formatAmount(data.penaltyAmount));
        $("#txtExpiredPPN").text(data.expiredPPN);
        $("#txtExpiredPPNAmount").text(formatAmount(data.expiredPPNAmount));
        $("#txtPaymentType").text(data.paymentType);
        $("#txtBalance").text(formatAmount(data.balance));
    }
}

var API = {
    GetData: async function () {
        try {
            var ID = HeaderID
            const response = await apiCall("ARR", "/TowerSAP/Detail", "POST", ID);
            return response;
        } catch (error) {
            Common.Alert.Error(error.cause.errors[0] || error);
        }
    }
}

function formatDate(dateString) {
    if (!dateString) return "-";

    return new Date(dateString)
        .toLocaleDateString("id-ID", {
            day: "2-digit",
            month: "short",
            year: "numeric"
        })
        .replaceAll(" ", "-");
}

function formatAmount(data) {
    if (data == null) return "Rp 0.00";

    return "Rp " + parseFloat(data)
        .toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}