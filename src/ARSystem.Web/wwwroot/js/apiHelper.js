/**
 * Helper serbaguna untuk AJAX call dari dalam ASP.NET Core MVC View.
 * Otomatis menyertakan Anti-Forgery Token untuk keamanan.
 *
 * PENTING: Variabel global API_URLS harus sudah didefinisikan di View (.cshtml)
 * oleh server-side rendering.
 *
 * @param {'RAS' | 'RA' | 'BAPS'} apiType - Kunci modul API (contoh: 'RAS').
 * @param {string} endpoint - Endpoint spesifik (contoh: '/invoices/123').
 * @param {string} [method='GET'] - Metode HTTP.
 * @param {object|null} [data=null] - Body data untuk dikirim.
 * @returns {Promise<any>}
 */
let normalizedApiUrls = {};
if (typeof API_URLS !== 'undefined') {
    for (const key in API_URLS) {
        if (API_URLS.hasOwnProperty(key)) {
            normalizedApiUrls[key.toLowerCase()] = API_URLS[key];
        }
    }
}
async function apiCall(apiType, endpoint, method = 'GET', data = null) {
    // Validasi bahwa konfigurasi dari server sudah tersedia
    if (typeof API_URLS === 'undefined') {
        throw new Error('Konfigurasi API_URLS tidak ditemukan. Pastikan sudah di-render dari Razor View.');
    }

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) {
        throw new Error("Tipe API tidak valid:" +  apiType);
    }

    const fullUrl = baseUrl + endpoint;
    const upperCaseMethod = method.toUpperCase();

    const headers = {
        'Accept': 'application/json'
    };

    // Konfigurasi dasar fetch
    const config = {
        method: upperCaseMethod,
        headers: headers,
        // "credentials: 'include'" biasanya tidak diperlukan jika API berada di domain yang sama,
        // karena browser akan otomatis mengirim cookie. Namun, menambahkannya tidak masalah.
        credentials: 'include'
    };

    // Untuk metode selain GET, kita perlu mengirim Content-Type dan Anti-Forgery Token
    if (upperCaseMethod !== 'GET') {
        if (data && data instanceof FormData) {
            config.body = data;
        } else if (data) {
            // Jika data bukan FormData, set Content-Type menjadi 'application/json'
            headers['Content-Type'] = 'application/json';

            // Ambil Anti-Forgery Token dari form
            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            if (tokenInput) {
                headers['RequestVerificationToken'] = tokenInput.value;
            } else {
                console.warn('Anti-Forgery Token tidak ditemukan. Request non-GET mungkin akan ditolak oleh server.');
            }

            // Jika data bukan FormData, lakukan JSON.stringify
            config.body = JSON.stringify(data);
        }
    }

    try {
        const response = await fetch(fullUrl, config);
        if (!response.ok) {
            let errorData;
            try {
                errorData = await response.json();
            }
            catch (e) {
                errorData = { message: await response.text() };
            }
            throw new Error(errorData.message || `HTTP error! Status: ${response.status}`);
        }

        if (response.status === 204) {
            return null;
        }

        return await response.json();
    } catch (error) {
        console.error("API call ke " + fullUrl + " gagal: " + error.message);
        throw error;
    }

}

function apiStorage(apiType, filePath) { //disini
    if (typeof API_URLS === 'undefined') {
        throw new Error('Konfigurasi API_URLS tidak ditemukan. Pastikan sudah di-render dari Razor View.');
    }

    apiType = apiType.toLowerCase();
    const baseUrl = normalizedApiUrls[apiType];
    if (!baseUrl) {
        throw new Error("Tipe API tidak valid:" + apiType);
    }
    const origin = new URL(baseUrl).origin;
    return `${origin}/storage${filePath}`;
}

function buildUrl(base, path, isdownload) {
    if (isdownload) {
        path = `storage/${path}`;
    }

    try {
        return new URL(path, base).toString();
    } catch (e) {
        const b = base.replace(/\/$/, '');
        const p = path.replace(/^\//, '');
        return b + '/' + p;
    }
}

function openUrl(base, path, isdownload = false) {
    const url = buildUrl(base, path, isdownload);
    window.open(url, '_blank', 'noopener,noreferrer');
}
function downloadUrl(base, path) {
    const url = buildUrl(base, path, true);

    const link = document.createElement('a');
    link.href = url;
    link.download = '';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}