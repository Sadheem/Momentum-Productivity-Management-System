(function () {
    'use strict';

    var root = document.documentElement;
    var colorScheme = window.matchMedia ? window.matchMedia('(prefers-color-scheme: dark)') : null;

    function getPreference() {
        try { return localStorage.getItem('momentum-theme') || root.dataset.themePreference || 'system'; }
        catch (ignore) { return root.dataset.themePreference || 'system'; }
    }

    function applyTheme(preference, persist) {
        var selected = preference === 'light' || preference === 'dark' ? preference : 'system';
        var dark = selected === 'dark' || (selected === 'system' && colorScheme && colorScheme.matches);
        root.dataset.theme = dark ? 'dark' : 'light';
        root.dataset.themePreference = selected;
        if (persist) {
            try { localStorage.setItem('momentum-theme', selected); } catch (ignore) { }
        }
        document.querySelectorAll('[data-theme-toggle]').forEach(function (button) {
            button.setAttribute('aria-label', 'Appearance: ' + selected + '. Change appearance');
        });
    }

    applyTheme(getPreference(), false);

    document.querySelectorAll('[data-theme-toggle]').forEach(function (button) {
        button.addEventListener('click', function () {
            var current = getPreference();
            applyTheme(current === 'system' ? 'light' : current === 'light' ? 'dark' : 'system', true);
        });
    });

    if (colorScheme) {
        var updateSystemTheme = function () {
            if (getPreference() === 'system') applyTheme('system', false);
        };
        if (colorScheme.addEventListener) colorScheme.addEventListener('change', updateSystemTheme);
        else if (colorScheme.addListener) colorScheme.addListener(updateSystemTheme);
    }

    var menuButton = document.querySelector('[data-menu-toggle]');
    var menuMedia = window.matchMedia ? window.matchMedia('(max-width: 900px)') : null;

    function setNavigation(open) {
        var shouldOpen = !!open && (!menuMedia || menuMedia.matches);
        document.body.classList.toggle('nav-open', shouldOpen);
        if (menuButton) {
            menuButton.setAttribute('aria-expanded', shouldOpen ? 'true' : 'false');
            menuButton.setAttribute('aria-label', shouldOpen ? 'Close navigation' : 'Open navigation');
            menuButton.setAttribute('title', shouldOpen ? 'Close navigation' : 'Open navigation');
        }
    }

    if (menuButton) {
        menuButton.addEventListener('click', function (event) {
            event.preventDefault();
            event.stopPropagation();
            setNavigation(menuButton.getAttribute('aria-expanded') !== 'true');
        });
    }

    document.querySelectorAll('[data-menu-close], .sidebar .nav-link').forEach(function (element) {
        element.addEventListener('click', function () { setNavigation(false); });
    });

    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && document.body.classList.contains('nav-open')) {
            setNavigation(false);
            if (menuButton) menuButton.focus();
        }
    });

    if (menuMedia) {
        var resetMenuOnDesktop = function (event) { if (!event.matches) setNavigation(false); };
        if (menuMedia.addEventListener) menuMedia.addEventListener('change', resetMenuOnDesktop);
        else if (menuMedia.addListener) menuMedia.addListener(resetMenuOnDesktop);
    }

    // Native Windows select popups ignore page CSS for their blue option highlight.
    // Keep the original select as the submitted ASP.NET field and provide a themed,
    // keyboard-accessible menu as its visible control.
    var selectCounter = 0;
    function enhanceSelect(select) {
        if (select.dataset.momentumEnhanced || select.multiple || select.size > 1) return;
        select.dataset.momentumEnhanced = 'true';

        var wrapper = document.createElement('div');
        wrapper.className = 'select-control';
        select.parentNode.insertBefore(wrapper, select);
        wrapper.appendChild(select);

        var labelText = Array.prototype.map.call(select.labels || [], function (label) {
            return label.textContent.trim();
        }).filter(Boolean).join(' ');
        var trigger = document.createElement('button');
        trigger.type = 'button';
        trigger.className = 'select-trigger';
        trigger.setAttribute('aria-haspopup', 'listbox');
        trigger.setAttribute('aria-expanded', 'false');
        if (labelText) trigger.setAttribute('aria-label', labelText);
        if (select.disabled) trigger.disabled = true;

        var value = document.createElement('span');
        value.className = 'select-trigger-value';
        var chevron = document.createElement('span');
        chevron.className = 'select-chevron';
        chevron.setAttribute('aria-hidden', 'true');
        trigger.appendChild(value);
        trigger.appendChild(chevron);

        var list = document.createElement('div');
        list.className = 'select-options';
        list.id = 'momentum-select-options-' + (++selectCounter);
        list.setAttribute('role', 'listbox');
        list.hidden = true;
        trigger.setAttribute('aria-controls', list.id);

        select.classList.add('select-native-hidden');
        select.tabIndex = -1;
        select.setAttribute('aria-hidden', 'true');
        wrapper.appendChild(trigger);
        wrapper.appendChild(list);

        function sync() {
            var selected = select.options[select.selectedIndex];
            value.textContent = selected ? selected.text : '';
            Array.prototype.forEach.call(list.children, function (optionButton, index) {
                optionButton.setAttribute('aria-selected', index === select.selectedIndex ? 'true' : 'false');
            });
        }

        Array.prototype.forEach.call(select.options, function (option, index) {
            var optionButton = document.createElement('button');
            optionButton.type = 'button';
            optionButton.className = 'select-option';
            optionButton.setAttribute('role', 'option');
            optionButton.setAttribute('aria-selected', 'false');
            optionButton.textContent = option.text;
            optionButton.disabled = option.disabled;
            optionButton.addEventListener('click', function () {
                select.selectedIndex = index;
                select.dispatchEvent(new Event('change', { bubbles: true }));
                sync();
                close();
                trigger.focus();
            });
            list.appendChild(optionButton);
        });

        function close() {
            list.hidden = true;
            trigger.setAttribute('aria-expanded', 'false');
            wrapper.classList.remove('is-open');
            var settingsSection = wrapper.closest('.settings-section');
            if (settingsSection) settingsSection.classList.remove('dropdown-open');
        }
        function open() {
            if (select.disabled) return;
            document.querySelectorAll('.select-control.is-open').forEach(function (openWrapper) {
                if (openWrapper !== wrapper) {
                    openWrapper.classList.remove('is-open');
                    openWrapper.querySelector('.select-options').hidden = true;
                    openWrapper.querySelector('.select-trigger').setAttribute('aria-expanded', 'false');
                    var previousSection = openWrapper.closest('.settings-section');
                    if (previousSection) previousSection.classList.remove('dropdown-open');
                }
            });
            sync();
            list.hidden = false;
            wrapper.classList.add('is-open');
            var settingsSection = wrapper.closest('.settings-section');
            if (settingsSection) settingsSection.classList.add('dropdown-open');
            trigger.setAttribute('aria-expanded', 'true');
            var active = list.children[select.selectedIndex] || list.querySelector('.select-option:not(:disabled)');
            if (active) active.focus();
        }

        trigger.addEventListener('click', function () {
            if (list.hidden) open(); else close();
        });
        trigger.addEventListener('keydown', function (event) {
            if (event.key === 'ArrowDown' || event.key === 'Enter' || event.key === ' ') {
                event.preventDefault();
                open();
            }
        });
        list.addEventListener('keydown', function (event) {
            var options = Array.prototype.slice.call(list.querySelectorAll('.select-option:not(:disabled)'));
            var currentIndex = options.indexOf(document.activeElement);
            if (event.key === 'Escape') { event.preventDefault(); close(); trigger.focus(); }
            else if (event.key === 'ArrowDown' || event.key === 'ArrowUp' || event.key === 'Home' || event.key === 'End') {
                event.preventDefault();
                var nextIndex = event.key === 'Home' ? 0 : event.key === 'End' ? options.length - 1 :
                    (currentIndex + (event.key === 'ArrowDown' ? 1 : -1) + options.length) % options.length;
                if (options[nextIndex]) options[nextIndex].focus();
            } else if (event.key === 'Enter' || event.key === ' ') {
                event.preventDefault();
                if (document.activeElement) document.activeElement.click();
            }
        });
        select.addEventListener('change', sync);
        Array.prototype.forEach.call(select.labels || [], function (label) {
            label.addEventListener('click', function (event) {
                event.preventDefault();
                event.stopPropagation();
                trigger.focus();
                open();
            });
        });
        sync();
    }

    document.querySelectorAll('select.form-select').forEach(enhanceSelect);
    var savedThemeSelect = document.querySelector('select[id$="ThemeInput"]');
    if (savedThemeSelect) {
        savedThemeSelect.addEventListener('change', function () {
            var selectedTheme = savedThemeSelect.value.toLowerCase();
            if (selectedTheme === 'light' || selectedTheme === 'dark') applyTheme(selectedTheme, false);
        });
    }
    document.addEventListener('click', function (event) {
        if (!event.target.closest('.select-control')) {
            document.querySelectorAll('.select-control.is-open').forEach(function (wrapper) {
                wrapper.classList.remove('is-open');
                wrapper.querySelector('.select-options').hidden = true;
                wrapper.querySelector('.select-trigger').setAttribute('aria-expanded', 'false');
                var settingsSection = wrapper.closest('.settings-section');
                if (settingsSection) settingsSection.classList.remove('dropdown-open');
            });
        }
    });

    document.querySelectorAll('[data-password-toggle]').forEach(function (button) {
        button.addEventListener('click', function () {
            var input = document.getElementById(button.getAttribute('data-password-toggle'));
            if (!input) return;
            var show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            button.textContent = show ? 'Hide' : 'Show';
            button.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
        });
    });

    window.MomentumDrawActivity = function (canvasId, data, monthly) {
        var canvas = document.getElementById(canvasId);
        if (!canvas || !data || !data.length) return;
        if (window.Chart) {
            var style = getComputedStyle(root);
            var ink = style.getPropertyValue('--muted').trim();
            var grid = style.getPropertyValue('--line').trim();
            var accent = style.getPropertyValue('--accent').trim();
            new window.Chart(canvas, {
                type: monthly ? 'line' : 'bar',
                data: { labels: data.map(function (x) { return x.day; }), datasets: [
                    { label: 'Tasks completed', data: data.map(function (x) { return x.tasks; }), backgroundColor: accent, borderColor: accent, borderRadius: 5, maxBarThickness: 22, tension: .32, fill: false },
                    { label: 'Habit check-ins', data: data.map(function (x) { return x.habits; }), backgroundColor: '#4eb998', borderColor: '#4eb998', borderRadius: 5, maxBarThickness: 22, tension: .32, fill: false }
                ] },
                options: { maintainAspectRatio: false, responsive: true, interaction: { mode: 'index', intersect: false }, plugins: { legend: { labels: { color: ink, usePointStyle: true, boxWidth: 8, boxHeight: 8, font: { size: 11 } } } }, scales: { x: { grid: { display: false }, ticks: { color: ink, autoSkip: true, maxTicksLimit: 12, maxRotation: 0 } }, y: { beginAtZero: true, ticks: { precision: 0, color: ink }, grid: { color: grid } } } }
            });
            return;
        }

        var ns = 'http://www.w3.org/2000/svg';
        var svg = document.createElementNS(ns, 'svg');
        var style = getComputedStyle(root);
        var ink = style.getPropertyValue('--muted').trim() || '#888';
        var grid = style.getPropertyValue('--line').trim() || '#ddd';
        var accent = style.getPropertyValue('--accent').trim() || '#006466';
        var green = '#4eb998';
        var width = 720, height = 250, left = 42, right = 12, top = 18, bottom = 34;
        var plotWidth = width - left - right, plotHeight = height - top - bottom;
        var max = Math.max.apply(null, data.map(function (x) { return Math.max(x.tasks, x.habits); }).concat([1]));
        var step = plotWidth / data.length;
        var add = function (tag, attrs, text) {
            var el = document.createElementNS(ns, tag);
            Object.keys(attrs || {}).forEach(function (key) { el.setAttribute(key, attrs[key]); });
            if (text !== undefined) el.textContent = text;
            svg.appendChild(el);
            return el;
        };
        svg.setAttribute('viewBox', '0 0 ' + width + ' ' + height);
        svg.setAttribute('width', '100%');
        svg.setAttribute('height', '100%');
        svg.setAttribute('role', 'img');
        svg.setAttribute('aria-label', canvas.getAttribute('aria-label') || 'Productivity activity chart');
        for (var tick = 0; tick <= 4; tick++) {
            var value = max * tick / 4;
            var y = top + plotHeight - plotHeight * tick / 4;
            add('line', { x1: left, x2: width - right, y1: y, y2: y, stroke: grid, 'stroke-width': 1 });
            add('text', { x: left - 8, y: y + 4, fill: ink, 'font-size': 10, 'text-anchor': 'end' }, String(Math.round(value)));
        }
        add('line', { x1: left, x2: width - right, y1: top + plotHeight, y2: top + plotHeight, stroke: grid, 'stroke-width': 1 });
        if (monthly) {
            ['tasks', 'habits'].forEach(function (key, series) {
                var color = series ? green : accent;
                var points = data.map(function (entry, i) { return (left + step * (i + .5)) + ',' + (top + plotHeight - plotHeight * entry[key] / max); }).join(' ');
                add('polyline', { points: points, fill: 'none', stroke: color, 'stroke-width': 2.5, 'stroke-linejoin': 'round', 'stroke-linecap': 'round' });
                data.forEach(function (entry, i) { add('circle', { cx: left + step * (i + .5), cy: top + plotHeight - plotHeight * entry[key] / max, r: 2.5, fill: color }); });
            });
        } else {
            var barWidth = Math.max(3, Math.min(18, step * .28));
            data.forEach(function (entry, i) {
                var x = left + step * (i + .5);
                [['tasks', -barWidth * .58, accent], ['habits', barWidth * .58, green]].forEach(function (item) {
                    var barHeight = plotHeight * entry[item[0]] / max;
                    add('rect', { x: x + item[1] - barWidth / 2, y: top + plotHeight - barHeight, width: barWidth, height: Math.max(0, barHeight), rx: 2, fill: item[2] });
                });
            });
        }
        var labelEvery = Math.max(1, Math.ceil(data.length / 8));
        data.forEach(function (entry, i) { if (i % labelEvery === 0 || i === data.length - 1) add('text', { x: left + step * (i + .5), y: height - 8, fill: ink, 'font-size': 9, 'text-anchor': 'middle' }, entry.day); });
        [['Tasks completed', accent], ['Habit check-ins', green]].forEach(function (item, i) {
            var x = width - 205 + i * 110;
            add('circle', { cx: x, cy: 8, r: 4, fill: item[1] });
            add('text', { x: x + 8, y: 11, fill: ink, 'font-size': 9 }, item[0]);
        });
        canvas.parentNode.replaceChild(svg, canvas);
    };
}());
