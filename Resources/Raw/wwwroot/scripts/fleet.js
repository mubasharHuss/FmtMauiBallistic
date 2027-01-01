'use strict';
const el = id => document.getElementById(id);
const call = (name, ...args) => window.HybridWebView.InvokeDotNet(name, args);
const emptyId = '00000000-0000-0000-0000-000000000000';
const all = { id: emptyId, name: '' };
const sheet = el('sheet');
const query = el('query');
let assets = [], selected = all, positions = [];
let map, report = 1, busy = false, panel = '', collapsed = false;
let showNames = false;
let activation = 'Unknown', activationRequest = 0;

function escapeText(value) {
    const span = document.createElement('span');
    span.textContent = value ?? '—';
    return span.innerHTML;
}

function speed(p) {
    const value = p.SpeedOverGround ?? p.Speed;
    return value == null || value === '' || !(+value >= 0) ? null : Number(value);
}

function timestamp(p) {
    const raw = String(p.MessageUTC ?? '');
    return new Date(/^\d{4}-\d\d-\d\dT[\d:.]+$/.test(raw) ? raw + 'Z' : raw);
}

function source(p) {
    return escapeText(p.NetworkTypeDisplayName || (p.NetworkType === 5 ? 'AIS' : p.NetworkType));
}

function search() {
    const term = query.value.trim().toLowerCase();
    el('clear').hidden = !term && report === 1;
    const results = el('results');
    results.replaceChildren();
    for (const asset of [all, ...assets]) {
        if (asset !== all && ![asset.name, asset.mobile].some(v => String(v ?? '').toLowerCase().includes(term))) continue;
        const button = document.createElement('button');
        button.innerHTML = escapeText(asset.name || 'All vessels') + '<small>' + escapeText(asset.mobile || '') + '</small>';
        button.onclick = () => select(asset);
        results.append(button);
    }
    results.hidden = false;
}

function dismiss() {
    el('results').hidden = true;
    query.value = selected.name || '';
    el('clear').hidden = report === 1;
    query.blur();
}

function markerAsset(p) {
    const matches = assets.filter(a => a.id === p.AssetGuid);
    const list = matches.length ? matches : assets.filter(a => a.name === p.AssetName);
    return list.length === 1 ? list[0] : null;
}

async function select(asset) {
    if (busy) return;
    busy = true;
    try {
        if (!await call('SelectFleetAsset', asset.id)) throw Error('Unavailable vessel');
        selected = asset;
        report = asset.id === emptyId ? 1 : 2;
        panel = '';
        collapsed = false;
        dismiss();
        fmtMap.setSelectedAsset(asset.id);
    } catch (error) {
        showError(error);
        return;
    } finally {
        busy = false;
    }
    await getPositionsList(report);
}

function showError(error) {
    console.error(error);
    el('mapStatus').textContent = 'Unable to load fleet. Tap refresh to retry.';
    el('mapStatus').hidden = false;
}

async function getPositionsList(type) {
    if (busy) return;
    busy = true;
    try {
        report = type;
        const request = ++activationRequest;
        activation = 'Unknown';
        if (type !== 1) {
            call('GetMapActivationAsync').then(value => {
                if (request !== activationRequest) return;
                activation = ['Active', 'Inactive'].includes(value) ? value : 'Unknown';
                const badge = el('activation');
                if (badge) badge.innerHTML = activationText();
            }).catch(error => console.error('Activation unavailable', error));
        }
        el('mapStatus').hidden = true;
        const method = [null, 'GetAllAssetsPositionListAsync', 'GetAssetPositionsListAsync',
            'GetAssetPositionsListDateWiseAsync'][type];
        const result = await call(method);
        positions = (result.vesselPositions ?? result.assetPositionMessages ?? []).map(item =>
            Object.fromEntries(Object.entries(item).map(([key, value]) => [key[0].toUpperCase() + key.slice(1), value])));
        if (type !== 1) {
            positions.sort((a, b) => timestamp(b) - timestamp(a));
            positions.forEach(p => p.AssetName ||= selected.name);
        }
        render();
        draw();
        fit();
        return { result: type, operationName: 'reportType' };
    } catch (error) {
        positions = [];
        draw();
        render();
        showError(error);
        return { result: 0, operationName: 'error' };
    } finally {
        busy = false;
    }
}

