/* =====================================================
   MedCore HMS - main.js (Clean version without Demo data)
   ===================================================== */

/* ---------- 1. Config ---------- */
const CONFIG = {
    loginPage: "/",
    filterMenuByRole: true,
    useMock: false,
    lowStock: 50,
};

const HOME = {
    Admin: "/Dashboard",
    Patient: "/Appointments",
};

const NAV = [
    { key: "dashboard", label: "Dashboard", href: "/Dashboard", roles: ["Admin"], icon: "M3 11l9-8 9 8v10H3z" },
    { key: "patients", label: "Patients", href: "/Patients", roles: ["Admin"], icon: "M16 21v-2a4 4 0 00-8 0v2M12 11a4 4 0 100-8 4 4 0 000 8z" },
    { key: "doctors", label: "Doctors", href: "/Doctors", roles: ["Admin", "Patient"], icon: "M3 8h18v12H3zM9 8V5h6v3" },
    { key: "nurses", label: "Nurses", href: "/Nurses", roles: ["Admin"], icon: "M12 5v14M5 12h14" },
    { key: "appointments", label: "Appointments", href: "/Appointments", roles: ["Admin", "Patient"], icon: "M4 6h16v14H4zM4 10h16M9 3v4M15 3v4" },
    { key: "records", label: "Medical Records", href: "/MedicalRecords", roles: ["Admin", "Patient"], icon: "M6 3h9l4 4v14H6zM9 12h7M9 16h7" },
    { key: "prescriptions", label: "Prescriptions", href: "/Prescriptions", roles: ["Admin", "Patient"], icon: "M10 14l4-4M5 19a4 4 0 010-6l6-6a4 4 0 016 6l-6 6a4 4 0 01-6 0z" },
    { key: "pharmacy", label: "Pharmacy", href: "/Pharmacy", roles: ["Admin"], icon: "M4 8l8-4 8 4v8l-8 4-8-4zM4 8l8 4 8-4M12 12v8" },
];

const BADGES = {
    Active: "b-green", Inactive: "b-red", Available: "b-green", Unavailable: "b-red",
    Scheduled: "b-blue", Completed: "b-green", Cancelled: "b-red",
    Pending: "b-amber", Dispensed: "b-green",
    "In stock": "b-green", "Low stock": "b-amber", "Out of stock": "b-red",
};

/* ---------- 2. API ---------- */
const PAGE_ID = new URLSearchParams(location.search).get("id");
const url = path => path.replace("{id}", encodeURIComponent(PAGE_ID ?? ""));

function unauthorized() {
    if (!document.body.dataset.page) return;
    sessionStorage.clear();
    location.href = CONFIG.loginPage;
}

async function api(path, { method = "GET", body } = {}) {
    let res;
    try {
        res = await fetch(path, {
            method,
            credentials: "same-origin",
            headers: body ? { "Content-Type": "application/json" } : {},
            body: body ? JSON.stringify(body) : undefined,
        });
    } catch {
        throw new Error("Cannot reach server. Check that the MVC application is running.");
    }
    if (res.status === 401) unauthorized();
    const data = res.status === 204 ? null : await res.json().catch(() => null);
    if (!res.ok) {
        throw new Error(data?.message || (res.status === 401 ? "Unauthorized." : "Something went wrong. Please try again."));
    }
    return data;
}

async function currentUser() {
    return await api("/auth/me");
}

/* ---------- 3. Helpers ---------- */
const motionOK = !matchMedia("(prefers-reduced-motion: reduce)").matches;

const esc = s => String(s).replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
const initials = name => (name || "").split(" ").filter(Boolean).map(w => w[0]).slice(0, 2).join("").toUpperCase();

const FORMAT = {
    date: v => (v ? String(v).slice(0, 10) : ""),
    time: v => (v ? String(v).slice(0, 5) : ""),
    datetime: v => (v ? new Date(v).toLocaleString("en-GB", { dateStyle: "medium", timeStyle: "short" }) : ""),
    money: v => "$" + Number(v ?? 0).toLocaleString("en", { minimumFractionDigits: 2, maximumFractionDigits: 2 }),
    number: v => Number(v ?? 0).toLocaleString("en"),
};

