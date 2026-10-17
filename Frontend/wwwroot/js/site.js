// BeeMart POS - Minimal Vanilla JS Helper
const API_BASE_URL = window.API_BASE_URL || "http://localhost:5000";

// Format Rupiah (contoh: 35000 -> "Rp 35.000")
function formatRupiah(amount) {
  if (amount === null || amount === undefined || isNaN(amount)) return "Rp 0";
  return "Rp " + Math.round(Number(amount)).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".");
}

// Jam Realtime di Header (contoh: 4/9/2026, 10.32.46)
function startRealtimeClock(clockElementId) {
  const el = document.getElementById(clockElementId);
  if (!el) return;
  function update() {
    const d = new Date();
    el.textContent = `${d.getDate()}/${d.getMonth() + 1}/${d.getFullYear()}, ${String(d.getHours()).padStart(2, '0')}.${String(d.getMinutes()).padStart(2, '0')}.${String(d.getSeconds()).padStart(2, '0')}`;
  }
  update();
  setInterval(update, 1000);
}

// Popup Alert Modal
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
      </div>`;
    document.body.appendChild(overlay);
  }
  const titleEl = document.getElementById("popupTitle");
  titleEl.className = "popup-modal-title " + (isError ? "error" : "success");
  titleEl.textContent = title || (isError ? "Peringatan" : "Informasi");
  document.getElementById("popupMsg").textContent = message;
  overlay.classList.add("active");

  document.getElementById("popupBtn").onclick = function () {
    overlay.classList.remove("active");
    if (typeof onClose === "function") onClose();
  };
}
