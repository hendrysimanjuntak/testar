/**
 * Theme Customizer — Sneat-Style Floating Panel
 * Dynamically injects a gear button + offcanvas drawer with color presets.
 * Persists selections to cookies.
 */
(function () {
    'use strict';

    // ── Color Presets (Sneat Pro palette) ──
    var PRESETS = [
        { name: 'Indigo', hex: '#696CFF' },
        { name: 'Blue', hex: '#0d6efd' },
        { name: 'Red', hex: '#FF3E1D' },
        { name: 'Orange', hex: '#FFAB00' },
        { name: 'Green', hex: '#71DD37' },
        { name: 'Cyan', hex: '#03C3EC' },
        { name: 'Purple', hex: '#836AF9' },
        { name: 'Pink', hex: '#E91E63' }
    ];

    var DEFAULT_COLOR = '#0d6efd';

    // ── Seasonal Themes ──
    var SEASONAL_THEMES = [
        { name: 'Ramadan Green', id: 'ramadan-green', icon: '🌙', desc: 'Green & Gold' },
        { name: 'Ramadan Blue', id: 'ramadan-blue', icon: '🌙', desc: 'Blue & Gold' }
    ];

    // ── Helpers ──
    function hexToRgb(hex) {
        var result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
        return result ? {
            r: parseInt(result[1], 16),
            g: parseInt(result[2], 16),
            b: parseInt(result[3], 16)
        } : null;
    }

    function triggerParticleUpdate() {
        if (typeof window.updateWelcomeParticles === 'function') {
            // Slight delay so DOM changes to variables apply first
            setTimeout(window.updateWelcomeParticles, 50);
        }
    }

    function getCookie(name) {
        var value = '; ' + document.cookie;
        var parts = value.split('; ' + name + '=');
        if (parts.length === 2) return parts.pop().split(';').shift();
        return null;
    }

    function setCookie(name, value, days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        document.cookie = name + '=' + value + ';expires=' + date.toUTCString() + ';path=/';
    }

    // ── Apply Color ──
    function applyColor(hex) {
        var root = document.documentElement;
        var rgb = hexToRgb(hex);

        root.style.setProperty('--primary-accent', hex);
        root.style.setProperty('--primary-color', hex);
        root.style.setProperty('--primary-hover', hex);

        if (rgb) {
            root.style.setProperty('--primary-accent-rgb', rgb.r + ', ' + rgb.g + ', ' + rgb.b);
            // Re-render particles if on dashboard
            triggerParticleUpdate();
        }

        setCookie('primaryColor', hex, 365);

        // Update toggle button color
        var btn = document.getElementById('themeCustomizerToggle');
        if (btn) btn.style.backgroundColor = hex;

        // Update active swatch
        var swatches = document.querySelectorAll('.color-swatch');
        swatches.forEach(function (s) {
            s.classList.toggle('active', s.getAttribute('data-color') === hex);
        });
    }

    // ── Apply Theme Mode ──
    function applyThemeMode(mode) {
        document.documentElement.setAttribute('data-bs-theme', mode);
        setCookie('themeMode', mode, 365);

        // Also set legacy data-theme for compatibility
        document.documentElement.setAttribute('data-theme', mode);

        // Update active buttons
        var btns = document.querySelectorAll('.theme-mode-btn');
        btns.forEach(function (b) {
            b.classList.toggle('active', b.getAttribute('data-mode') === mode);
        });

        // Re-render particles if on dashboard
        triggerParticleUpdate();
    }

    // ── Seasonal Theme Colors ──
    var SEASONAL_COLORS = {
        midnight: '#2A2A4A',
        'ramadan-green': '#1B7A3D'
    };

    // ── Apply Seasonal Theme ──
    function applySeasonalTheme(seasonId) {
        var root = document.documentElement;
        var currentSeason = root.getAttribute('data-theme-season');

        if (currentSeason === seasonId) {
            // Toggle off — restore saved primary color
            root.removeAttribute('data-theme-season');
            setCookie('themeSeason', '', -1);
            var savedColor = getCookie('primaryColor') || DEFAULT_COLOR;
            applyColor(savedColor);
        } else {
            // Toggle on — apply seasonal color
            root.setAttribute('data-theme-season', seasonId);
            setCookie('themeSeason', seasonId, 365);

            // Force-apply seasonal primary color via inline styles
            var seasonColor = SEASONAL_COLORS[seasonId];
            if (seasonColor) {
                var rgb = hexToRgb(seasonColor);
                root.style.setProperty('--primary-accent', seasonColor);
                root.style.setProperty('--primary-color', seasonColor);
                root.style.setProperty('--primary-hover', seasonColor);
                if (rgb) {
                    root.style.setProperty('--primary-accent-rgb', rgb.r + ', ' + rgb.g + ', ' + rgb.b);
                }
                root.style.setProperty('--primary-soft', 'rgba(' + rgb.r + ', ' + rgb.g + ', ' + rgb.b + ', 0.16)');
                root.style.setProperty('--menu-hover-bg', 'rgba(' + rgb.r + ', ' + rgb.g + ', ' + rgb.b + ', 0.08)');

                // Update toggle button
                var btn = document.getElementById('themeCustomizerToggle');
                if (btn) btn.style.background = 'linear-gradient(135deg, #1B7A3D, #D4A017)';
            }
        }

        // Update active state on seasonal buttons
        var seasonBtns = document.querySelectorAll('.seasonal-theme-btn');
        seasonBtns.forEach(function (b) {
            var active = root.getAttribute('data-theme-season') === b.getAttribute('data-season');
            b.classList.toggle('active', active);
        });

        // Re-render particles if on dashboard
        triggerParticleUpdate();
    }

    // ── Build HTML ──
    function buildDrawer() {
        var currentColor = getCookie('primaryColor') || DEFAULT_COLOR;
        var currentMode = getCookie('themeMode') ||
            (document.documentElement.getAttribute('data-bs-theme') || 'light');
        var currentSeason = getCookie('themeSeason');
        if (currentSeason === null) currentSeason = 'ramadan-blue';

        // Overlay
        var overlay = document.createElement('div');
        overlay.className = 'customizer-overlay';
        overlay.id = 'customizerOverlay';

        // Drawer
        var drawer = document.createElement('div');
        drawer.className = 'theme-customizer-drawer';
        drawer.id = 'themeCustomizerDrawer';

        // Build swatch HTML
        var swatchesHtml = '';
        PRESETS.forEach(function (p) {
            var isActive = p.hex.toLowerCase() === currentColor.toLowerCase() ? ' active' : '';
            swatchesHtml +=
                '<div class="color-swatch' + isActive + '" ' +
                'data-color="' + p.hex + '" ' +
                'style="color: ' + p.hex + ';" ' +
                'title="' + p.name + '">' +
                '<div class="color-swatch-inner" style="background: ' + p.hex + ';"></div>' +
                '</div>';
        });

        // Build seasonal themes HTML
        var seasonalHtml = '';
        SEASONAL_THEMES.forEach(function (t) {
            var isActive = currentSeason === t.id ? ' active' : '';
            seasonalHtml +=
                '<button class="seasonal-theme-btn' + isActive + '" data-season="' + t.id + '" title="' + t.name + '">' +
                '<span class="seasonal-icon">' + t.icon + '</span>' +
                '<div class="seasonal-info">' +
                '<span class="seasonal-name">' + t.name + '</span>' +
                '<span class="seasonal-desc">' + t.desc + '</span>' +
                '</div>' +
                '</button>';
        });

        drawer.innerHTML =
            '<div class="customizer-header">' +
            '<div>' +
            '<h5>Theme Customizer</h5>' +
            '<div class="sub">Customize & Preview in Real Time</div>' +
            '</div>' +
            '<button class="customizer-close" id="customizerClose">' +
            '<i class="bx bx-x"></i>' +
            '</button>' +
            '</div>' +
            '<div class="customizer-body">' +
            /* Mode Section */
            '<div class="customizer-section-label">Theming</div>' +
            '<div class="theme-mode-options">' +
            '<button class="theme-mode-btn' + (currentMode === 'light' ? ' active' : '') + '" data-mode="light">' +
            '<i class="bx bx-sun"></i>' +
            '<span>Light</span>' +
            '</button>' +
            '<button class="theme-mode-btn' + (currentMode === 'dark' ? ' active' : '') + '" data-mode="dark">' +
            '<i class="bx bx-moon"></i>' +
            '<span>Dark</span>' +
            '</button>' +
            '</div>' +

            /* Color Section */
            '<div class="customizer-section-label">Primary Color</div>' +
            '<div class="color-swatches">' +
            swatchesHtml +
            '</div>' +

            /* Seasonal Themes Section */
            '<div class="customizer-section-label">Seasonal Theme</div>' +
            '<div class="seasonal-themes">' +
            seasonalHtml +
            '</div>' +

            /* Reset */
            '<button class="customizer-reset" id="customizerReset">' +
            '<i class="bx bx-refresh"></i> Reset to Default' +
            '</button>' +
            '</div>';

        // Append to DOM
        document.body.appendChild(overlay);
        document.body.appendChild(drawer);

        // Apply fallback on first load if missing
        if (getCookie('themeSeason') === null) {
            applySeasonalTheme('ramadan-blue');
        }

        // Toggle Button
        var toggle = document.createElement('button');
        toggle.className = 'theme-customizer-toggle';
        toggle.id = 'themeCustomizerToggle';
        toggle.title = 'Theme Customizer';
        toggle.style.backgroundColor = currentColor;
        toggle.innerHTML = '<i class="bx bx-cog"></i>';

        // Append to DOM
        document.body.appendChild(overlay);
        document.body.appendChild(drawer);
        document.body.appendChild(toggle);

        // ── Event Listeners ──
        // Toggle open
        toggle.addEventListener('click', function () {
            drawer.classList.add('open');
            overlay.classList.add('show');
        });

        // Close
        function closeDrawer() {
            drawer.classList.remove('open');
            overlay.classList.remove('show');
        }

        document.getElementById('customizerClose').addEventListener('click', closeDrawer);
        overlay.addEventListener('click', closeDrawer);

        // Escape key
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape' && drawer.classList.contains('open')) {
                closeDrawer();
            }
        });

        // Color swatches
        drawer.querySelectorAll('.color-swatch').forEach(function (swatch) {
            swatch.addEventListener('click', function () {
                var color = this.getAttribute('data-color');
                applyColor(color);
            });
        });

        // Theme mode buttons
        drawer.querySelectorAll('.theme-mode-btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var mode = this.getAttribute('data-mode');
                applyThemeMode(mode);
            });
        });

        // Seasonal theme buttons
        drawer.querySelectorAll('.seasonal-theme-btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var season = this.getAttribute('data-season');
                applySeasonalTheme(season);
            });
        });

        // Reset
        document.getElementById('customizerReset').addEventListener('click', function () {
            applyColor(DEFAULT_COLOR);
            applyThemeMode('light');
            // Remove seasonal theme entirely? The user wants ramadan as default, so reset goes to ramadan
            applySeasonalTheme('ramadan-blue');
        });
    }

    // ── Init ──
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', buildDrawer);
    } else {
        buildDrawer();
    }
})();