function draw() {
    fmtMap.drawPositions(positions, report === 1);
}

function fit() {
    map.invalidateSize({ animate: false });
    const bounds = positions.filter(p => p.Latitude != null && p.Longitude != null &&
        Math.abs(p.Latitude) <= 90 && Math.abs(p.Longitude) <= 180).map(p => [+p.Latitude, +p.Longitude]);
    if (bounds.length) map.fitBounds(bounds, { animate: false, paddingTopLeft: [48, 86], paddingBottomRight: [74, 62], maxZoom: report === 1 ? 7 : 14 });
}

function layers() {
    const { bases, overlays, active } = fmtMap.availableLayers();
    const names = { BASEMAP_LIGHT: 'Light', BASEMAP_DARK: 'Dark', OPEN_SEA: 'OpenSeaMap', ESRI_SATELLITE: 'Satellite' };
    return `<h2>Map layers ${closeButton}</h2><h3>Base map</h3>
        <div class="tiles">${bases.map(b => {
            const image = `<svg viewBox="0 0 200 96" preserveAspectRatio="xMidYMid slice" aria-hidden="true">
                <g fill="none" stroke="currentColor" opacity=".5">
                    <path d="M-5 63Q20 42 43 55T90 53T130 70T175 72L210 54"/>
                    <path d="M-5 71Q20 50 43 63T90 61T130 78T175 80L210 62"/>
                    <path d="M-5 83Q20 62 43 75T90 73T130 90T175 92L210 74"/>
                </g>
                <path fill="var(--land)" d="M0 0H200V45L187 51L182 46L177 55L166 57L152 69L132 61L129 51L118 52L112 37L98 43L90 36L72 48L59 50L43 45L37 38L21 43L12 39L0 50Z"/>
                <path fill="var(--hill)" d="M0 0H65L47 12L30 10L24 23L0 34ZM94 0H200V21L167 34L148 21L123 25Z"/>
                <g stroke="var(--road)" fill="none" stroke-width="1.4">
                    <path d="M0 29L20 35L40 25L49 35L76 40L109 27L128 40L149 46L200 30M27 0L40 25L62 19L76 40M109 27L124 0M149 46L152 62M150 0L165 22L149 46"/>
                    <path d="M4 5L38 10L62 19L103 10L137 29L165 22L182 43M83 0L80 27L49 35"/>
                </g>
            </svg>`;
            return `<button data-base="${b.key}" aria-pressed="${active === b.key}">
                <span class="${b.key}">${image}</span>${escapeText(names[b.key] || b.title)}</button>`;
        }).join('')}</div>
        ${overlays.map(o => `<label class="toggle">${escapeText(o.title)}
            <input type="checkbox" data-overlay="${o.key}" ${o.active ? 'checked' : ''}></label>`).join('')}`;
}

const closeButton = '<button data-action="close" aria-label="Close">×</button>';
function activationText() {
    return `<i class="dot ${activation}"></i>${activation === 'Inactive' ? 'Not active' : activation}`;
}

let pollRequest = 0;
let canPollPower = false;
let ssasAction = 'checking';
let openingPoll = false;

async function showPoll() {
    if (busy || report === 1) return;
    const id = selected.id;
    const request = ++pollRequest;
    canPollPower = false;
    ssasAction = 'checking';
    changePanel('poll');
    try {
        const state = await call('GetMapSsasActionAsync', id);
        if (request === pollRequest) {
            const [action, capability] = state.split('|');
            ssasAction = action;
            canPollPower = capability === 'power';
        }
    } catch {
        if (request === pollRequest) ssasAction = 'unavailable';
    }
    if (panel === 'poll' && selected.id === id && request === pollRequest) render();
}