function fill(template, item, escape = true) {
    return template.replace(/\{(\w+)(?:\|(\w+))?\}/g, (_, key, filter) => {
        const value = filter ? FORMAT[filter](item[key]) : (item[key] ?? "");
        return escape ? esc(value) : value;
    });
}

function showToast(message, isError = false) {
    const toast = document.createElement("div");
    toast.className = "toast" + (isError ? " error" : "");
    toast.textContent = message;
    document.body.append(toast);
    setTimeout(() => toast.remove(), 3200);
}

function showForm(id) {
    document.querySelectorAll(".auth-form").forEach(f => (f.hidden = f.id !== id));
}

function firstVisit() {
    try {
        if (sessionStorage.getItem("seen")) return false;
        sessionStorage.setItem("seen", "1");
    } catch { }
    return true;
}

function showLoader(target, message) {
    const loader = document.createElement("div");
    loader.className = "loader";
    loader.innerHTML = `<svg viewBox="0 0 420 80" aria-hidden="true"><path class="ecg" pathLength="1" d="M0 40H110L125 8L145 72L165 40H280L295 16L312 64L330 40H420"/></svg><p>${esc(message)}</p>`;
    document.body.append(loader);
    setTimeout(() => (location.href = target), motionOK ? 2000 : 300);
}

/* ---------- 4. Layout ---------- */
function icon(path) {
    return `<svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="${path}"/></svg>`;
}

async function renderUser() {
    const navEl = document.getElementById("nav");
    const nameEl = document.getElementById("userName");
    const roleEl = document.getElementById("userRole");
    const avatarEl = document.getElementById("userAvatar");
    if (!navEl && !nameEl && !roleEl && !avatarEl) return;

    let user = null;
    try {
        user = await currentUser();
    } catch {
        return;
    }

    const page = document.body.dataset.page;
    if (navEl && user?.role) {
        navEl.innerHTML = NAV
            .filter(n => !CONFIG.filterMenuByRole || n.roles.includes(user.role))
            .map((n, i) => `<a style="--i:${i}" href="${n.href}" class="${n.key === page ? "active" : ""}">${icon(n.icon)}${n.label}</a>`)
            .join("");
    }
    if (nameEl && user?.fullName) nameEl.textContent = user.fullName;
    if (roleEl && user?.role) roleEl.textContent = user.role;
    if (avatarEl && user?.fullName) avatarEl.textContent = initials(user.fullName);
}

/* ---------- 5. Data ---------- */
const rowData = new WeakMap();
const filterFns = new WeakMap();

async function loadTable(table) {
    const body = table.tBodies[0];
    const cols = [...table.querySelectorAll("thead th")];
    const empty = table.closest(".card")?.querySelector(".empty");
    const showState = html => (body.innerHTML = `<tr class="state"><td colspan="${cols.length}">${html}</td></tr>`);

    showState("Loading...");
    if (empty) empty.hidden = true;
    try {
        const items = await api(url(table.dataset.endpoint));
        body.innerHTML = "";
        items.forEach((item, i) => body.append(buildRow(table, cols, item, i)));
        if (empty) empty.hidden = items.length > 0;
        filterFns.get(table)?.();
        setTimeout(() => body.querySelectorAll("tr").forEach(tr => (tr.style.animation = "none")), 1500);
    } catch (err) {
        showState(`${esc(err.message)} <button class="btn btn-ghost btn-sm" data-action="retry">Retry</button>`);
    }
}

function badge(label) {
    const span = document.createElement("span");
    span.className = "badge " + (BADGES[label] || "b-blue");
    span.textContent = label ?? "";
    return span;
}

const ACTION_LABELS = { edit: "Edit", delete: "Delete", schedule: "Schedule" };

