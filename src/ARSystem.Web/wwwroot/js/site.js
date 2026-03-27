// Initialize theme mode
function initTheme() {
    const themeMode = getCookie('themeMode') || 'light';
    document.documentElement.setAttribute('data-theme', themeMode);
    document.documentElement.setAttribute('data-bs-theme', themeMode);

    // Update CSS variables
    const root = document.documentElement;
    const primaryColor = getCookie('primaryColor') || '#696CFF';
    root.style.setProperty('--primary-accent', primaryColor);
    root.style.setProperty('--primary-color', primaryColor);
    root.style.setProperty('--primary-hover', primaryColor);

    // Convert hex to RGB for rgba usage
    const hexToRgb = hex => {
        const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
        return result ? {
            r: parseInt(result[1], 16),
            g: parseInt(result[2], 16),
            b: parseInt(result[3], 16)
        } : null;
    };

    const rgb = hexToRgb(primaryColor);
    if (rgb) {
        root.style.setProperty('--primary-accent-rgb', `${rgb.r}, ${rgb.g}, ${rgb.b}`);
    }
}

// Cookie helper functions
function getCookie(name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
}

function setCookie(name, value, days) {
    const date = new Date();
    date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
    document.cookie = `${name}=${value};expires=${date.toUTCString()};path=/`;
}

// Initialize dashboard charts
function initializeDashboardCharts() {
    const primaryAccent = getComputedStyle(document.documentElement).getPropertyValue('--primary-accent').trim();
    const textMuted = getComputedStyle(document.documentElement).getPropertyValue('--text-muted').trim();
    const cardBg = getComputedStyle(document.documentElement).getPropertyValue('--card-bg').trim();

    // Analytics Chart (Bar) — Sneat Style
    const ctxAnalytics = document.getElementById('analyticsChart')?.getContext('2d');
    if (ctxAnalytics) {
        const sc = window.SneatColors || {};
        window.analyticsChartInstance = new Chart(ctxAnalytics, {
            type: 'bar',
            data: {
                labels: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug'],
                datasets: [{
                    label: 'Revenue',
                    data: [3500, 3000, 4000, 2800, 4500, 3200, 3800, 4800],
                    backgroundColor: sc.primary || primaryAccent,
                    borderColor: 'transparent',
                    maxBarThickness: 25,
                    barPercentage: 0.6,
                    categoryPercentage: 0.7
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        displayColors: false,
                        callbacks: {
                            label: function (context) {
                                return 'Rp ' + context.parsed.y.toLocaleString();
                            }
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { borderDash: [5, 5] },
                        ticks: {
                            callback: function (value) {
                                return 'Rp ' + value.toLocaleString();
                            }
                        }
                    },
                    x: {
                        grid: { display: false }
                    }
                }
            }
        });
    }

    // Activity Chart (Doughnut) — Sneat Style
    const ctxActivity = document.getElementById('activityChart')?.getContext('2d');
    const activityLegendItems = document.querySelectorAll('#activityLegend li');

    if (ctxActivity && activityLegendItems.length >= 3) {
        const sc = window.SneatColors || {};
        const activityColors = [sc.primary || primaryAccent, sc.info || '#03C3EC', sc.dark || '#4F5D70'];
        activityLegendItems.forEach((item, index) => {
            if (activityColors[index]) {
                item.style.setProperty('--color', activityColors[index]);
            }
        });

        window.activityChartInstance = new Chart(ctxActivity, {
            type: 'doughnut',
            data: {
                datasets: [{
                    label: 'Activity',
                    data: [70, 20, 10],
                    backgroundColor: activityColors,
                    pointStyle: 'rectRounded'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                animation: {
                    animateRotate: true,
                    animateScale: true
                }
            }
        });
    }
}

// Toggle theme mode
function toggleTheme() {
    const currentTheme = document.documentElement.getAttribute('data-theme');
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', newTheme);
    setCookie('themeMode', newTheme, 365);
}

// Initialize on DOM load
document.addEventListener('DOMContentLoaded', function () {
    initTheme();

    // Theme toggle button
    document.querySelector('.theme-toggle')?.addEventListener('click', toggleTheme);

    // Initialize Select2
    //$('#companyGroupSelect').select2({
    //    minimumResultsForSearch: Infinity,
    //    dropdownParent: $('#companyGroupSelect-dropdown')
    //});

    // Company group change handler


    // Sidebar toggle
    const sidebar = document.getElementById('sidebar');
    const sidebarToggler = document.getElementById('sidebarToggler');

    function toggleSidebar() {
        document.body.classList.toggle('sidebar-collapsed');
        sidebar.classList.toggle('collapsed');
    }

    if (sidebarToggler) {
        sidebarToggler.addEventListener('click', toggleSidebar);
    }

    // Navigation active state
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('#sidebar .nav-link');

    navLinks.forEach(link => {
        const linkPath = link.getAttribute('href');
        if (linkPath && linkPath !== '#' && currentPath.startsWith(linkPath)) {
            link.classList.add('active');

            // Expand parent menus
            let parent = link.closest('.collapse');
            while (parent) {
                const parentLink = document.querySelector(`a[href="#${parent.id}"]`);
                if (parentLink) {
                    parentLink.setAttribute('aria-expanded', 'true');
                    const bsCollapse = bootstrap.Collapse.getInstance(parent) ||
                        new bootstrap.Collapse(parent, { toggle: false });
                    bsCollapse.show();
                }
                parent = parent.parentElement.closest('.collapse');
            }
        }
    });

    // Initialize charts if on dashboard
    if (document.getElementById('analyticsChart')) {
        initializeDashboardCharts();
    }

    // Add smooth transitions
    document.querySelectorAll('a, button, .nav-link').forEach(element => {
        element.style.transition = 'all 0.25s ease';
    });

    // Notification bell animation
    const notificationBell = document.querySelector('.notification-bell');
    if (notificationBell) {
        notificationBell.addEventListener('click', function () {
            this.classList.add('ringing');
            setTimeout(() => this.classList.remove('ringing'), 1000);
        });
    }
});

// Add animation to notification bell
document.addEventListener('DOMContentLoaded', function () {
    const style = document.createElement('style');
    style.innerHTML = `
        @keyframes ring {
            0% { transform: rotate(0deg); }
            25% { transform: rotate(15deg); }
            50% { transform: rotate(-15deg); }
            75% { transform: rotate(10deg); }
            100% { transform: rotate(0deg); }
        }
        .notification-bell.ringing {
            animation: ring 0.5s ease-in-out;
        }
    `;
    document.head.appendChild(style);
});

// Resize charts on window resize
window.addEventListener('resize', function () {
    if (window.analyticsChartInstance) {
        window.analyticsChartInstance.resize();
    }
    if (window.activityChartInstance) {
        window.activityChartInstance.resize();
    }
});