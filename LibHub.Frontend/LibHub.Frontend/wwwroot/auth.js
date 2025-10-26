// auth.js
import { getProfile, clearSession } from "./api.js";

export function requireAuth(role /* optional: "Admin" */) {
    const p = getProfile();
    if (!p) {
        location.href = "login.html?next=" + encodeURIComponent(location.pathname);
        return null;
    }
    if (role && p.role !== role) {
        location.href = "index.html";
        return null;
    }
    return p;
}
// ẩn Admin nếu không phải admin.
export function renderNavbar(el) {
    const p = getProfile();
    const adminLink = p && p.role === "Admin" ? `<a href="admin.html">Admin</a>` : "";

    el.innerHTML = `
    <div style="
      display:flex;
      justify-content:space-between;
      align-items:center;
      width:100%;
      flex-wrap:wrap;
      gap:12px;
    ">
      <!-- Bên trái: logo + Trang chủ -->
      <div style="display:flex;align-items:center;gap:16px;">
        <span style="font-size:20px;font-weight:700;color:#0b57d0;">LibHub</span>
        <a href="index.html" style="text-decoration:none;font-weight:600;">Trang chủ</a>
      </div>

      <!-- Bên phải: các tab và user info -->
      <nav style="display:flex;align-items:center;gap:16px;flex-wrap:wrap;justify-content:center;">
        <a href="history.html">Lịch sử</a>
        ${adminLink}
        ${p
            ? `<span>Xin chào, <b>${p.name}</b> <small>(${p.role})</small></span>
               <button id="btnLogout">Đăng xuất</button>`
            : `<a href="login.html">Đăng nhập</a> <a href="register.html">Đăng ký</a>`
        }
      </nav>
    </div>
  `;

    const btn = el.querySelector("#btnLogout");
    if (btn) btn.onclick = () => {
        clearSession();
        location.href = "login.html";
    };
}

