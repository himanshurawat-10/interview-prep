/* Knowledge Hub — shared behaviour. Offline, dependency-free, works on file:// */
(function () {
  'use strict';
  var HUB = window.HUB || { pages: [], sections: [], icons: {} };
  var body = document.body;
  var ROOT = body.getAttribute('data-root') || '';
  var PAGE = body.getAttribute('data-page') || '';

  function store(k, v) {
    try { if (v === undefined) return localStorage.getItem(k); localStorage.setItem(k, v); } catch (e) { return null; }
  }
  function esc(s) { return String(s).replace(/[&<>"]/g, function (c) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]; }); }
  function $(sel, el) { return (el || document).querySelector(sel); }
  function $$(sel, el) { return Array.prototype.slice.call((el || document).querySelectorAll(sel)); }
  function stripMd(s) { return String(s).replace(/`([^`]+)`/g, '$1').replace(/\*\*([^*]+)\*\*/g, '$1').replace(/\*([^*]+)\*/g, '$1'); }
  function mdInline(s) {
    return esc(s).replace(/`([^`]+)`/g, '<code>$1</code>').replace(/\*\*([^*]+)\*\*/g, '<b>$1</b>');
  }

  /* ------------------------------------------------------------ theme */
  var themeBtn = $('#themeToggle');
  if (themeBtn) themeBtn.addEventListener('click', function () {
    var cur = document.documentElement.getAttribute('data-theme') === 'light' ? 'dark' : 'light';
    document.documentElement.setAttribute('data-theme', cur);
    store('hub-theme', cur);
  });

  /* ------------------------------------------------------------ sidebar */
  var isMobile = function () { return window.matchMedia('(max-width: 960px)').matches; };
  if (store('hub-side-collapsed') === '1' && !isMobile()) body.classList.add('side-collapsed');
  var sideBtn = $('#sidebarToggle');
  if (sideBtn) sideBtn.addEventListener('click', function () {
    if (isMobile()) { body.classList.toggle('side-open'); }
    else { body.classList.toggle('side-collapsed'); store('hub-side-collapsed', body.classList.contains('side-collapsed') ? '1' : '0'); }
  });
  var scrim = $('#scrim');
  if (scrim) scrim.addEventListener('click', function () { body.classList.remove('side-open'); });

  function groupsFor(type) {
    var order = [], map = {};
    HUB.pages.forEach(function (p) {
      if (p.type !== type) return;
      if (!map[p.group]) { map[p.group] = []; order.push(p.group); }
      map[p.group].push(p);
    });
    return order.map(function (g) { return { name: g, pages: map[g] }; });
  }

  var openState = {};
  try { openState = JSON.parse(store('hub-side-open') || '{}') || {}; } catch (e) { openState = {}; }

  function renderTree() {
    var nav = $('#sideTree');
    if (!nav) return;
    var html = '<div class="tree"><a class="home-link' + (PAGE === 'index' ? ' current' : '') + '" href="' + ROOT + 'index.html">⌂ Home · Dashboard</a>';
    html += '<a class="home-link' + (PAGE === 'coverage-audit' ? ' current' : '') + '" href="' + ROOT + 'coverage-audit.html">🧪 Six-track scenario audit</a>';
    html += '<a class="home-link' + (PAGE === 'study-plan' ? ' current' : '') + '" href="' + ROOT + 'study-plan.html">◇ Full-stack study plan</a>';
    html += '<a class="home-link' + (PAGE === 'query-practice' ? ' current' : '') + '" href="' + ROOT + 'query-practice.html">▤ SQL + LINQ practice</a>';
    html += '<a class="home-link' + (PAGE === 'dsa' ? ' current' : '') + '" href="' + ROOT + 'dsa.html">⌘ DSA · NeetCode 150</a>';
    HUB.sections.forEach(function (sec) {
      var groups = groupsFor(sec.key);
      if (!groups.length) return;
      html += '<div class="tree-sec">' + esc(sec.name) + '</div>';
      groups.forEach(function (g) {
        var hasCurrent = g.pages.some(function (p) { return p.id === PAGE; });
        var key = sec.key + ':' + g.name;
        var open = hasCurrent || openState[key] === true || (openState[key] === undefined && PAGE === 'index' && false);
        var ready = g.pages.filter(function (p) { return p.ready; }).length;
        html += '<details data-key="' + esc(key) + '"' + (open ? ' open' : '') + '><summary>' + (HUB.icons[g.name] || '•') + ' ' + esc(g.name) +
          '<span class="count">' + ready + '/' + g.pages.length + '</span></summary><ul>';
        g.pages.forEach(function (p) {
          html += '<li data-title="' + esc((p.title + ' ' + p.tags.join(' ')).toLowerCase()) + '">' +
            (p.ready ? '<a href="' + ROOT + p.url + '"' + (p.id === PAGE ? ' class="current" aria-current="page"' : '') + '>' + esc(p.title) + '</a>'
              : '<span class="pending" title="Not generated yet">' + esc(p.title) + '</span>') + '</li>';
        });
        html += '</ul></details>';
      });
    });
    nav.innerHTML = html + '</div>';
    $$('details[data-key]', nav).forEach(function (d) {
      d.addEventListener('toggle', function () {
        if (nav.getAttribute('data-filtering')) return;
        openState[d.getAttribute('data-key')] = d.open;
        store('hub-side-open', JSON.stringify(openState));
      });
    });
    var cur = $('a.current', nav);
    if (cur) setTimeout(function () { cur.scrollIntoView({ block: 'center' }); }, 0);
  }
  renderTree();

  var sideFilter = $('#sideFilter');
  if (sideFilter) sideFilter.addEventListener('input', function () {
    var q = sideFilter.value.trim().toLowerCase();
    var nav = $('#sideTree');
    if (q) nav.setAttribute('data-filtering', '1'); else nav.removeAttribute('data-filtering');
    $$('details[data-key]', nav).forEach(function (d) {
      var any = false;
      $$('li', d).forEach(function (li) {
        var hit = !q || li.getAttribute('data-title').indexOf(q) >= 0 || d.getAttribute('data-key').toLowerCase().indexOf(q) >= 0;
        li.style.display = hit ? '' : 'none';
        if (hit) any = true;
      });
      d.style.display = any ? '' : 'none';
      if (q) d.open = any;
      else d.open = openState[d.getAttribute('data-key')] === true || !!$('a.current', d);
    });
  });

  /* ------------------------------------------------------------ search */
  function searchPages(q, opts) {
    opts = opts || {};
    var terms = q.toLowerCase().split(/\s+/).filter(Boolean);
    var res = [];
    HUB.pages.forEach(function (p) {
      if (opts.type && opts.type !== 'all' && p.type !== opts.type) return;
      if (opts.tags && opts.tags.length && !opts.tags.every(function (t) { return p.tags.indexOf(t) >= 0; })) return;
      if (!terms.length) { res.push({ p: p, score: 0 }); return; }
      var title = p.title.toLowerCase(), tags = p.tags.join(' ').toLowerCase(), group = p.group.toLowerCase();
      var tldr = (p.tldr || []).join(' ').toLowerCase(), heads = (p.h || []).join(' | ').toLowerCase();
      var score = 0, hit = null;
      for (var i = 0; i < terms.length; i++) {
        var t = terms[i], s = 0;
        if (title.indexOf(t) >= 0) s += title.indexOf(t) === 0 ? 14 : 10;
        if (tags.indexOf(t) >= 0) s += 6;
        if (group.indexOf(t) >= 0) s += 4;
        if (tldr.indexOf(t) >= 0) s += 3;
        if (heads.indexOf(t) >= 0) {
          s += 2;
          if (!hit) (p.h || []).some(function (h) { if (h.toLowerCase().indexOf(t) >= 0) { hit = h; return true; } return false; });
        }
        if (!s) return;
        score += s;
      }
      if (!p.ready) score -= 1;
      res.push({ p: p, score: score, hit: hit });
    });
    if (terms.length) res.sort(function (a, b) { return b.score - a.score; });
    return res;
  }

  var top = $('#topSearch'), topRes = $('#topResults'), sel = -1;
  function topRender() {
    var q = top.value.trim();
    if (!q) { topRes.hidden = true; return; }
    var r = searchPages(q).filter(function (x) { return x.p.ready; }).slice(0, 8);
    sel = -1;
    topRes.innerHTML = r.length ? r.map(function (x) {
      return '<a href="' + ROOT + x.p.url + '"><div class="r-title">' + esc(x.p.title) + '</div><div class="r-meta">' +
        (HUB.icons[x.p.group] || '') + ' ' + esc(x.p.group) + (x.hit ? ' · § ' + esc(x.hit) : (x.p.tldr && x.p.tldr[0] ? ' · ' + esc(stripMd(x.p.tldr[0])).slice(0, 90) : '')) + '</div></a>';
    }).join('') + '<a href="' + ROOT + 'index.html?q=' + encodeURIComponent(q) + '"><div class="r-meta">See all results on the dashboard →</div></a>'
      : '<div class="r-empty">No matches for “' + esc(q) + '”</div>';
    topRes.hidden = false;
  }
  if (top) {
    top.addEventListener('input', function () {
      if (PAGE === 'index' && $('#mainSearch')) { $('#mainSearch').value = top.value; $('#mainSearch').dispatchEvent(new Event('input')); topRes.hidden = true; return; }
      topRender();
    });
    top.addEventListener('keydown', function (e) {
      var links = $$('a', topRes);
      if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
        e.preventDefault();
        sel = Math.max(0, Math.min(links.length - 1, sel + (e.key === 'ArrowDown' ? 1 : -1)));
        links.forEach(function (l, i) { l.classList.toggle('active', i === sel); });
      } else if (e.key === 'Enter') {
        if (sel >= 0 && links[sel]) location.href = links[sel].href;
        else if (links[0] && !topRes.hidden) location.href = links[0].href;
      } else if (e.key === 'Escape') { topRes.hidden = true; top.blur(); }
    });
    document.addEventListener('click', function (e) { if (!e.target.closest('.top-search')) topRes.hidden = true; });
  }
  document.addEventListener('keydown', function (e) {
    if (e.key === '/' && !/input|textarea/i.test((document.activeElement || {}).tagName || '')) {
      e.preventDefault();
      var m = $('#mainSearch') || top;
      if (m) m.focus();
    }
  });

  /* ------------------------------------------------------------ copy buttons */
  function copyText(text, btn) {
    function done(ok) {
      btn.textContent = ok ? 'Copied ✓' : 'Press Ctrl+C';
      btn.classList.toggle('copied', ok);
      setTimeout(function () { btn.textContent = 'Copy'; btn.classList.remove('copied'); }, 1600);
    }
    function fallback() {
      var ta = document.createElement('textarea');
      ta.value = text; ta.setAttribute('readonly', ''); ta.style.position = 'fixed'; ta.style.opacity = '0';
      document.body.appendChild(ta); ta.select();
      var ok = false;
      try { ok = document.execCommand('copy'); } catch (e) { ok = false; }
      document.body.removeChild(ta);
      done(ok);
    }
    if (navigator.clipboard && window.isSecureContext !== false) {
      navigator.clipboard.writeText(text).then(function () { done(true); }, fallback);
    } else fallback();
  }
  document.addEventListener('click', function (e) {
    var b = e.target.closest('.copy-btn');
    if (!b) return;
    var code = b.closest('.code-block').querySelector('code');
    copyText(code.textContent, b);
  });

  /* ------------------------------------------------------------ expand / collapse */
  document.addEventListener('click', function (e) {
    var b = e.target.closest('[data-expand],[data-collapse]');
    if (!b) return;
    var open = b.hasAttribute('data-expand');
    var scope = $(b.getAttribute(open ? 'data-expand' : 'data-collapse'));
    if (scope) $$('details', scope).forEach(function (d) { if (!d.classList.contains('notes-toc')) d.open = open; });
  });

  function revealHash(id) {
    if (!id) return;
    var el = document.getElementById(decodeURIComponent(id));
    if (!el) return;
    var n = el;
    while (n) { if (n.tagName === 'DETAILS') n.open = true; n = n.parentElement; }
    setTimeout(function () { el.scrollIntoView({ behavior: 'smooth', block: 'start' }); }, 30);
  }
  document.addEventListener('click', function (e) {
    var a = e.target.closest('a[href^="#"]');
    if (!a) return;
    var id = a.getAttribute('href').slice(1);
    var el = id && document.getElementById(decodeURIComponent(id));
    if (!el) return;
    e.preventDefault();
    try { history.replaceState(null, '', '#' + id); } catch (err) { /* file:// quirks */ }
    revealHash(id);
  });
  if (location.hash) revealHash(location.hash.slice(1));
  window.addEventListener('hashchange', function () { revealHash(location.hash.slice(1)); });

  /* ------------------------------------------------------------ jump-nav scroll spy + back to top */
  var jumpLinks = $$('.jump a');
  if (jumpLinks.length && 'IntersectionObserver' in window) {
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (en) {
        if (!en.isIntersecting) return;
        jumpLinks.forEach(function (l) { l.classList.toggle('active', l.getAttribute('href') === '#' + en.target.id); });
      });
    }, { rootMargin: '-30% 0px -60% 0px' });
    jumpLinks.forEach(function (l) { var s = document.getElementById(l.getAttribute('href').slice(1)); if (s) io.observe(s); });
  }
  var toTop = $('#toTop');
  if (toTop) {
    window.addEventListener('scroll', function () { toTop.classList.toggle('show', window.scrollY > 700); }, { passive: true });
    toTop.addEventListener('click', function () { window.scrollTo({ top: 0, behavior: 'smooth' }); });
  }

  /* ------------------------------------------------------------ syntax highlighting (lightweight) */
  var KW = {
    csharp: 'abstract as async await base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in init int interface internal is lock long namespace new null object operator out override params private protected public readonly record ref required return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using var virtual void volatile while yield get set value when where with nameof dynamic and or not let from select orderby group join into on equals by',
    typescript: 'abstract any as async await boolean break case catch class const constructor continue debugger declare default delete do else enum export extends false finally for from function get if implements import in instanceof interface keyof let module namespace never new null number of private protected public readonly return set static string super switch symbol this throw true try type typeof undefined unknown var void while yield',
    python: 'and as assert async await break class continue def del elif else except False finally for from global if import in is lambda None nonlocal not or pass raise return True try while with yield self cls match case print',
    sql: 'select from where and or not in is null like between join inner left right full outer cross on group by order having as distinct top limit offset fetch next rows only insert into values update set delete create alter drop table index view procedure function trigger primary key foreign references unique default check constraint begin end commit rollback transaction declare exec execute union all exists case when then else with over partition row_number rank dense_rank lag lead coalesce isnull count sum avg min max cast convert nolock clustered nonclustered include asc desc go if return output merge using matched identity varchar nvarchar int bigint datetime bit decimal',
    bash: 'if then else elif fi for while do done case esac function return in export local echo cd sudo apt docker kubectl git npm dotnet pip python uv terraform aws az'
  };
  KW.javascript = KW.typescript; KW.java = 'abstract assert boolean break byte case catch char class const continue default do double else enum extends final finally float for if implements import instanceof int interface long native new package private protected public record return short static strictfp super switch synchronized this throw throws transient try var void volatile while true false null yield sealed permits'; KW.c = KW.csharp; KW.go = KW.typescript;
  KW.powershell = KW.bash; KW.dockerfile = 'FROM RUN CMD COPY ADD WORKDIR ENV EXPOSE ENTRYPOINT ARG USER LABEL VOLUME AS';
  KW.hcl = 'resource variable output module provider data locals terraform for_each count depends_on true false null';
  function kwRe(list, ci) { return '\\b(?:' + list.split(' ').join('|') + ')\\b'; }
  var STR = '"(?:[^"\\\\\\n]|\\\\.)*"|\'(?:[^\'\\\\\\n]|\\\\.)*\'';
  var RULES = {
    clike: function (lang) {
      return [['\\/\\/[^\\n]*|\\/\\*[\\s\\S]*?\\*\\/', 'c'], ['@"(?:[^"]|"")*"|\\$"(?:[^"\\\\\\n]|\\\\.)*"|`(?:[^`\\\\]|\\\\.)*`|' + STR, 's'],
        ['\\[[A-Z]\\w*(?:\\([^\\)\\n]*\\))?\\]|@\\w+', 'a'], [kwRe(KW[lang] || KW.csharp), 'k'], ['\\b\\d[\\d_]*(?:\\.\\d+)?[fFdDmMlLuU]?\\b|\\b0x[\\da-fA-F]+\\b', 'n'],
        ['\\b[A-Z][A-Za-z0-9_]*\\b', 't'], ['\\b[a-zA-Z_]\\w*(?=\\s*\\()', 'f']];
    },
    python: function () {
      return [['#[^\\n]*', 'c'], ['[rRbBfFuU]{0,2}(?:"""[\\s\\S]*?"""|\'\'\'[\\s\\S]*?\'\'\')|[rRbBfFuU]{0,2}(?:' + STR + ')', 's'], ['@[\\w.]+', 'a'],
        [kwRe(KW.python), 'k'], ['\\b\\d[\\d_]*(?:\\.\\d+)?\\b', 'n'], ['\\b[A-Z][A-Za-z0-9_]*\\b', 't'], ['\\b[a-zA-Z_]\\w*(?=\\s*\\()', 'f']];
    },
    sql: function () {
      return [['--[^\\n]*|\\/\\*[\\s\\S]*?\\*\\/', 'c'], ['N?\'(?:[^\']|\'\')*\'', 's'], [kwRe(KW.sql), 'k'], ['\\b\\d+(?:\\.\\d+)?\\b', 'n'], ['@\\w+|#\\w+', 'a']];
    },
    hash: function (lang) {
      return [['#[^\\n]*', 'c'], [STR, 's'], ['^\\s*[\\w.-]+(?=\\s*:)', 'a'], [kwRe(KW[lang] || KW.bash), 'k'], ['\\$\\{?[\\w:.]+\\}?', 't'], ['\\b\\d+(?:\\.\\d+)?\\b', 'n']];
    },
    json: function () { return [['"(?:[^"\\\\]|\\\\.)*"(?=\\s*:)', 'a'], ['"(?:[^"\\\\]|\\\\.)*"', 's'], ['\\b(?:true|false|null)\\b', 'k'], ['-?\\b\\d+(?:\\.\\d+)?\\b', 'n']]; },
    html: function () {
      return [['<!--[\\s\\S]*?-->|@\\*[\\s\\S]*?\\*@', 'c'], ['"[^"\\n]*"|\'[^\'\\n]*\'', 's'], ['<\\/?[\\w-]+|\\/?>', 'k'],
        ['\\s[\\w:@.\\[\\]()*#-]+(?==)', 'a'], ['\\{\\{[^}]*\\}\\}|@[\\w.]+', 't']];
    },
    css: function () { return [['\\/\\*[\\s\\S]*?\\*\\/', 'c'], [STR, 's'], ['[\\w-]+(?=\\s*:[^;{]*;)', 'a'], ['#[\\da-fA-F]{3,8}\\b|\\b\\d+(?:\\.\\d+)?(?:px|rem|em|%|vh|vw|s|ms)?\\b', 'n'], ['[.#]?[\\w-]+(?=[^{}]*\\{)', 'k']]; },
    http: function () { return [['^(?:GET|POST|PUT|PATCH|DELETE|HEAD|OPTIONS)\\b|^HTTP\\/[\\d.]+', 'k'], ['^[\\w-]+(?=:)', 'a'], ['\\b[1-5]\\d\\d\\b', 'n'], [STR, 's']]; }
  };
  var LANGMAP = { csharp: 'clike', typescript: 'clike', javascript: 'clike', java: 'clike', c: 'clike', go: 'clike', python: 'python', sql: 'sql',
    bash: 'hash', powershell: 'hash', yaml: 'hash', dockerfile: 'hash', hcl: 'hash', json: 'json', html: 'html', css: 'css', http: 'http' };
  var compiled = {};
  function getRe(lang) {
    if (compiled[lang]) return compiled[lang];
    var fam = LANGMAP[lang];
    if (!fam) return null;
    var rules = RULES[fam](lang);
    var re = new RegExp(rules.map(function (r) { return '(' + r[0] + ')'; }).join('|'), 'gm' + (lang === 'sql' || lang === 'dockerfile' ? 'i' : ''));
    compiled[lang] = { re: re, cls: rules.map(function (r) { return r[1]; }) };
    return compiled[lang];
  }
  function highlight(code, lang) {
    var c = getRe(lang);
    if (!c) return null;
    var out = '', last = 0, m;
    c.re.lastIndex = 0;
    while ((m = c.re.exec(code))) {
      if (m[0] === '') { c.re.lastIndex++; continue; }
      var gi = 1; while (gi < m.length && m[gi] === undefined) gi++;
      out += esc(code.slice(last, m.index)) + '<span class="tk-' + c.cls[gi - 1] + '">' + esc(m[0]) + '</span>';
      last = m.index + m[0].length;
    }
    return out + esc(code.slice(last));
  }
  function highlightAll() {
    $$('pre code[class*="lang-"]').forEach(function (el) {
      if (el.getAttribute('data-hl')) return;
      var lang = (el.className.match(/lang-([\w-]+)/) || [])[1];
      if (el.textContent.length > 60000) return;
      var h = highlight(el.textContent, lang);
      if (h !== null) el.innerHTML = h;
      el.setAttribute('data-hl', '1');
    });
  }
  if ('requestIdleCallback' in window) requestIdleCallback(highlightAll, { timeout: 600 }); else setTimeout(highlightAll, 30);

  /* ------------------------------------------------------------ preview mode: ?only=visual,interview&theme=light */
  (function () {
    var p = new URLSearchParams(location.search);
    if (p.get('theme')) document.documentElement.setAttribute('data-theme', p.get('theme'));
    var only = p.get('only');
    var lessons = $$('.integrated-lesson');
    if (lessons.length && (only || p.get('lesson'))) {
      var selected = p.get('lesson');
      var visible = { notes: 'lesson-note', enhanced: 'lesson-explanation', visual: 'lesson-visual', interview: 'lesson-qna' };
      var kinds = only ? only.split(',').map(function (k) { return visible[k]; }).filter(Boolean) : [];
      document.body.classList.add('lesson-preview');
      $$('.hub-section, .page-hero, .crumbs, .jump, .prev-next').forEach(function (s) {
        if (!s.classList.contains('integrated-lesson')) s.style.display = 'none';
      });
      lessons.forEach(function (lesson) {
        if (selected && lesson.id !== selected && lesson.id !== 'lesson-' + selected) {
          lesson.style.display = 'none'; return;
        }
        if (kinds.length) {
          Array.prototype.forEach.call(lesson.children, function (child) {
            if (!child.classList.contains('sec-head') && !kinds.some(function (k) { return child.classList.contains(k); })) child.style.display = 'none';
          });
        }
        $$('details', lesson).forEach(function (d) { d.open = true; });
      });
      var lessonSidebar = $('#sidebar'); if (lessonSidebar) lessonSidebar.style.display = 'none';
      return;
    }
    if (!only || PAGE === 'index') return;
    var keep = only.split(',');
    $$('.hub-section, .page-hero, .crumbs, .jump, .prev-next').forEach(function (s) {
      if (keep.indexOf(s.id) < 0) s.style.display = 'none';
    });
    keep.forEach(function (id) { var s = document.getElementById(id); if (s) $$('details', s).forEach(function (d) { d.open = true; }); });
    var sb = $('#sidebar'); if (sb) sb.style.display = 'none';
  })();

  /* ------------------------------------------------------------ index / dashboard */
  if (PAGE === 'index') initIndex();

  function initIndex() {
    var params = new URLSearchParams(location.search);
    var state = { q: params.get('q') || '', type: params.get('type') || 'all', tags: params.get('tag') ? params.get('tag').split(',') : [] };
    var input = $('#mainSearch'), cards = $('#cards'), meta = $('#resultMeta');
    input.value = state.q;

    // stats
    var cnt = function (type) { var all = HUB.pages.filter(function (p) { return !type || p.type === type; }); return [all.filter(function (p) { return p.ready; }).length, all.length]; };
    var tagFreq = {};
    HUB.pages.forEach(function (p) { p.tags.forEach(function (t) { tagFreq[t] = (tagFreq[t] || 0) + 1; }); });
    var tagList = Object.keys(tagFreq).sort(function (a, b) { return tagFreq[b] - tagFreq[a] || a.localeCompare(b); });
    var s = [['topic', 'Notes & Topics', 'a'], ['example', 'Code Examples', 'g'], ['query', 'SQL + LINQ Problems', 'g'], ['dsa', 'DSA Problems', 'a'], ['project', 'Projects', 'p']].map(function (x) {
      var c = cnt(x[0]);
      return '<div class="stat ' + x[2] + '"><b>' + c[0] + (c[0] !== c[1] ? '<small class="muted" style="font-size:14px"> / ' + c[1] + '</small>' : '') + '</b><span>' + x[1] + (c[0] !== c[1] ? ' ready' : '') + '</span></div>';
    }).join('');
    s += '<div class="stat y"><b>' + tagList.length + '</b><span>Tags</span></div>';
    $('#statRow').innerHTML = s;

    // tabs
    var tabs = [['all', 'All'], ['topic', 'Notes & Topics'], ['example', 'Code Examples'], ['query', 'SQL + LINQ'], ['dsa', 'DSA · NeetCode 150'], ['project', 'Projects']];
    var tabsEl = $('#typeTabs');
    tabsEl.innerHTML = tabs.map(function (t) { return '<button role="tab" data-type="' + t[0] + '">' + t[1] + '</button>'; }).join('');
    tabsEl.addEventListener('click', function (e) { var b = e.target.closest('button'); if (!b) return; state.type = b.getAttribute('data-type'); render(); });

    // tags
    var tagEl = $('#tagFilter');
    tagEl.innerHTML = '<button class="more" data-more="1">show all tags</button>' +
      tagList.map(function (t) { return '<button data-tag="' + esc(t) + '">#' + esc(t) + ' <span class="muted">' + tagFreq[t] + '</span></button>'; }).join('');
    tagEl.addEventListener('click', function (e) {
      var b = e.target.closest('button'); if (!b) return;
      if (b.hasAttribute('data-more')) { tagEl.classList.toggle('expanded'); b.textContent = tagEl.classList.contains('expanded') ? 'fewer tags' : 'show all tags'; return; }
      var t = b.getAttribute('data-tag'), i = state.tags.indexOf(t);
      if (i >= 0) state.tags.splice(i, 1); else state.tags.push(t);
      render();
    });
    input.addEventListener('input', function () { state.q = input.value; render(); });

    function card(x) {
      var p = x.p;
      var inner = '<div class="card-top"><span class="type-badge t-' + p.type + '">' + ({ topic: 'Topic', example: 'Example', query: 'SQL + LINQ', dsa: 'DSA', project: 'Project' }[p.type]) + '</span>' +
        '<span>' + (HUB.icons[p.group] || '') + ' ' + esc(p.group) + '</span></div><h3>' + esc(p.title) + '</h3>';
      if (p.ready && p.tldr && p.tldr.length) inner += '<ul>' + p.tldr.slice(0, 3).map(function (t) { return '<li>' + mdInline(t) + '</li>'; }).join('') + '</ul>';
      else if (!p.ready) inner += '<div class="hit">⏳ Not generated yet</div>';
      if (x.hit) inner += '<div class="hit">§ ' + esc(x.hit) + '</div>';
      inner += '<div class="tags">' + p.tags.slice(0, 5).map(function (t) { return '<span>#' + esc(t) + '</span>'; }).join(' ') + '</div>';
      return p.ready ? '<a class="card" href="' + p.url + '">' + inner + '</a>' : '<div class="card pending">' + inner + '</div>';
    }

    function render() {
      $$('button', tabsEl).forEach(function (b) { b.classList.toggle('on', b.getAttribute('data-type') === state.type); });
      $$('button[data-tag]', tagEl).forEach(function (b) { b.classList.toggle('on', state.tags.indexOf(b.getAttribute('data-tag')) >= 0); });
      var res = searchPages(state.q, { type: state.type, tags: state.tags });
      var filtering = state.q.trim() || state.tags.length;
      var html = '';
      if (!res.length) html = '<div class="empty">No pages match. Try a different word or clear the tag filters.</div>';
      else if (filtering) html = '<div class="cards">' + res.map(card).join('') + '</div>';
      else {
        HUB.sections.forEach(function (sec) {
          if (state.type !== 'all' && state.type !== sec.key) return;
          groupsFor(sec.key).forEach(function (g) {
            var items = res.filter(function (x) { return x.p.group === g.name && x.p.type === sec.key; });
            if (!items.length) return;
            var r = items.filter(function (x) { return x.p.ready; }).length;
            html += '<div class="group-block"><h2>' + (HUB.icons[g.name] || '') + ' ' + esc(g.name) + ' <span class="count">' + r + '/' + items.length + ' ready · ' + esc(sec.name) + '</span></h2><div class="cards">' +
              items.map(card).join('') + '</div></div>';
          });
        });
      }
      cards.innerHTML = html;
      var readyN = res.filter(function (x) { return x.p.ready; }).length;
      meta.textContent = filtering ? res.length + ' result' + (res.length === 1 ? '' : 's') + ' (' + readyN + ' ready)' + (state.tags.length ? ' · tags: ' + state.tags.map(function (t) { return '#' + t; }).join(' ') : '') : '';
      try {
        var qs = [];
        if (state.q) qs.push('q=' + encodeURIComponent(state.q));
        if (state.type !== 'all') qs.push('type=' + state.type);
        if (state.tags.length) qs.push('tag=' + encodeURIComponent(state.tags.join(',')));
        history.replaceState(null, '', location.pathname + (qs.length ? '?' + qs.join('&') : ''));
      } catch (e) { /* ignore on file:// in strict browsers */ }
    }
    render();
  }
})();