function pollOptions() {
    const actions = [['position', 'map-marked-alt', 'Poll Position']];
    if (canPollPower) actions.push(['power', 'bolt', 'Poll Power']);
    if (ssasAction === 'reset') actions.push(['reset', 'triangle-exclamation', 'Reset SSAS']);
    if (ssasAction === 'test') actions.push(['test', 'triangle-exclamation', 'SSAS Test Mode']);
    const note = ssasAction === 'checking' ? 'Checking SSAS status…'
        : ssasAction === 'onboard' ? 'Reset the SSAS alert on board using the SatC device.'
        : ssasAction === 'suspended' ? 'SSAS service is suspended.'
        : 'SSAS status unavailable. Tap Poll to retry.';
    return `<div class="poll-options">${actions.map(([key, icon, label]) =>
        `<button data-poll="${key}"><i class="fas fa-${icon}"></i>${label}</button>`).join('')}</div>
        ${ssasAction !== 'reset' && ssasAction !== 'test' ? `<p role="status">${note}</p>` : ''}`;
}

async function openPoll(action) {
    if (busy || openingPoll || panel !== 'poll' || report === 1) return;
    openingPoll = true;
    try {
        await call('OpenMapPollAsync', selected.id, action);
        if (panel === 'poll') changePanel('history');
    } catch {
        changePanel('history');
        sheet.insertAdjacentHTML('beforeend', '<p role="alert">Unable to open polling controls.</p>');
    } finally {
        openingPoll = false;
    }
}

function vessel() {
    const p = positions[0];
    const title = `<h2><i class="fas fa-ship"></i><strong>${escapeText(selected.name)}</strong>`;
    if (['history', 'poll', 'filter'].includes(panel)) {
        const tabs = title + `</h2><nav>
            <button data-action="close"><i class="far fa-map"></i>Map</button>
            <button aria-current="${panel === 'history' ? 'page' : 'false'}" data-action="history"><i class="fas fa-clock-rotate-left"></i>History</button>
            <button aria-current="${panel === 'poll' ? 'page' : 'false'}" data-action="poll"><i class="fas fa-satellite-dish"></i>Poll</button>
            <button aria-current="${panel === 'filter' ? 'page' : 'false'}" data-action="filter"><i class="fas fa-sliders"></i>Filter</button></nav>`;
        if (panel === 'filter') return tabs + filterControls();
        if (panel === 'poll') return tabs + pollOptions();
        const dates = positions.map(timestamp);
        const day = d => isNaN(d) ? '—' : d.toLocaleDateString('en-GB', { timeZone: 'UTC', day: '2-digit', month: 'short', year: 'numeric' });
        const multiple = dates.length && day(dates[0]) !== day(dates[dates.length - 1]);
        return tabs + `
            <h3>Position history<button data-action="filter"><i class="far fa-calendar"></i> ${multiple ? 'Dates' : day(dates[0])}</button></h3>
            ${positions.length ? '' : '<p role="status">No positions found. Try a different filter.</p>'}
            <table><thead><tr><th>Time (UTC)</th><th>Source</th><th>Type</th></tr></thead><tbody>
            ${positions.map((row, i) => `<tr data-index="${i}"><td>${multiple ? day(dates[i]) + ' ' : ''}${isNaN(dates[i]) ? '—' : dates[i].toISOString().slice(11, 19)}</td>
            <td>${source(row)}</td><td>${escapeText(row.PositionMessageTypeName || row.PositionMessageType)}</td></tr>`).join('')}
            </tbody></table>`;
    }
    const heading = title + `<small id="activation">${activationText()}</small></h2>`;
    if (!p) return heading + '<p>No positions found</p><button class="primary" data-action="history">Position history</button>';
    const course = p.CourseOverGround;
    return heading + `
        <div class="metrics"><div>Speed<b>${speed(p) == null ? '—' : speed(p).toFixed(1) + ' kn'}</b></div>
        <div>Course<b>${course != null && course >= 0 && course < 360 ? String(Math.round(course) % 360).padStart(3, '0') + '°' : '—'}</b></div>
        <div>Source<b>${source(p)}</b></div></div>
        <button class="primary" data-action="history"><i class="fas fa-clock-rotate-left"></i> Position history</button>`;
}

