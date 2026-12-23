/*
 * fmtLeaflet.js  (MAUI HybridWebView version of the web FmtLeafletMap)
 * Same structure as the FMS web map: layer registry, overlay registry, locked layers,
 * z-index map, seamarks always on top, graticule, vessel markers + popups.
 * Differences from web: no $.ajax (data comes from .NET via HybridWebView.InvokeDotNet),
 * no ruler / draw / context-menu plugins, layer picker is built inside the map.
 *
 * Nautical layers (NAUTICAL_CHART, OCEANWISE) are shown only when the customer has them
 * (plan access OR the selected asset is in nauticalChartAssets). Availability is re-checked
 * every time the selected asset changes (setSelectedAsset).
 */
function FmtLeafletMap() {
    const NAUTICAL_KEYS = ['NAUTICAL_CHART', 'OCEANWISE'];

    let mapobj = null;
    let vesselMarkerLayer = null;
    let vesselRoute = null;
    let seamarksLayer = null;

    let _lastVesselPositions = [];

    let _baseLayerRegistry = {};
    let _overlayRegistry = {};
    let _currentBaseKey = null;
    let _vesselsVisible = true;
    let _nauticalChartAssets = [];
    let _trackingLayers = [];

    const _zIndexMap = {
        BASEMAP_LIGHT: 1,
        BASEMAP_DARK: 1,
        ESRI_SATELLITE: 1,
        OPEN_SEA: 1,
        NAUTICAL_CHART: 2,
        GRATICULE: 3,
        OCEANWISE: 10,   // above every other overlay
        SEAMARKS: 1000   // always on top
    };

    // ---------- helpers ----------
    function applyZIndex(layer, z) {
        if (layer && typeof layer.setZIndex === 'function') layer.setZIndex(z);
    }

    function bringSeamarksToTop() {
        applyZIndex(seamarksLayer, _zIndexMap.SEAMARKS);
    }

    function esc(s) {
        return String(s ?? '').replace(/[&<>"']/g, c =>
        ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
    }

    function toast(msg) {
        let el = document.getElementById('fmtToast');
        if (!el) {
            el = document.createElement('div');
            el.id = 'fmtToast';
            document.body.appendChild(el);
        }
        el.textContent = msg;
        el.classList.add('show');
        clearTimeout(el._t);
        el._t = setTimeout(() => el.classList.remove('show'), 2500);
    }

    function hasAccess(key) {
        return _trackingLayers.some(x => (x.MapLayerKey ?? x.mapLayerKey) === key);
    }

    // Nautical chart rule: asset-level entitlement (same as the web).
    // Guid.Empty ("All" vessels) = 00000000-0000-0000-0000-000000000000.
    function hasNauticalForSelectedAsset() {
        const sel = window.selectedAsset;
        if (!_nauticalChartAssets.length) return false;
        if (sel === '00000000-0000-0000-0000-000000000000') return true; // all assets
        return !!sel && _nauticalChartAssets.some(g => String(g).toLowerCase() === String(sel).toLowerCase());
    }

    // Nautical layers: plan access OR selected asset is entitled. Graticule: free.
    // Every other layer: plan access only.
    function isLocked(entry) {
        if (!entry) return true;
        if (entry.key === 'GRATICULE') return false;
        if (NAUTICAL_KEYS.includes(entry.key))
            return !(hasAccess('NAUTICAL_CHART') || hasNauticalForSelectedAsset());
        return !hasAccess(entry.key);
    }

    // ---------- init ----------
    this.initializeMap = async function (mapDivId) {
        if (typeof window.HybridWebView?.InvokeDotNet !== 'function')
            throw new Error('MAUI bridge is unavailable.');

        mapobj = L.map(mapDivId, {
            zoomControl: false,
            minZoom: 2,
            maxZoom: 18,
            maxBounds: [[-90, -540], [90, 540]],
            maxBoundsViscosity: 1
        }).setView([24.04321, 62.564749], 4);
        mapobj.attributionControl.setPrefix(false);

        if (!document.getElementById('fmt-basemap-filters')) {
            document.head.insertAdjacentHTML('beforeend',
                '<style id="fmt-basemap-filters">' +
                '.light-map .leaflet-tile{filter:grayscale(100%) brightness(1) contrast(1.25)}' +
                '.dark-map .leaflet-tile{filter:invert(1) hue-rotate(180deg) brightness(.85)}' +
                '.seamark-layer .leaflet-tile{filter:saturate(1.6) hue-rotate(12deg)}' +
                '</style>');
        }

        const osm = 'https://tile.openstreetmap.org/{z}/{x}/{y}.png';
        const osmOpt = { maxZoom: 19, attribution: '&copy; OpenStreetMap' };

        const baseMapDark = L.tileLayer(osm, { ...osmOpt, className: 'dark-map', zIndex: _zIndexMap.BASEMAP_DARK });
        const baseMapLight = L.tileLayer(osm, { ...osmOpt, className: 'light-map', zIndex: _zIndexMap.BASEMAP_LIGHT });
        const otm = L.tileLayer(osm, { ...osmOpt, className: 'seamark-layer', zIndex: _zIndexMap.OPEN_SEA });
        const esri = L.tileLayer(
            'https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}',
            { attribution: 'Tiles &copy; Esri', zIndex: _zIndexMap.ESRI_SATELLITE });

        const enc = typeof nauticalChartLayers === 'undefined' ? null : nauticalChartLayers;
        const oceanwise = typeof oceanwiseChartLayers === 'undefined' ? null : oceanwiseChartLayers;

        // Same keys as the web registry (these are the entitlement keys from the API)
        const layerRegistry = {
            BASEMAP_LIGHT: { title: 'Base Map Light', layer: baseMapLight },
            OPEN_SEA: { title: 'Open Sea Map', layer: otm },
            BASEMAP_DARK: { title: 'Base Map Dark', layer: baseMapDark },
            ESRI_SATELLITE: { title: 'ESRI SATELLITE', layer: esri },
            NAUTICAL_CHART: { title: enc?.LayerENC_AllName || 'Nautical Chart', layer: enc?.LayerENC_All }
        };
        const overLayerRegistry = {
            OCEANWISE: { title: oceanwise?.LayerOceanWiseName || 'OceanWise', layer: oceanwise?.LayerOceanWise }
        };

        // Allowed layers come from .NET instead of /api/maplayermanagement/getuserallowedlayers
        let apiResponse = {};
        try {
            apiResponse = await window.HybridWebView.InvokeDotNet('GetAllLayers') || {};
        } catch (e) {
            console.error('GetAllLayers failed', e);
        }
        _trackingLayers = apiResponse.mapTrackingLayers ?? apiResponse.MapTrackingLayers ?? [];
        _nauticalChartAssets = apiResponse.nauticalChartAssets ?? apiResponse.NauticalChartAssets ?? [];

        let firstAllowedKey = null;
        _baseLayerRegistry = {};
        _overlayRegistry = {};
        _currentBaseKey = null;

        Object.keys(layerRegistry).forEach(key => {
            const item = layerRegistry[key];
            if (!item.layer) return;
            applyZIndex(item.layer, _zIndexMap[key] ?? 1);
            _baseLayerRegistry[key] = { key, title: item.title, layer: item.layer };
            if (!firstAllowedKey && !isLocked(_baseLayerRegistry[key])) firstAllowedKey = key;
        });

        Object.keys(overLayerRegistry).forEach(key => {
            const item = overLayerRegistry[key];
            if (!item.layer) return;
            applyZIndex(item.layer, _zIndexMap[key] ?? 5);
            _overlayRegistry[key] = { key, title: item.title, layer: item.layer, active: false };
        });

        if (firstAllowedKey) {
            mapobj.addLayer(_baseLayerRegistry[firstAllowedKey].layer);
            _currentBaseKey = firstAllowedKey;
        } else {
            toast('No base map is available for this account.');
        }

        // Free OpenSeaMap seamarks, always on top
        seamarksLayer = L.tileLayer('https://tiles.openseamap.org/seamark/{z}/{x}/{y}.png',
            { maxZoom: 18, opacity: 1.0, zIndex: _zIndexMap.SEAMARKS }).addTo(mapobj);
        bringSeamarksToTop();

        // Grid lines overlay
        if (typeof L.simpleGraticule === 'function') {
            const simpleGrid = L.simpleGraticule({
                interval: 5,
                showOriginLabel: false,
                redraw: 'move',
                zoomIntervals: [
                    { start: 0, end: 1, interval: 50 }, { start: 2, end: 3, interval: 30 },
                    { start: 4, end: 4, interval: 10 }, { start: 5, end: 5, interval: 3 },
                    { start: 6, end: 6, interval: 2 }, { start: 7, end: 7, interval: 1 },
                    { start: 8, end: 10, interval: .5 }, { start: 11, end: 13, interval: .1 },
                    { start: 14, end: 15, interval: .05 }, { start: 16, end: 18, interval: .01 },
                    { start: 19, end: 27, interval: .005 }
                ]
            });
            applyZIndex(simpleGrid, _zIndexMap.GRATICULE);
            _overlayRegistry.GRATICULE = { key: 'GRATICULE', title: 'Graticule', layer: simpleGrid, active: false };
        }



        if (typeof ResizeObserver === 'function') {
            new ResizeObserver(() => mapobj.invalidateSize({ pan: false })).observe(mapobj.getContainer());
        }
        return mapobj;
    };

    // Available layers for the fleet sheet
    this.availableLayers = () => ({
        bases: Object.values(_baseLayerRegistry).filter(entry => !isLocked(entry)),
        overlays: Object.values(_overlayRegistry).filter(entry => !isLocked(entry)),
        active: _currentBaseKey
    });

    this.setBaseLayer = function (key) {
        const entry = _baseLayerRegistry[key];
        if (!entry) return false;

        if (isLocked(entry)) {
            toast(`${entry.title} is not included in your plan.`);
            return false;
        }
        const cur = _baseLayerRegistry[_currentBaseKey];
        if (cur && mapobj.hasLayer(cur.layer)) mapobj.removeLayer(cur.layer);
        mapobj.addLayer(entry.layer);
        _currentBaseKey = key;
        bringSeamarksToTop();
        return true;
    };

    this.toggleOverlay = function (key, show) {
        const entry = _overlayRegistry[key];
        if (!entry) return false;

        if (show) {
            if (isLocked(entry)) {
                toast(`${entry.title} is not included in your plan.`);
                return false;
            }
            mapobj.addLayer(entry.layer);
            applyZIndex(entry.layer, _zIndexMap[key] ?? 5);
            bringSeamarksToTop();
            entry.active = true;
        } else {
            mapobj.removeLayer(entry.layer);
            entry.active = false;
        }
        return true;
    };

    // Called when the selected asset changes: re-evaluate nautical availability,
    // drop layers the asset is not allowed to use, and rebuild the picker.
    this.setSelectedAsset = function (assetGuid) {
        window.selectedAsset = assetGuid;
        if (!mapobj) return;

        const cur = _baseLayerRegistry[_currentBaseKey];
        if (!cur || isLocked(cur)) {
            if (cur && mapobj.hasLayer(cur.layer)) mapobj.removeLayer(cur.layer);
            _currentBaseKey = null;
            const fallback = Object.values(_baseLayerRegistry).find(e => !isLocked(e));
            if (fallback) {
                mapobj.addLayer(fallback.layer);
                _currentBaseKey = fallback.key;
            }
            bringSeamarksToTop();
        }

        Object.values(_overlayRegistry).forEach(o => {
            if (isLocked(o) && mapobj.hasLayer(o.layer)) {
                mapobj.removeLayer(o.layer);
                o.active = false;
            }
        });


    };

    this.getLayerRegistrySnapshot = () =>
    ({ baseLayers: _baseLayerRegistry, overlays: _overlayRegistry, currentBaseKey: _currentBaseKey });

    this.getMapObject = () => mapobj;
    this.getLastVesselPositions = () => _lastVesselPositions;

    // ---------- vessels ----------
    this.toggleVessels = function (show) {
        _vesselsVisible = !!show;
        [vesselMarkerLayer, vesselRoute].forEach(l => {
            if (!l) return;
            if (_vesselsVisible) { if (!mapobj.hasLayer(l)) l.addTo(mapobj); }
            else if (mapobj.hasLayer(l)) mapobj.removeLayer(l);
        });
        return true;
    };

    this.areVesselsVisible = () => _vesselsVisible;

    this.clearVesselImgMarkerLayer = function () {
        if (mapobj) mapobj.closePopup();
        if (vesselMarkerLayer) { vesselMarkerLayer.clearLayers(); mapobj.removeLayer(vesselMarkerLayer); vesselMarkerLayer = null; }
        if (vesselRoute) { vesselRoute.remove(); vesselRoute = null; }
    };

    function darkenColor(hex, amount = 30) {
        hex = hex.replace('#', '');
        const c = i => Math.max(0, parseInt(hex.substring(i, i + 2), 16) - amount)
            .toString(16).padStart(2, '0');
        return `#${c(0)}${c(2)}${c(4)}`;
    }

    function isAlert(p) {
        // An alert overrides its transport, including AIS.
        return Number(p.PositionMessageType) === 3 || p.IsAlert === true ||
            /\balert\b/i.test(p.PositionMessageTypeName || p.PositionMessageType);
    }

    function getVesselMarkerImage(p, small) {
        const ais = Number(p.NetworkType) === 5 || /\bAIS\b/i.test(p.NetworkTypeDisplayName || p.NetworkType);
        const color = isAlert(p) ? '#FA2020' : ais ? '#FFFC12' : '#08963E';
        if (small) {
            return `<svg width="100%" height="100%" viewBox="0 0 1024 1024" preserveAspectRatio="xMidYMid meet">
              <path fill="${color}" stroke="${darkenColor(color, 40)}" fill-opacity="0.8" stroke-width="18" stroke-linejoin="round" transform="rotate(315 600 600)"
                d="m249.6 417.088 319.744 43.072 39.168 310.272L845.12 178.88 249.6 417.088zm-129.024 47.168a32 32 0 0 1-7.68-61.44l777.792-311.04a32 32 0 0 1 41.6 41.6l-310.336 775.68a32 32 0 0 1-61.44-7.808L512 516.992l-391.424-52.736z"/></svg>`;
        }
        return `<svg width="100%" height="100%" viewBox="0 0 23 23" preserveAspectRatio="xMidYMid meet"><path d="M11.437 17.608 3.354 22.828l8.336 -21.536 8.337 21.536L11.944 17.608l-0.253 -0.163 -0.254 0.163Z" fill="${color}" stroke="${darkenColor(color, 40)}"></path></svg>`;
    }

    this.drawPositions = function (positions, fleet, showNames) {
        this.clearVesselImgMarkerLayer();
        _lastVesselPositions = positions;
        const path = [];
        vesselMarkerLayer = L.featureGroup();
        positions.forEach(p => {
            if (p.Latitude == null || p.Longitude == null || Math.abs(p.Latitude) > 90 ||
                Math.abs(p.Longitude) > 180 || !Number.isFinite(+p.Latitude + +p.Longitude)) return;
            const point = L.latLng(+p.Latitude, +p.Longitude);
            const latest = !fleet && path.length === 0;
            path.push(point);
            const history = !fleet && !latest;
            const size = history ? 21 : 23;
            const angle = Number(p.CourseOverGround) || 0;
            const html = `<div style="transform:rotate(${angle}deg)">${getVesselMarkerImage(p, history)}</div>`
                + (fleet && showNames && p.AssetName ? '<b>' + esc(p.AssetName) + '</b>' : '');
            const icon = L.divIcon({ html, iconSize: [size, size], className: 'pin' });
            const marker = L.marker(point, { icon, alt: String(p.AssetName || 'Asset'),
                zIndexOffset: latest || (fleet && isAlert(p)) ? 1000 : 0 }).addTo(vesselMarkerLayer);
            marker.ReturnMessageIndex = p.ReturnMessageIndex ?? -1;
            marker.ShouldShowRouteStatistics = latest;
            marker.on('click', () => {
                openMarkerPopup(marker, point, p, fleet ? markerAsset(p) : null);
            });
        });
        if (!fleet && path.length > 1)
            vesselRoute = L.polyline(path, { color: '#999999', weight: 2, opacity: .7, interactive: false }).addTo(mapobj);
        vesselMarkerLayer.addTo(mapobj);
        if (!_vesselsVisible) this.toggleVessels(false);
    };

    // ---------- popup (data from .NET instead of /MapTracking/GetAssetPositionByReturnMessageIndex) ----------
    async function openMarkerPopup(marker, latlng, position, asset) {
        const size = mapobj.getSize();
        const content = document.createElement('div');
        const details = document.createElement('div');
        details.textContent = 'Loading…';
        content.append(details);
        if (asset) {
            const button = document.createElement('button');
            button.textContent = 'View asset';
            button.onclick = () => { mapobj.closePopup(); select(asset); };
            content.append(button);
        }
        const popup = L.popup({ minWidth: 160, maxWidth: Math.min(320, size.x - 70),
            maxHeight: Math.max(80, size.y - 84), className: 'fmt-popup' })
            .setLatLng(latlng).setContent(content).openOn(mapobj);
        try {
            const data = await window.HybridWebView.InvokeDotNet('getMarkerDetails',
                [marker.ReturnMessageIndex, marker.ShouldShowRouteStatistics]);
            if (!data) throw Error('Missing marker details');
            const fields = Object.fromEntries(Object.entries(data).map(([key, value]) =>
                [key[0].toUpperCase() + key.slice(1), value]));
            fields.AssetName ||= position.AssetName;
            fields.NetworkType ??= position.NetworkType;
            details.innerHTML = markerDetailsHtml(fields);
        } catch (error) {
            details.textContent = 'Unable to load vessel information.';
        }
        if (popup.isOpen()) popup.update();
    }

    function row(label, value) {
        if (value == null || value === '') return '';
        return `<tr><td><label>${esc(label)}:</label></td><td>${esc(value)}</td></tr>`;
    }

    // For values the server returns as HTML (e.g. "114&#176; True North <img ...> ESE").
    // Keeps text (entities decoded and re-escaped) and only <img> tags pointing at falconmegatrack.com;
    // every other tag is dropped. A <template> is inert, so nothing loads or runs while parsing.
    function safeHtml(s) {
        const tpl = document.createElement('template');
        tpl.innerHTML = String(s ?? '');
        let out = '';
        tpl.content.childNodes.forEach(n => {
            if (n.nodeType === 3) {
                out += esc(n.textContent);
            } else if (n.nodeName === 'IMG') {
                const src = n.getAttribute('src') || '';
                if (/^https:\/\/(www\.)?falconmegatrack\.com\//i.test(src)) {
                    const h = parseInt(n.getAttribute('height'), 10) || 16;
                    out += `<img src="${esc(src)}" height="${h}" style="vertical-align:middle" alt="">`;
                }
            }
        });
        return out;
    }

    function rowHtml(label, value) {
        if (value == null || value === '') return '';
        return `<tr><td><label>${esc(label)}:</label></td><td>${safeHtml(value)}</td></tr>`;
    }

    function markerDetailsHtml(d) {
        const isAIS = Number(d.NetworkType) === 5;
        let html = `<div class="popup-title"><strong>${esc(d.AssetName)}</strong>
            <span>${esc(d.ReceiveUTCString)}</span></div><table class="fmt-popup-pane">`;
        const pair = (a, b) => [a, b].filter(v => v != null && v !== '').join(', ');
        const pos = pair(d.LatitudeInDegree, d.LongitudeInDegree);
        if (!isAIS) {
            html += row('Position', pos) + row('Speed, COG', pair(d.Speed, d.CourseOverGround)) +
                row('Temperature', d.TemperatureString) + row('Water Temp.', d.WaterTemperature_C) +
                rowHtml('Wind Direction', d.WindBearing) + row('Wind Speed', d.WindSpeedInMilesPerHour) +
                row('Wind Gust', d.WindGustInMilesPerHour) + row('Pressure', d.PressureInMB) +
                row('Visibility', d.VisibilityInMiles) + row('Dew Point', d.DewPoint_C) +
                row('Weather', d.Weather) + rowHtml('Swell Direction', d.SwellDirection) +
                row('Swell Height', d.SwellHeight_m) + row('Swell Period', d.SwellPeriod_secs);
        } else {
            html += row('Position', pos) + row('Position Accuracy', d.PositionAccuracy) + row('Speed', d.Speed) +
                row('COG, TrueHeading', pair(d.CourseOverGround, d.TrueHeading)) +
                row('Rate Of Turn', d.RateOfTurn) + row('Turning Direction', d.TurningDirection) +
                row('Special Manoeuvre', d.SpecialManoeuvre) + row('Navigation Status', d.NavigationStatus) +
                row('Max Draught', d.MaxDraught) + row('Destination', d.Destination) + row('ETA', d.ETA);
        }
        return html + '</table>';
    }
}

// =====================================================================
// Page glue: .NET calls window.getPositionsList(reportType)
// =====================================================================
const fmtMap = new FmtLeafletMap();
let fmtMapReady = null;
window.initFmtMap = function (divId) {
    if (!fmtMapReady) {
        fmtMapReady = fmtMap.initializeMap(divId).catch(err => {
            console.error('Map initialization failed', err);
            fmtMapReady = null;
            const s = document.getElementById('mapStatus');
            if (s) { s.hidden = false; s.textContent = 'Could not load the map. Reopen this page.'; }
        });
    }
    return fmtMapReady;
};
