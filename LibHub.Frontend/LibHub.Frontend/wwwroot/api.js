// api.js
export const API = {
    USERS: "http://localhost:5101/api",
    BOOKS: "http://localhost:5102/api",
    LOANS: "http://localhost:5103/api",
};

// KHÔNG lưu lâu: dùng sessionStorage. Đồng thời dọn rác localStorage cũ (nếu có).
(function clearLegacy() {
    if (localStorage.getItem("libhub.token") || localStorage.getItem("libhub.session")) {
        localStorage.removeItem("libhub.token");
        localStorage.removeItem("libhub.session");
    }
})();

export function getToken() {
    return sessionStorage.getItem("libhub.token");
}
export function getProfile() {
    const raw = sessionStorage.getItem("libhub.session");
    return raw ? JSON.parse(raw) : null;
}
export function saveSession(profile, token) {
    sessionStorage.setItem("libhub.session", JSON.stringify(profile));
    sessionStorage.setItem("libhub.token", token);
}
export function clearSession() {
    sessionStorage.removeItem("libhub.session");
    sessionStorage.removeItem("libhub.token");
}

export async function api(url, method = "GET", body) {
    const headers = { "Content-Type": "application/json" };
    const t = getToken();
    if (t) headers["Authorization"] = "Bearer " + t;

    const res = await fetch(url, { method, headers, body: body ? JSON.stringify(body) : undefined });
    if (!res.ok) throw new Error(await res.text() || res.statusText);
    const ct = res.headers.get("content-type") || "";
    return ct.includes("application/json") ? res.json() : res.text();
}

export const users = (p, m = "GET", b) => api(`${API.USERS}${p}`, m, b);
export const books = (p, m = "GET", b) => api(`${API.BOOKS}${p}`, m, b);
export const loans = (p, m = "GET", b) => api(`${API.LOANS}${p}`, m, b);