function fleetList() {
    if (!assets.length) return '<p>No assets available</p>';

    // Match the latest report once per asset. Never guess between duplicate names.
    const byId = new Map();
    const byName = new Map();
    assets.forEach((asset, index) => {
        byId.set(asset.id.toLowerCase(), index);
        if (asset.name) byName.set(asset.name, byName.has(asset.name) ? null : index);
    });
    const latest = new Map();
    for (const p of positions) {
        const id = String(p.AssetGuid || '').toLowerCase();
        const index = id && id !== emptyId ? byId.get(id) : byName.get(p.AssetName);
        if (index == null) continue;
        const time = timestamp(p);
        const previous = latest.get(index);
        if (!previous || isNaN(previous.time) || time > previous.time)
            latest.set(index, { p, time });
    }

    return `<div class="fleet-list">
        <div class="fleet-columns"><span>Asset</span><span>Source</span><span>Last report (UTC)</span></div>
        ${assets.map((asset, index) => {
            const item = latest.get(index);
            const date = item && !isNaN(item.time) ? item.time.toISOString() : '';
            return `<button class="fleet-columns" data-asset="${index}">
                <span>${escapeText(asset.name || asset.mobile)}
                    ${byName.get(asset.name) === null && asset.mobile ? '<small>' + escapeText(asset.mobile) + '</small>' : ''}</span>
                <span>${item ? source(item.p) : '—'}</span>
                <span>${date ? date.slice(0, 10) + '<small>' + date.slice(11, 19) + '</small>' : '—'}</span>
            </button>`;
        }).join('')}
    </div>`;
}

function render() {
    sheet.classList.remove("calendar-open");
    sheet.classList.toggle('filter-panel', panel === 'filter');
    let body;
    if (panel === 'layers') body = layers();
    else if (report !== 1) body = vessel();
    else body = `<h2>Fleet overview<button data-action="collapse" aria-label="Toggle overview">
        <i class="fas fa-chevron-${collapsed ? 'up' : 'down'}"></i></button></h2>
        ${collapsed ? '' : `<div class="legend">
            <button data-action="all" aria-label="Show all assets">
                <i class="fas fa-ship" aria-hidden="true"></i> All assets (${assets.length})
            </button>
            <label class="names"><input type="checkbox" id="showNames" ${showNames ? 'checked' : ''}>Show names</label>
            </div>${fleetList()}`}`;
    sheet.innerHTML = '<button class="handle" data-action="collapse" aria-label="Toggle panel"></button>' +
        (collapsed && report !== 1 && !panel ? '' : body);
    sheet.scrollTop = 0;
    map.invalidateSize({ animate: false });
}

function changePanel(next) {
    panel = next;
    collapsed = false;
    render();
}

sheet.onclick = event => {
    const target = event.target.closest('button,tr');
    if (!target) return;
    const { base, action, index } = target.dataset;
    if (target.dataset.dateField) {
        openCalendar(target.dataset.dateField);
        return;
    }
    if (base) {
        fmtMap.setBaseLayer(base);
        render();
    } else if (target.dataset.asset != null && report === 1) {
        select(assets[Number(target.dataset.asset)]);
    } else if (action === 'all') {
        fit();
    } else if (index != null) {
        const p = positions[index];
        changePanel('');
        if (p.Latitude != null && p.Longitude != null) map.setView([p.Latitude, p.Longitude], 14);
    } else if (action === 'collapse' && !panel) {
        collapsed = !collapsed;
        render();
    } else if (action === 'history') {
        changePanel('history');
        fit();
    } else if (action === 'poll') showPoll();
    else if (target.dataset.poll) openPoll(target.dataset.poll);
    else if (action === 'filter') openPositionFilter();
    else if (action === 'apply-filter') applyFilter();
    else if (action) changePanel('');
};
sheet.onchange = e => {
    if (e.target.closest('.position-filter')) return;
    if (e.target.id === 'showNames') {
        showNames = e.target.checked;
        el('map').classList.toggle('show-names', showNames);
    } else fmtMap.toggleOverlay(e.target.dataset.overlay, e.target.checked);
};

