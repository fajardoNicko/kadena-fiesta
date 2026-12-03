(function () {
  if (window.lucide) window.lucide.createIcons();

  var toggle = document.querySelector('[data-nav-toggle]');
  var nav = document.querySelector('[data-nav]');
  if (toggle && nav) {
    toggle.addEventListener('click', function () {
      var open = nav.classList.toggle('open');
      toggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    });
  }

  document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
      var msg = form.getAttribute('data-confirm');
      if (msg && !window.confirm(msg)) {
        e.preventDefault();
        e.stopImmediatePropagation();
      }
    });
  });

  document.querySelectorAll('form').forEach(function (form) {
    form.addEventListener('submit', function (e) {
      if (e.defaultPrevented) return;
      var btn = e.submitter || form.querySelector('[data-busy-text]');
      if (btn && btn.hasAttribute('data-busy-text')) {
        btn.setAttribute('disabled', 'disabled');
        btn.innerHTML = '<span class="loading"><i></i><i></i><i></i></span> ' + btn.getAttribute('data-busy-text');
      }
    });
  });

  document.querySelectorAll('[data-tabs]').forEach(function (box, boxIndex) {
    var tabs = Array.prototype.filter.call(box.querySelectorAll('[data-tab]'), function (t) { return t.closest('[data-tabs]') === box; });
    if (!tabs.length) return;
    var key = 'kf-tab-' + location.pathname.split('/')[1] + '-' + boxIndex;
    function panelOf(tab) { return document.getElementById(tab.getAttribute('aria-controls')); }
    function select(tab, focus, remember) {
      tabs.forEach(function (t) {
        var on = t === tab;
        t.setAttribute('aria-selected', on ? 'true' : 'false');
        t.setAttribute('tabindex', on ? '0' : '-1');
        var p = panelOf(t);
        if (p) { if (on) p.removeAttribute('hidden'); else p.setAttribute('hidden', ''); }
      });
      if (focus) tab.focus();
      if (remember) { try { sessionStorage.setItem(key, tab.id); } catch (e) {} }
    }
    var start = tabs.filter(function (t) { return t.getAttribute('aria-selected') === 'true'; })[0] || tabs[0];
    try {
      var saved = sessionStorage.getItem(key);
      var match = saved && document.getElementById(saved);
      if (match && tabs.indexOf(match) >= 0) start = match;
    } catch (e) {}
    box.classList.add('tabs-ready');
    select(start, false, false);
    tabs.forEach(function (t, i) {
      t.addEventListener('click', function () { select(t, false, true); });
      t.addEventListener('keydown', function (e) {
        var next = null;
        if (e.key === 'ArrowDown' || e.key === 'ArrowRight') next = tabs[(i + 1) % tabs.length];
        if (e.key === 'ArrowUp' || e.key === 'ArrowLeft') next = tabs[(i - 1 + tabs.length) % tabs.length];
        if (e.key === 'Home') next = tabs[0];
        if (e.key === 'End') next = tabs[tabs.length - 1];
        if (next) { e.preventDefault(); select(next, true, true); }
      });
    });
  });

  document.addEventListener('click', function (e) {
    document.querySelectorAll('details.menu[open]').forEach(function (m) {
      if (!m.contains(e.target)) m.removeAttribute('open');
    });
  });
  document.addEventListener('keydown', function (e) {
    if (e.key !== 'Escape') return;
    document.querySelectorAll('details.menu[open]').forEach(function (m) {
      m.removeAttribute('open');
      var s = m.querySelector('summary');
      if (s) s.focus();
    });
  });

  var sidebar = document.querySelector('[data-sidebar]');
  if (sidebar && window.matchMedia('(max-width: 960px)').matches) sidebar.removeAttribute('open');

  document.addEventListener('keydown', function (e) {
    var tag = (e.target && e.target.tagName) || '';
    if (/INPUT|TEXTAREA|SELECT/.test(tag) || e.target.isContentEditable || e.altKey || e.ctrlKey || e.metaKey) return;
    var link = null;
    if (e.key === 'ArrowLeft') link = document.querySelector('[data-key-prev]:not(.disabled)');
    if (e.key === 'ArrowRight') link = document.querySelector('[data-key-next]:not(.disabled)');
    if (link) {
      e.preventDefault();
      window.location.href = link.getAttribute('href');
    }
  });

  var chainSelected = document.querySelector('.chain .selected');
  if (chainSelected && chainSelected.scrollIntoView) {
    var wrap = chainSelected.closest('.chain');
    if (wrap) wrap.scrollLeft = chainSelected.offsetLeft - wrap.clientWidth / 2 + chainSelected.clientWidth / 2;
  }
})();
