/* Offline DSA controls. No network, eval, frameworks or external assets. */
(function () {
  'use strict';
  var all = function (s, p) { return Array.prototype.slice.call((p || document).querySelectorAll(s)); };
  function read(k) { try { return localStorage.getItem(k); } catch (e) { return null; } }
  function write(k, v) { try { localStorage.setItem(k, v); } catch (e) {} }
  all('.dsa-trace').forEach(function (trace) {
    var frames = all('.dsa-frame', trace), at = 0;
    var controls = trace.querySelector('.dsa-controls');
    controls.hidden = false;
    function show() {
      frames.forEach(function (f, i) { f.hidden = i !== at; });
      controls.querySelector('[data-trace-position]').textContent = (at + 1) + ' / ' + frames.length;
      controls.querySelector('[data-trace-prev]').disabled = at === 0;
      controls.querySelector('[data-trace-next]').disabled = at === frames.length - 1;
    }
    controls.querySelector('[data-trace-prev]').onclick = function () { at = Math.max(0, at - 1); show(); };
    controls.querySelector('[data-trace-next]').onclick = function () { at = Math.min(frames.length - 1, at + 1); show(); };
    controls.querySelector('[data-trace-reset]').onclick = function () { at = 0; show(); };
    show();
  });
  function language(value) {
    if (['both', 'java', 'csharp'].indexOf(value) < 0) value = 'both';
    all('[data-code-language]').forEach(function (panel) { panel.hidden = value !== 'both' && panel.getAttribute('data-code-language') !== value; });
    all('[data-language]').forEach(function (button) { button.setAttribute('aria-pressed', String(button.getAttribute('data-language') === value)); });
    write('hub-dsa-language', value);
  }
  all('[data-language]').forEach(function (button) { button.onclick = function () { language(button.getAttribute('data-language')); }; });
  if (all('[data-language]').length) language(read('hub-dsa-language') || 'both');
  function revealHash() {
    var id = decodeURIComponent(location.hash.slice(1));
    var section = document.getElementById(id);
    if (section && section.classList.contains('dsa-approach')) section.querySelector('details').open = true;
  }
  window.addEventListener('hashchange', revealHash); revealHash();
  var progress = {};
  try { progress = JSON.parse(read('hub-dsa-practiced') || '{}') || {}; } catch (e) {}
  if (typeof progress !== 'object' || Array.isArray(progress)) progress = {};
  var search = document.getElementById('dsa-search'), difficulty = document.getElementById('dsa-difficulty'), status = document.getElementById('dsa-status');
  function filter() {
    if (!search) return;
    var q = search.value.trim().toLowerCase(), visible = 0, done = 0;
    all('.dsa-row').forEach(function (row) {
      var checked = row.querySelector('[data-practiced]').checked;
      if (checked) done++;
      row.hidden = (q && row.getAttribute('data-search').indexOf(q) < 0) || (difficulty.value && difficulty.value !== row.getAttribute('data-difficulty')) || (status.value === 'done' && !checked) || (status.value === 'pending' && checked);
      if (!row.hidden) visible++;
    });
    all('.dsa-pattern').forEach(function (group) { group.hidden = !all('.dsa-row', group).some(function (r) { return !r.hidden; }); });
    document.getElementById('dsa-count').textContent = visible + ' of 150 problems shown · ' + done + ' marked practiced';
  }
  all('[data-practiced]').forEach(function (box) {
    box.checked = progress[box.getAttribute('data-practiced')] === true;
    box.onchange = function () {
      var id = box.getAttribute('data-practiced');
      if (box.checked) progress[id] = true; else delete progress[id];
      write('hub-dsa-practiced', JSON.stringify(progress)); filter();
    };
  });
  if (search) { search.addEventListener('input', filter); difficulty.addEventListener('change', filter); status.addEventListener('change', filter); filter(); }
}());