function dismissPanels() {
    dismiss();
    if (panel) changePanel('');
}

async function start() {
    try {
        await call('SetMapLoadingAsync', true);
        map = await window.initFmtMap('map');
        if (!map) throw Error('Map unavailable');
        map.off('click', dismissPanels).on('click', dismissPanels);
        const fleet = await call('GetFleetAsync');
        assets = fleet.assets;
        savedFilter = fleet.filter || {};
        await select(fleet.id === emptyId ? all : fleet);
    } catch (error) { showError(error); }
    finally {
        if (window.HybridWebView?.InvokeDotNet)
            await call('SetMapLoadingAsync', false);
    }
}

query.onfocus = query.oninput = search;
el('clear').onclick = () => select(all);
window.refreshFleet = () => {
    if (busy) return;
    if (!map || !assets.length) return start();
    dismiss();
    if (panel === 'poll') changePanel('history');
    return getPositionsList(report);
};
el('layers').onclick = () => { dismiss(); changePanel(panel === 'layers' ? '' : 'layers'); };
el('center').onclick = fit;
const counts = [5, 10, 15, 20, 25, 30];
let savedFilter = {};
let draft;

function isoDay(date, offset = 0) {
    return new Date(date.getTime() + offset * 86400000).toISOString().slice(0, 10);
}

function openPositionFilter() {
    if (report === 1 || busy || panel === 'filter') return;
    dismiss();
    const today = new Date();
    const earliest = new Date(today);
    earliest.setUTCFullYear(today.getUTCFullYear() - 2);
    if (earliest.getUTCMonth() !== today.getUTCMonth()) earliest.setUTCDate(0);
    const min = isoDay(earliest), max = isoDay(today);
    const from = savedFilter.from >= min && savedFilter.from < max ? savedFilter.from : isoDay(today, -7);
    draft = {
        byDate: !!savedFilter.byDate,
        count: counts.includes(savedFilter.count) ? savedFilter.count : 5,
        from, to: savedFilter.to > from && savedFilter.to <= max ? savedFilter.to : max,
        min, max
    };
    changePanel('filter');
}

const dayFormat = new Intl.DateTimeFormat('en-GB', {
    day: '2-digit', month: 'short', year: 'numeric', timeZone: 'UTC'
});
const formatDay = value => dayFormat.format(new Date(value));

function openCalendar(key) {
    const from = key === 'from';
    const min = from ? draft.min : isoDay(new Date(draft.from), 1);
    const max = from ? isoDay(new Date(draft.max), -1) : draft.max;
    let pending = draft[key];
    let month = new Date(pending);
    month.setUTCDate(1);

    const calendar = document.createElement('div');
    calendar.className = 'date-calendar';
    calendar.innerHTML = `<h3>${from ? 'From' : 'To'} date <span aria-live="polite"></span></h3>
        <div class="month-nav">
            <button data-step="-1" aria-label="Previous month">‹</button>
            <strong aria-live="polite"></strong>
            <button data-step="1" aria-label="Next month">›</button>
        </div>
        <div class="days"></div>
        <div class="date-actions"><button data-cancel>Cancel</button><button data-ok>OK</button></div>`;
    sheet.classList.add("calendar-open");
    sheet.replaceChildren(calendar);
    sheet.scrollTop = 0;
    map.invalidateSize({ animate: false });

    function drawMonth() {
        const current = isoDay(month).slice(0, 7);
        calendar.querySelector('h3 span').textContent = formatDay(pending);
        calendar.querySelector('strong').textContent = month.toLocaleDateString('en-GB',
            { month: 'long', year: 'numeric', timeZone: 'UTC' });
        calendar.querySelector('[data-step="-1"]').disabled = current <= min.slice(0, 7);
        calendar.querySelector('[data-step="1"]').disabled = current >= max.slice(0, 7);
        const count = new Date(Date.UTC(month.getUTCFullYear(), month.getUTCMonth() + 1, 0)).getUTCDate();
        let html = ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa'].map(d => `<span>${d}</span>`).join('');
        html += '<span></span>'.repeat(month.getUTCDay());
        for (let n = 1; n <= count; n++) {
            const date = isoDay(month, n - 1);
            html += `<button data-day="${date}" aria-label="${formatDay(date)}" aria-pressed="${date === pending}"
                ${date < min || date > max ? 'disabled' : ''}>${n}</button>`;
        }
        calendar.querySelector('.days').innerHTML = html;
    }

    calendar.onclick = event => {
        event.stopPropagation();
        const button = event.target.closest('button');
        if (!button || button.disabled) return;
        const { step, day } = button.dataset;
        if (step) {
            month.setUTCMonth(month.getUTCMonth() + Number(step));
            drawMonth();
        } else if (day) {
            pending = day;
            calendar.querySelector('[aria-pressed=true]')?.setAttribute('aria-pressed', 'false');
            button.setAttribute('aria-pressed', 'true');
            calendar.querySelector('h3 span').textContent = formatDay(day);
        } else {
            if (button.hasAttribute('data-ok')) {
                draft[key] = pending;
                if (from && draft.to <= pending) draft.to = isoDay(new Date(pending), 1);
            }
            render();
            sheet.querySelector(`[data-date-field="${key}"]`).focus();
        }
    };
    drawMonth();
    calendar.querySelector('[aria-pressed=true]').focus({ preventScroll: true });
}

