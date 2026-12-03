(function () {
  if (window.lucide) window.lucide.createIcons();
  var root = document.querySelector('[data-present]');
  if (!root) return;
  var slides = root.querySelectorAll('[data-slide]');
  var count = root.querySelector('[data-present-count]');
  var exitUrl = root.getAttribute('data-exit') || '/';
  var index = parseInt(root.getAttribute('data-start'), 10) || 0;

  function show(next) {
    if (!slides.length) return;
    index = Math.max(0, Math.min(slides.length - 1, next));
    slides.forEach(function (s, i) { if (i === index) s.removeAttribute('hidden'); else s.setAttribute('hidden', ''); });
    if (count) count.textContent = 'Slide ' + (index + 1) + ' of ' + slides.length;
    var prev = root.querySelector('[data-present-prev]');
    var nextBtn = root.querySelector('[data-present-next]');
    if (prev) prev.disabled = index === 0;
    if (nextBtn) nextBtn.disabled = index === slides.length - 1;
    if (window.history && window.history.replaceState) {
      var url = new URL(window.location.href);
      url.searchParams.set('s', index + 1);
      window.history.replaceState(null, '', url.toString());
    }
  }

  function exit() {
    if (document.fullscreenElement && document.exitFullscreen) document.exitFullscreen();
    window.location.href = exitUrl;
  }

  document.addEventListener('keydown', function (e) {
    if (e.altKey || e.ctrlKey || e.metaKey) return;
    switch (e.key) {
      case 'ArrowRight': case 'ArrowDown': case 'PageDown': case ' ': e.preventDefault(); show(index + 1); break;
      case 'ArrowLeft': case 'ArrowUp': case 'PageUp': e.preventDefault(); show(index - 1); break;
      case 'Home': e.preventDefault(); show(0); break;
      case 'End': e.preventDefault(); show(slides.length - 1); break;
      case 'Escape': if (!document.fullscreenElement) exit(); break;
      case 'f': case 'F': toggleFull(); break;
    }
  });

  function toggleFull() {
    if (!document.fullscreenEnabled) return;
    if (document.fullscreenElement) document.exitFullscreen();
    else root.requestFullscreen().catch(function () {});
  }

  var full = root.querySelector('[data-present-full]');
  if (full) full.addEventListener('click', toggleFull);
  var p = root.querySelector('[data-present-prev]');
  var n = root.querySelector('[data-present-next]');
  if (p) p.addEventListener('click', function () { show(index - 1); });
  if (n) n.addEventListener('click', function () { show(index + 1); });
  root.querySelector('.present-stage').addEventListener('click', function (e) {
    if (e.target.closest('a,button')) return;
    var rect = e.currentTarget.getBoundingClientRect();
    show(e.clientX < rect.left + rect.width / 3 ? index - 1 : index + 1);
  });
  show(index);
})();