function buildRow(table, cols, item, index) {
    const tr = document.createElement("tr");
    tr.style.setProperty("--r", Math.min(index, 12));
    rowData.set(tr, item);

    cols.forEach(th => {
        const td = tr.insertCell();
        const type = th.dataset.type || "text";

        if (type === "ownedActions") {
            td.className = "row-actions";
            td.innerHTML = item.isMine && item.canEdit
                ? '<button data-action="edit">Edit</button>'
                : '<span class="muted">View only</span>';
            return;
        }

        if (type === "actions") {
            td.className = "row-actions";
            td.innerHTML = th.dataset.actions.split(" ").map(action => {
                if (action === "view") return `<a href="${esc(fill(table.dataset.view, item, false))}">View</a>`;
                if (action === "dispense") return `<button class="btn btn-primary btn-sm" data-action="dispense">Dispense</button>`;
                return `<button class="${action === "delete" ? "danger" : ""}" data-action="${action}">${ACTION_LABELS[action]}</button>`;
            }).join("");
            return;
        }

        const [value, second] = th.dataset.field.split(",").map(f => item[f.trim()]);
        if (type === "status") {
            const label = typeof value === "boolean" ? (value ? th.dataset.true || "Active" : th.dataset.false || "Inactive") : value;
            td.append(badge(label));
        } else if (type === "stock") {
            const qty = Number(value);
            const label = qty <= 0 ? "Out of stock" : qty <= CONFIG.lowStock ? "Low stock" : "In stock";
            if (label !== "In stock") tr.classList.add("low");
            td.append(badge(label));
        } else if (type === "timerange") {
            td.textContent = `${FORMAT.time(value)} - ${FORMAT.time(second)}`;
        } else {
            td.textContent = FORMAT[type] ? FORMAT[type](value) : (value ?? "");
        }
    });
    return tr;
}

async function loadList(list) {
    try {
        const items = await api(url(list.dataset.endpoint));
        list.innerHTML = items.length
            ? items.map(item => `<li>${fill(list.dataset.item, item)}</li>`).join("")
            : `<li class="muted">${esc(list.dataset.empty || "Nothing to show yet.")}</li>`;
    } catch (err) {
        list.innerHTML = `<li class="muted">${esc(err.message)}</li>`;
    }
}

async function loadDetail(el) {
    try {
        const data = el.dataset.detail === "user" ? await currentUser() : await api(url(el.dataset.detail));
        data.initials = initials(data.fullName);
        el.querySelectorAll("[data-bind]").forEach(node => {
            const value = data[node.dataset.bind];
            const format = FORMAT[node.dataset.type];
            node.textContent = format ? format(value) : (value ?? "");
        });
        el.querySelectorAll("[data-show-if]").forEach(node => (node.hidden = !data[node.dataset.showIf]));
        countUp(el);
    } catch (err) {
        showToast(err.message, true);
    }
}

async function loadOptions(select) {
    try {
        const items = await api(select.dataset.options);
        select.length = 1;
        items.forEach(item => select.append(new Option(fill(select.dataset.label, item, false), item[select.dataset.value])));
    } catch { }
}

function initTableFilters() {
    document.querySelectorAll("table[id]").forEach(table => {
        const controls = [...document.querySelectorAll(`[data-table="${table.id}"]`)];
        if (!controls.length) return;
        const apply = () => {
            const rows = [...table.querySelectorAll("tbody tr:not(.state)")];
            rows.forEach(row => {
                row.hidden = !controls.every(c => {
                    const wanted = c.value.trim().toLowerCase();
                    if (!wanted) return true;
                    if (c.dataset.col) return row.cells[c.dataset.col].textContent.trim().toLowerCase() === wanted;
                    return row.textContent.toLowerCase().includes(wanted);
                });
            });
            const empty = table.closest(".card")?.querySelector(".empty");
            if (empty && rows.length) empty.hidden = rows.some(r => !r.hidden);
        };
        controls.forEach(c => c.addEventListener("input", apply));
        filterFns.set(table, apply);
    });
}

function refreshData() {
    document.querySelectorAll("table[data-endpoint]").forEach(loadTable);
    document.querySelectorAll("ul[data-endpoint]").forEach(loadList);
    document.querySelectorAll("[data-detail]").forEach(loadDetail);
    document.querySelectorAll("select[data-options]").forEach(loadOptions);
    drawCalendar();
}

