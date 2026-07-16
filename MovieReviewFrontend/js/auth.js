/* ==========================================================================
   auth.js — everything about who is logged in.
   The backend hands back a JWT access token + a refresh token. We store
   both in localStorage, decode the access token's payload to know the
   user's id/email/role (no extra API call needed), and refresh silently
   when it expires.
   ========================================================================== */

const ACCESS_TOKEN_KEY = "mra_access_token";
const REFRESH_TOKEN_KEY = "mra_refresh_token";

/* ---- storage ---- */
function getAccessToken() { return localStorage.getItem(ACCESS_TOKEN_KEY); }
function getRefreshToken() { return localStorage.getItem(REFRESH_TOKEN_KEY); }

function setSession(accessToken, refreshToken) {
    localStorage.setItem(ACCESS_TOKEN_KEY, accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, refreshToken);
}

function clearSession() {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
}

/* ---- decoding the JWT payload (no signature check needed client-side —
   the server verifies it on every request; here we only read claims) ---- */
function decodeToken(token) {
    try {
        const payload = token.split(".")[1];
        const json = decodeURIComponent(
            atob(payload.replace(/-/g, "+").replace(/_/g, "/"))
                .split("")
                .map((c) => "%" + c.charCodeAt(0).toString(16).padStart(2, "0"))
                .join("")
        );
        return JSON.parse(json);
    } catch {
        return null;
    }
}

// ASP.NET's ClaimTypes serialize as long XML-namespace URIs inside the JWT.
// These are the exact keys AuthService.cs puts in the token.
const CLAIM_NAMEID = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";
const CLAIM_EMAIL = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";
const CLAIM_ROLE = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

function getCurrentUser() {
    const token = getAccessToken();
    if (!token) return null;

    const claims = decodeToken(token);
    if (!claims) return null;

    // Expiry check (exp is seconds since epoch).
    if (claims.exp && Date.now() >= claims.exp * 1000) return null;

    return {
        id: Number(claims[CLAIM_NAMEID] || claims.nameid || claims.sub),
        email: claims[CLAIM_EMAIL] || claims.email,
        role: claims[CLAIM_ROLE] || claims.role || "User",
    };
}

function isLoggedIn() { return getCurrentUser() !== null; }
function isAdmin() {
    const user = getCurrentUser();
    return !!user && user.role === "Admin";
}

async function tryRefreshToken() {
    const refreshToken = getRefreshToken();
    if (!refreshToken) return false;
    try {
        const res = await fetch(API_BASE_URL + "/auth/refresh-token", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ refreshToken }),
        });
        if (!res.ok) return false;
        const data = await res.json();
        setSession(data.accessToken, data.refreshToken);
        return true;
    } catch {
        return false;
    }
}

/* ---- register / login / logout ---- */
async function registerUser({ fullName, email, password }) {
    return api.post("/auth/register", { fullName, email, password });
}

async function loginUser({ email, password }) {
    const data = await api.post("/auth/login", { email, password });
    setSession(data.accessToken, data.refreshToken);
    return data;
}

function logoutUser() {
    clearSession();
    window.location.href = "index.html";
}

/* ---- route guards, call at the top of a protected page ---- */
function requireAuth() {
    if (!isLoggedIn()) {
        redirectToLogin();
        return false;
    }
    return true;
}

function requireAdmin() {
    if (!isLoggedIn()) {
        redirectToLogin();
        return false;
    }
    if (!isAdmin()) {
        alert("This page is for admins only.");
        window.location.href = "index.html";
        return false;
    }
    return true;
}

/* ==========================================================================
   Shared nav bar — every page has <header id="site-header"></header> and
   calls renderNav() on load so login state stays in sync everywhere.
   ========================================================================== */
function renderNav(activePage = "") {
    const header = document.getElementById("site-header");
    if (!header) return;

    const user = getCurrentUser();
    const admin = user && user.role === "Admin";

    const link = (href, label, key) =>
        `<a href="${href}" class="${activePage === key ? "active" : ""}">${label}</a>`;

    const rightSide = user
        ? `
      <div class="nav-user">
        <span>${escapeHtml(user.email || "")}</span>
        ${admin ? '<span class="role-badge">ADMIN</span>' : ""}
        <button class="btn btn-ghost btn-sm" id="logout-btn" type="button">Log out</button>
      </div>`
        : `
      <div class="nav-user">
        <a href="login.html" class="btn btn-ghost btn-sm">Log in</a>
        <a href="register.html" class="btn btn-primary btn-sm">Sign up</a>
      </div>`;

    header.innerHTML = `
    <div class="filmstrip filmstrip--gold"></div>
    <nav class="nav">
      <a href="index.html" class="brand">REEL<span>TALK</span></a>
      <div class="nav-links">
        ${link("index.html", "Movies", "movies")}
        ${admin ? link("add-movie.html", "+ Add Movie", "add-movie") : ""}
      </div>
      ${rightSide}
    </nav>
    <div class="filmstrip"></div>
  `;

    const logoutBtn = document.getElementById("logout-btn");
    if (logoutBtn) logoutBtn.addEventListener("click", logoutUser);
}

function escapeHtml(str) {
    const div = document.createElement("div");
    div.textContent = str;
    return div.innerHTML;
}

