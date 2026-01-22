let pojazdy = [
  {
    nrRej: "SK820PK",
    marka: "OPEL",
    model: "Astra",
    rok: 2020,
    data: "2026-01-26",
    wlasciciel: "Marcin Krutak",
  },
];

let editIndex = null;
let deleteIndex = null;

function formatDatePL(iso) {
  if (!iso) return "";
  const [y, m, d] = iso.split("-");
  return `${d}.${m}.${y}`;
}

function showAlert(type, message) {
  const alertBox = document.getElementById("alertBox");
  alertBox.innerHTML = `
    <div class="alert alert-${type} alert-dismissible fade show" role="alert">
      ${message}
      <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Zamknij"></button>
    </div>
  `;
}

function renderTabela() {
  const tbody = document.getElementById("tabelaPojazdow");
  tbody.innerHTML = "";

  pojazdy.forEach((p, i) => {
    const tr = document.createElement("tr");

    tr.innerHTML = `
      <td>${escapeHtml(p.nrRej)}</td>
      <td>${escapeHtml(p.marka)}</td>
      <td>${escapeHtml(p.model || "")}</td>
      <td>${Number.isFinite(p.rok) ? p.rok : ""}</td>
      <td>${formatDatePL(p.data)}</td>
      <td>${escapeHtml(p.wlasciciel)}</td>
      <td class="d-flex flex-wrap gap-2">
        <button class="btn btn-sm btn-warning" data-action="edit" data-index="${i}">Edytuj</button>
        <button class="btn btn-sm btn-danger" data-action="delete" data-index="${i}">Usuń</button>
      </td>
    `;

    tbody.appendChild(tr);
  });
}

function escapeHtml(text) {
  return String(text)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll("\"", "&quot;")
    .replaceAll("'", "&#039;");
}

function wyczyscFormularz() {
  document.getElementById("nrRej").value = "";
  document.getElementById("marka").value = "";
  document.getElementById("model").value = "";
  document.getElementById("rok").value = "";
  document.getElementById("data").value = "";
  document.getElementById("wlasciciel").value = "";

  const form = document.getElementById("formularzDodaj");
  form.classList.remove("was-validated");
}

function pobierzZFormularza() {
  return {
    nrRej: document.getElementById("nrRej").value.trim(),
    marka: document.getElementById("marka").value.trim(),
    model: document.getElementById("model").value.trim(),
    rok: Number(document.getElementById("rok").value),
    data: document.getElementById("data").value,
    wlasciciel: document.getElementById("wlasciciel").value.trim(),
  };
}

function validateForm() {
  const form = document.getElementById("formularzDodaj");
  const nrRej = document.getElementById("nrRej");

  // Prosta walidacja nr rej: 4-10 znaków A-Z/0-9/-
  const reg = /^[A-Z0-9-]{4,10}$/i;
  if (nrRej.value && !reg.test(nrRej.value.trim())) {
    nrRej.setCustomValidity("invalid");
  } else {
    nrRej.setCustomValidity("");
  }

  const ok = form.checkValidity();
  form.classList.add("was-validated");
  return ok;
}

function otworzModalDodaj() {
  editIndex = null;
  document.getElementById("modalTitle").textContent = "Dodaj pojazd";
  document.getElementById("btnZapisz").textContent = "Zapisz";
  wyczyscFormularz();

  const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("modalDodaj"));
  modal.show();
}

function otworzModalEdytuj(index) {
  editIndex = index;
  const p = pojazdy[index];

  document.getElementById("modalTitle").textContent = "Edytuj pojazd";
  document.getElementById("btnZapisz").textContent = "Zapisz zmiany";

  document.getElementById("nrRej").value = p.nrRej;
  document.getElementById("marka").value = p.marka;
  document.getElementById("model").value = p.model || "";
  document.getElementById("rok").value = p.rok;
  document.getElementById("data").value = p.data;
  document.getElementById("wlasciciel").value = p.wlasciciel;

  const form = document.getElementById("formularzDodaj");
  form.classList.remove("was-validated");

  const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("modalDodaj"));
  modal.show();
}

function zapisz() {
  if (!validateForm()) {
    showAlert("danger", "Popraw błędy w formularzu.");
    return;
  }

  const p = pobierzZFormularza();

  if (editIndex === null) {
    pojazdy.push(p);
    showAlert("success", "Dodano pojazd.");
  } else {
    pojazdy[editIndex] = p;
    showAlert("success", "Zapisano zmiany.");
  }

  renderTabela();

  const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("modalDodaj"));
  modal.hide();
}

function otworzModalUsun(index) {
  deleteIndex = index;
  const p = pojazdy[index];
  document.getElementById("usunInfo").textContent = `${p.nrRej} — ${p.marka} ${p.model || ""} (${p.wlasciciel})`;

  const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("modalUsun"));
  modal.show();
}

function potwierdzUsun() {
  if (deleteIndex === null) return;

  pojazdy.splice(deleteIndex, 1);
  deleteIndex = null;

  renderTabela();

  const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("modalUsun"));
  modal.hide();

  showAlert("success", "Usunięto pojazd.");
}

// Delegacja zdarzeń dla tabeli
document.addEventListener("click", (e) => {
  const btn = e.target.closest("button[data-action]");
  if (!btn) return;

  const action = btn.getAttribute("data-action");
  const index = Number(btn.getAttribute("data-index"));

  if (action === "edit") {
    otworzModalEdytuj(index);
  }

  if (action === "delete") {
    otworzModalUsun(index);
  }
});

document.addEventListener("DOMContentLoaded", () => {
  renderTabela();

  document.getElementById("btnZapisz").addEventListener("click", zapisz);
  document.getElementById("btnPotwierdzUsun").addEventListener("click", potwierdzUsun);

  // Górny przycisk "Dodaj" czyści formularz
  document.getElementById("btnOtworzDodaj").addEventListener("click", () => {
    editIndex = null;
    document.getElementById("modalTitle").textContent = "Dodaj pojazd";
    document.getElementById("btnZapisz").textContent = "Zapisz";
    wyczyscFormularz();
  });

  // Wysyłanie formularza Enterem (dla wygody)
  document.getElementById("formularzDodaj").addEventListener("submit", (e) => {
    e.preventDefault();
    zapisz();
  });
});