async function updateBookingAvailability() {
    const form = document.querySelector('#appointmentDialog form');
    const info = document.getElementById('bookingAvailability');
    if (!form || !info || document.body.dataset.role !== 'Patient') return;

    const doctorId = Number(form.elements.doctorId?.value || 0);
    const date = form.elements.appointmentDate?.value || '';
    if (!doctorId || !date) {
        info.textContent = 'Choose a doctor and date to see working hours and booked times.';
        return;
    }

    info.textContent = 'Checking doctor availability...';
    try {
        const [doctors, appointments] = await Promise.all([
            api('/doctors'),
            api('/appointments'),
        ]);
        const doctor = doctors.find(d => d.doctorId === doctorId);
        if (!doctor) {
            info.textContent = 'Doctor information is not available.';
            return;
        }

        const weekday = new Date(`${date}T12:00:00`).toLocaleDateString('en-US', { weekday: 'long' });
        const hours = (doctor.schedules || []).filter(s => s.isAvailable && s.dayOfWeek === weekday);
        const booked = appointments
            .filter(a => a.doctorId === doctorId && a.appointmentDate === date && a.status !== 'Cancelled')
            .sort((a, b) => a.startTime.localeCompare(b.startTime))
            .map(a => `${FORMAT.time(a.startTime)}–${FORMAT.time(a.endTime)}`);

        const hoursText = hours.length
            ? hours.map(s => `${FORMAT.time(s.startTime)}–${FORMAT.time(s.endTime)}`).join(', ')
            : 'Not working on this day';
        const bookedText = booked.length ? booked.join(', ') : 'No bookings yet';
        info.innerHTML = `<strong>Working hours:</strong> ${esc(hoursText)}<br><strong>Booked times:</strong> ${esc(bookedText)}<br><span class="muted">Each visit is 30 minutes. A booked time cannot be selected.</span>`;
    } catch (err) {
        info.textContent = err.message || 'Could not load availability.';
    }
}

/* ---------- Forms ---------- */
function formToObject(form) {
    const data = {};
    [...form.elements].forEach(el => {
        if (!el.name || el.disabled || el.hasAttribute("data-local")) return;
        if (el.type === "checkbox") data[el.name] = el.checked;
        else if (el.type === "number") data[el.name] = el.value === "" ? null : Number(el.value);
        else if (el.type === "password") data[el.name] = el.value;
        else {
            const v = el.value.trim();
            data[el.name] = v === "" ? null : (el.name.endsWith("Id") && /^\d+$/.test(v) ? Number(v) : v);
        }
    });
    return data;
}

function fillForm(form, item) {
    [...form.elements].forEach(el => {
        if (!el.name || !(el.name in item)) return;
        const v = item[el.name] ?? "";
        if (el.type === "checkbox") el.checked = !!v;
        else if (el.type === "date") el.value = FORMAT.date(v);
        else if (el.type === "time") el.value = FORMAT.time(v);
        else el.value = v;
    });
}

function resetForm(form) {
    if (!form) return;
    form.reset();
    delete form.dataset.id;
    delete form.dataset.parent;
    form.querySelectorAll("[data-new-only]").forEach(input => { input.disabled = false; input.closest("label").hidden = false; });
    const title = form.querySelector("h2[data-add]");
    if (title) title.textContent = title.dataset.add;
}

function openEdit(table, item) {
    const dialog = document.getElementById(table.dataset.dialog);
    const form = dialog.querySelector("form");
    fillForm(form, item);
    form.dataset.id = item[table.dataset.id];
    form.querySelectorAll("[data-new-only]").forEach(input => { input.disabled = true; input.closest("label").hidden = true; });
    const title = form.querySelector("h2[data-edit]");
    if (title) title.textContent = title.dataset.edit;
    dialog.showModal();
}

async function run(task, message) {
    try {
        await task();
        showToast(message);
        refreshData();
    } catch (err) {
        showToast(err.message, true);
    }
}

