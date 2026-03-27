/**
 * Sneat Pro Chart.js Global Defaults
 * Sets beautiful, consistent styling for all Chart.js charts.
 * Load this file AFTER chart.js and BEFORE any chart code.
 */
(function () {
    'use strict';

    // ── Sneat color palette ──
    window.SneatColors = {
        primary: '#696CFF',
        success: '#71DD37',
        danger: '#FF3E1D',
        warning: '#FFAB00',
        info: '#03C3EC',
        purple: '#836AF9',
        cyan: '#28DAC6',
        blue: '#2B9AFF',
        lightBlue: '#84D0FF',
        yellow: '#FFE800',
        orange: '#FF8132',
        dark: '#4F5D70',
        // Chart-specific sets
        set1: ['#696CFF', '#03C3EC', '#71DD37', '#FFAB00', '#FF3E1D', '#836AF9', '#28DAC6'],
        set2: ['#836AF9', '#FFE800', '#28DAC6', '#2B9AFF', '#84D0FF', '#FF8132', '#4F5D70'],
        set3: ['#696CFF', '#8592A3', '#FF3E1D', '#71DD37', '#FFAB00', '#03C3EC']
    };

    // ── Detect dark mode ──
    function isDarkMode() {
        return document.documentElement.getAttribute('data-bs-theme') === 'dark';
    }

    // ── Theme-aware colors ──
    function getThemeColors() {
        var dark = isDarkMode();
        return {
            paperBg: dark ? '#2B2C40' : '#FFFFFF',
            headingClr: dark ? '#CFC8FF' : '#566A7F',
            bodyClr: dark ? '#A3A4B9' : '#697A8D',
            borderClr: dark ? '#434968' : '#DBDADE',
            secondaryClr: dark ? '#7C7FA0' : '#A1ACB8',
            labelClr: dark ? '#B6BEE3' : '#566A7F'
        };
    }

    // ── Apply global defaults ──
    if (typeof Chart !== 'undefined') {
        var tc = getThemeColors();

        // Font
        Chart.defaults.font.family = "'Public Sans', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif";
        Chart.defaults.font.size = 13;
        Chart.defaults.color = tc.bodyClr;

        // Animation
        Chart.defaults.animation.duration = 500;

        // ── Tooltip ──
        Chart.defaults.plugins.tooltip.backgroundColor = tc.paperBg;
        Chart.defaults.plugins.tooltip.titleColor = tc.headingClr;
        Chart.defaults.plugins.tooltip.bodyColor = tc.bodyClr;
        Chart.defaults.plugins.tooltip.borderWidth = 1;
        Chart.defaults.plugins.tooltip.borderColor = tc.borderClr;
        Chart.defaults.plugins.tooltip.padding = 10;
        Chart.defaults.plugins.tooltip.boxPadding = 4;
        Chart.defaults.plugins.tooltip.usePointStyle = true;
        Chart.defaults.plugins.tooltip.caretSize = 6;
        Chart.defaults.plugins.tooltip.cornerRadius = 8;

        // ── Legend ──
        Chart.defaults.plugins.legend.labels.usePointStyle = true;
        Chart.defaults.plugins.legend.labels.padding = 20;
        Chart.defaults.plugins.legend.labels.boxWidth = 8;
        Chart.defaults.plugins.legend.labels.boxHeight = 8;
        Chart.defaults.plugins.legend.labels.color = tc.bodyClr;

        // ── Scales ──
        Chart.defaults.scale.grid.color = tc.borderClr;
        Chart.defaults.scale.grid.drawBorder = false;
        Chart.defaults.scale.border = Chart.defaults.scale.border || {};
        Chart.defaults.scale.border.color = tc.borderClr;
        Chart.defaults.scale.ticks.color = tc.secondaryClr;

        // ── Bar element ──
        Chart.defaults.elements.bar.borderRadius = { topRight: 15, topLeft: 15 };
        Chart.defaults.elements.bar.borderWidth = 0;
        Chart.defaults.elements.bar.borderColor = 'transparent';

        // ── Line element ──
        Chart.defaults.elements.line.tension = 0.4;
        Chart.defaults.elements.line.borderWidth = 3;

        // ── Point element ──
        Chart.defaults.elements.point.radius = 1;
        Chart.defaults.elements.point.hoverRadius = 5;
        Chart.defaults.elements.point.hoverBorderWidth = 5;
        Chart.defaults.elements.point.borderColor = 'transparent';

        // ── Arc element (doughnut/pie) ──
        Chart.defaults.elements.arc.borderWidth = 0;

        // ── Doughnut ──
        Chart.defaults.datasets.doughnut = Chart.defaults.datasets.doughnut || {};
        Chart.defaults.datasets.doughnut.cutout = '68%';

        // ── Bar ──
        Chart.defaults.datasets.bar = Chart.defaults.datasets.bar || {};
        Chart.defaults.datasets.bar.maxBarThickness = 25;
        Chart.defaults.datasets.bar.borderRadius = { topRight: 15, topLeft: 15 };

        // ── Disable datalabels plugin by default (opt-in per chart) ──
        if (typeof ChartDataLabels !== 'undefined') {
            Chart.defaults.plugins.datalabels = Chart.defaults.plugins.datalabels || {};
            Chart.defaults.plugins.datalabels.display = false;
        }
    }
})();
