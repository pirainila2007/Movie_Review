
/* ==========================================================================
   api.js — single place that knows how to talk to the Movie Review API.
   Every other script calls the helpers below instead of using fetch()
   directly, so the base URL and auth header only need to be handled once.
   ========================================================================== */

// Your backend's "http" launch profile runs on this port (see
// Properties/launchSettings.json). If you run the "https" profile instead,
// change this to "https://localhost:7168/api".
const API_BASE_URL = "http://localhost:5163/api";

/**
 * Core request helper.
 * @param {string} path - endpoint starting with "/", e.g. "/movies"
 * @param {object} options
 * @param {string} [options.method="GET"]
 * @param {object} [options.body] - will be JSON.stringify'd
 * @param {boolean} [options.auth=false] - attach the Bearer token if true
 */
async function apiRequest(path, { method = "GET", body, auth = false } = {}) {
    const headers = { "Content-Type": "application/json" };

    if (auth) {
        const token = getAccessToken();
        if (!token) {
            // No token at all — send straight to login rather than let the API
            // reject the request.
            redirectToLogin();
            throw new ApiError("Not logged in", 401);
        }
        headers["Authorization"] = "Bearer " + token;
    }

    let response;
    try {
        response = await fetch(API_BASE_URL + path, {
            method,
            headers,
            body: body !== undefined ? JSON.stringify(body) : undefined,
        });
    } catch (networkErr) {
        // The API is unreachable — most commonly the backend isn't running,
        // or it's running on a different port/protocol than API_BASE_URL.
        throw new ApiError(
            "Can't reach the Movie Review API. Make sure the backend is running at " +
            API_BASE_URL + ".",
            0
        );
    }

    // 401 while using an auth'd call: token missing/expired. Try one silent
    // refresh before giving up, since our tokens only last an hour.
    if (response.status === 401 && auth) {
        const refreshed = await tryRefreshToken();
        if (refreshed) {
            headers["Authorization"] = "Bearer " + getAccessToken();
            response = await fetch(API_BASE_URL + path, {
                method,
                headers,
                body: body !== undefined ? JSON.stringify(body) : undefined,
            });
        } else {
            clearSession();
            redirectToLogin();
            throw new ApiError("Session expired. Please log in again.", 401);
        }
    }

    const text = await response.text();
    const data = text ? safeJsonParse(text) : null;

    if (!response.ok) {
        const message = extractErrorMessage(data) || `Request failed (${response.status})`;
        throw new ApiError(message, response.status, data);
    }

    return data;
}

function safeJsonParse(text) {
    try {
        return JSON.parse(text);
    } catch {
        return text;
    }
}

function extractErrorMessage(data) {
    if (!data) return null;
    if (typeof data === "string") return data;
    if (data.message) return data.message;
    if (data.title) return data.title; // ASP.NET validation problem details
    if (data.errors) {
        const first = Object.values(data.errors)[0];
        return Array.isArray(first) ? first[0] : String(first);
    }
    return null;
}

class ApiError extends Error {
    constructor(message, status, data) {
        super(message);
        this.status = status;
        this.data = data;
    }
}

function redirectToLogin() {
    const here = encodeURIComponent(window.location.pathname + window.location.search);
    window.location.href = "login.html?redirect=" + here;
}

/* ---- convenience verbs ---- */
const api = {
    get: (path, auth = false) => apiRequest(path, { method: "GET", auth }),
    post: (path, body, auth = false) => apiRequest(path, { method: "POST", body, auth }),
    put: (path, body, auth = false) => apiRequest(path, { method: "PUT", body, auth }),
    patch: (path, body, auth = false) => apiRequest(path, { method: "PATCH", body, auth }),
    delete: (path, auth = false) => apiRequest(path, { method: "DELETE", auth }),
};
