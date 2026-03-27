var Common = {
    Format: {
        ConvertJSONDate: function (value) {
            if (!value || value === "null" || value === "NaN") return "";

            var dt = new Date(value);

            if (isNaN(dt.getTime())) return "";
            var month = "";
            switch (dt.getMonth() + 1) {
                case 1:
                    month = "Jan";
                    break;
                case 2:
                    month = "Feb";
                    break;
                case 3:
                    month = "Mar";
                    break;
                case 4:
                    month = "Apr";
                    break;
                case 5:
                    month = "May";
                    break;
                case 6:
                    month = "Jun";
                    break;
                case 7:
                    month = "Jul";
                    break;
                case 8:
                    month = "Aug";
                    break;
                case 9:
                    month = "Sep";
                    break;
                case 10:
                    month = "Oct";
                    break;
                case 11:
                    month = "Nov";
                    break;
                case 12:
                    month = "Dec";
                    break;
            }
            return ((parseInt(dt.getDate()) < 10) ? "0" + dt.getDate() : dt.getDate()) + "-" + month + "-" + dt.getFullYear();
        },
        ConvertJSONDateTimeComplete: function (value) {
            if (value === null) return "-";
            var dt = new Date(value);
            var month = "";
            switch (dt.getMonth() + 1) {
                case 1:
                    month = "January";
                    break;
                case 2:
                    month = "February";
                    break;
                case 3:
                    month = "March";
                    break;
                case 4:
                    month = "April";
                    break;
                case 5:
                    month = "May";
                    break;
                case 6:
                    month = "June";
                    break;
                case 7:
                    month = "July";
                    break;
                case 8:
                    month = "August";
                    break;
                case 9:
                    month = "September";
                    break;
                case 10:
                    month = "October";
                    break;
                case 11:
                    month = "November";
                    break;
                case 12:
                    month = "December";
                    break;
            }
            return ((parseInt(dt.getDate()) < 10) ? "0" + dt.getDate() : dt.getDate()) + "-" + month + "-" + dt.getFullYear() + " " + ((parseInt(dt.getHours()) < 10) ? "0" + dt.getHours() : dt.getHours()) + ":" + ((parseInt(dt.getMinutes()) < 10) ? "0" + dt.getMinutes() : dt.getMinutes()) + ":" + ((parseInt(dt.getSeconds()) < 10) ? "0" + dt.getSeconds() : dt.getSeconds());
        },
        ConvertJSONDateTimeCompleteCustom: function (value) {
            if (value === null) return "";
            var dt = new Date(value);
            var month = "";
            switch (dt.getMonth() + 1) {
                case 1:
                    month = "January";
                    break;
                case 2:
                    month = "February";
                    break;
                case 3:
                    month = "March";
                    break;
                case 4:
                    month = "April";
                    break;
                case 5:
                    month = "May";
                    break;
                case 6:
                    month = "June";
                    break;
                case 7:
                    month = "July";
                    break;
                case 8:
                    month = "August";
                    break;
                case 9:
                    month = "September";
                    break;
                case 10:
                    month = "October";
                    break;
                case 11:
                    month = "November";
                    break;
                case 12:
                    month = "December";
                    break;
            }
            return ((parseInt(dt.getDate()) < 10) ? "0" + dt.getDate() : dt.getDate()) + " " + month + " " + dt.getFullYear() + " - " + ((parseInt(dt.getHours()) < 10) ? "0" + dt.getHours() : dt.getHours()) + ":" + ((parseInt(dt.getMinutes()) < 10) ? "0" + dt.getMinutes() : dt.getMinutes());
        },
        ConvertJSONDateTime: function (value) {
            if (value === null) return "";
            var dt = new Date(value);
            var month = "";
            switch (dt.getMonth() + 1) {
                case 1:
                    month = "Jan";
                    break;
                case 2:
                    month = "Feb";
                    break;
                case 3:
                    month = "Mar";
                    break;
                case 4:
                    month = "Apr";
                    break;
                case 5:
                    month = "May";
                    break;
                case 6:
                    month = "Jun";
                    break;
                case 7:
                    month = "Jul";
                    break;
                case 8:
                    month = "Aug";
                    break;
                case 9:
                    month = "Sep";
                    break;
                case 10:
                    month = "Oct";
                    break;
                case 11:
                    month = "Nov";
                    break;
                case 12:
                    month = "Dec";
                    break;
            }
            return ((parseInt(dt.getDate()) < 10) ? "0" + dt.getDate() : dt.getDate()) + "-" + month + "-" + dt.getFullYear() + " " + ((parseInt(dt.getHours()) < 10) ? "0" + dt.getHours() : dt.getHours()) + ":" + ((parseInt(dt.getMinutes()) < 10) ? "0" + dt.getMinutes() : dt.getMinutes());
        },
        CommaSeparation: function (yourNumber) {
            //Seperates the components of the number
            // Set the parameter to string, to enable replace functionality (replace won't work on float / int)
            var temp = yourNumber + "";
            var value = parseFloat(temp.replace(/,/g, ""));
            if (value != "" && !isNaN(value)) {
                var n = parseFloat(value).toFixed(2).toString().split(".");
                //Comma-fies the first part
                n[0] = n[0].replace(/\B(?=(\d{3})+(?!\d))/g, ".");
                //Combines the two sections
                return n.join(",");
            } else {
                return "0.00";
            }
        },
        CommaSeparationUS: function (yourNumber) {
            var temp = yourNumber + "";
            var value = parseFloat(temp.replace(/,/g, ""));

            if (value !== "" && !isNaN(value)) {
                var n = parseFloat(value).toFixed(2).toString().split(".");
                // Format ribuan → pakai koma
                n[0] = n[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                // Gabungkan integer + decimal → desimal pakai titik
                return n.join(".");
            } else {
                return "0.00";
            }
        },
        CommaSeparationCustomDecimalPoint: function (yourNumber, decimalPlace) {
            //Seperates the components of the number
            // Set the parameter to string, to enable replace functionality (replace won't work on float / int)
            var temp = yourNumber + "";
            var value = parseFloat(temp.replace(/,/g, ""));
            if (value != "" && !isNaN(value)) {
                var n = parseFloat(value).toFixed(decimalPlace).toString().split(".");
                //Comma-fies the first part
                n[0] = n[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                //Combines the two sections
                return n.join(".");
            } else {
                return "0.00";
            }
        },
        CommaSeparationRemoveDecimalPoint: function (yourNumber) {
            var temp = yourNumber + "";
            var value = parseFloat(temp.replace(/,/g, ""));
            if (value != "" && !isNaN(value)) {
                var n = parseFloat(value).toString().split(".");
                return n[0].replace(/\B(?=(\d{3})+(?!\d))/g, ",");
            } else {
                return "0";
            }
        },
        Terbilang: function (number, currency) {
            var numberSplit = parseFloat(number).toFixed(2).toString().split('.');
            var a = numberSplit[0];
            var b = numberSplit[1];
            if (b == undefined)
                b = 0;
            if (currency == undefined)
                currency = 'IDR'

            if (currency == 'IDR')
                currency = 'Rupiah';
            else
                currency = 'Dolar';
            return Common.Format.TerbilangBeforeComma(a) + " " + Common.Format.TerbilangAfterComma(b) + '' + currency;
        },
        TerbilangBeforeComma: function (a) {
            var bilangan = ['', 'Satu', 'Dua', 'Tiga', 'Empat', 'Lima', 'Enam', 'Tujuh', 'Delapan', 'Sembilan', 'Sepuluh', 'Sebelas'];

            // 1 - 11
            if (a < 12) {
                var kalimat = bilangan[a];
            }
            // 12 - 19
            else if (a < 20) {
                var kalimat = bilangan[a - 10] + ' Belas';
            }
            // 20 - 99
            else if (a < 100) {
                var utama = a / 10;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 10;
                var kalimat = bilangan[depan] + ' Puluh ' + bilangan[belakang];
            }
            // 100 - 199
            else if (a < 200) {
                var kalimat = 'Seratus ' + Common.Format.TerbilangBeforeComma(a - 100);
            }
            // 200 - 999
            else if (a < 1000) {
                var utama = a / 100;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 100;
                var kalimat = bilangan[depan] + ' Ratus ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            // 1,000 - 1,999
            else if (a < 2000) {
                var kalimat = 'Seribu ' + Common.Format.TerbilangBeforeComma(a - 1000);
            }
            // 2,000 - 9,999
            else if (a < 10000) {
                var utama = a / 1000;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 1000;
                var kalimat = bilangan[depan] + ' Ribu ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            // 10,000 - 99,999
            else if (a < 100000) {
                var utama = a / 100;
                var depan = parseInt(String(utama).substr(0, 2));
                var belakang = a % 1000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Ribu ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            // 100,000 - 999,999
            else if (a < 1000000) {
                var utama = a / 1000;
                var depan = parseInt(String(utama).substr(0, 3));
                var belakang = a % 1000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Ribu ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            // 1,000,000 - 	99,999,999
            else if (a < 100000000) {
                var utama = a / 1000000;
                var depan = parseInt(String(utama).substr(0, 4));
                var belakang = a % 1000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Juta ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 1000000000) {
                var utama = a / 1000000;
                var depan = parseInt(String(utama).substr(0, 4));
                var belakang = a % 1000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Juta ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 10000000000) {
                var utama = a / 1000000000;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 1000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Milyar ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 100000000000) {
                var utama = a / 1000000000;
                var depan = parseInt(String(utama).substr(0, 2));
                var belakang = a % 1000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Milyar ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 1000000000000) {
                var utama = a / 1000000000;
                var depan = parseInt(String(utama).substr(0, 3));
                var belakang = a % 1000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Milyar ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 10000000000000) {
                var utama = a / 10000000000;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 10000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Triliun ' + Common.Format.TerbilangBeforeComma(belakang);
            }
            else if (a < 100000000000000) {
                var utama = a / 1000000000000;
                var depan = parseInt(String(utama).substr(0, 2));
                var belakang = a % 1000000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Triliun ' + Common.Format.TerbilangBeforeComma(belakang);
            }

            else if (a < 1000000000000000) {
                var utama = a / 1000000000000;
                var depan = parseInt(String(utama).substr(0, 3));
                var belakang = a % 1000000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Triliun ' + Common.Format.TerbilangBeforeComma(belakang);
            }

            else if (a < 10000000000000000) {
                var utama = a / 1000000000000000;
                var depan = parseInt(String(utama).substr(0, 1));
                var belakang = a % 1000000000000000;
                var kalimat = Common.Format.TerbilangBeforeComma(depan) + ' Kuadriliun ' + Common.Format.TerbilangBeforeComma(belakang);
            }

            var pisah = kalimat.split(' ');
            var full = [];
            for (var i = 0; i < pisah.length; i++) {
                if (pisah[i] != "") { full.push(pisah[i]); }
            }
            return full.join(' ');
        },
        TerbilangAfterComma: function (b) {
            var fullKoma = [];
            if (b == 0)
                return "";
            else {
                var bilanganKoma = ['', 'Satu', 'Dua', 'Tiga', 'Empat', 'Lima', 'Enam', 'Tujuh', 'Delapan', 'Sembilan', 'Sepuluh', 'Sebelas'];

                // 1 - 11
                if (b < 12) {
                    var kalimat = bilanganKoma[b];
                    fullKoma.push(kalimat);
                }
                // 12 - 19
                else if (b < 20) {
                    var kalimat = bilanganKoma[b - 10] + ' Belas';
                    fullKoma.push(kalimat);

                }
                // 20 - 99
                else if (b < 100) {
                    var utama = b / 10;
                    var depan = parseInt(String(utama).substr(0, 1));
                    var belakang = b % 10;
                    var kalimat = bilanganKoma[depan] + ' Puluh ' + bilanganKoma[belakang];
                    fullKoma.push(kalimat);

                }
                return fullKoma.join(' ');
            }
        },
        FormatCurrency: function (value) {
            if (value == null) return "0.00";
            let numeric = parseFloat(String(value).replace(/,/g, ""));
            if (!isNaN(numeric)) {
                return Common.Format.CommaSeparation(numeric);
            } else {
                return "0.00";
            }
        },
        FormatCurrencyToBillion: function (value) {
            if (value == null) return "0";

            let numeric = parseFloat(String(value).replace(/,/g, ""));
            if (!isNaN(numeric)) {
                let billionValue = numeric / 1_000_000_000;
                billionValue = Math.round(billionValue * 1000) / 1000;

                return billionValue.toLocaleString('id-ID', {
                    minimumFractionDigits: 0,
                    maximumFractionDigits: 0
                });
            } else {
                return "0";
            }
        },
        FormatCurrencyToMillion: function (value) {
            if (value == null) return "0.000";

            let numeric = parseFloat(String(value).replace(/,/g, ""));

            if (!isNaN(numeric)) {
                let billionValue = numeric / 1_000_000;
                let formatted = billionValue.toFixed(3);
                return Common.Format.CommaSeparation(formatted);
            } else {
                return "0.000";
            }
        },
        CommaSeparationOnly: function (yourNumber) {
            var temp = yourNumber + "";
            var value = parseFloat(temp.replace(/,/g, ""));
            if (value != "" && !isNaN(value)) {
                var n = 0;
                n = value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
                return n;
            } else {
                return "0";
            }
        },
        ConvertToDecimal: function (yourStringNumber) {
            if (yourStringNumber == "") return 0;
            const decimalString = yourStringNumber.replace(/,/g, '');
            const decimalNumber = parseFloat(decimalString);
            return decimalNumber;
        },
        ConvertIndonesiaDateTime: function (value) {
            if (value === null) return "";
            var dt = new Date(value);
            var month = "";
            switch (dt.getMonth() + 1) {
                case 1:
                    month = "Januari";
                    break;
                case 2:
                    month = "Februari";
                    break;
                case 3:
                    month = "Maret";
                    break;
                case 4:
                    month = "April";
                    break;
                case 5:
                    month = "Mei";
                    break;
                case 6:
                    month = "Juni";
                    break;
                case 7:
                    month = "Juli";
                    break;
                case 8:
                    month = "Agustus";
                    break;
                case 9:
                    month = "September";
                    break;
                case 10:
                    month = "Oktober";
                    break;
                case 11:
                    month = "November";
                    break;
                case 12:
                    month = "Desember";
                    break;
            }
            return ((parseInt(dt.getDate()) < 10) ? "0" + dt.getDate() : dt.getDate()) + " " + month + " " + dt.getFullYear();
        },
        FormatToApiDate: function (dateStr) {
            if (!dateStr) return null;

            // Contoh input: "18-Nov-25"
            const months = {
                Jan: "01", Feb: "02", Mar: "03", Apr: "04", May: "05", Jun: "06",
                Jul: "07", Aug: "08", Sep: "09", Oct: "10", Nov: "11", Dec: "12"
            };

            const parts = dateStr.split("-");
            if (parts.length !== 3) return null;

            const [day, mon, year] = parts;

            const fullYear = year.length === 2 ? "20" + year : year; // "25" → "2025"

            return `${fullYear}-${months[mon]}-${day.padStart(2, "0")}`;
        }
    },
    Alert: {
        Success: function (sa_message, callback) {
            Swal.fire({
                title: "Success!",
                icon: "success",
                text: sa_message,
                allowOutsideClick: false,
            }).then((result) => {
                if (result.isConfirmed && typeof callback === 'function') {
                    callback();
                }
            });
        },
        Error: function (sa_message) {
            Swal.fire({
                title: "Something Wrong!",
                icon: "error",
                text: sa_message,
                allowOutsideClick: false,
            });
        },
        Confirm: function (sa_message, title, callback) {
            Swal.fire({
                title: title,
                html: sa_message,
                icon: 'warning',
                reverseButtons: true,
                confirmButtonColor: '#3085d6',
                cancelButtonColor: '#aaa',
                confirmButtonText: 'Yes',
                cancelButtonText: 'No',
                showCancelButton: true,
                allowOutsideClick: false,
            }).then((result) => {
                callback(result.isConfirmed);
            });
        },
        Warning: function (sa_message) {
            Swal.fire({
                icon: 'warning',
                title: '',
                text: sa_message,
                allowOutsideClick: true,
                confirmButtonColor: '#f0ad4e'
            });
        }

    }
}

var Spinner = {
    Create: function (btn, color = 'white') {
        const $btn = typeof btn === 'string' ? document.querySelector(btn) : btn;

        if (!$btn) throw new Error('Button element not found.');

        const type = 'border';
        const size = 'sm';
        const loadingText = '';
        const btnText = $btn.innerHTML;

        const spinnerHTML = `<span class="spinner-${type} spinner-${type}-${size} text-${color}" role="status" aria-hidden="true"></span> ${loadingText}`;

        let isLoading = false;

        return {
            start: function () {
                if (isLoading) return;
                $btn.disabled = true;
                $btn.innerHTML = spinnerHTML;
                isLoading = true;
            },
            stop: function () {
                if (!isLoading) return;
                $btn.disabled = false;
                $btn.innerHTML = btnText;
                isLoading = false;
            }
        };
    }
};