/* ---------- 6. Charts, calendar, effects ---------- */
async function drawChart() {
    const el = document.getElementById("chart");
    if (!el) return;
    let data;
    try {
        data = await api(url(el.dataset.endpoint));
    } catch (err) {
        el.innerHTML = `<p class="muted">${esc(err.message)}</p>`;
        return;
    }
    if (!data.length) {
        el.innerHTML = `<p class="muted">No data for this period yet.</p>`;
        return;
    }
    const values = data.map(d => d.value), labels = data.map(d => d.label);
    const W = 420, H = 180, pad = 28, max = Math.max(...values, 1) * 1.15;
    const steps = Math.max(values.length - 1, 1);
    const pts = values.map((v, i) => [pad + i * (W - 2 * pad) / steps, H - pad - (v / max) * (H - 2 * pad)]);
    const path = "M" + pts.map(p => p.map(n => n.toFixed(1)).join(" ")).join("L");
    const area = `${path}L${pts[pts.length - 1][0].toFixed(1)} ${H - pad}L${pad} ${H - pad}Z`;

    el.innerHTML = `<svg class="${motionOK ? "animate" : ""}" viewBox="0 0 ${W} ${H}" role="img" aria-label="${esc(el.dataset.title)}">
    <defs><clipPath id="chartClip"><rect x="0" y="0" width="${W}" height="${H}"/></clipPath></defs>
    <path class="area" d="${area}" clip-path="url(#chartClip)"/>
    <path class="line" d="${path}" pathLength="1"/>
    ${pts.map((p, k) => `<g class="pt" style="--k:${k}"><circle cx="${p[0]}" cy="${p[1]}" r="4"/><text class="val" x="${p[0]}" y="${p[1] - 11}" text-anchor="middle">${esc(values[k])}</text></g>`).join("")}
    ${labels.map((l, i) => `<text x="${pts[i][0]}" y="${H - 8}" text-anchor="middle">${esc(l)}</text>`).join("")}
  </svg>`;
}

async function drawCalendar() {
    const el = document.getElementById("calendar");
    if (!el) return;
    const now = new Date(), year = now.getFullYear(), month = now.getMonth();
    const offset = new Date(year, month, 1).getDay();
    const days = new Date(year, month + 1, 0).getDate();

    let cells = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"].map(d => `<b>${d}</b>`).join("");
    cells += "<span></span>".repeat(offset);
    for (let d = 1; d <= days; d++) {
        const iso = `${year}-${String(month + 1).padStart(2, "0")}-${String(d).padStart(2, "0")}`;
        const pastForPatient = document.body.dataset.role === "Patient" && iso < `${year}-${String(month + 1).padStart(2, "0")}-${String(now.getDate()).padStart(2, "0")}`;
        cells += `<button type="button" class="${d === now.getDate() ? "today" : ""}" data-date="${iso}" ${pastForPatient ? "disabled" : ""}>${d}</button>`;
    }
    el.innerHTML = `<h2>${now.toLocaleString("en", { month: "long" })} ${year}</h2><div class="cal-grid">${cells}</div>`;

    try {
        const dates = await api(`${el.dataset.endpoint}?year=${year}&month=${month + 1}`);
        dates.forEach(date => el.querySelector(`[data-date="${String(date).slice(0, 10)}"]`)?.classList.add("booked"));
    } catch { }
}

function countUp(root = document) {
    if (!motionOK) return;
    root.querySelectorAll(".stat strong").forEach(el => {
        const m = el.textContent.match(/^(\D*)([\d,.]+)(\D*)$/);
        if (!m) return;
        const target = parseFloat(m[2].replace(/,/g, ""));
        const decimals = (m[2].split(".")[1] || "").length;
        const start = performance.now(), duration = 1400;
        const tick = now => {
            const p = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - p, 3);
            el.textContent = m[1] + (target * eased).toLocaleString("en", { minimumFractionDigits: decimals, maximumFractionDigits: decimals }) + m[3];
            if (p < 1) requestAnimationFrame(tick);
        };
        requestAnimationFrame(tick);
    });
}

function initReveal() {
    const main = document.querySelector("main");
    if (!motionOK || !main || !document.body.dataset.page) return;
    const items = [];
    [...main.children].forEach(child => {
        if (child.matches(".stats, .grid-2, .action-cards")) items.push(...child.children);
        else items.push(child);
    });
    items.forEach((el, i) => { el.classList.add("reveal"); el.style.setProperty("--i", i); });
}