function filterControls() {
    const choice = (name, value, label, checked) =>
        `<label><input type="radio" name="${name}" value="${value}" ${checked ? 'checked' : ''}><span>${label}</span></label>`;
    return `<div class="position-filter">
        <h3>Filter positions</h3>
        <div class="choices" role="radiogroup" aria-label="Filter by">
            ${choice('mode', 'recent', 'Recent positions', !draft.byDate)}
            ${choice('mode', 'dates', 'Date range', draft.byDate)}
        </div>
        <div id="recent" ${draft.byDate ? 'hidden' : ''}>
            <p>Number of positions</p>
            <div class="choices counts" role="radiogroup" aria-label="Number of positions">
                ${counts.map(n => choice('count', n, n, n === draft.count)).join('')}
            </div>
        </div>
        <div id="dates" ${draft.byDate ? '' : 'hidden'}>
            <p>Position dates (UTC)</p>
            ${['from', 'to'].map(key => `<div class="date-row">
                <span>${key === 'from' ? 'From' : 'To'}</span>
                <button data-date-field="${key}" aria-label="${key} ${formatDay(draft[key])}">
                    <i class="far fa-calendar" aria-hidden="true"></i>${formatDay(draft[key])}
                </button></div>`).join('')}
        </div>
        <div id="filterError" role="alert"></div>
        <button class="primary" data-action="apply-filter">Apply filter</button>
    </div>`;
}

sheet.addEventListener('input', event => {
    const field = event.target;
    if (!field.closest('.position-filter')) return;
    el('filterError').textContent = '';
    if (field.name === 'mode') {
        draft.byDate = field.value === 'dates';
        el('recent').hidden = draft.byDate;
        el('dates').hidden = !draft.byDate;
    } else if (field.name === 'count') draft.count = Number(field.value);
    else draft[field.name] = field.value;
});

async function applyFilter() {
    if (busy || report === 1 || panel !== 'filter') return;
    const { byDate, count, from, to, min, max } = draft;
    const error = el('filterError');
    if (byDate && (!from || !to || from < min || to > max || from >= to)) {
        error.textContent = 'Choose an end date after the start date, within the last two years.';
        return;
    }
    busy = true;
    const button = sheet.querySelector('[data-action="apply-filter"]');
    button.disabled = true;
    try {
        if (!await call('SetPositionFilterAsync', selected.id, byDate, count, from, to)) {
            error.textContent = 'Check the selected asset and date range.';
            return;
        }
        savedFilter = { ...savedFilter, byDate, ...(byDate ? { from, to } : { count }) };
        panel = 'history';
        collapsed = false;
    } catch {
        error.textContent = 'Unable to apply the filter. Please retry.';
        return;
    } finally {
        button.disabled = false;
        busy = false;
    }
    await getPositionsList(byDate ? 3 : 2);
}

start();
