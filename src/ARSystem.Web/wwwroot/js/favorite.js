/**
 * Favorite Pages Manager
 * Stores favorites in localStorage and provides UI for star toggle + Quick Access.
 */
var Favorite = {
    STORAGE_KEY: 'arFavorites',

    getAll: function () {
        try {
            return JSON.parse(localStorage.getItem(this.STORAGE_KEY)) || [];
        } catch (e) {
            return [];
        }
    },

    save: function (favorites) {
        localStorage.setItem(this.STORAGE_KEY, JSON.stringify(favorites));
    },

    isFavorite: function (url) {
        return this.getAll().some(function (f) { return f.url === url; });
    },

    /** Find icon class from sidebar menu link matching a URL */
    getSidebarIcon: function (url) {
        var links = document.querySelectorAll('#sidebarMenu .menu-link');
        var normalizedUrl = url.replace(/\/+$/, '').toLowerCase();
        for (var i = 0; i < links.length; i++) {
            var href = (links[i].getAttribute('href') || '').replace(/\/+$/, '').toLowerCase();
            if (href && href !== '#' && href !== 'javascript:void(0);' && href === normalizedUrl) {
                var iconEl = links[i].querySelector('.menu-icon');
                if (iconEl) return iconEl.className.replace('menu-icon', '').trim();
            }
        }
        return 'bx bx-link-alt'; // fallback
    },

    add: function (url, title) {
        var favorites = this.getAll();
        if (!favorites.some(function (f) { return f.url === url; })) {
            favorites.push({
                url: url,
                title: title,
                icon: this.getSidebarIcon(url),
                addedAt: new Date().toISOString()
            });
            this.save(favorites);
        }
    },

    remove: function (url) {
        var favorites = this.getAll().filter(function (f) { return f.url !== url; });
        this.save(favorites);
    },

    toggle: function (url, title) {
        if (this.isFavorite(url)) {
            this.remove(url);
            return false;
        } else {
            this.add(url, title);
            return true;
        }
    },

    /** Initialize the star button on every page */
    initButton: function () {
        var btn = document.getElementById('btnFavorite');
        if (!btn) return;

        var currentUrl = window.location.pathname;
        var pageTitle = (document.getElementById('pageHeaderTitle') || {}).textContent || document.title;
        var icon = btn.querySelector('i');

        // Set initial state
        if (Favorite.isFavorite(currentUrl)) {
            icon.className = 'bx bxs-star';
            btn.classList.add('is-favorite');
        }

        btn.addEventListener('click', function () {
            var isFav = Favorite.toggle(currentUrl, pageTitle.trim());
            if (isFav) {
                icon.className = 'bx bxs-star';
                btn.classList.add('is-favorite');
                Favorite.showToast('Added to favorites');
            } else {
                icon.className = 'bx bx-star';
                btn.classList.remove('is-favorite');
                Favorite.showToast('Removed from favorites');
            }
        });
    },

    /** Render Favorite Menu cards on Dashboard */
    renderQuickAccess: function () {
        var container = document.getElementById('favoritesQuickAccess');
        if (!container) return;

        var favorites = this.getAll();
        var emptyState = document.getElementById('favoritesEmpty');
        var grid = document.getElementById('favoritesGrid');

        if (favorites.length === 0) {
            if (emptyState) emptyState.style.display = 'block';
            if (grid) grid.innerHTML = '';
            return;
        }

        if (emptyState) emptyState.style.display = 'none';

        // Color palette for cards
        var colors = [
            { bg: 'rgba(13, 110, 253, 0.12)', color: '#0d6efd', icon: 'bx bx-link-alt' },
            { bg: 'rgba(40, 199, 111, 0.12)', color: '#28c76f', icon: 'bx bx-link-alt' },
            { bg: 'rgba(255, 159, 67, 0.12)', color: '#ff9f43', icon: 'bx bx-link-alt' },
            { bg: 'rgba(234, 84, 85, 0.12)', color: '#ea5455', icon: 'bx bx-link-alt' },
            { bg: 'rgba(0, 207, 232, 0.12)', color: '#00cfe8', icon: 'bx bx-link-alt' },
            { bg: 'rgba(115, 103, 240, 0.12)', color: '#7367f0', icon: 'bx bx-link-alt' }
        ];

        var html = '';
        favorites.forEach(function (fav, i) {
            var c = colors[i % colors.length];
            var iconClass = fav.icon || 'bx bx-link-alt';
            html += '<div class="col-6 col-sm-4 col-md-3 col-lg-2">' +
                '<div class="quick-card position-relative">' +
                '<button class="btn-remove-fav" data-url="' + fav.url + '" title="Remove from favorites">&times;</button>' +
                '<a href="' + fav.url + '" class="quick-card-link text-decoration-none">' +
                '<div class="icon-wrapper" style="background:' + c.bg + ';color:' + c.color + '">' +
                '<i class="' + iconClass + '"></i>' +
                '</div>' +
                '<div>' +
                '<div class="quick-title">' + Favorite.escapeHtml(fav.title) + '</div>' +
                '</div>' +
                '</a>' +
                '</div>' +
                '</div>';
        });

        if (grid) {
            grid.innerHTML = html;

            // Attach remove handlers
            grid.querySelectorAll('.btn-remove-fav').forEach(function (btn) {
                btn.addEventListener('click', function (e) {
                    e.preventDefault();
                    e.stopPropagation();
                    var url = this.getAttribute('data-url');
                    Favorite.remove(url);
                    Favorite.renderQuickAccess();
                    Favorite.showToast('Removed from favorites');
                });
            });
        }
    },

    escapeHtml: function (str) {
        var div = document.createElement('div');
        div.textContent = str;
        return div.innerHTML;
    },

    showToast: function (message) {
        if (typeof toastr !== 'undefined') {
            toastr.success(message, '', { timeOut: 1500, positionClass: 'toast-bottom-right' });
        }
    }
};

// Auto-init on DOM ready
document.addEventListener('DOMContentLoaded', function () {
    Favorite.initButton();
    Favorite.renderQuickAccess();
});
