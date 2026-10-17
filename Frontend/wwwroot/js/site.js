/**
 * BeeMart POS - Frontend Vanilla JavaScript
 * Zero Bootstrap, Pure Separation of Concerns HTTP API Integration
 */

const API_BASE_URL = window.API_BASE_URL || "http://localhost:5000";

// Format Rupiah (e.g. 35000 -> "Rp 35.000")
function formatRupiah(amount) {
  if (isNaN(amount) || amount === null || amount === undefined) return "Rp 0";
  const num = Math.round(Number(amount));
  return "Rp " + num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".");
}

// Format Realtime Clock (e.g. 4/9/2026, 10.32.46)
function startRealtimeClock(clockElementId) {
  const el = document.getElementById(clockElementId);
  if (!el) return;

  function update() {
    const now = new Date();
    const day = now.getDate();
    const month = now.getMonth() + 1;
    const year = now.getFullYear();
    const h = String(now.getHours()).padStart(2, '0');
    const m = String(now.getMinutes()).padStart(2, '0');
    const s = String(now.getSeconds()).padStart(2, '0');
    el.textContent = `${day}/${month}/${year}, ${h}.${m}.${s}`;
  }

  update();
  setInterval(update, 1000);
}

// Global UI Popup Message (Toast / Modal Alert)
function showPopup(message, isError = false, title = null, onClose = null) {
  let overlay = document.getElementById("beemartPopupOverlay");
  if (!overlay) {
    overlay = document.createElement("div");
    overlay.id = "beemartPopupOverlay";
    overlay.className = "popup-modal-overlay";
    overlay.innerHTML = `
      <div class="popup-modal-card">
        <div id="popupTitle" class="popup-modal-title"></div>
        <div id="popupMsg" class="popup-modal-msg"></div>
        <button id="popupBtn" class="popup-modal-btn">OK</button>
      </div>
    `;
    document.body.appendChild(overlay);
  }

  const titleEl = document.getElementById("popupTitle");
  const msgEl = document.getElementById("popupMsg");
  const btnEl = document.getElementById("popupBtn");

  titleEl.className = "popup-modal-title " + (isError ? "error" : "success");
  titleEl.textContent = title || (isError ? "Peringatan" : "Informasi");
  msgEl.textContent = message;

  overlay.classList.add("active");

  btnEl.onclick = function () {
    overlay.classList.remove("active");
    if (typeof onClose === "function") onClose();
  };
}
