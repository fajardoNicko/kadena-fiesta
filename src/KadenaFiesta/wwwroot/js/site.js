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