/* ---------- 7. Events ---------- */
document.addEventListener("click", async e => {
    const t = e.target;

    const opener = t.closest("[data-open]");
    if (opener) {
        const dialog = document.getElementById(opener.dataset.open);
        dialog.showModal();
        if (dialog.id === "appointmentDialog") updateBookingAvailability();
    }
    if (t.closest("[data-close]")) t.closest("dialog").close();

    if (t.closest(".menu-btn")) document.body.classList.toggle("nav-open");

    const swapLink = t.closest("[data-switch]");
    if (swapLink) {
        e.preventDefault();
        showForm(swapLink.dataset.switch);
    }

    const day = t.closest(".cal-grid button");
    const bookDialog = document.getElementById("appointmentDialog");
    if (day && bookDialog) {
        bookDialog.querySelector('[name="appointmentDate"]').value = day.dataset.date;
        bookDialog.showModal();
        updateBookingAvailability();
    }

    const tab = t.closest(".tab");
    if (tab) {
        document.querySelectorAll(".tab").forEach(b => b.classList.toggle("active", b === tab));
        document.querySelectorAll(".panel").forEach(p => (p.hidden = p.id !== tab.dataset.tab));
    }

    const button = t.closest("[data-action]");
    if (!button) return;
    const action = button.dataset.action;

    if (action === "logout") {
        e.preventDefault();
        try { await api("/auth/logout", { method: "POST" }); } catch { }
        sessionStorage.clear();
        location.href = CONFIG.loginPage;
        return;
    }
    if (action === "retry") return loadTable(button.closest("table"));

    const tr = button.closest("tr");
    const table = tr?.closest("table");
    const item = tr && rowData.get(tr);
    if (!item) return;
    const id = item[table.dataset.id];

    if (action === "edit") {
        if (table.dataset.endpoint === "/appointments" && document.body.dataset.role === "Patient" && !item.isMine) {
            return showToast("You can only edit appointments booked by your account.", true);
        }
        openEdit(table, item);
        if (table.dataset.endpoint === "/appointments") updateBookingAvailability();
    }
    if (action === "schedule") {
        const dialog = document.getElementById("scheduleDialog");
        dialog.querySelector("form").dataset.parent = id;
        dialog.showModal();
    }
    if (action === "delete" && confirm("Delete this record?")) {
        run(() => api(`${table.dataset.endpoint}/${id}`, { method: "DELETE" }), "Record deleted");
    }
    if (action === "dispense") {
        run(() => api(table.dataset.dispense.replace("{rowId}", id), { method: "PUT" }), "Prescription dispensed");
    }
});

document.addEventListener("change", e => {
    if (e.target.matches('#appointmentDialog [name="doctorId"], #appointmentDialog [name="appointmentDate"]')) {
        updateBookingAvailability();
    }
});

document.addEventListener("submit", async e => {
    const form = e.target;
    if (!form.dataset.endpoint) return;
    e.preventDefault();

    const repeat = form.elements.confirmPassword;
    if (repeat && repeat.value !== form.elements.password.value) {
        return showToast("Passwords don't match. Check both fields.", true);
    }

    const submit = form.querySelector("button:not([type=button])");
    const path = form.dataset.endpoint.replace("{parent}", form.dataset.parent || "");
    const editing = form.dataset.id;
    submit.disabled = true;
    try {
        const payload = formToObject(form);
        const result = await api(editing ? `${path}/${editing}` : path, { method: editing ? "PUT" : "POST", body: payload });
        if (form.dataset.after) {
            const email = form.elements.email.value;
            showToast(form.dataset.toast);
            form.reset();
            showForm(form.dataset.after);
            document.getElementById(form.dataset.after).elements.email.value = email;
            return;
        }
        if (form.dataset.loader) {
            try { sessionStorage.setItem("user", JSON.stringify(result)); } catch { }
            return showLoader(HOME[result.role] || HOME.Admin, form.dataset.loader);
        }
        showToast(path === "/appointments" && editing ? "Your appointment was updated successfully" : (form.dataset.toast || "Saved"));
        form.closest("dialog")?.close();
        refreshData();
    } catch (err) {
        showToast(err.message, true);
    } finally {
        submit.disabled = false;
    }
});

document.addEventListener("click", e => {
    const link = e.target.closest("a[href*='.html']");
    if (!link || e.defaultPrevented || e.metaKey || e.ctrlKey || e.shiftKey || !motionOK) return;
    e.preventDefault();
    document.body.classList.add("leaving");
    setTimeout(() => (location.href = link.href), 180);
});
window.addEventListener("pageshow", () => document.body.classList.remove("leaving"));

/* ---------- 8. Start ---------- */
document.addEventListener("DOMContentLoaded", () => {
    initTableFilters();
    renderUser();
    refreshData();
    drawChart();
    initReveal();
});