/* Offline query practice; controls replay verified rows, no database or network is invoked. */
(function () {
  'use strict';
  var all = function (s, el) { return Array.prototype.slice.call((el || document).querySelectorAll(s)); };
  function read(k) { try { return localStorage.getItem(k); } catch (e) { return null; } }
  function write(k, v) { try { localStorage.setItem(k, v); } catch (e) {} }
  all('.query-trace').forEach(function (trace) {
    var frames = all('.query-frame', trace), controls = trace.querySelector('.query-trace-controls'), at = 0;
    controls.hidden = false;
    function show() {
      frames.forEach(function (f, i) { f.hidden = i !== at; });
      controls.querySelector('[data-query-position]').textContent = (at + 1) + ' / ' + frames.length;
      controls.querySelector('[data-query-prev]').disabled = at === 0;
      controls.querySelector('[data-query-next]').disabled = at === frames.length - 1;
    }
    controls.querySelector('[data-query-prev]').onclick = function () { at = Math.max(0, at - 1); show(); };
    controls.querySelector('[data-query-next]').onclick = function () { at = Math.min(frames.length - 1, at + 1); show(); };
    controls.querySelector('[data-query-reset]').onclick = function () { at = 0; show(); }; show();
  });
  function language(value) {
    if (['both', 'sql', 'linq'].indexOf(value) < 0) value = 'both';
    all('[data-query-code]').forEach(function (p) { p.hidden = value !== 'both' && p.getAttribute('data-query-code') !== value; });
    all('[data-query-language]').forEach(function (b) { b.setAttribute('aria-pressed', String(b.getAttribute('data-query-language') === value)); });
    write('hub-query-language', value);
  }
  all('[data-query-language]').forEach(function (b) { b.onclick = function () { language(b.getAttribute('data-query-language')); }; });
  if (all('[data-query-language]').length) language(read('hub-query-language') || 'both');
  var progress = {};
  try { progress = JSON.parse(read('hub-query-practiced') || '{}') || {}; } catch (e) {}
  if (typeof progress !== 'object' || Array.isArray(progress)) progress = {};
  var search = document.getElementById('query-search'), level = document.getElementById('query-level'), status = document.getElementById('query-progress');
  function filter() {
    if (!search) return;
    var q = search.value.trim().toLowerCase(), count = 0, done = 0;
    all('.query-row').forEach(function (r) {
      var checked = r.querySelector('[data-query-practiced]').checked;
      if (checked) done++;
      r.hidden = (q && r.getAttribute('data-query-search').indexOf(q) < 0) || (level.value && level.value !== r.getAttribute('data-query-level')) || (status.value === 'done' && !checked) || (status.value === 'pending' && checked);
      if (!r.hidden) count++;
    });
    all('.query-group').forEach(function (g) { g.hidden = !all('.query-row', g).some(function (r) { return !r.hidden; }); });
    document.getElementById('query-count').textContent = count + ' of ' + all('.query-row').length + ' problems shown · ' + done + ' marked practiced';
  }
  all('[data-query-practiced]').forEach(function (box) {
    var id = box.getAttribute('data-query-practiced'); box.checked = progress[id] === true;
    box.onchange = function () { if (box.checked) progress[id] = true; else delete progress[id]; write('hub-query-practiced', JSON.stringify(progress)); filter(); };
  });
  if (search) { search.addEventListener('input', filter); level.addEventListener('change', filter); status.addEventListener('change', filter); filter(); }
}());
