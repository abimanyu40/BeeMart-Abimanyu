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

// Alert Bawaan Browser (Native JavaScript Alert)
function showPopup(message, isError = false, title = null, onClose = null) {
  if (message) {
    alert(message);
  }
  if (typeof onClose === "function") {
    onClose();
  }
}

