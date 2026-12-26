# -*- coding: utf-8 -*-
"""
سازنده‌ی مستندات HTML دوره‌ی DDD کدمحور (.NET 10).
هر مرحله یک فایل HTML مستقل و آفلاین است: بدون CDN، بدون فونت خارجی، بدون شبکه.
اجرا:  python3 build.py
"""
import html
import os
from pathlib import Path
from datetime import date

OUT_DIR = Path(__file__).resolve().parent
TODAY = "۱۴۰۴/۱۰/۰۵ — 2026-12-26"

# ---------------------------------------------------------------- CSS
CSS = r"""
:root{
  --bg:#f6f7fb; --bg2:#eef1f8; --card:#ffffff; --ink:#111827; --ink2:#374151; --muted:#6b7280;
  --line:#e5e7eb; --code-bg:#0f172a; --code-ink:#e2e8f0;
  --accent:#6366f1; --accent2:#8b5cf6; --accent-soft:#eef2ff;
  --ok:#059669; --ok-soft:#ecfdf5; --warn:#b45309; --warn-soft:#fffbeb;
  --bad:#dc2626; --bad-soft:#fef2f2; --info:#0284c7; --info-soft:#f0f9ff;
  --shadow:0 10px 30px -12px rgba(17,24,39,.18), 0 2px 6px -4px rgba(17,24,39,.12);
  --radius:18px; --maxw:1240px;
  --font:"Vazirmatn","IRANSans","IRANYekan","Segoe UI",Tahoma,Arial,sans-serif;
  --mono:"JetBrains Mono","Cascadia Code","Fira Code",Consolas,"Courier New",monospace;
}
[data-theme="dark"]{
  --bg:#0b1020; --bg2:#0e1428; --card:#121a30; --ink:#e8ecf7; --ink2:#c7cede; --muted:#9aa3b8;
  --line:#243050; --accent-soft:#182246; --ok-soft:#0c2c22; --warn-soft:#2c2110; --bad-soft:#2c1414; --info-soft:#0b2436;
  --shadow:0 14px 40px -18px rgba(0,0,0,.7), 0 2px 8px -4px rgba(0,0,0,.5);
}
*{box-sizing:border-box}
html{scroll-behavior:smooth}
body{
  margin:0; background:
    radial-gradient(1200px 600px at 90% -10%, color-mix(in srgb, var(--accent) 16%, transparent), transparent 60%),
    radial-gradient(900px 500px at -10% 10%, color-mix(in srgb, var(--accent2) 14%, transparent), transparent 55%),
    linear-gradient(180deg,var(--bg),var(--bg2) 60%,var(--bg));
  color:var(--ink); font-family:var(--font); line-height:1.95; font-size:16.5px;
  -webkit-font-smoothing:antialiased;
}
a{color:var(--accent); text-decoration:none}
a:hover{text-decoration:underline}
.wrap{max-width:var(--maxw); margin:0 auto; padding:0 20px}
#progress{position:fixed; top:0; right:0; height:4px; background:linear-gradient(90deg,var(--accent),var(--accent2)); width:0; z-index:99}

/* ---------- top bar ---------- */
.topbar{position:sticky; top:0; z-index:50; backdrop-filter:blur(14px);
  background:color-mix(in srgb, var(--card) 82%, transparent); border-bottom:1px solid var(--line)}
.topbar-in{max-width:var(--maxw); margin:0 auto; padding:10px 20px; display:flex; gap:14px; align-items:center; flex-wrap:wrap}
.brand{display:flex; align-items:center; gap:10px; font-weight:800; letter-spacing:-.2px}
.brand .dot{width:12px;height:12px;border-radius:50%;background:linear-gradient(135deg,var(--accent),var(--accent2)); box-shadow:0 0 0 4px color-mix(in srgb, var(--accent) 18%, transparent)}
.spacer{flex:1}
.btn{border:1px solid var(--line); background:var(--card); color:var(--ink2); border-radius:12px;
  padding:7px 12px; font:inherit; font-size:13.5px; cursor:pointer; display:inline-flex; gap:6px; align-items:center}
.btn:hover{border-color:var(--accent); color:var(--accent)}
.pills{display:flex; gap:6px; flex-wrap:wrap}
.pill{font-size:12.5px; padding:4px 10px; border-radius:999px; border:1px solid var(--line); color:var(--muted); background:var(--card)}
.pill.on{background:linear-gradient(135deg,var(--accent),var(--accent2)); color:#fff; border-color:transparent; font-weight:700}

/* ---------- hero ---------- */
.hero{padding:54px 0 26px}
.kicker{display:inline-flex; align-items:center; gap:8px; font-size:13px; font-weight:700; color:var(--accent);
  background:var(--accent-soft); border:1px solid color-mix(in srgb, var(--accent) 30%, transparent);
  padding:6px 12px; border-radius:999px; margin-bottom:16px}
.hero h1{font-size:clamp(30px,4.6vw,52px); line-height:1.25; margin:0 0 10px; letter-spacing:-1px}
.hero h1 .num{display:inline-block; font-size:.62em; vertical-align:super; padding:2px 12px; border-radius:12px;
  background:linear-gradient(135deg,var(--accent),var(--accent2)); color:#fff; margin-inline-start:10px; letter-spacing:0}
.hero p.lead{font-size:clamp(16px,2vw,20px); color:var(--ink2); margin:0 0 22px; max-width:75ch}
.stats{display:grid; grid-template-columns:repeat(auto-fit,minmax(150px,1fr)); gap:12px; margin:22px 0 8px}
.stat{background:var(--card); border:1px solid var(--line); border-radius:16px; padding:14px 16px; box-shadow:var(--shadow)}
.stat b{display:block; font-size:22px; background:linear-gradient(135deg,var(--accent),var(--accent2));
  -webkit-background-clip:text; background-clip:text; color:transparent}
.stat span{font-size:12.5px; color:var(--muted)}

/* ---------- layout ---------- */
.layout{display:grid; grid-template-columns:270px minmax(0,1fr); gap:34px; padding:26px 0 70px; align-items:start}
@media (max-width:1000px){ .layout{grid-template-columns:1fr} .toc{position:static!important; order:-1} }
.toc{position:sticky; top:74px; background:var(--card); border:1px solid var(--line); border-radius:var(--radius);
  padding:16px; box-shadow:var(--shadow); max-height:calc(100vh - 100px); overflow:auto}
.toc h4{margin:0 0 10px; font-size:13px; color:var(--muted); letter-spacing:.5px}
.toc a{display:block; padding:6px 10px; border-radius:10px; color:var(--ink2); font-size:14px; border-inline-start:3px solid transparent}
.toc a:hover{background:var(--bg2); text-decoration:none}
.toc a.active{background:var(--accent-soft); color:var(--accent); border-inline-start-color:var(--accent); font-weight:700}
.toc a.sub{padding-inline-start:22px; font-size:13px; color:var(--muted)}
main{min-width:0}

/* ---------- cards & typography ---------- */
section.card{background:var(--card); border:1px solid var(--line); border-radius:var(--radius); padding:26px 28px;
  box-shadow:var(--shadow); margin-bottom:22px; scroll-margin-top:90px}
h2{font-size:clamp(21px,2.4vw,28px); margin:0 0 6px; letter-spacing:-.4px; display:flex; align-items:center; gap:10px}
h2 .ic{width:34px;height:34px;border-radius:11px; display:grid; place-items:center; color:#fff;
  background:linear-gradient(135deg,var(--accent),var(--accent2)); font-size:16px; flex:0 0 auto}
h2 + .sub{color:var(--muted); font-size:14px; margin:0 0 18px}
h3{font-size:18.5px; margin:26px 0 8px; letter-spacing:-.2px}
h3:first-of-type{margin-top:6px}
h4{font-size:15.5px; margin:18px 0 6px; color:var(--ink2)}
p{margin:0 0 14px}
ul,ol{margin:0 0 14px; padding-inline-start:22px}
li{margin:6px 0}
strong{font-weight:800}
code.i{background:var(--accent-soft); color:var(--accent); padding:1px 7px; border-radius:7px; font-family:var(--mono);
  font-size:.88em; direction:ltr; display:inline-block; unicode-bidi:embed}
hr{border:0; border-top:1px dashed var(--line); margin:22px 0}

/* ---------- keywords ---------- */
.kw-grid{display:grid; grid-template-columns:repeat(auto-fit,minmax(280px,1fr)); gap:14px}
.kw{background:linear-gradient(180deg,var(--card),var(--bg2)); border:1px solid var(--line); border-radius:14px; padding:14px 16px}
.kw .t{display:flex; align-items:center; gap:8px; font-weight:800; margin-bottom:4px}
.kw .t code{font-family:var(--mono); font-size:12px; background:var(--accent); color:#fff; padding:1px 8px; border-radius:8px; direction:ltr}
.kw p{margin:0 0 6px; font-size:14.2px; color:var(--ink2)}
.kw .why{font-size:13px; color:var(--muted); border-top:1px dashed var(--line); padding-top:8px}
.kw .src{font-size:12px; color:var(--accent); margin-top:6px}

/* ---------- rules ---------- */
.rule{display:grid; grid-template-columns:86px 1fr; gap:14px; padding:14px 0; border-bottom:1px dashed var(--line)}
.rule:last-child{border-bottom:0}
.rule .id{font-family:var(--mono); font-size:12px; font-weight:700; color:#fff; text-align:center; border-radius:10px; padding:5px 6px; height:fit-content;
  background:linear-gradient(135deg,var(--accent),var(--accent2)); direction:ltr}
.rule .body b{display:block; margin-bottom:2px}
.rule .body p{margin:0 0 6px; color:var(--ink2); font-size:14.5px}
.rule .where{font-size:12.5px; color:var(--muted)}
.rule .where code{font-family:var(--mono); direction:ltr; display:inline-block; font-size:12px; color:var(--ink2)}

/* ---------- callouts ---------- */
.note, .warn, .bad, .good{border-radius:14px; padding:14px 18px; margin:16px 0; border:1px solid; font-size:14.8px}
.note{background:var(--info-soft); border-color:color-mix(in srgb,var(--info) 35%, transparent)}
.warn{background:var(--warn-soft); border-color:color-mix(in srgb,var(--warn) 35%, transparent)}
.bad{background:var(--bad-soft); border-color:color-mix(in srgb,var(--bad) 35%, transparent)}
.good{background:var(--ok-soft); border-color:color-mix(in srgb,var(--ok) 35%, transparent)}
.note b, .warn b, .bad b, .good b{display:block; margin-bottom:4px}
.note b{color:var(--info)} .warn b{color:var(--warn)} .bad b{color:var(--bad)} .good b{color:var(--ok)}
.note p:last-child, .warn p:last-child, .bad p:last-child, .good p:last-child{margin-bottom:0}

/* ---------- code ---------- */
.code{background:var(--code-bg); border-radius:14px; overflow:hidden; margin:16px 0; border:1px solid #1e293b}
.code .bar{display:flex; align-items:center; gap:10px; padding:9px 14px; background:#0b1222; border-bottom:1px solid #1e293b}
.code .bar .f{font-family:var(--mono); font-size:11.5px; color:#94a3b8; direction:ltr}
.code .bar .copy{margin-inline-start:auto; background:#1e293b; color:#cbd5e1; border:0; border-radius:8px;
  font:inherit; font-size:11.5px; padding:4px 10px; cursor:pointer}
.code .bar .copy:hover{background:#334155}
.code pre{margin:0; padding:16px; overflow:auto; direction:ltr; text-align:left}
.code code{font-family:var(--mono); font-size:13.2px; line-height:1.75; color:var(--code-ink); white-space:pre}
.code .c{color:#64748b}  /* comment */
.code .k{color:#c084fc}  /* keyword */
.code .s{color:#86efac}  /* string */
.code .t{color:#7dd3fc}  /* type */
.code .n{color:#fdba74}  /* number */
.code .a{color:#fca5a5}  /* attribute/annotation */

/* ---------- tables ---------- */
.tw{overflow:auto; border:1px solid var(--line); border-radius:14px; margin:16px 0}
table{border-collapse:collapse; width:100%; font-size:14.4px; min-width:520px}
th,td{padding:10px 14px; text-align:right; border-bottom:1px solid var(--line); vertical-align:top}
th{background:var(--bg2); font-weight:800; font-size:13.5px; color:var(--ink2)}
tbody tr:nth-child(even){background:color-mix(in srgb, var(--bg2) 55%, transparent)}
tbody tr:last-child td{border-bottom:0}
td code{font-family:var(--mono); font-size:12.6px; direction:ltr; display:inline-block; color:var(--accent)}

/* ---------- files tree ---------- */
.tree{background:var(--bg2); border:1px dashed var(--line); border-radius:14px; padding:16px 18px; direction:ltr; text-align:left;
  font-family:var(--mono); font-size:12.8px; line-height:1.9; color:var(--ink2); white-space:pre; overflow:auto}
.tree .dim{color:var(--muted)}
.tree .hl{color:var(--accent); font-weight:700}

/* ---------- checklist ---------- */
.check{list-style:none; padding:0; margin:0; display:grid; gap:8px}
.check li{display:flex; gap:10px; align-items:flex-start; background:var(--bg2); border:1px solid var(--line);
  border-radius:12px; padding:10px 14px; font-size:14.4px}
.check li:before{content:"✔"; color:var(--ok); font-weight:900}

/* ---------- refs ---------- */
.refs{display:grid; gap:12px}
.ref{display:grid; grid-template-columns:38px 1fr; gap:12px; background:var(--card); border:1px solid var(--line);
  border-radius:14px; padding:13px 15px}
.ref .n{width:34px;height:34px;border-radius:10px; display:grid; place-items:center; font-weight:800; font-size:13px;
  background:var(--accent-soft); color:var(--accent)}
.ref b{display:block; font-size:14.6px}
.ref .meta{font-size:12.6px; color:var(--muted); margin:2px 0 4px}
.ref a{font-size:12.6px; direction:ltr; display:inline-block; word-break:break-all}
.ref .why{font-size:13.2px; color:var(--ink2); margin-top:4px}

/* ---------- nav ---------- */
.nav2{display:grid; grid-template-columns:1fr 1fr; gap:14px; margin-top:6px}
@media (max-width:700px){ .nav2{grid-template-columns:1fr} }
.nav2 a{display:block; background:var(--card); border:1px solid var(--line); border-radius:14px; padding:14px 16px;
  box-shadow:var(--shadow); color:var(--ink)}
.nav2 a:hover{border-color:var(--accent); text-decoration:none}
.nav2 .lbl{font-size:12px; color:var(--muted)}
.nav2 .ttl{font-weight:800; font-size:15.5px}
.nav2 .next{text-align:left}

footer.foot{border-top:1px solid var(--line); padding:26px 0 60px; color:var(--muted); font-size:13px; text-align:center}
.totop{position:fixed; inset-inline-start:20px; bottom:20px; z-index:60; width:44px; height:44px; border-radius:50%;
  border:1px solid var(--line); background:var(--card); color:var(--accent); cursor:pointer; box-shadow:var(--shadow);
  font-size:18px; display:none}
.totop.show{display:block}
.badge{display:inline-block; font-size:12px; padding:2px 9px; border-radius:999px; background:var(--accent-soft); color:var(--accent); font-weight:700}
.grid2{display:grid; grid-template-columns:1fr 1fr; gap:16px}
@media (max-width:820px){ .grid2{grid-template-columns:1fr} }
.muted{color:var(--muted); font-size:13.5px}
/* ---------- index: stage cards ---------- */
.stagegrid{display:grid; grid-template-columns:repeat(auto-fit,minmax(280px,1fr)); gap:16px; margin-top:18px}
.stagecard{display:block; position:relative; background:linear-gradient(160deg,var(--card),var(--bg2));
  border:1px solid var(--line); border-radius:16px; padding:18px 18px 16px; box-shadow:var(--shadow);
  color:var(--ink); overflow:hidden; transition:transform .15s ease, border-color .15s ease}
.stagecard:before{content:""; position:absolute; inset-block-start:0; inset-inline:0; height:4px;
  background:linear-gradient(90deg,var(--accent),var(--accent2))}
.stagecard:hover{transform:translateY(-3px); border-color:var(--accent); text-decoration:none}
.stagecard .num{font-family:var(--mono); font-size:12.5px; font-weight:800; color:#fff; direction:ltr;
  display:inline-block; padding:2px 10px; border-radius:8px; background:linear-gradient(135deg,var(--accent),var(--accent2))}
.stagecard .ttl{font-size:17.5px; font-weight:800; margin:10px 0 2px; letter-spacing:-.3px}
.stagecard .focus{font-size:12.5px; color:var(--accent); font-weight:700}
.stagecard p{font-size:13.6px; color:var(--ink2); margin:8px 0 10px}
.stagecard .meta{font-size:12.2px; color:var(--muted); border-top:1px dashed var(--line); padding-top:8px}
.chipline{display:flex; flex-wrap:wrap; gap:8px; margin:14px 0 4px}
.chip{display:inline-flex; align-items:center; gap:6px; font-size:12.6px; color:var(--ink2);
  background:var(--bg2); border:1px solid var(--line); border-radius:999px; padding:4px 12px}
.chip b{font-family:var(--mono); font-size:11.5px; color:#fff; direction:ltr;
  background:linear-gradient(135deg,var(--accent),var(--accent2)); border-radius:8px; padding:1px 7px}
.stagecard .meta{display:flex; align-items:center; justify-content:space-between; gap:8px}
.stagecard .meta code{font-family:var(--mono); font-size:11.4px; color:var(--accent)}
.grid3{display:grid; grid-template-columns:repeat(auto-fit,minmax(230px,1fr)); gap:14px; margin:16px 0}
.mini{background:var(--bg2); border:1px solid var(--line); border-radius:14px; padding:14px 16px}
.mini b{display:block; margin-bottom:4px}
.mini p{margin:0; font-size:13.8px; color:var(--ink2)}
@media print{
  .topbar,.toc,.totop,#progress,.code .bar .copy{display:none!important}
  .layout{grid-template-columns:1fr; padding:0}
  body{background:#fff}
  section.card{box-shadow:none; break-inside:avoid; page-break-inside:avoid; border:1px solid #ddd}
  .code{break-inside:avoid}
}
"""

JS = r"""
<script>
(function(){
  // تم روشن/تاریک
  var root=document.documentElement;
  try{ var saved=localStorage.getItem('ddd-theme'); if(saved) root.setAttribute('data-theme',saved); }catch(e){}
  document.addEventListener('click',function(e){
    var t=e.target.closest('[data-act]'); if(!t) return;
    var act=t.getAttribute('data-act');
    if(act==='theme'){
      var next = root.getAttribute('data-theme')==='dark' ? 'light':'dark';
      root.setAttribute('data-theme',next);
      try{ localStorage.setItem('ddd-theme',next); }catch(e){}
    }
    if(act==='print'){ window.print(); }
    if(act==='copy'){
      var pre=t.closest('.code').querySelector('pre');
      var txt=pre.innerText;
      if(navigator.clipboard){ navigator.clipboard.writeText(txt); }
      t.textContent='کپی شد ✓'; setTimeout(function(){ t.textContent='کپی'; },1400);
    }
  });
  // نوار پیشرفت
  var bar=document.getElementById('progress');
  var toTop=document.querySelector('.totop');
  window.addEventListener('scroll',function(){
    var h=document.documentElement;
    var p=(h.scrollTop)/(h.scrollHeight-h.clientHeight)*100;
    if(bar) bar.style.width=p+'%';
    if(toTop) toTop.classList.toggle('show', h.scrollTop>600);
  },{passive:true});
  if(toTop) toTop.addEventListener('click',function(){ window.scrollTo({top:0,behavior:'smooth'}); });
  // فهرست مطالب + ردیابی
  var main=document.querySelector('main');
  var toc=document.querySelector('.toc-links');
  if(main && toc){
    var heads=main.querySelectorAll('section.card > h2, section.card h3');
    heads.forEach(function(h,i){
      if(!h.id) h.id='h-'+i;
      var a=document.createElement('a');
      a.href='#'+h.id; a.textContent=h.getAttribute('data-toc')||h.textContent.trim();
      if(h.tagName==='H3') a.className='sub';
      toc.appendChild(a);
    });
    var links=toc.querySelectorAll('a');
    var obs=new IntersectionObserver(function(entries){
      entries.forEach(function(en){
        if(en.isIntersecting){
          links.forEach(function(l){ l.classList.remove('active'); });
          var active=toc.querySelector('a[href="#'+en.target.id+'"]');
          if(active) active.classList.add('active');
        }
      });
    },{rootMargin:'-90px 0px -75% 0px'});
    heads.forEach(function(h){ obs.observe(h); });
  }
})();
</script>
"""

# ---------------------------------------------------------------- helpers
import re

CS_KEYWORDS = ("public private protected internal sealed abstract static readonly partial class record struct interface enum "
               "void var new return using namespace async await if else throw try catch finally foreach for while switch when "
               "is not null default true false this base override virtual get set init required where out ref params yield").split()

def hl_cs(text: str) -> str:
    """هایلایت سبک و سریع برای C#/C-like (بدون کتابخانه‌ی خارجی)."""
    token_re = re.compile(r"(//[^\n]*|///[^\n]*)|(\"(?:[^\"\\]|\\.)*\")|\b(" + "|".join(CS_KEYWORDS) + r")\b|\b(\d[\d_,]*\.?\d*)\b|\b([A-Z][A-Za-z0-9_]*)\b")
    out, pos = [], 0
    for m in token_re.finditer(text):
        out.append(html.escape(text[pos:m.start()]))
        com, s, k, n, t = m.groups()
        tok = m.group(0)
        if com:   out.append(f'<span class="c">{html.escape(tok)}</span>')
        elif s:   out.append(f'<span class="s">{html.escape(tok)}</span>')
        elif k:   out.append(f'<span class="k">{html.escape(tok)}</span>')
        elif n:   out.append(f'<span class="n">{html.escape(tok)}</span>')
        elif t:   out.append(f'<span class="t">{html.escape(tok)}</span>')
        else:     out.append(html.escape(tok))
        pos = m.end()
    out.append(html.escape(text[pos:]))
    return "".join(out)

def hl_plain(text: str) -> str:
    return html.escape(text)

def code_block(text: str, filename: str = "", lang: str = "cs") -> str:
    body = hl_cs(text) if lang == "cs" else hl_plain(text)
    fname = f'<span class="f">{html.escape(filename)}</span>' if filename else '<span class="f">code</span>'
    return f'''<div class="code"><div class="bar">{fname}<button class="copy" data-act="copy">کپی</button></div><pre><code>{body}</code></pre></div>'''

def h2(anchor: str, icon: str, title: str, sub: str = "") -> str:
    s = f'<p class="sub">{sub}</p>' if sub else ""
    return f'<h2 id="{anchor}"><span class="ic">{icon}</span>{title}</h2>{s}'

def callout(kind: str, title: str, body: str) -> str:
    return f'<div class="{kind}"><b>{title}</b>{body}</div>'

def kw_card(fa: str, code_name: str, short: str, why: str, src: str = "") -> str:
    c = f'<code>{code_name}</code>' if code_name else ""   # نام کد از قبل HTML-safe است
    s = f'<div class="src">مرجع: {src}</div>' if src else ""
    return f'''<div class="kw"><div class="t"><span>{fa}</span>{c}</div>
    <p>{short}</p><div class="why">{why}</div>{s}</div>'''

def rule_card(rid: str, title: str, body: str, where: str) -> str:
    return f'''<div class="rule"><div class="id">{rid}</div><div class="body">
    <b>{title}</b><p>{body}</p><div class="where">اعمال در کد: {where}</div></div></div>'''

def table(headers, rows) -> str:
    th = "".join(f"<th>{h}</th>" for h in headers)
    tr = "".join("<tr>" + "".join(f"<td>{c}</td>" for c in r) + "</tr>" for r in rows)
    return f'<div class="tw"><table><thead><tr>{th}</tr></thead><tbody>{tr}</tbody></table></div>'

def tree(text: str) -> str:
    return f'<div class="tree">{text}</div>'

def checks(items) -> str:
    return '<ul class="check">' + "".join(f"<li><span>{i}</span></li>" for i in items) + "</ul>"

def bullets(items) -> str:
    return "<ul>" + "".join(f"<li>{i}</li>" for i in items) + "</ul>"

# ---------------------------------------------------------------- global library of DDD laws
LAWS = {
 "R-01": ("زبان فراگیر", "نام‌های کد باید همان نام‌هایی باشند که متخصص دامنه به کار می‌برد: <code class='i'>Order</code> نه <code class='i'>OrderTable</code>، <code class='i'>Place()</code> نه <code class='i'>SaveOrderRecord()</code>.", "evans"),
 "R-02": ("دامنه بی‌طرف از فناوری", "لایه‌ی دامنه به دیتابیس، HTTP، فریم‌ورک و DI وابسته نیست. نشانه‌ی عملی: پروژه‌ی دامنه هیچ <code class='i'>PackageReference</code> ندارد.", "evans"),
 "R-03": ("مدل غنی، نه آنمیک", "رفتار کنار داده است: <code class='i'>order.Place()</code>، نه <code class='i'>orderService.Place(order)</code>. اگر همه‌ی منطق در سرویس‌ها باشد، Aggregate فقط یک رکورد است.", "vernon"),
 "R-04": ("مرز Aggregate = مرز سازگاری", "یک تراکنش، یک Aggregate را تغییر می‌دهد. تغییر دو Aggregate در یک تراکنش یعنی قفل‌های طولانی و ناورداهای شکسته‌شدنی.", "vernon"),
 "R-05": ("ورود فقط از ریشه", "بیرون از Aggregate فقط با ریشه حرف می‌زنیم؛ هیچ‌کس به <code class='i'>OrderLine</code> مستقیم دست نمی‌زند.", "evans"),
 "R-06": ("ارجاع به Aggregate دیگر = شناسه", "به جای ارجاع زنده به <code class='i'>Product</code>، از <code class='i'>ProductId</code> یا «عکس فوری» (<code class='i'>ProductRef</code>) استفاده کنیم.", "vernon"),
 "R-07": ("Aggregate را کوچک نگه دار", "مرز را روی «ناوردایی که باید همزمان برقرار بماند» بگذار، نه روی «چیزهایی که به هم مربوط‌اند».", "vernon"),
 "R-08": ("ناورداها همیشه برقرار", "هر شیء دامنه در هر لحظه معتبر است: سازنده‌ی خصوصی + کارخانه + اعتبارسنجی متمرکز؛ هیچ setter عمومی.", "evans"),
 "R-09": ("شیء ارزشی: تغییرناپذیر و بی‌هویت", "برابری مقداری، تغییرناپذیری، اعتبارسنجی در ساخت. مبلغ، آدرس، کد کالا نمونه‌های کلاسیک‌اند.", "evans"),
 "R-10": ("از Primitive Obsession پرهیز کن", "<code class='i'>string sku</code> و <code class='i'>decimal price</code> را با <code class='i'>Sku</code> و <code class='i'>Money</code> جایگزین کن تا قاعده در یک نقطه تضمین شود.", "khorikov"),
 "R-11": ("Repository فقط برای Aggregate Root", "قرارداد Repository در دامنه، پیاده‌سازی در زیرساخت. برای اقلام درون Aggregate، Repository جدا نساز.", "vernon"),
 "R-12": ("Repository نباید IQueryable بدهد", "خروجی <code class='i'>IQueryable</code> مدل دامنه را به مدل دیتابیس گره می‌زند؛ متدهای معنادار بده: <code class='i'>FindAsync</code>, <code class='i'>ListByCustomerAsync</code>.", "vernon"),
 "R-13": ("رویداد دامنه = گذشته، تغییرناپذیر", "نام رویداد در زمان گذشته: <code class='i'>OrderPlaced</code>. رویداد با <code class='i'>record</code> و شناسه‌ی یکتا (کلید idempotency).", "fowler_devent"),
 "R-14": ("رویداد دامنه درون تراکنش، رویداد یکپارچه بیرون", "رویداد دامنه جزئی از مدل است و آزادانه تغییر می‌کند؛ رویداد یکپارچه قرارداد عمومی و پایدار است. این دو را قاطی نکن.", "vernon"),
 "R-15": ("انتشار مطمئن = Outbox", "«ذخیره‌ی تغییر» و «ثبت رویداد» باید در یک تراکنش باشند؛ انتشار پس از Commit و به‌صورت At-least-once.", "richardson_outbox"),
 "R-16": ("مصرف‌کننده باید idempotent باشد", "با At-least-once، تکرار اجتناب‌ناپذیر است: <code class='i'>EventId</code> را در همان تراکنشِ تغییر ذخیره کن.", "richardson_outbox"),
 "R-17": ("قواعد کسب‌وکار در دامنه می‌مانند", "لایه‌ی اپلیکیشن هماهنگ می‌کند (تراکنش، پورت)، نه اینکه قاعده بنویسد. اگر در Handler یک <code class='i'>if</code> کسب‌وکاری دیدی، جای اشتباهی است.", "evans"),
 "R-18": ("هر Bounded Context مدل خودش را دارد", "یک مدل مشترک برای «کالا» در دو Context، به مدل آنمیک مشترک می‌رسد. مدل‌ها مستقل‌اند؛ ترجمه با ACL.", "fowler_bc"),
 "R-19": ("مرز را با قرارداد عمومی نگه دار", "ماژول دیگران فقط <code class='i'>ICatalogApi</code> را می‌بینند، نه <code class='i'>Product</code> و نه <code class='i'>CatalogDbContext</code>.", "fowler_bc"),
 "R-20": ("سرویس دامنه: بی‌حالت و بدون I/O", "عملیاتی که مفهومی از دامنه است ولی مال یک موجودیت نیست. اگر به دیتابیس یا شبکه نیاز دارد، سرویس اپلیکیشن است.", "vernon"),
 "R-21": ("CQRS: مدل خواندن و نوشتن جدا", "خواندن Aggregate را بارگذاری نمی‌کند. دو دیتابیس لازم نیست؛ دو مدل لازم است.", "fowler_cqrs"),
 "R-22": ("خطای قابل انتظار ≠ استثنا", "«یافت نشد» و «سبد خالی است» با <code class='i'>Result</code> برمی‌گردند؛ استثنا برای شرایط غیرمنتظره است.", "khorikov"),
 "R-23": ("زمان و تصادف را تزریق کن", "<code class='i'>DateTime.Now</code> و <code class='i'>Guid.NewGuid</code> درون دامنه = تست غیرقطعی. زمان را پارامتر کن، شناسه را از بیرون بده (<code class='i'>TimeProvider</code>).", "microsoft_timeprovider"),
 "R-24": ("قواعد را بدون زیرساخت تست کن", "اگر برای تست یک قاعده‌ی کسب‌وکار به دیتابیس نیاز داری، مدل به زیرساخت آلوده شده است.", "evans"),
 "R-25": ("معماری را با تست قفل کن", "قانون وابستگی و «بدون setter عمومی» را با تست معماری تضمین کن؛ وگرنه ماه سوم پروژه بی‌صدا خراب می‌شود.", "netarch"),
}
LAW_ORDER = list(LAWS.keys())

# ---------------------------------------------------------------- global reference library
REFS = {
 "evans": ("Domain-Driven Design: Tackling Complexity in the Heart of Software", "Eric Evans — Addison-Wesley, 2003 (کتاب آبی)", "https://www.domainlanguage.com/ddd/", "منبع اصلی مفاهیم Aggregate، Bounded Context، زبان فراگیر و مدل غنی."),
 "evans_ref": ("Domain-Driven Design Reference — Definitions and Pattern Summaries", "Eric Evans — 2015، PDF رایگان", "https://www.domainlanguage.com/ddd/reference/", "خلاصه‌ی ۱۵۰ صفحه‌ای همه‌ی الگوهای DDD؛ بهترین مرجع سریع برای واژه‌نامه."),
 "vernon": ("Implementing Domain-Driven Design", "Vaughn Vernon — Addison-Wesley, 2013 (کتاب قرمز)", "https://www.informit.com/store/implementing-domain-driven-design-9780321834577", "پل نظریه تا کد: اندازه‌ی Aggregate، Repository، Domain Event و Context Mapping."),
 "vernon_distilled": ("Domain-Driven Design Distilled", "Vaughn Vernon — 2016", "https://www.informit.com/store/domain-driven-design-distilled-9780134434421", "نسخه‌ی کوتاه و کاربردی برای شروع؛ مناسب معرفی به تیم."),
 "khononov": ("Learning Domain-Driven Design", "Vlad Khononov — O'Reilly, 2021", "https://www.oreilly.com/library/view/learning-domain-driven-design/9781098100124/", "نگاه عملی به Subdomain، Bounded Context و تصمیم‌های معماری."),
 "khorikov": ("Enterprise Craftsmanship — مقالات Vladimir Khorikov", "مجموعه مقالات", "https://enterprisecraftsmanship.com/", "الگوی Result، Specification، و مرز «خطای قابل انتظار/استثنا»."),
 "fowler_bc": ("BoundedContext", "Martin Fowler — bliki", "https://martinfowler.com/bliki/BoundedContext.html", "تعریف مرجع Bounded Context و تفاوتش با Subdomain."),
 "fowler_ul": ("UbiquitousLanguage", "Martin Fowler — bliki", "https://martinfowler.com/bliki/UbiquitousLanguage.html", "چرا زبان مشترک، بخشی از مدل است و نه مستندات."),
 "fowler_devent": ("DomainEvent", "Martin Fowler — PoEAA catalog", "https://martinfowler.com/eaaDev/DomainEvent.html", "تعریف رویداد دامنه و تفاوتش با رویداد سیستم."),
 "fowler_cqrs": ("CQRS", "Martin Fowler — bliki", "https://martinfowler.com/bliki/CQRS.html", "مرزهای CQRS و هشدار درباره‌ی پیچیدگی زودهنگام."),
 "richardson_outbox": ("Pattern: Transactional outbox", "Chris Richardson — microservices.io", "https://microservices.io/patterns/data/transactional-outbox.html", "شرح دقیق الگوی Outbox و مسئله‌ی «دو نوشتن، یک حقیقت»."),
 "richardson_dbper": ("Pattern: Database per service", "Chris Richardson — microservices.io", "https://microservices.io/patterns/data/database-per-service.html", "چرا هر Bounded Context مالک داده‌ی خودش است."),
 "netarch": ("معرفی تست معماری با Reflection / NetArchTest", ".NET Architecture tests", "https://github.com/BenMorris/NetArchTest", "الگوی تست قانون وابستگی؛ نسخه‌ی بدون وابستگی هم با Reflection ممکن است."),
 "ms_ef": ("Entity Framework Core — مستندات رسمی", "Microsoft Learn", "https://learn.microsoft.com/ef/core/", "مرجع نگاشت، مهاجرت و رفتار ChangeTracker."),
 "ms_owned": ("Owned Entity Types", "Microsoft Learn — EF Core", "https://learn.microsoft.com/ef/core/modeling/owned-entities", "نگاشت اشیاء ارزشی چندفیلدی (Table Splitting)."),
 "ms_conv": ("Value Conversions", "Microsoft Learn — EF Core", "https://learn.microsoft.com/ef/core/modeling/value-conversions", "مبدل شناسه‌های نوع‌دار، enum به رشته و انواع سفارشی."),
 "ms_minimal": ("Minimal APIs", "Microsoft Learn — ASP.NET Core", "https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis", "Route Groups، TypedResults و فیلترها."),
 "ms_openapi": ("OpenAPI در ASP.NET Core (.NET 9/10)", "Microsoft Learn", "https://learn.microsoft.com/aspnet/core/fundamentals/openapi/aspnetcore-openapi", "مستندسازی API توکار، بدون Swashbuckle."),
 "ms_problem": ("کنترل خطا در APIها — ProblemDetails", "Microsoft Learn", "https://learn.microsoft.com/aspnet/core/fundamentals/error-handling-api", "RFC 9457 و IExceptionHandler."),
 "ms_hosted": ("Background tasks با IHostedService", "Microsoft Learn", "https://learn.microsoft.com/dotnet/architecture/microservices/multi-container-microservice-net-applications/background-tasks-with-ihostedservice", "BackgroundService، Scope و رفتار خاموشی."),
 "ms_di": ("Dependency injection در .NET", "Microsoft Learn", "https://learn.microsoft.com/dotnet/core/extensions/dependency-injection", "چرخه‌ی عمر (Singleton/Scoped/Transient) و خطای «Cannot resolve scoped from root»."),
 "ms_timeprovider": ("TimeProvider", "Microsoft Learn — .NET 8+", "https://learn.microsoft.com/dotnet/api/system.timeprovider", "جایگزین DateTime.Now برای تست‌پذیری زمان."),
 "ms_guid7": ("Guid.CreateVersion7", "Microsoft Learn — .NET 9+", "https://learn.microsoft.com/dotnet/api/system.guid.createversion7", "شناسه‌های زمان‌محور و ایندکس‌پسند."),
 "ms_net10": ("What's new in .NET 10", "Microsoft Learn", "https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview", "تغییرات نسخه‌ای که این پروژه روی آن ساخته شده (از جمله SLNX)."),
 "ms_inttest": ("Integration tests در ASP.NET Core", "Microsoft Learn", "https://learn.microsoft.com/aspnet/core/test/integration-tests", "WebApplicationFactory و الگوی تست انتها-به-انتها."),
 "ms_ef_sqlite_types": ("SQLite — محدودیت انواع داده", "Microsoft Learn", "https://learn.microsoft.com/dotnet/standard/data/sqlite/types", "پشتیبانی DateTimeOffset و دام ORDER BY در SQLite."),
 "ardalis_spec": ("Specification Pattern در C#", "Ardalis / Enterprise Craftsmanship", "https://github.com/ardalis/Specification", "پیاده‌سازی Expression-based Specification و ترکیب And/Or/Not."),
 "bogard_vsa": ("Vertical Slice Architecture", "Jimmy Bogard", "https://jimmybogard.com/vertical-slice-architecture/", "جایگزین یا مکمل لایه‌بندی؛ چرا مرز بر اساس Feature هم معنا دارد."),
 "eventstorming": ("EventStorming", "Alberto Brandolini", "https://www.eventstorming.com/", "روش کشف دامنه و رویدادها پیش از نوشتن کد."),
 "xunit": ("xUnit.net", "مستندات رسمی", "https://xunit.net/", "چارچوب تست استفاده‌شده در همه‌ی مراحل."),
 "rfc7519": ("RFC 7519 — JSON Web Token (JWT)", "IETF — استاندارد", "https://datatracker.ietf.org/doc/html/rfc7519", "ساختار توکن، ادعاهای استاندارد (sub/exp/iss/aud) و معنای امضا."),
 "ms_auth": ("احراز هویت و مجوز در ASP.NET Core", "Microsoft Learn", "https://learn.microsoft.com/aspnet/core/security/authentication/", "JwtBearer، سیاست‌های مجوز (Policy) و ترتیب UseAuthentication/UseAuthorization."),
 "ms_jwtbearer": ("پیکربندی JwtBearerHandler", "Microsoft Learn", "https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication", "TokenValidationParameters و نکته‌های ClockSkew و RoleClaimType."),
 "postgres_ddd": ("SQLite WAL & concurrency", "SQLite Docs", "https://www.sqlite.org/wal.html", "برای درک محدودیت‌های هم‌زمانی در نمونه‌ی این دوره."),
}

def refs_block(keys) -> str:
    items = []
    for i, key in enumerate(keys, 1):
        title, meta, url, why = REFS[key]
        items.append(f'''<div class="ref"><div class="n">{i}</div><div>
          <b>{title}</b><div class="meta">{meta}</div>
          <a href="{url}" target="_blank" rel="noopener">{url}</a>
          <div class="why">{why}</div></div></div>''')
    return '<div class="refs">' + "".join(items) + "</div>"

# ---------------------------------------------------------------- page template
STAGES = []

def render_page(st: dict) -> str:
    stage_pills = []
    for s in STAGES:
        cls = "pill on" if s["n"] == st["n"] else "pill"
        stage_pills.append(f'<a class="{cls}" href="{s["n"]}-{s["slug"]}.html" title="{s["title"]}">{s["num"]}</a>')
    pills = "".join(stage_pills)

    stats = "".join(f'<div class="stat"><b>{v}</b><span>{l}</span></div>' for v, l in st["stats"])

    sections = []

    # ۱) کلیات
    overview = "".join(f"<p>{p}</p>" for p in st["overview"])
    built = bullets(st["built"])
    howto = callout("note", "این سند را چگونه به‌عنوان مرجع استفاده کنیم؟",
        """<p>هر سند مستقل و آفلاین است: می‌توانید آن را چاپ کنید، به PDF بگیرید یا در ویکی تیم بگذارید.
        ساختار ثابت همه‌ی سندها یکی است: <b>کلیات → کلیدواژه‌ها → قوانین DDD → توضیحات فنی → نقشه‌ی فایل‌ها → چک‌لیست → مراجع</b>.
        برای «چرا این تصمیم گرفته شد؟» بخش قوانین، و برای «کجای کد؟» بخش نقشه‌ی فایل‌ها و ارجاع‌های داخل قوانین را ببینید.</p>
        <p class="muted">مسیر کد این مرحله: <code class="i">stages/"""+st["folder"]+"""</code> — نسخه‌ی متنی: <code class="i">docs/"""+st["slug"]+""".md</code></p>""")
    sections.append(f'''<section class="card" id="general">{h2("general","◈","کلیات","چرا این مرحله وجود دارد و از کجا شروع می‌شود")}
      {overview}
      <h3>آنچه در این مرحله ساخته می‌شود</h3>{built}{howto}</section>''')

    # ۲) کلیدواژه‌ها
    kws = "".join(kw_card(*k[:4], REFS[k[4]][0] if len(k) > 4 and k[4] else "") for k in st["keywords"])
    sections.append(f'''<section class="card" id="keywords">{h2("keywords","⌘","کلیدواژه‌ها","واژه‌نامه‌ی همین مرحله — با معادل کد و معادل انگلیسی")}
      <div class="kw-grid">{kws}</div>
      <div class="note"><b>قاعده‌ی طلایی نام‌گذاری</b>
      <p>کلمه‌ی فارسی و نام کد باید یک مفهوم باشند. اگر در جلسه «قلم سفارش» می‌گویید، در کد باید
      <code class="i">OrderLine</code> باشد؛ نه <code class="i">OrderItem</code>، نه <code class="i">OrderDetail</code> و نه <code class="i">BasketRow</code>.
      سه نام برای یک مفهوم = سه مدل ذهنی = باگ.</p></div></section>''')

    # ۳) قوانین
    applied = "".join(rule_card(rid, LAWS[rid][0], (extra or LAWS[rid][1]), where) for rid, where, extra in st["applied_rules"])
    law_rows = []
    for rid in LAW_ORDER:
        title, body, _src = LAWS[rid]
        marker = " ★" if rid in [a[0] for a in st["applied_rules"]] else ""
        law_rows.append([f"<code>{rid}</code>{marker}", title, body])
    laws_table = table(["کد", "قانون", "بیان قاعده"], law_rows)
    sections.append(f'''<section class="card" id="rules">{h2("rules","⚖","قوانین و قواعد DDD","ابتدا قوانینی که در این مرحله اجرا شده‌اند، سپس فهرست کامل مرجع")}
      <p class="sub">هر قانون یک شناسه‌ی پایدار دارد (<code class="i">R-01</code> … <code class="i">R-25</code>) تا در کد، بازبینی و گفتگو به آن ارجاع بدهید. علامت ★ یعنی «در این مرحله اجرا شده».</p>
      <h3>قوانینی که در این مرحله اجرا شده‌اند</h3>
      {applied}
      <h3>فهرست کامل قوانین و قواعد DDD (مرجع)</h3>
      <p class="muted">این جدول در همه‌ی سندهای دوره تکرار شده است تا هر فایل HTML، به‌تنهایی یک مرجع کامل باشد.</p>
      {laws_table}
      <div class="warn"><b>قانون‌ها ابزارند، نه مذهب</b>
      <p>هر قانون یک «هزینه» و یک «سود» دارد. قانونی که سودش در دامنه‌ی شما صفر است، فقط پیچیدگی است.
      DDD همیشه پاسخ نیست: برای سیستم‌های CRUD ساده، یک لایه‌ی ساده‌ی داده کافی و درست است.</p></div></section>''')

    # ۴) توضیحات فنی
    topics_html = []
    for anchor, icon, title, sub, body in st["topics"]:
        topics_html.append(f"{h2(anchor, icon, title, sub)}{body}")
    sections.append(f'''<section class="card" id="deep">{h2("deep","⚙","توضیحات فنی","تصمیم‌های طراحی، کد و دلیل هر تصمیم")}
      {''.join(topics_html)}</section>''')

    # ۵) فایل‌ها
    sections.append(f'''<section class="card" id="files">{h2("files","🗂","نقشه‌ی فایل‌ها","کجای کد چه چیزی است")}
      {tree(st["files"])}
      <p class="muted">برای دیدن تفاوت با مرحله‌ی بعد:
      <code class="i">diff -ru stages/{st["folder"]}/src stages/NEXT/src</code></p></section>''')

    # ۶) چک‌لیست و دام‌ها
    pits = "".join(f"<li>{p}</li>" for p in st["pitfalls"])
    sections.append(f'''<section class="card" id="check">{h2("check","✔","چک‌لیست و دام‌های مرحله","پیش از رفتن به مرحله‌ی بعد، این‌ها را بررسی کنید")}
      <h3>چک‌لیست پذیرش</h3>{checks(st["checks"])}
      <h3>اشتباهات رایجی که این مرحله از آن‌ها پرهیز می‌کند</h3><ul>{pits}</ul></section>''')

    # ۷) منابع
    sections.append(f'''<section class="card" id="refs">{h2("refs","📚","منابع و مراجع","هر ادعا در این سند ریشه در یکی از این منابع دارد")}
      {refs_block(st["refs"])}
      <div class="note"><b>چطور منبع را به کار ببرید؟</b>
      <p>اگر جایی از این سند با منبع اصلی تفاوت داشت، به منبع اصلی تکیه کنید و تفاوت را در تیم به بحث بگذارید؛
      DDD در جزئیات (مثل «اندازه‌ی Aggregate») نظر یکسان ندارد و تصمیم باید بر اساس دامنه‌ی خودتان گرفته شود.</p></div></section>''')

    # ناوبری
    prev_stage = next((s for s in STAGES if s["n"] == f"{int(st['n'])-1:02d}"), None)
    next_stage = next((s for s in STAGES if s["n"] == f"{int(st['n'])+1:02d}"), None)
    prev_html = (f'<a href="{prev_stage["n"]}-{prev_stage["slug"]}.html"><div class="lbl">→ مرحله‌ی قبل</div>'
                 f'<div class="ttl">{prev_stage["num"]} — {prev_stage["title"]}</div></a>') if prev_stage else \
                '<a href="index.html"><div class="lbl">→ صفحه‌ی اصلی</div><div class="ttl">فهرست دوره</div></a>'
    next_html = (f'<a class="next" href="{next_stage["n"]}-{next_stage["slug"]}.html"><div class="lbl">مرحله‌ی بعد ←</div>'
                 f'<div class="ttl">{next_stage["num"]} — {next_stage["title"]}</div></a>') if next_stage else \
                '<a class="next" href="index.html"><div class="lbl">پایان دوره ←</div><div class="ttl">بازگشت به فهرست</div></a>'

    return f'''<!doctype html>
<html lang="fa" dir="rtl" data-theme="light">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>مرحله {st["num"]} — {st["title"]} | دوره‌ی DDD کدمحور در .NET 10</title>
<meta name="description" content="{html.escape(st["tagline"])}">
<meta name="author" content="دوره‌ی DDD کدمحور — پروژه‌ی آفتاب‌شاپ">
<style>:root{{--accent:{st["accent"]};--accent2:{st["accent2"]}}}{CSS}</style>
</head>
<body>
<div id="progress"></div>
<div class="topbar"><div class="topbar-in">
  <a class="brand" href="index.html"><span class="dot"></span> DDD کدمحور · .NET 10</a>
  <div class="pills">{pills}</div>
  <span class="spacer"></span>
  <button class="btn" data-act="theme">🌗 تم</button>
  <button class="btn" data-act="print">🖨 چاپ/PDF</button>
</div></div>

<header class="hero"><div class="wrap">
  <div class="kicker">مرحله {st["num"]} از ۰۹ · {st["focus"]}</div>
  <h1>{st["title"]}<span class="num">{st["num"]}</span></h1>
  <p class="lead">{st["tagline"]}</p>
  <div class="stats">{stats}</div>
</div></header>

<div class="wrap layout">
  <aside class="toc">
    <h4>فهرست این سند</h4>
    <div class="toc-links"></div>
    <hr>
    <h4>پیوندها</h4>
    <a href="index.html">◂ صفحه‌ی اصلی دوره</a>
    <a href="../../stages/{st["folder"]}/README.md">◂ کد این مرحله</a>
    <a href="../{st["n"]}-{st["slug"]}.md">◂ نسخه‌ی Markdown</a>
  </aside>
  <main>
    {''.join(sections)}
    <div class="nav2">{prev_html}{next_html}</div>
    <footer class="foot">
      دوره‌ی DDD کدمحور با .NET 10 · پروژه‌ی آفتاب‌شاپ · {TODAY}<br>
      این سند مستقل و آفلاین است: بدون CDN، بدون فونت خارجی، بدون شبکه. مرجع کد: <code class="i">stages/{st["folder"]}</code>
    </footer>
  </main>
</div>
<button class="totop" title="بازگشت به بالا">↑</button>
{JS}
</body></html>'''

# ================================================================ STAGE 01
S1_VO = """namespace AftabShop.Domain.BuildingBlocks;

public abstract class ValueObject : IEquatable<ValueObject>
{
    // مؤلفه‌هایی که «هویت مقداری» شیء را می‌سازند؛ زیرکلاس پیاده می‌کند
    protected abstract IEnumerable<object?> GetEqualityComponents();

    public bool Equals(ValueObject? other)
        => other is not null
           && other.GetType() == GetType()
           && GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());

    public override int GetHashCode()
        => GetEqualityComponents().Aggregate(17, (hash, c) => HashCode.Combine(hash, c));
}"""
S1_ENT = """public abstract class Entity<TId> where TId : notnull
{
    protected Entity(TId id) => Id = id;

    public TId Id { get; protected set; }   // شناسه نوع‌دار، نه Guid خام

    public override bool Equals(object? obj)
        => obj is Entity<TId> other && other.GetType() == GetType()
           && EqualityComparer<TId>.Default.Equals(Id, other.Id);
}"""
S1_AGG = """public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // فقط رفتارهای خودِ Aggregate می‌توانند رویداد تولید کنند
    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}"""
S1_QTY = """public readonly record struct Quantity
{
    public const int MaxPerLine = 1_000;

    private Quantity(int value) => Value = value;   // ساخت فقط از مسیر Create

    public int Value { get; }

    public static Quantity Create(int value)
    {
        if (value < 1)
            throw new InvariantViolationException("quantity.min", "مقدار هر قلم باید دست‌کم ۱ باشد.");

        if (value > MaxPerLine)
            throw new InvariantViolationException("quantity.max", $"مقدار هر قلم حداکثر {MaxPerLine} عدد است.");

        return new Quantity(value);
    }

    public static Quantity operator +(Quantity left, Quantity right)
        => left.Value + right.Value > MaxPerLine
            ? throw new BusinessRuleViolationException("quantity.overflow", "مقدار هر قلم از سقف گذشت.")
            : new Quantity(left.Value + right.Value);
}"""
S1_MONEY = """public readonly record struct Money(decimal Amount, Currency Currency)
{
    public static Money Create(decimal amount, Currency currency)
    {
        if (amount < 0)
            throw new InvariantViolationException("money.negative", "مبلغ نمی‌تواند منفی باشد.");

        return new Money(decimal.Round(amount, currency.DecimalPlaces, MidpointRounding.AwayFromZero), currency);
    }

    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new BusinessRuleViolationException("money.currency_mismatch", "جمع ریال و دلار ممکن نیست.");

        return Create(left.Amount + right.Amount, left.Currency);
    }
}"""
S1_ORDER = """public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines = [];

    private Order(OrderId id, OrderNumber number, CustomerId customerId, Currency currency, DateTimeOffset createdAt)
        : base(id) { /* ... */ }

    public IReadOnlyList<OrderLine> Lines => _lines;              // فقط خواندنی

    // «محاسبه‌شده» است، نه ذخیره‌شده؛ پس هرگز با اقلام ناسازگار نمی‌شود
    public Money Total => _lines.Count == 0
        ? Money.Zero(Currency)
        : _lines.Select(line => line.LineTotal).Aggregate((a, b) => a + b);

    public static Order Create(CustomerId customerId, Currency currency, OrderNumber number, DateTimeOffset now)
    {
        var order = new Order(OrderId.New(), number, customerId, currency, now);
        order.Raise(new OrderCreatedDomainEvent(order.Id, customerId, number, now));
        return order;
    }

    public void Place(DateTimeOffset now)
    {
        if (Status != OrderStatus.Draft)
            throw new BusinessRuleViolationException("order.status.draft", "تنها سفارش پیش‌نویس قابل ثبت است.");

        if (_lines.Count == 0)
            throw new BusinessRuleViolationException("order.empty", "سفارش بدون کالا قابل ثبت نیست.");

        if (ShippingAddress is null)
            throw new BusinessRuleViolationException("order.address_required", "آدرس تحویل الزامی است.");

        Status = OrderStatus.Placed;
        PlacedAt = now;
        Raise(new OrderPlacedDomainEvent(Id, CustomerId, PayableTotal, now));
    }
}"""
S1_EXC = """namespace AftabShop.Domain.Exceptions;

public class DomainException : Exception
{
    public DomainException(string code, string message) : base(message) => Code = code;

    // کد ماشین‌خوان و پایدار: order.empty — پیام فارسی، کد قابل تست
    public string Code { get; }
}

public sealed class BusinessRuleViolationException : DomainException { /* 409 */ }
public sealed class InvariantViolationException : DomainException { /* 400 */ }"""

STAGES.append({
 "n": "01", "num": "۰۱", "slug": "domain-core", "folder": "01-domain-core",
 "title": "هسته‌ی دامنه", "focus": "Domain Core · بدون هیچ فریم‌ورک",
 "accent": "#6366f1", "accent2": "#a855f7",
 "tagline": "نقطه‌ی شروع هر پروژه‌ی DDD، دیتابیس نیست؛ دامنه است. در این مرحله «سفارش» را می‌سازیم — با ناورداها، اشیاء ارزشی، شناسه‌های نوع‌دار و رویدادهای دامنه. نه EF، نه ASP.NET، نه هیچ بسته‌ی NuGet.",
 "stats": [("۳۰", "تست خودکار"), ("۰", "بسته‌ی NuGet"), ("۱۰", "شیء ارزشی و شناسه"), ("۶", "رویداد دامنه")],
 "overview": [
  "داستان پروژه‌ی «آفتاب‌شاپ» از یک شکایت ساده شروع می‌شود: در فروشگاه قبلی، سفارشی ثبت شده بود که جمعش با اقلامش نمی‌خواند، سفارش بدون آدرس ثبت شده بود، و کسی نمی‌دانست چه کسی تخفیف را عوض کرده. هیچ‌کدام از این‌ها باگ پایگاه‌داده نبود؛ همه‌شان باگ <b>مدل</b> بودند: مدل، اجازه‌ی ورود به وضعیت نامعتبر را می‌داد.",
  "پس در این مرحله هیچ تصمیم فنی درباره‌ی EF Core، Controller یا Docker گرفته نمی‌شود. تنها کار این است: <b>مدل کسب‌وکار را طوری بنویسیم که نتواند دروغ بگوید</b>. اگر Aggregate سفارش بگوید «ثبت شد»، حتماً اقلام دارد، آدرس دارد و جمعش درست است.",
  "این مرحله پایه‌ی هشت مرحله‌ی بعد است. هر چیزی که این‌جا اشتباه بگذارید (مثلاً <code class='i'>Total</code> ذخیره‌شده، یا setter عمومی، یا منطق در سرویس) تا مرحله‌ی ۰۹ با شما می‌آید و هزینه‌اش چند برابر می‌شود."
 ],
 "built": [
  "<b>پروژه‌ی <code class='i'>AftabShop.Domain</code></b> بدون هیچ <code class='i'>PackageReference</code> — نشانه‌ی عملی «دامنه‌ی بی‌طرف از فناوری».",
  "<b>بلوک‌های سازنده</b>: <code class='i'>Entity&lt;TId&gt;</code>، <code class='i'>AggregateRoot&lt;TId&gt;</code>، <code class='i'>ValueObject</code>، <code class='i'>Guard</code>، <code class='i'>IDomainEvent</code>.",
  "<b>ده شیء ارزشی و شناسه</b>: <code class='i'>Money</code>، <code class='i'>Currency</code>، <code class='i'>Quantity</code>، <code class='i'>Sku</code>، <code class='i'>OrderNumber</code>، <code class='i'>Address</code>، <code class='i'>ProductRef</code>، <code class='i'>OrderId</code>، <code class='i'>OrderLineId</code>، <code class='i'>CustomerId</code>.",
  "<b>Aggregate <code class='i'>Order</code></b> با چرخه‌ی عمر Draft → Placed → Confirmed → Shipped → Delivered / Cancelled و محاسبه‌ی زنده‌ی مبالغ.",
  "<b>شش رویداد دامنه</b> و دو نوع خطای دامنه (ناوردا ۴۰۰ / قاعده‌ی کسب‌وکار ۴۰۹) با کد ماشین‌خوان.",
  "<b>۳۰ تست</b> که بدون دیتابیس و بدون mock، فقط مدل را می‌آزمایند."
 ],
 "keywords": [
  ("زبان فراگیر", "Ubiquitous Language", "واژه‌نامه‌ی مشترک تیم فنی و متخصص دامنه؛ نام کلاس‌ها همان کلماتی است که در جلسه گفته می‌شود.", "اگر کد <code class='i'>OrderRow</code> باشد و تیم «سفارش» بگوید، هر گفتگو یک ترجمه‌ی ذهنی لازم دارد و ترجمه‌ها اشتباه می‌کنند.", "fowler_ul"),
  ("موجودیت", "Entity&lt;TId&gt;", "شیئی که هویتش مهم است، نه مقادیرش. دو سفارش با شناسه‌ی یکسان، همان یک سفارش‌اند حتی اگر اقلامشان عوض شده باشد.", "بدون این تفکیک، همه‌چیز را با مقادیر مقایسه می‌کنیم و دوباره‌کاری/گم‌شدن تغییرات رخ می‌دهد.", "evans"),
  ("شیء ارزشی", "ValueObject", "شیء بی‌هویت و تغییرناپذیر که با مقادیرش مقایسه می‌شود: مبلغ، آدرس، کد کالا.", "قواعد را در یک نقطه تضمین می‌کند؛ <code class='i'>decimal</code> خام نمی‌تواند بگوید «منفی ممنوع» یا «واحد پول لازم است».", "evans"),
  ("ریشه‌ی تجمیع", "AggregateRoot&lt;TId&gt;", "مرز سازگاری: تنها در ورودی به خوشه‌ی موجودیت‌ها، و تنها راه تغییر، متدهای ریشه.", "بدون این مرز، هر کسی از هر جا هر فیلدی را عوض می‌کند و ناورداها بی‌سروصدا می‌شکنند.", "vernon"),
  ("ناوردا", "Invariant", "شرطی که باید در هر لحظه برقرار باشد: «جمع اقلام = Total»، «مقدار بین ۱ و ۱۰۰۰».", "ناوردا تفاوت «مدل» و «ساختار داده» است؛ اگر کد نمی‌تواند آن را نقض کند، باگ ممکن نیست.", "vernon"),
  ("قاعده‌ی کسب‌وکار", "BusinessRuleViolation", "قاعده‌ای که متخصص دامنه گفته و وابسته به وضعیت است: «سفارش بدون آدرس ثبت نمی‌شود».", "این‌ها خطاهای غیرعادی نیستند؛ رفتار عادی سیستم‌اند و باید قابل تست و قابل ترجمه به ۴۰۹ باشند.", "khorikov"),
  ("کارخانه", "Order.Create(...)", "سازنده‌ی معنادار که جای <code class='i'>new</code> عمومی را می‌گیرد و فقط شیء معتبر می‌سازد.", "سازنده‌ی عمومی یعنی هر کسی می‌تواند شیء نیمه‌معتبر بسازد؛ کارخانه یعنی تنها یک راه ورود.", "evans"),
  ("رویداد دامنه", "OrderPlacedDomainEvent", "ثبت یک واقعیت گذشته درون دامنه: «سفارش ثبت شد».", "Aggregate تاریخچه‌ی خودش را می‌نویسد و مراحل بعد (Outbox، کاتالوگ) به آن واکنش می‌دهند بدون کوپل مستقیم.", "fowler_devent"),
  ("شناسه‌ی نوع‌دار", "OrderId / CustomerId", "بسته‌بندی شناسه در یک نوع، تا <code class='i'>OrderId</code> را نتوان به‌جای <code class='i'>CustomerId</code> پاس داد.", "با <code class='i'>Guid</code> خام، جابه‌جایی دو شناسه در امضای متد کامپایل می‌شود و در تولید فاجعه است.", "khorikov"),
  ("Guard", "Guard.NotNull(...)", "بیان پیش‌شرط در یک خط با پیام یکدست.", "تکرار <code class='i'>if (x == null) throw ...</code> هم نویز است هم روزی فراموش می‌شود؛ اما منطق کسب‌وکار هرگز نباید در Guard پنهان شود.", "evans"),
  ("خطای دامنه", "DomainException + Code", "استثنای دامنه با کد پایدار مثل <code class='i'>order.empty</code> که لایه‌ی بالاتر ترجمه می‌کند.", "دامنه نباید از HTTP بداند؛ کد معنادار، پل ترجمه به ۴۰۹/۴۰۰ است.", "khorikov")
 ],
 "applied_rules": [
  ("R-02", "<code class='i'>AftabShop.Domain.csproj</code> بدون هیچ PackageReference", None),
  ("R-03", "<code class='i'>Order.Place()</code> / <code class='i'>AddLine()</code> — منطق درون Aggregate، نه در سرویس بیرونی", None),
  ("R-05", "<code class='i'>_lines</code> خصوصی است و <code class='i'>Lines</code> فقط <code class='i'>IReadOnlyList</code> می‌دهد", None),
  ("R-06", "<code class='i'>ProductRef</code> عکس فوری کالاست، نه ارجاع زنده به Aggregate کالا", None),
  ("R-08", "سازنده‌ی خصوصی + <code class='i'>Create</code>؛ هیچ setter عمومی در <code class='i'>Order</code> نیست (<code class='i'>private set</code>)", None),
  ("R-09", "<code class='i'>Money</code>/<code class='i'>Quantity</code>/<code class='i'>Address</code> تغییرناپذیرند و برابری مقداری دارند", None),
  ("R-10", "<code class='i'>Sku</code> و <code class='i'>OrderNumber</code> به‌جای <code class='i'>string</code> خام", None),
  ("R-13", "رویدادها <code class='i'>record</code> و در زمان گذشته‌اند، با <code class='i'>EventId</code> و <code class='i'>OccurredOn</code>", None),
  ("R-22", "خطاها با کد پایدار (<code class='i'>order.empty</code>) و تفکیک ناوردا/قاعده", None),
  ("R-23", "زمان به‌صورت پارامتر (<code class='i'>DateTimeOffset now</code>) وارد دامنه می‌شود — هیچ <code class='i'>DateTime.Now</code> در دامنه نیست", None)
 ],
 "topics": [
  ("bb", "🧱", "بلوک‌های سازنده‌ی مدل", "چهار انتزاع کوچک که هشت مرحله‌ی بعد روی آن‌ها می‌ایستد",
   "<p>قبل از نوشتن «سفارش»، ابزارهای بیان مدل را می‌سازیم. این چهار انتزاع، برای همیشه ثابت می‌مانند و در مرحله‌ی ۰۸ بی‌تغییر به <code class='i'>AftabShop.SharedKernel</code> منتقل می‌شوند.</p>"
   + code_block(S1_VO + "\n\n" + S1_ENT + "\n\n" + S1_AGG, "src/AftabShop.Domain/BuildingBlocks/*.cs")
   + callout("note", "چرا برابری مقداری و برابری هویتی را دستی نوشتیم؟",
     "<p>چون C# به‌صورت پیش‌فرض برابری <b>مرجعی</b> دارد. برای مدل دامنه این غلط است: دو <code class='i'>Money(125000, IRR)</code> باید برابر باشند. در <code class='i'>record</code>ها این کار خودکار است، اما برای <code class='i'>class</code>ها (که برای نگاشت EF لازم می‌شوند) باید صریح پیاده شود.</p>")
  ),
  ("vo", "💎", "اشیاء ارزشی: جایی که قواعد زندگی می‌کنند", "مقدار و مبلغ، دو نمونه‌ی کلاسیک از «از Primitive Obsession پرهیز کن»",
   "<p>در مدل آنمیک، <code class='i'>int quantity</code> و <code class='i'>decimal price</code> همه‌جا پخش می‌شوند و هر لایه باید دوباره چک کند. در مدل غنی، قاعده یک‌بار در سازنده‌ی نوع تضمین می‌شود.</p>"
   + code_block(S1_QTY, "src/AftabShop.Domain/Ordering/ValueObjects/Quantity.cs")
   + code_block(S1_MONEY, "src/AftabShop.Domain/Ordering/ValueObjects/Money.cs")
   + table(["ورودی خام", "جایگزین در مدل", "قاعده‌ای که یک‌جا تضمین می‌شود"], [
      ["<code>int quantity</code>", "<code>Quantity</code>", "۱ ≤ مقدار ≤ ۱۰۰۰ و جلوگیری از سرریز در جمع"],
      ["<code>decimal price</code>", "<code>Money</code>", "نامنفی، دقت اعشار مطابق واحد پول، جمع فقط هم‌واحد"],
      ["<code>string sku</code>", "<code>Sku</code>", "قالب <code>^[A-Z]{3}-\\d{4}$</code>"],
      ["<code>string orderNo</code>", "<code>OrderNumber</code>", "قالب <code>^ORD-\\d{8}-\\d{4}$</code>"],
      ["<code>Guid customerId</code>", "<code>CustomerId</code>", "خالی نبودن + جلوگیری از جابه‌جایی با <code>OrderId</code>"]
     ])
   + callout("warn", "دام: شیء ارزشی با setter عمومی",
     "<p>اگر <code class='i'>Money.Amount</code> setter عمومی داشته باشد، قاعده‌ی «نامنفی» در همان لحظه بی‌اثر می‌شود. تغییرناپذیری، شرط لازم اعتبار است، نه یک سلیقه.</p>")
  ),
  ("agg", "👑", "Aggregate سفارش", "مرز سازگاری در عمل",
   "<p><code class='i'>Order</code> تنها نقطه‌ی ورود به خوشه‌ی سفارش است. <code class='i'>OrderLine</code> یک موجودیت داخلی است و متدهایش <code class='i'>internal</code>‌اند؛ پس از بیرون فقط از مسیر <code class='i'>Order</code> قابل تغییر است.</p>"
   + code_block(S1_ORDER, "src/AftabShop.Domain/Ordering/Order.cs (نسخه‌ی مرحله ۰۱)")
   + "<p>سه نکته‌ی طلایی که در همین چهل خط وجود دارد:</p>"
   + bullets([
      "<b>مبالغ محاسبه‌شده‌اند</b>: <code class='i'>Total</code> و <code class='i'>PayableTotal</code> پراپرتی‌های خواندنی‌اند؛ حتی اگر کسی اقلام را تغییر دهد، جمع خودش درست می‌شود.",
      "<b>وضعیت فقط از مسیر رفتار عوض می‌شود</b>: <code class='i'>Place</code>, <code class='i'>Cancel</code>, <code class='i'>Ship</code> هر کدام پیش‌شرط دارند.",
      "<b>زمان پارامتر است</b>: <code class='i'>Place(DateTimeOffset now)</code> — همین یک تصمیم، تست‌ها را قطعی می‌کند."
     ])
  ),
  ("rules-errors", "⚠", "دو نوع خطا، دو سرنوشت", "ناوردا (۴۰۰) در برابر قاعده‌ی کسب‌وکار (۴۰۹)",
   "<p>اشتباه رایج: همه‌چیز <code class='i'>ArgumentException</code>. نتیجه: لایه‌ی API نمی‌تواند ۴۰۰ و ۴۰۹ را تشخیص دهد و کاربر پیام مبهم می‌بیند.</p>"
   + code_block(S1_EXC, "src/AftabShop.Domain/Exceptions/*.cs")
   + table(["نوع", "معنی", "مثال", "کد HTTP در مرحله ۰۵"], [
      ["<code>InvariantViolationException</code>", "ورودی خام یا کد اشتباه — «هرگز نباید رخ دهد»", "<code>quantity.min</code>, <code>sku.format</code>", "۴۰۰"],
      ["<code>BusinessRuleViolationException</code>", "قاعده‌ی دامنه در وضعیت فعلی برقرار نیست", "<code>order.empty</code>, <code>order.status.shipped</code>", "۴۰۹"],
      ["<code>DomainException</code> (پایه)", "کد پایدار + پیام فارسی", "—", "بسته به زیرنوع"]
     ])
   + callout("good", "چرا کد خطا و نه فقط پیام؟",
     "<p>پیام برای انسان است و ممکن است ترجمه/ویرایش شود؛ کد برای ماشین است و تست‌ها و کلاینت‌ها به آن تکیه می‌کنند. همین کد در مرحله ۰۵ داخل <code class='i'>ProblemDetails.extensions.code</code> برمی‌گردد.</p>")
  ),
  ("tests", "🧪", "تست‌های بدون زیرساخت", "چرا ۳۰ تست در دو ثانیه اجرا می‌شوند",
   "<p>اگر برای تست یک قاعده‌ی کسب‌وکار به دیتابیس نیاز دارید، مدل به زیرساخت آلوده شده است. تست‌های این مرحله فقط <code class='i'>new Order(...)</code> می‌سازند و رفتار را می‌آزمایند.</p>"
   + code_block("""[Fact]
public void سفارش_بدون_قلم_قابل_ثبت_نیست()
{
    var order = OrderTestData.DraftOrder();

    var exception = Assert.Throws<BusinessRuleViolationException>(() => order.Place(OrderTestData.Now));

    Assert.Equal("order.empty", exception.Code);
}

[Fact]
public void جمع_سفارش_همیشه_از_اقلام_محاسبه_می‌شود()
{
    var order = OrderTestData.DraftOrder();
    order.AddLine(OrderTestData.Product(100_000m), OrderTestData.Price(100_000m), Quantity.Create(2), OrderTestData.Now);

    Assert.Equal(200_000m, order.Total.Amount);

    order.ChangeLineQuantity(OrderTestData.ProductId, Quantity.Create(3), OrderTestData.Now);

    Assert.Equal(300_000m, order.Total.Amount);   // هیچ‌گاه از اقلام جدا نمی‌شود
}""", "tests/AftabShop.Domain.Tests/OrderTests.cs")
   + callout("note", "الگوی داده‌ی تست: Builder نه Mock",
     "<p>در دامنه چیزی برای mock کردن نیست؛ همه‌چیز شیء واقعی است. <code class='i'>OrderTestData</code> یک Builder کوچک است تا تست‌ها کوتاه و خواناتر از کد اصلی باشند.</p>")
  )
 ],
 "files": """stages/01-domain-core/
├─ src/AftabShop.Domain/
│  ├─ BuildingBlocks/          ← Entity, AggregateRoot, ValueObject, Guard, DomainEvent, IDomainEvent
│  ├─ Exceptions/              ← DomainException, InvariantViolation, BusinessRuleViolation
│  └─ Ordering/
│     ├─ Order.cs              ← Aggregate Root
│     ├─ OrderLine.cs          ← موجودیت داخلی (internal mutators)
│     ├─ OrderStatus.cs        ← Draft | Placed | Confirmed | Shipped | Delivered | Cancelled
│     ├─ Events/               ← ۶ رویداد دامنه
│     └─ ValueObjects/         ← Money, Currency, Quantity, Sku, OrderNumber, Address, ProductRef, *Id
├─ tests/AftabShop.Domain.Tests/
│  ├─ OrderTests.cs            ← رفتار Aggregate
│  ├─ ValueObjectTests.cs      ← برابری و ناورداها
│  └─ Builders/OrderTestData.cs
├─ AftabShop.slnx
└─ global.json                 ← SDK 10.0.40x""",
 "checks": [
  "<code class='i'>dotnet test</code> سبز است و ۳۰ تست در کمتر از دو ثانیه اجرا می‌شود.",
  "فایل <code class='i'>AftabShop.Domain.csproj</code> هیچ <code class='i'>PackageReference</code> ندارد.",
  "در کل پروژه‌ی دامنه هیچ <code class='i'>public set</code> یا setter عمومی وجود ندارد.",
  "هیچ <code class='i'>DateTime.Now</code>، <code class='i'>Guid.NewGuid()</code> یا <code class='i'>Random</code> درون دامنه نیست (زمان/شناسه پارامتر یا در سازنده‌ی رویداد است).",
  "برای هر قانون کسب‌وکار، دست‌کم یک تست منفی وجود دارد که <code class='i'>Code</code> خطا را بررسی می‌کند.",
  "نام همه‌ی کلاس‌ها با واژه‌نامه‌ی فارسی تیم یکی است (سفارش = Order، قلم = Line، ثبت = Place)."
 ],
 "pitfalls": [
  "<b>مدل آنمیک</b>: کلاس‌های فقط‌داده + یک <code class='i'>OrderService</code> با ۴۰۰ خط if — سریع نوشته می‌شود، اما قواعد در چند مسیر تکرار می‌شوند.",
  "<b>ذخیره‌ی مقادیر مشتق</b>: نگه‌داشتن <code class='i'>Total</code> در فیلد، همیشه دیر یا زود با اقلام ناسازگار می‌شود.",
  "<b>setter عمومی</b>: یعنی هیچ ناوردایی واقعی نیست؛ فقط ادعای مستندات است.",
  "<b>رشد نامحدود Aggregate</b>: اگر «مشتری» و «کالا» را هم داخل <code class='i'>Order</code> بگذارید، هر عملیات یک تراکنش غول‌آسا می‌شود.",
  "<b>پیام خطای انگلیسی/کد نامنظم</b>: کدهایی مثل <code class='i'>ERR_17</code> که معنی ندارند، تست و ترجمه را غیرممکن می‌کنند."
 ],
 "refs": ["evans", "evans_ref", "vernon", "vernon_distilled", "fowler_ul", "fowler_devent", "ms_guid7", "khorikov"]
})

# ================================================================ STAGE 02
S2_RULE = """/// <summary>«قانون کسب‌وکار» = مشخصه + نام ماشین‌خوان + پیام فارسی.</summary>
public abstract class BusinessRule<T> : Specification<T>
{
    public abstract string RuleName { get; }          // «order.empty»
    public abstract string ViolationMessage { get; }  // «سفارش بدون کالا قابل ثبت نیست.»

    public void Ensure(T candidate)
    {
        if (!IsSatisfiedBy(candidate))
            throw new BusinessRuleViolationException(RuleName, ViolationMessage);
    }
}

/// <summary>قانون: آدرس تحویل الزامی است.</summary>
public sealed class OrderMustHaveShippingAddress : BusinessRule<Order>
{
    public override string RuleName => "order.address_required";
    public override string ViolationMessage => "پیش از ثبت سفارش، آدرس تحویل الزامی است.";
    public override Expression<Func<Order, bool>> ToExpression() => order => order.ShippingAddress != null;
}

/// <summary>مجموعه‌ی قوانین «ثبت سفارش»؛ ترتیب = اولویت پیام برای کاربر.</summary>
public static class OrderPlacementRules
{
    public static IReadOnlyList<BusinessRule<Order>> All { get; } =
    [
        new OrderMustBeDraft(),
        new OrderMustHaveAtLeastOneLine(),
        new OrderMustHaveShippingAddress(),
        new OrderMustMeetMinimumAmount(),
    ];
}"""
S2_SPEC = """public abstract class Specification<T>
{
    // Expression، نه Func: هم قابل کامپایل است، هم قابل ترجمه به SQL (مرحله ۰۴)
    public abstract Expression<Func<T, bool>> ToExpression();

    public bool IsSatisfiedBy(T candidate) => ToExpression().Compile()(candidate);

    public Specification<T> And(Specification<T> other) => new AndSpecification<T>(this, other);
    public Specification<T> Or(Specification<T> other)  => new OrSpecification<T>(this, other);
    public Specification<T> Not()                        => new NotSpecification<T>(this);
}

// نکته‌ی ظریف: هر Expression پارامتر خودش را دارد؛ برای ترکیب باید پارامترها یکی شوند
var parameter = leftExpression.Parameters[0];
var rightBody = new ParameterReplaceVisitor(rightExpression.Parameters[0], parameter)
    .Visit(rightExpression.Body)!;"""
S2_POLICY = """/// <summary>زمینه‌ی محاسبه — ورودی سیاست، نه خودِ Aggregate.</summary>
public readonly record struct DiscountContext(
    Money Subtotal, int ItemCount, CustomerId CustomerId, DateOnly Today);

/// <summary>پورت سیاست تخفیف (Strategy).</summary>
public interface IDiscountPolicy
{
    string Name { get; }
    Money Calculate(DiscountContext context);
}

/// <summary>تخفیف درصدی با سقف اختیاری.</summary>
public sealed class PercentageDiscountPolicy(int percent, Money? maxDiscount = null) : IDiscountPolicy
{
    public string Name => $"percentage-{percent}";

    public Money Calculate(DiscountContext context)
    {
        var raw = Money.Create(
            Math.Round(context.Subtotal.Amount * percent / 100m,
                       context.Subtotal.Currency.DecimalPlaces, MidpointRounding.AwayFromZero),
            context.Subtotal.Currency);

        return maxDiscount is { } cap && cap.Currency == raw.Currency && raw > cap ? cap : raw;
    }
}"""
S2_SVC = """/// <summary>سرویس دامنه: بی‌حالت، فقط با اشیاء دامنه، بدون I/O.</summary>
public sealed class OrderPricingService(IDiscountPolicy discountPolicy)
{
    public PricingQuote Quote(Order order, DateOnly today)
    {
        var context = new DiscountContext(order.Total, order.TotalItems, order.CustomerId, today);
        var discount = discountPolicy.Calculate(context);

        // دفاع در عمق: هیچ سیاستی نمی‌تواند تخفیفِ بیشتر از مبلغ اقلام بدهد
        if (discount > order.Total)
            discount = order.Total;

        return new PricingQuote(order.Total, discount, order.Total - discount, discountPolicy.Name);
    }

    public PricingQuote ApplyPricing(Order order, DateOnly today, DateTimeOffset now)
    {
        var quote = Quote(order, today);
        order.ApplyDiscount(quote.Discount, now);   // تغییر فقط از مسیر رفتار Aggregate
        return quote;
    }
}"""

STAGES.append({
 "n": "02", "num": "۰۲", "slug": "rich-domain-model", "folder": "02-rich-domain-model",
 "title": "مدل غنی دامنه", "focus": "قواعد نام‌دار · Specification · Domain Service",
 "accent": "#0ea5e9", "accent2": "#22d3ee",
 "tagline": "در مرحله‌ی ۰۱ قواعد به‌صورت if نوشته می‌شدند. اگر فردا مدیر فروشگاه قانون پنجم را اضافه کند چه؟ این مرحله قواعد را از «کد» به «شیء» تبدیل می‌کند: هر قانون یک کلاس نام‌دار، تست‌پذیر و قابل ترکیب؛ و هر سیاست، یک پورت قابل جایگزینی.",
 "stats": [("۴۵", "تست خودکار"), ("۴", "قانون ثبت سفارش"), ("۳", "سیاست تخفیف"), ("۰", "وابستگی بیرونی")],
 "overview": [
  "مرحله‌ی ۰۱ مدل درستی داشت، اما یک بدهی: متد <code class='i'>Place()</code> مجموعه‌ای از <code class='i'>if</code>های پشت‌سرهم بود. این سبک سه هزینه دارد: (۱) افزودن قانون جدید یعنی دست‌زدن به متدی که تست‌های زیادی دارد؛ (۲) تست هر قانون به‌تنهایی سخت است؛ (۳) پیام خطا و کد خطا در چند جای مختلف پخش می‌شود.",
  "این مرحله دو الگوی کلاسیک را اضافه می‌کند: <b>Specification</b> (قاعده را به شیء تبدیل کن) و <b>Policy/Strategy</b> (سیاست متغیر را از Aggregate جدا کن). نتیجه: <code class='i'>OrderPlacementRules.All</code> فهرستی از قوانین نام‌دار است و متد <code class='i'>Place</code> فقط یک حلقه دارد.",
  "همچنین یک «سرویس دامنه» اضافه می‌شود: <code class='i'>OrderPricingService</code>. این تفکیک، ظریف و مهم است — سرویس دامنه بی‌حالت و بی‌I/O است، ولی هندلر اپلیکیشن تراکنش و دیتابیس را می‌شناسد."
 ],
 "built": [
  "<b><code class='i'>BusinessRule&lt;T&gt;</code></b> روی شانه‌ی <code class='i'>Specification&lt;T&gt;</code>؛ هر قانون = Expression + کد + پیام فارسی.",
  "<b><code class='i'>OrderRules.cs</code></b> با چهار قانون ثبت سفارش (پیش‌نویس، حداقل یک قلم، آدرس، حداقل مبلغ).",
  "<b><code class='i'>Specification</code></b> با ترکیب <code class='i'>And/Or/Not</code> و اتصال صحیح Expression Tree (بازدیدکننده‌ی پارامتر).",
  "<b>سیاست تخفیف</b> به‌شکل پورت <code class='i'>IDiscountPolicy</code> + <code class='i'>NoDiscountPolicy</code> (Null Object) + <code class='i'>PercentageDiscountPolicy</code>.",
  "<b>سرویس دامنه‌ی قیمت‌گذاری</b> با <code class='i'>PricingQuote</code> و «دفاع در عمق» برای سقف تخفیف.",
  "<b>حداقل مبلغ‌ها به‌تفکیک ارز</b> در <code class='i'>MinimumOrderAmounts</code> — داده، نه ifهای پراکنده.",
  "<b>۴۵ تست</b> شامل تست هر قانون به‌تنهایی، تست ترکیب Specification و تست سیاست‌ها."
 ],
 "keywords": [
  ("قانون نام‌دار", "BusinessRule&lt;T&gt;", "قاعده‌ای که نام ماشین‌خوان و پیام فارسی دارد و به‌تنهایی پرتاب‌شدنی است.", "افزودن قانون جدید = افزودن یک کلاس؛ متد <code class='i'>Place</code> دست نمی‌خورد (اصل Open/Closed).", "evans"),
  ("الگوی مشخصه", "Specification&lt;T&gt;", "تبدیل یک شرط به شیئی که می‌توان آن را ترکیب، نام‌گذاری، تست و به Expression تبدیل کرد.", "همان قاعده هم در حافظه کار می‌کند هم در کوئری EF — بدون تکرار منطق.", "ardalis_spec"),
  ("ترکیب قواعد", "And / Or / Not", "ترکیب دو Specification با یک Expression Tree معتبر.", "نکته‌ی فنی: بدون یکسان‌سازی پارامترها، Expression ترکیبی نامعتبر است — دام رایج.", "ardalis_spec"),
  ("سیاست", "IDiscountPolicy", "الگوی Strategy: قرارداد محاسبه‌ی تخفیف در دامنه، پیاده‌سازی‌های متغیر.", "تغییر سیاست (درصدی، پله‌ای، مناسبتی) نباید Aggregate را تغییر دهد.", "vernon"),
  ("شیء تهی", "NoDiscountPolicy", "پیاده‌سازی «بدون تخفیف» به‌جای <code class='i'>null</code>.", "حذف شاخه‌های <code class='i'>if (policy == null)</code> و حذف NREهای آینده.", "fowler_bc"),
  ("زمینه‌ی تخفیف", "DiscountContext", "شیء ارزشی کوچک با ورودی‌های لازم برای محاسبه‌ی تخفیف.", "سیاست نمی‌تواند Aggregate را تغییر دهد؛ اصل کمترین دسترسی.", "vernon"),
  ("سرویس دامنه", "OrderPricingService", "عملیاتی که مفهومی از دامنه است اما مال یک موجودیت نیست؛ بی‌حالت و بدون I/O.", "اگر به دیتابیس یا شبکه نیاز دارد، سرویس دامنه نیست؛ سرویس اپلیکیشن است.", "vernon"),
  ("سقف‌ها به‌عنوان داده", "MinimumOrderAmounts", "حداقل مبلغ مجاز به تفکیک ارز، در یک نقطه.", "قاعده‌ی کسب‌وکار در چند فایل پخش نمی‌شود و تغییرش یک‌جاست.", "khononov"),
  ("قیمت‌گذاری نقل‌قولی", "PricingQuote", "نتیجه‌ی محاسبه: جمع، تخفیف، قابل پرداخت و نام سیاست.", "قابل تست و لاگ است؛ «چرا این مبلغ؟» پاسخ دارد.", "evans")
 ],
 "applied_rules": [
  ("R-03", "<code class='i'>Place()</code> فقط <code class='i'>OrderPlacementRules.All</code> را می‌چرخاند؛ منطق در قوانین است", None),
  ("R-08", "<code class='i'>Ensure(...)</code> در <code class='i'>BusinessRule</code> تنها مسیر پرتاب خطای قاعده است", None),
  ("R-13", "<code class='i'>OrderDiscountAppliedDomainEvent</code> اضافه شد؛ هر تغییر مهم، رویداد دارد", None),
  ("R-20", "<code class='i'>OrderPricingService</code> بی‌حالت و بدون I/O است و به پورت سیاست وابسته است", None),
  ("R-22", "نقض هر قانون با <code class='i'>RuleName</code> مشخص برمی‌گردد؛ خطاها داده‌اند، نه استثنای ناشناخته", None),
  ("R-24", "هر قانون به‌تنهایی تست شده است (<code class='i'>DiscountPolicyTests</code>, <code class='i'>SpecificationTests</code>) بدون دیتابیس", None)
 ],
 "topics": [
  ("rule", "📐", "از if زنجیره‌ای به قانون نام‌دار", "BusinessRule&lt;T&gt; = Specification + هویت متنی",
   "<p>تفاوت را در دو نسخه ببینید: نسخه‌ی مرحله ۰۱ سه <code class='i'>if</code> داشت و پیام‌ها داخل متد بودند. نسخه‌ی این مرحله یک حلقه دارد و هر قاعده، خودش را می‌شناسد.</p>"
   + code_block(S2_RULE, "src/AftabShop.Domain/Ordering/Rules/OrderRules.cs")
   + code_block("""public void Place(DateTimeOffset now)
{
    foreach (var rule in OrderPlacementRules.All)
        rule.Ensure(this);          // ← افزودن قانون پنجم، این متد را تغییر نمی‌دهد

    Status = OrderStatus.Placed;
    PlacedAt = now;
    Raise(new OrderPlacedDomainEvent(Id, CustomerId, PayableTotal, items, now));
}""", "src/AftabShop.Domain/Ordering/Order.cs")
   + callout("good", "سود عملی این تغییر",
     "<p>«مدیر فروشگاه گفت سفارش‌های بالای ۵۰ میلیون باید تأیید مدیر داشته باشند» → یک کلاس <code class='i'>HighValueOrderNeedsApproval</code> اضافه می‌شود و یک قانون در فهرست؛ صفر تغییر در متد <code class='i'>Place</code> و صفر تغییر در تست‌های موجود.</p>")
  ),
  ("spec", "🧩", "Specification: قاعده‌ای که در SQL هم کار می‌کند", "چرا Expression و نه Func",
   "<p>اگر قاعده را با <code class='i'>Func&lt;T,bool&gt;</code> بنویسیم، فقط در حافظه اجرا می‌شود. با <code class='i'>Expression&lt;Func&lt;T,bool&gt;&gt;</code> هم می‌توان آن را کامپایل کرد (تست/دامنه) و هم به EF داد تا به SQL ترجمه شود.</p>"
   + code_block(S2_SPEC, "src/AftabShop.Domain/BuildingBlocks/Specification.cs")
   + callout("bad", "دام واقعی: ترکیب ساده‌لوحانه",
     "<p><code class='i'>Expression.Lambda(Expression.AndAlso(left.Body, right.Body), left.Parameters[0])</code> <b>خطا</b> می‌دهد وقتی پارامترهای دو طرف یکی نباشند. راه حل: <code class='i'>ParameterReplaceVisitor</code>. این جزئیات، همان چیزی است که بین «کتاب» و «کد کارکننده» فاصله می‌اندازد.</p>")
  ),
  ("policy", "🎯", "سیاست تخفیف: پورت، نه if", "چرا Aggregate را به سیاست نمی‌دهیم",
   "<p>وسوسه‌ی اول این است: <code class='i'>IDiscountPolicy.Calculate(Order order)</code>. مشکل: سیاست می‌تواند <code class='i'>order.Cancel()</code> صدا بزند. پس یک شیء ارزشی کوچک می‌دهیم که فقط داده‌ی لازم برای محاسبه را دارد.</p>"
   + code_block(S2_POLICY, "src/AftabShop.Domain/Ordering/Policies/*.cs")
   + table(["سیاست", "منطق", "کجا استفاده می‌شود"], [
      ["<code>NoDiscountPolicy</code>", "همیشه صفر (Null Object)", "تست‌ها، محیط بدون تخفیف"],
      ["<code>PercentageDiscountPolicy</code>", "درصد با سقف اختیاری", "پیش‌فرض محیط اجرا (مرحله ۰۵ از تنظیمات)"],
      ["سیاست پله‌ای/مناسبتی (تمرین)", "پیاده‌سازی جدید <code>IDiscountPolicy</code>", "بدون تغییر در دامنه"]
     ])
   + callout("note", "چرا مبلغ تخفیف ذخیره می‌شود، نه درصد؟",
     "<p>درصد یک ورودی محاسبه است؛ مبلغ، نتیجه‌ی نهایی. اگر درصد را ذخیره کنیم، تغییر آینده‌ی سیاست باعث می‌شود سفارش‌های ثبت‌شده‌ی گذشته به‌طور ضمنی بازمحاسبه شوند — یعنی تاریخچه‌ی مالی شما عوض شود.</p>")
  ),
  ("svc", "🔧", "سرویس دامنه در برابر سرویس اپلیکیشن", "مرزی که اغلب اشتباه گرفته می‌شود",
   "<p>سرویس دامنه: بی‌حالت، فقط اشیاء دامنه، بدون I/O، قابل تست بدون زیرساخت. سرویس اپلیکیشن (مرحله ۰۳): تراکنش، پورت‌ها، هماهنگی چند Aggregate.</p>"
   + code_block(S2_SVC, "src/AftabShop.Domain/Ordering/Services/OrderPricingService.cs")
   + table(["سؤال", "سرویس دامنه", "سرویس اپلیکیشن"], [
      ["دیتابیس می‌بیند؟", "نه", "بله (از طریق پورت)"],
      ["وضعیت دارد؟", "نه", "معمولاً نه، ولی تراکنش را مدیریت می‌کند"],
      ["قاعده‌ی کسب‌وکار دارد؟", "بله", "نه — فقط هماهنگی"],
      ["در کدام پروژه؟", "Domain", "Application"]
     ])
  ),
  ("tests", "🧪", "قانون‌ها را جداگانه بیازما", "چرا تست ترکیبی کافی نیست",
   "<p>اگر هر چهار قانون فقط با تست <code class='i'>Place()</code> سنجیده شوند، وقتی یک تست شکست می‌خورد نمی‌دانید کدام قانون مشکل دارد. تست قانون به‌تنهایی، پیام شکست را دقیق می‌کند.</p>"
   + code_block("""[Theory]
[InlineData(0, false, "order.empty")]
[InlineData(1, false, "order.address_required")]
[InlineData(1, true, null)]
public void قوانین_ثبت_سفارش_تک_تک_آزموده_می‌شوند(int lineCount, bool hasAddress, string? expectedCode)
{
    var order = OrderTestData.DraftOrder(lineCount, hasAddress);

    if (expectedCode is null)
    {
        order.Place(OrderTestData.Now);
        Assert.Equal(OrderStatus.Placed, order.Status);
        return;
    }

    var exception = Assert.Throws<BusinessRuleViolationException>(() => order.Place(OrderTestData.Now));
    Assert.Equal(expectedCode, exception.Code);
}

[Fact]
public void ترکیب_مشخصه_ها_درخت_عبارت_معتبر_می_سازد()
{
    var rule = new OrderMustHaveAtLeastOneLine().And(new OrderMustHaveShippingAddress());

    Assert.False(rule.IsSatisfiedBy(OrderTestData.DraftOrder(lineCount: 1, hasAddress: false)));
}""", "tests/AftabShop.Domain.Tests/DiscountPolicyTests.cs · SpecificationTests.cs")
  )
 ],
 "files": """stages/02-rich-domain-model/
├─ src/AftabShop.Domain/
│  ├─ BuildingBlocks/
│  │  ├─ Specification.cs        ← ← جدید: And/Or/Not + ExpressionCombiner
│  │  └─ BusinessRule.cs         ← ← جدید
│  └─ Ordering/
│     ├─ Policies/               ← ← جدید: IDiscountPolicy, DiscountPolicies, MinimumOrderAmounts
│     ├─ Rules/OrderRules.cs     ← ← جدید: ۴ قانون ثبت سفارش
│     ├─ Services/               ← ← جدید: OrderPricingService, IOrderNumberGenerator
│     ├─ Events/                 ← OrderDiscountAppliedDomainEvent اضافه شد
│     └─ Order.cs                ← Place() حالا حلقه‌ی قوانین است
└─ tests/AftabShop.Domain.Tests/
   ├─ DiscountPolicyTests.cs     ← ← جدید
   └─ SpecificationTests.cs      ← ← جدید""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۴۵ تست سبز.",
  "افزودن یک قانون جدید نیازی به تغییر <code class='i'>Order.Place</code> ندارد (اصل Open/Closed).",
  "هیچ سیاستی به <code class='i'>Order</code> دسترسی ندارد؛ فقط <code class='i'>DiscountContext</code>.",
  "همه‌ی قواعد، هم <code class='i'>RuleName</code> ماشین‌خوان دارند و هم پیام فارسی.",
  "<code class='i'>OrderPricingService</code> هیچ وابستگی زیرساختی ندارد و در پروژه‌ی Domain است.",
  "تخفیف بزرگ‌تر از جمع اقلام، حتی با سیاست اشتباه، توسط Aggregate رد می‌شود (<code class='i'>order.discount_exceeds_total</code>)."
 ],
 "pitfalls": [
  "<b>قانون در لایه‌ی اپلیکیشن</b>: نوشتن <code class='i'>if (order.Lines.Count == 0)</code> در Handler — دوباره‌کاری و امکان دور زدن.",
  "<b>سیاست با دسترسی کامل</b>: دادن <code class='i'>Order</code> به <code class='i'>IDiscountPolicy</code>.",
  "<b>Specification با Func</b>: غیرقابل ترجمه به SQL در مرحله ۰۴.",
  "<b>ترکیب Expression بدون یکسان‌سازی پارامتر</b>: خطای زمان اجرا فقط وقتی هر دو طرف استفاده شوند.",
  "<b>سرویس دامنه‌ی وابسته به DbContext</b>: سریع شکسته می‌شود، چون سرویس دامنه نباید SaveChanges داشته باشد."
 ],
 "refs": ["evans", "vernon", "ardalis_spec", "fowler_cqrs", "khononov", "khorikov", "ms_ef"]
})

# ================================================================ STAGE 03
S3_RESULT = """public class Result
{
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("نتیجه‌ی موفق نمی‌تواند خطا داشته باشد.");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("نتیجه‌ی ناموفق باید خطا داشته باشد.");

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);
}

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation); // 400
    public static Error NotFound(string code, string message)   => new(code, message, ErrorType.NotFound);   // 404
    public static Error Conflict(string code, string message)   => new(code, message, ErrorType.Conflict);   // 409
}"""
S3_MAPPER = """/// <summary>تنها نقطه‌ی ترجمه‌ی «خطای دامنه» به «خطای اپلیکیشن».</summary>
public static class DomainErrorMapper
{
    public static Error ToError(this DomainException exception) => exception switch
    {
        InvariantViolationException   => Error.Validation(exception.Code, exception.Message),  // 400
        BusinessRuleViolationException => Error.Conflict(exception.Code, exception.Message),   // 409
        _ => Error.Failure(exception.Code, exception.Message),                                 // 500
    };

    public static async Task<Result<TValue>> TryAsync<TValue>(Func<Task<Result<TValue>>> action)
    {
        try
        {
            return await action().ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            return Result.Failure<TValue>(exception.ToError());
        }
    }
}"""
S3_HANDLER = """namespace AftabShop.Application.Ordering.Orders.CreateOrder;

/// <summary>هر Command فقط داده‌ی لازم را می‌آورد — نه DbContext، نه HttpContext.</summary>
public sealed record CreateOrderCommand(Guid CustomerId, string CurrencyCode);

/// <summary>خروجی: تنها چیزی که فراخواننده لازم دارد.</summary>
public sealed record CreateOrderResult(Guid OrderId, string Number);

public sealed class CreateOrderHandler(
    IOrderRepository repository,
    IOrderNumberGenerator numberGenerator,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    public Task<Result<CreateOrderResult>> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var now = clock.GetUtcNow();
            var currency = Currency.FromCode(command.CurrencyCode);
            var number = await numberGenerator.NextAsync(DateOnly.FromDateTime(now.UtcDateTime), cancellationToken);

            // قاعده‌ی کسب‌وکار این‌جا نیست؛ فقط هماهنگی و ساخت شیء دامنه
            var order = Order.Create(CustomerId.From(command.CustomerId), currency, number, now);

            await repository.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new CreateOrderResult(order.Id.Value, order.Number.Value));
        });
}"""
S3_PORTS = """// قرارداد در دامنه — پیاده‌سازی در زیرساخت (وارونگی وابستگی)
public interface IOrderRepository
{
    Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNumberAsync(OrderNumber number, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> ListByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken = default);
}

// پورت تراکنش در لایه‌ی اپلیکیشن — دامنه تراکنش نمی‌شناسد
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// پورت دسترسی به داده‌ی BC دیگر (ACL در مرحله ۰۸ واقعی می‌شود)
public interface IProductPriceProvider
{
    Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default);
}"""
S3_FAKE = """/// <summary>جانشین درون‌حافظه‌ای؛ چون قرارداد ۴ متد است، ۲۰ خط کافی است.</summary>
internal sealed class FakeOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = [];

    public Task<Order?> FindAsync(OrderId id, CancellationToken cancellationToken = default)
        => Task.FromResult(_orders.GetValueOrDefault(id.Value));

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        _orders[order.Id.Value] = order;
        return Task.CompletedTask;
    }

    // ...
}

[Fact]
public async Task سفارش_پیش_نویس_پس_از_افزودن_کالا_قابل_ثبت_است()
{
    var create = await CreateOrderHandler().HandleAsync(new CreateOrderCommand(CustomerId, "IRR"));
    var orderId = create.Value.OrderId;

    await AddLineHandler().HandleAsync(new AddOrderLineCommand(orderId, ProductId, 2));
    var placed = await PlaceHandler().HandleAsync(new PlaceOrderCommand(orderId, "تهران", "تهران",
        "خیابان ولیعصر", "1234567890", "سارا", "09120000000"));

    Assert.True(placed.IsSuccess, placed.Error.Message);
    Assert.Equal(1, _unitOfWork.SaveCount - 1);   // Save در هر مرحله، شمارش‌شده و قابل بررسی
}"""

STAGES.append({
 "n": "03", "num": "۰۳", "slug": "application-layer", "folder": "03-application-layer",
 "title": "لایه‌ی اپلیکیشن", "focus": "موارد استفاده · Result · پورت‌ها",
 "accent": "#10b981", "accent2": "#34d399",
 "tagline": "مدل غنی بدون «مورد استفاده» (Use Case) کار نمی‌کند: کسی باید سفارش را بارگذاری کند، رفتار دامنه را صدا بزند و Commit کند. این مرحله آن هماهنگ‌کننده را می‌سازد — با Result به‌جای استثنا، با پورت به‌جای دیتابیس، و یک پوشه برای هر مورد استفاده.",
 "stats": [("۵۸", "تست خودکار"), ("۹", "مورد استفاده"), ("۳", "پورت (قرارداد)"), ("۰", "اشاره به EF/HTTP")],
 "overview": [
  "تا این‌جا مدل کامل بود ولی «بی‌مصرف»: هیچ‌کس آن را صدا نمی‌زد. لایه‌ی اپلیکیشن یک لایه‌ی نازک است که سه کار می‌کند: (۱) ورودی را به اشیاء ارزشی تبدیل می‌کند، (۲) رفتار دامنه را صدا می‌زند، (۳) تغییر را ذخیره می‌کند. اگر در این لایه یک <code class='i'>if</code> کسب‌وکاری دیدید، جای اشتباهی است.",
  "دو تصمیم مهم این مرحله: اول، <b>خطاهای قابل انتظار با <code class='i'>Result</code></b> برمی‌گردند نه استثنا؛ «سفارش یافت نشد» یک اتفاق عادی است، نه استثنایی. دوم، <b>دسترسی به دنیای بیرون از طریق پورت</b>؛ لایه‌ی اپلیکیشن نمی‌داند دیتابیس SQLite است یا SQL Server.",
  "ساختار پوشه‌ها هم تصمیم معماری است: «یک پوشه برای هر مورد استفاده» باعث می‌شود Command، Result، Handler و تست‌ها کنار هم باشند و افزودن قابلیت جدید، یک پوشه‌ی جدید باشد؛ نه وصله‌زدن به فایل‌های غول."
 ],
 "built": [
  "<b><code class='i'>Result</code> / <code class='i'>Result&lt;T&gt;</code> / <code class='i'>Error</code></b> با <code class='i'>ErrorType</code> که بعداً به کد HTTP ترجمه می‌شود.",
  "<b><code class='i'>DomainErrorMapper</code></b>: استثنای دامنه را می‌گیرد و به <code class='i'>Result</code> ناموفق تبدیل می‌کند — تنها نقطه‌ی ترجمه.",
  "<b>پورت‌ها</b>: <code class='i'>IOrderRepository</code> (در دامنه)، <code class='i'>IUnitOfWork</code> و <code class='i'>IProductPriceProvider</code> (در اپلیکیشن).",
  "<b>۹ مورد استفاده</b>: ساخت، افزودن قلم، تغییر مقدار، حذف قلم، ثبت، تأیید، ارسال، تحویل، لغو (+ یک Query).",
  "<b><code class='i'>OrderErrors</code></b>: کدهای خطا در یک جا، چون کد خطا بخشی از قرارداد با کلاینت است.",
  "<b>Fakeها به‌جای Mock</b>: جانشین‌های دست‌نویس و خوانا؛ بدون هیچ فریم‌ورک Mocking.",
  "<b>۵۸ تست</b> که کل مسیر «ساخت → افزودن → ثبت» را بدون دیتابیس می‌آزمایند."
 ],
 "keywords": [
  ("مورد استفاده", "Use Case / Handler", "یک عملیات کامل کسب‌وکار: ورودی، هماهنگی، خروجی.", "واحد کار روزمره‌ی برنامه‌نویس است؛ نه «لایه‌ی سرویس» مبهم.", "evans"),
  ("فرمان", "Command", "ورودی تغییردهنده، با نام امری: <code class='i'>CreateOrder</code>.", "نام امری، قصد را مستند می‌کند و از «داده‌ی نمایشی» جدا می‌شود.", "fowler_cqrs"),
  ("نتیجه", "Result / Result&lt;T&gt;", "نوع بازگشتی موفق/ناموفق با <code class='i'>Error</code> بدون استثنا.", "کنترل جریان با استثنا گران و ناخواناست؛ شکست‌های عادی بخشی از API هستند.", "khorikov"),
  ("نوع خطا", "ErrorType", "پنج دسته: Validation، NotFound، Conflict، Forbidden، Failure.", "ترجمه به ۴۰۰/۴۰۴/۴۰۹/۴۰۳/۵۰۰ در یک نقطه‌ی واحد انجام می‌شود.", "ms_problem"),
  ("ترجمه‌ی خطا", "DomainErrorMapper", "پل استثنای دامنه به <code class='i'>Error</code>.", "اگر در هر Handler تکرار شود، یک جا فراموش می‌شود و یک استثنا تا لبه‌ی HTTP می‌رود.", "khorikov"),
  ("پورت", "Port / Interface", "قرارداد نیاز لایه‌ی اپلیکیشن به دنیای بیرون (دیتابیس، زمان، سرویس دیگر).", "وابستگی به سمت داخل است: زیرساخت به اپلیکیشن وابسته است، نه برعکس.", "evans"),
  ("مخزن", "IOrderRepository", "مجموعه‌ی رفتاری در سطح Aggregate، بدون <code class='i'>IQueryable</code>.", "برگرداندن <code class='i'>IQueryable</code> مدل دامنه را به مدل دیتابیس گره می‌زند.", "vernon"),
  ("واحد کار", "IUnitOfWork", "مرز تراکنش و نقطه‌ی Commit در لایه‌ی اپلیکیشن.", "دامنه تراکنش نمی‌شناسد؛ این‌جا است که Outbox (مرحله ۰۷) معنادار می‌شود.", "ms_ef"),
  ("جانشین", "Fake", "پیاده‌سازی ساده‌ی دستی یک پورت برای تست.", "خواناتر از Mock است، رفتار را مستند می‌کند و به فریم‌ورک وابسته نیست.", "xunit"),
  ("ساعت تزریق‌شده", "TimeProvider", "انتزاع زمان در .NET 8+ برای تست قطعی.", "بدون آن، تست‌های وابسته به تاریخ (تخفیف مناسبتی) در روزهای مختلف می‌شکنند.", "ms_timeprovider"),
  ("پوشه برای هر مورد استفاده", "Orders/PlaceOrder/", "Command، Result، Handler و تست در یک پوشه.", "پیدا کردن کد و افزودن قابلیت، یک عملیات مکانیکی می‌شود.", "bogard_vsa"),
  ("لایه‌ی مبدل", "Anti-Corruption Layer", "ترجمه‌ی مدل BC دیگر به نیاز این BC.", "بدون آن، مدل کاتالوگ بی‌سر‌و‌صدا وارد دامنه‌ی سفارش می‌شود.", "fowler_bc")
 ],
 "applied_rules": [
  ("R-02", "<code class='i'>AftabShop.Application</code> فقط به <code class='i'>Domain</code> و <code class='i'>Logging.Abstractions</code> وابسته است", None),
  ("R-11", "<code class='i'>IOrderRepository</code> فقط برای Aggregate Root است؛ برای <code class='i'>OrderLine</code> مخزنی وجود ندارد", None),
  ("R-12", "هیچ متدی <code class='i'>IQueryable</code> یا <code class='i'>Expression</code> برنمی‌گرداند؛ فقط متدهای معنادار", None),
  ("R-17", "Handlerها هیچ قاعده‌ی کسب‌وکاری ندارند؛ فقط تبدیل ورودی، صدا زدن دامنه و Commit", None),
  ("R-22", "«یافت نشد» و «قاعده نقض شد» با <code class='i'>Result</code> برمی‌گردند، نه استثنا", None),
  ("R-23", "<code class='i'>TimeProvider clock</code> تزریق می‌شود؛ هیچ <code class='i'>DateTime.Now</code> در اپلیکیشن نیست", None)
 ],
 "topics": [
  ("result", "📦", "Result: خطای قابل انتظار را از استثنا جدا کن", "چرا «سفارش یافت نشد» استثنا نیست",
   "<p>در .NET، استثنا برای «اتفاق غیرمنتظره» است. «سفارش یافت نشد» و «سبد خالی است» رفتار عادی سیستم‌اند و بخشی از قرارداد؛ اگر با استثنا مدیریت شوند، هر مسیر خوش‌بینانه پر از try/catch می‌شود.</p>"
   + code_block(S3_RESULT, "src/AftabShop.Application/Common/Result.cs · Error.cs")
   + table(["ErrorType", "معنی", "کد HTTP (مرحله ۰۵)", "منشأ معمول"], [
      ["<code>Validation</code>", "ورودی نامعتبر / نقض ناوردا", "۴۰۰", "<code>InvariantViolationException</code> یا اعتبارسنجی Command"],
      ["<code>NotFound</code>", "منبع وجود ندارد", "۴۰۴", "Repository تهی برگرداند"],
      ["<code>Conflict</code>", "تعارض با وضعیت یا سیاست", "۴۰۹", "<code>BusinessRuleViolationException</code>"],
      ["<code>Forbidden</code>", "مجوز ندارد", "۴۰۳", "سیاست دسترسی (تمرین)"],
      ["<code>Failure</code>", "خطای غیرمنتظره", "۵۰۰", "هر چیز دیگر"]
     ])
   + callout("warn", "قاعده‌ی سخت",
     "<p>معنای <code class='i'>Result</code> «بلعیدن خطا» نیست. خطای غیرمنتظره (NullReference، قطع اتصال دیتابیس) باید استثنا بماند و در لبه‌ی سیستم به ۵۰۰ تبدیل شود. اگر همه‌چیز را Result کنید، باگ‌ها پنهان می‌شوند.</p>")
  ),
  ("mapper", "🔀", "DomainErrorMapper: یک در، یک خروجی", "چرا ترجمه را در هر Handler تکرار نمی‌کنیم",
   "<p>هر Handler بدنه‌ی خود را داخل <code class='i'>DomainErrorMapper.TryAsync</code> می‌گذارد. نتیجه: خطای دامنه هرگز به‌صورت استثنای خام از لایه بیرون نمی‌زند.</p>"
   + code_block(S3_MAPPER, "src/AftabShop.Application/Common/DomainErrorMapper.cs")
   + callout("good", "چرا این الگو در تست‌ها هم کمک می‌کند",
     "<p>تست‌ها فقط <code class='i'>result.IsSuccess</code> و <code class='i'>result.Error.Code</code> را بررسی می‌کنند؛ نه نوع استثنا. نتیجه: تست‌ها به پیاده‌سازی گره نمی‌خورند و بازآرایی داخلی، تست‌ها را نمی‌شکند.</p>")
  ),
  ("structure", "🗂", "یک پوشه برای هر مورد استفاده", "ساختار Orders/PlaceOrder/",
   "<p>سه سبک رایج: پوشه‌بندی بر اساس نوع فنی (Commands/, Queries/, Handlers/)، بر اساس Aggregate، یا بر اساس مورد استفاده. این دوره سبک سوم را انتخاب می‌کند چون هر تغییر کسب‌وکار یک پوشه را لمس می‌کند.</p>"
   + code_block("""src/AftabShop.Application/Ordering/Orders/
├─ CreateOrder/          CreateOrderCommand.cs  + CreateOrderHandler.cs
├─ AddOrderLine/         …
├─ ChangeOrderLineQuantity/
├─ RemoveOrderLine/
├─ PlaceOrder/
├─ CancelOrder/
├─ Lifecycle/            OrderLifecycleCommands.cs (تأیید، ارسال، تحویل)
├─ Queries/GetOrderQuery.cs
├─ OrderDto.cs
└─ OrderErrors.cs        ← کدهای خطای مشترک این BC""", "ساختار پوشه‌ها")
   + code_block(S3_HANDLER, "src/AftabShop.Application/Ordering/Orders/CreateOrder/*.cs")
   + callout("note", "چرا تأیید/ارسال/تحویل، سه Command جدا هستند؟",
     "<p>یک <code class='i'>ChangeOrderStatusCommand(orderId, status)</code> «دامنه را به setter وضعیت تنزل می‌دهد»: هر کسی می‌تواند هر گذار را انجام دهد و قواعد گذار از بین می‌رود. سه Command جدا، هر کدام یک گذار مجاز با قاعده‌ی خودش است.</p>")
  ),
  ("ports", "🔌", "پورت‌ها و جهت وابستگی", "چرا قرارداد Repository در دامنه است",
   "<p>اصل وارونگی وابستگی: ماژول‌های سطح بالا و پایین هر دو به انتزاع وابسته‌اند. <code class='i'>IOrderRepository</code> در دامنه است چون دامنه است که می‌گوید «چه چیزی نیاز دارم»، نه دیتابیس که می‌گوید «چه چیزی می‌توانم بدهم».</p>"
   + code_block(S3_PORTS, "src/AftabShop.Domain/Ordering/IOrderRepository.cs · src/AftabShop.Application/Abstractions/*.cs")
   + table(["پورت", "پروژه", "جانشین در تست", "پیاده‌سازی واقعی (مرحله ۰۴+)"], [
      ["<code>IOrderRepository</code>", "Domain", "<code>FakeOrderRepository</code>", "<code>EfOrderRepository</code>"],
      ["<code>IUnitOfWork</code>", "Application", "<code>FakeUnitOfWork</code>", "<code>EfUnitOfWork</code>"],
      ["<code>IProductPriceProvider</code>", "Application", "<code>FakeProductPriceProvider</code>", "<code>CatalogProductPriceProvider</code> (مرحله ۰۸)"],
      ["<code>IOrderNumberGenerator</code>", "Domain", "<code>FakeOrderNumberGenerator</code>", "<code>EfOrderNumberGenerator</code> (مرحله ۰۴)"]
     ])
  ),
  ("tests", "🧪", "Fake بهتر از Mock", "تست‌هایی که رفتار را مستند می‌کنند",
   "<p>Mock برای «بررسی فراخوانی» است؛ Fake برای «جانشین‌سازی رفتار». در لایه‌ی اپلیکیشن تقریباً همیشه Fake کافی و خواناتر است.</p>"
   + code_block(S3_FAKE, "tests/AftabShop.Application.Tests/Fakes/Fakes.cs · OrderUseCaseTests.cs")
   + callout("bad", "نشانه‌ی هشدار در طراحی پورت",
     "<p>اگر جانشین‌سازی یک پورت به ۲۰۰ خط کد نیاز دارد، قرارداد شما بیش از حد بزرگ است. قرارداد Repository با ۴ متد، ۲۰ خط Fake می‌خواهد؛ قرارداد با ۲۰ متد یعنی مدل به دیتابیس گره خورده است.</p>")
  )
 ],
 "files": """stages/03-application-layer/
├─ src/AftabShop.Application/
│  ├─ Common/                 ← ← جدید: Result, Error, ErrorType, DomainErrorMapper
│  ├─ Abstractions/           ← ← جدید: IUnitOfWork, IProductPriceProvider
│  └─ Ordering/Orders/        ← ← جدید: ۹ مورد استفاده + OrderErrors + OrderDto
├─ src/AftabShop.Domain/
│  └─ Ordering/IOrderRepository.cs   ← ← جدید (قرارداد در دامنه)
└─ tests/AftabShop.Application.Tests/
   ├─ Fakes/Fakes.cs          ← ← جدید: ۵ جانشین دست‌نویس
   └─ OrderUseCaseTests.cs""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۵۸ تست سبز (۴۵ دامنه + ۱۳ اپلیکیشن).",
  "پروژه‌ی Application هیچ ارجاعی به <code class='i'>Microsoft.EntityFrameworkCore</code> یا <code class='i'>AspNetCore</code> ندارد.",
  "هیچ Handler مستقیماً <code class='i'>new Order(...)</code> نمی‌کند؛ فقط از <code class='i'>Order.Create</code> استفاده می‌کند.",
  "هر خطای دامنه‌ای که در تست تولید می‌شود، به <code class='i'>Result.IsFailure</code> تبدیل می‌شود (بدون استثنای فرار).",
  "نام Commandها امری و نام Queryها پرسشی است.",
  "هیچ <code class='i'>SaveChanges</code> یا تراکنش خامی در Handler نیست؛ همه از <code class='i'>IUnitOfWork</code> می‌گذرند."
 ],
 "pitfalls": [
  "<b>منطق کسب‌وکار در Handler</b>: <code class='i'>if (order.Status != Draft)</code> در Handler — دو منبع حقیقت.",
  "<b>استثنا برای کنترل جریان</b>: پرتاب <code class='i'>OrderNotFoundException</code> برای «یافت نشد».",
  "<b>پورت چاق</b>: <code class='i'>IOrderRepository</code> با ۱۵ متد Query مختلف.",
  "<b>بازگشت موجودیت از Handler</b>: باعث می‌شود لایه‌ی وب مدل دامنه را سریالیز کند و مدل، قرارداد عمومی شود.",
  "<b>وابستگی زمانی پنهان</b>: استفاده از <code class='i'>DateTime.UtcNow</code> مستقیم در Handler."
 ],
 "refs": ["evans", "vernon", "khorikov", "fowler_cqrs", "ms_timeprovider", "ms_ef", "bogard_vsa", "xunit"]
})

# ================================================================ STAGE 04
S4_CONV = """public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);

        // ---- مقادیر تک‌ستونی: مبدل مقدار ----
        builder.Property(order => order.Id)
            .HasConversion(id => id.Value, value => OrderId.From(value))
            .ValueGeneratedNever();

        builder.Property(order => order.Number)
            .HasConversion(number => number.Value, value => OrderNumber.Create(value))
            .HasMaxLength(32).IsRequired();

        builder.HasIndex(order => order.Number).IsUnique();

        // SQLite از ORDER BY روی DateTimeOffset پشتیبانی نمی‌کند → ذخیره به‌صورت Ticks
        builder.Property(order => order.CreatedAt)
            .HasConversion(value => value.UtcTicks, ticks => new DateTimeOffset(ticks, TimeSpan.Zero))
            .IsRequired();

        // محاسبه‌شده‌ها هرگز ستون نمی‌شوند
        builder.Ignore(order => order.Total);
        builder.Ignore(order => order.PayableTotal);
        builder.Ignore(order => order.DomainEvents);
    }
}"""
S4_OWNED = """// ---- اشیاء ارزشی چندفیلدی: Owned Type با نگاشت به همان جدول (Table Splitting) ----
builder.OwnsOne(order => order.Discount, money =>
{
    money.Property(m => m.Amount).HasColumnName("DiscountAmount").IsRequired();
    money.Property(m => m.Currency)
        .HasColumnName("DiscountCurrency")
        .HasConversion(currency => currency.Code, code => Currency.FromCode(code))
        .HasMaxLength(3).IsRequired();
});

builder.OwnsOne(order => order.ShippingAddress, address =>
{
    address.Property(a => a.Province).HasColumnName("ShipProvince").HasMaxLength(100);
    address.Property(a => a.City).HasColumnName("ShipCity").HasMaxLength(100);
    address.Property(a => a.PostalCode).HasColumnName("ShipPostalCode").HasMaxLength(10);
});

// ---- اقلام: EF باید از فیلد پشتیبان کار کند، نه از ناوبری فقط‌خواندنی ----
builder.Navigation(order => order.Lines)
    .UsePropertyAccessMode(PropertyAccessMode.Field)
    .HasField("_lines");"""
S4_UOW = """public sealed class EfUnitOfWork(AftabShopDbContext dbContext, IDomainEventPublisher publisher, ILogger<EfUnitOfWork> logger) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // ۱) رویدادها را «پیش از» ذخیره جمع می‌کنیم (بعد از ذخیره، دامنه پاک می‌شود)
        var aggregates = dbContext.ChangeTracker.Entries<IHasDomainEvents>()
            .Select(entry => entry.Entity)
            .Where(aggregate => aggregate.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();

        // ۲) یک SaveChanges = یک تراکنش ضمنی
        var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        if (domainEvents.Count == 0)
            return affectedRows;

        try
        {
            await publisher.PublishAsync(domainEvents, cancellationToken);
        }
        catch (Exception exception)
        {
            // TODO(مرحله ۰۷): با Outbox، رویداد در همان تراکنش ذخیره می‌شود
            logger.LogError(exception, "انتشار {Count} رویداد دامنه ناموفق بود؛ رویدادها از دست رفتند.", domainEvents.Count);
        }

        return affectedRows;
    }
}"""
S4_SEQ = """/// <summary>تولید شماره‌ی سفارش با UPSERT اتمیک — بدون Read-Modify-Write و بدون شماره‌ی تکراری.</summary>
public sealed class EfOrderNumberGenerator(AftabShopDbContext dbContext) : IOrderNumberGenerator
{
    private const string UpsertCommand = \"\"\"
        INSERT INTO OrderNumberSequences (Date, LastNumber) VALUES ($date, 1)
        ON CONFLICT(Date) DO UPDATE SET LastNumber = LastNumber + 1
        RETURNING LastNumber;
        \"\"\";

    public async Task<OrderNumber> NextAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        var connection = dbContext.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
            await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = UpsertCommand;
        command.Transaction = (SqliteTransaction?)dbContext.Database.CurrentTransaction?.GetDbTransaction();
        command.Parameters.Add(new SqliteParameter("$date", today.ToString("yyyy-MM-dd")));

        var sequence = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture);
        return OrderNumber.Generate(today, sequence);
    }
}"""

STAGES.append({
 "n": "04", "num": "۰۴", "slug": "persistence-efcore", "folder": "04-persistence-efcore",
 "title": "ماندگاری با EF Core 10", "focus": "نگاشت · Owned Type · مهاجرت · SQLite",
 "accent": "#f59e0b", "accent2": "#f97316",
 "tagline": "اولین باری که مدل دامنه با واقعیت دیتابیس روبرو می‌شود. این‌جا یاد می‌گیریم چطور بدون آلوده‌کردن دامنه، شیء ارزشی را به ستون تبدیل کنیم، اقلام Aggregate را از فیلد پشتیبان بارگذاری کنیم، و شماره‌ی سفارش را بدون شماره‌ی تکراری بسازیم.",
 "stats": [("۶۵", "تست خودکار"), ("۳", "مهاجرت"), ("۲", "Owned Type"), ("۱", "خطای شکسته‌ی مستند")],
 "overview": [
  "تا این‌جا دامنه «تمیز» بود چون هیچ‌چیز بیرونی نداشت. اما مدل باید ذخیره شود و این‌جا است که فشار واقعی شروع می‌شود: EF Core نه setter عمومی می‌خواهد، نه سازنده‌ی پارامتردار اجباری، نه ناوبری فقط‌خواندنی را می‌فهمد.",
  "استراتژی این مرحله: <b>هرگز دامنه را برای راحتی ORM تغییر نده، مگر با دلیل آگاهانه و مستند</b>. تنها تغییر واقعی در دامنه این بود که <code class='i'>Money</code>، <code class='i'>ProductRef</code> و <code class='i'>Address</code> از <code class='i'>record struct</code> به <code class='i'>class</code> تبدیل شدند — چون EF Core نمی‌تواند <code class='i'>record struct</code> را به‌شکل Owned Type نگاشت کند. این یک «تکامل مدل با بازخورد زیرساخت» است، نه عقب‌نشینی: تغییرناپذیری و ناورداها دست‌نخورده ماندند.",
  "همچنین این مرحله صادقانه یک نقص را مستند می‌کند: در <code class='i'>EfUnitOfWork</code>، اگر انتشار رویداد پس از Commit شکست بخورد، رویداد از دست می‌رود. راه‌حل (Outbox) در مرحله ۰۷ می‌آید؛ اما باگی که در کد با <code class='i'>TODO</code> علامت‌گذاری شده، بهتر از باگی است که کسی نمی‌داند وجود دارد."
 ],
 "built": [
  "<b>پروژه‌ی <code class='i'>AftabShop.Infrastructure</code></b> با <code class='i'>AftabShopDbContext</code>، پیکربندی‌های جدا برای هر Aggregate و مهاجرت‌ها.",
  "<b>مبدل‌های مقدار</b> برای شناسه‌های نوع‌دار، <code class='i'>Sku</code>، <code class='i'>OrderNumber</code>، <code class='i'>Currency</code>، enum و <code class='i'>DateTimeOffset</code>.",
  "<b>Owned Type</b> برای <code class='i'>Money</code>، <code class='i'>Address</code> و <code class='i'>ProductRef</code> با نگاشت به همان جدول (بدون جدول اضافه).",
  "<b>فیلد پشتیبان <code class='i'>_lines</code></b> با <code class='i'>PropertyAccessMode.Field</code> تا ناوبری فقط‌خواندنی حفظ شود.",
  "<b>مهاجرت <code class='i'>InitialCreate</code></b> و اجرای خودکار آن در شروع برنامه.",
  "<b><code class='i'>EfOrderRepository</code></b>، <code class='i'>EfUnitOfWork</code> و <code class='i'>EfOrderNumberGenerator</code> با UPSERT اتمیک.",
  "<b>۶۵ تست</b>: ۷ تست نگاشت/ماندگاری روی SQLite واقعی + تست‌های قبلی."
 ],
 "keywords": [
  ("مبدل مقدار", "HasConversion", "تبدیل نوع دامنه به نوع ستون و برعکس.", "با این ابزار، شناسه‌های نوع‌دار و اشیاء ارزشی تک‌فیلدی بدون تغییر دامنه نگاشت می‌شوند.", "ms_conv"),
  ("نوع تحت مالکیت", "OwnsOne", "نگاشت شیء ارزشی چندفیلدی به ستون‌های همان جدول.", "بدون جدول اضافه و بدون کلید مصنوعی؛ مالکیت در مدل حفظ می‌شود.", "ms_owned"),
  ("تقسیم جدول", "Table Splitting", "چند نوع منطقی، یک جدول فیزیکی.", "کارایی و سادگی کوئری؛ به‌جای joinهای بی‌پایان.", "ms_owned"),
  ("فیلد پشتیبان", "_lines / HasField", "EF از فیلد خصوصی پر می‌کند، نه از setter.", "ناوبری فقط‌خواندنی می‌ماند و کپسوله‌سازی Aggregate حفظ می‌شود.", "ms_ef"),
  ("مهاجرت", "Migration", "تغییر نسخه‌دار اسکیمای دیتابیس که از مدل تولید می‌شود.", "تاریخ تغییرات اسکیما قابل بازبینی و قابل اجرا در محیط‌های مختلف است.", "ms_ef"),
  ("ردیاب تغییر", "ChangeTracker", "دفترچه‌ی EF از موجودیت‌های بارگذاری/تغییر‌یافته.", "محل جمع‌آوری رویدادهای دامنه پیش از SaveChanges.", "ms_ef"),
  ("اتمیک بودن", "UPSERT / ON CONFLICT", "یک دستور که «درج یا افزایش» را بدون مسابقه انجام می‌دهد.", "شماره‌ی سفارش تکراری، در هم‌زمانی، فقط با یک دستور اتمیک حل می‌شود.", "ms_ef_sqlite_types"),
  ("تزریق وابستگی", "DbContext Scoped", "چرخه‌ی عمر DbContext به اندازه‌ی یک درخواست.", "Singleton کردن DbContext یعنی داده‌ی یک کاربر به کاربر دیگر نشت می‌کند.", "ms_di"),
  ("طراحی زمان ساخت", "IDesignTimeDbContextFactory", "کارخانه‌ای که ابزار <code class='i'>dotnet ef</code> برای تولید مهاجرت استفاده می‌کند.", "بدون آن، مهاجرت‌سازی در پروژه‌های بدون Program قابل اجرا نیاز به کلاس جدا دارد.", "ms_ef")
 ],
 "applied_rules": [
  ("R-02", "دامنه هیچ ارجاعی به EF ندارد؛ تنها تغییر، تبدیل سه نوع به <code class='i'>class</code> با دلیل مستند است", None),
  ("R-04", "هر SaveChanges یک Aggregate را در یک تراکنش ذخیره می‌کند؛ اقلام در همان تراکنش‌اند", None),
  ("R-08", "EF با سازنده‌ی خصوصی خالی و ستترهای خصوصی کار می‌کند؛ هیچ setter عمومی اضافه نشد", None),
  ("R-09", "تغییرناپذیری <code class='i'>Money</code>/<code class='i'>Address</code> حفظ شد؛ فقط شکل (struct → class) تغییر کرد", None),
  ("R-11", "تنها <code class='i'>EfOrderRepository</code> وجود دارد؛ مخزنی برای <code class='i'>OrderLine</code> ساخته نشد", None),
  ("R-12", "<code class='i'>FindAsync</code> و <code class='i'>ListByCustomerAsync</code> دامنه برمی‌گردانند، نه <code class='i'>IQueryable</code>", None),
  ("R-15", "نقص «انتشار پس از Commit» آگاهانه مستند و با <code class='i'>TODO</code> علامت‌گذاری شد (حل در ۰۷)", None)
 ],
 "topics": [
  ("mapping", "🔁", "شیء ارزشی را چطور ستون کنیم؟", "مبدل در برابر نوع تحت مالکیت",
   "<p>قاعده‌ی ساده: <b>یک‌فیلدی → مبدل مقدار</b>، <b>چندفیلدی → Owned Type</b>. هیچ‌کدام نیاز به setter عمومی یا سازنده‌ی عمومی ندارند، به شرطی که EF بتواند از سازنده‌ی خصوصی استفاده کند.</p>"
   + code_block(S4_CONV, "src/AftabShop.Infrastructure/Persistence/Configurations/OrderConfiguration.cs")
   + table(["نوع دامنه", "شکل", "روش نگاشت", "نتیجه در دیتابیس"], [
      ["<code>OrderId</code>, <code>CustomerId</code>", "تک‌فیلدی", "HasConversion", "ستون <code>uniqueidentifier</code> / TEXT"],
      ["<code>Sku</code>, <code>OrderNumber</code>", "تک‌فیلدی", "HasConversion + MaxLength", "ستون متنی با ایندکس یکتا"],
      ["<code>Currency</code>", "تک‌فیلدی", "HasConversion (Code)", "ستون ۳ حرفی"],
      ["<code>Money</code>", "چندفیلدی", "OwnsOne", "<code>DiscountAmount</code> + <code>DiscountCurrency</code>"],
      ["<code>Address</code>", "چندفیلدی", "OwnsOne", "۶ ستون <code>Ship*</code>"],
      ["<code>List&lt;OrderLine&gt;</code>", "مجموعه", "HasMany + Field Access", "جدول <code>OrderLines</code> با FK"]
     ])
   + callout("bad", "دام: `Ignore` را فراموش کن",
     "<p>بدون <code class='i'>builder.Ignore(order =&gt; order.Total)</code>، EF تلاش می‌کند <code class='i'>Total</code> را ستون کند و شکست می‌خورد (پراپرتی بدون setter و از نوع Owned). هر پراپرتی محاسبه‌شده باید صریحاً نادیده گرفته شود.</p>")
  ),
  ("owned", "🧊", "Owned Type در عمل", "چرا Money از struct به class تبدیل شد",
   "<p>این یکی از صادقانه‌ترین لحظه‌های دوره است: مدل دامنه به‌خاطر ORM تغییر کرد. اما «چگونه» تغییر کرد مهم است — تغییرناپذیری، سازنده‌ی خصوصی و ناورداها همه حفظ شدند؛ فقط <code class='i'>record struct</code> به <code class='i'>class</code> تبدیل شد.</p>"
   + code_block(S4_OWNED, "src/AftabShop.Infrastructure/Persistence/Configurations/OrderConfiguration.cs")
   + table(["معیار", "record struct (مرحله ۰۱–۰۳)", "class + Owned (مرحله ۰۴+)"], [
      ["نگاشت EF به‌صورت Owned", "پشتیبانی نمی‌شود", "پشتیبانی می‌شود"],
      ["تغییرناپذیری", "بله (readonly)", "بله (private set + private ctor)"],
      ["برابری مقداری", "خودکار", "دستی از طریق <code>ValueObject</code>"],
      ["هزینه‌ی حافظه", "کمتر (stack)", "بیشتر (heap)"]
     ])
  ),
  ("uow", "🧾", "واحد کار و مرز تراکنش", "و نقصی که آگاهانه می‌پذیریم",
   "<p><code class='i'>EfUnitOfWork</code> نسخه‌ی این مرحله دو کار می‌کند: ذخیره و انتشار رویدادهای دامنه. اما ترتیب «ذخیره → انتشار» یک شکاف دارد: اگر پروسه بین آن دو از کار بیفتد، داده ذخیره شده و رویداد گم شده است.</p>"
   + code_block(S4_UOW, "src/AftabShop.Infrastructure/Persistence/EfUnitOfWork.cs (نسخه‌ی مرحله ۰۴)")
   + callout("warn", "این باگ را مستند کن، پنهان نکن",
     "<p>کد بالا <code class='i'>catch</code> دارد و فقط لاگ می‌کند. این «بهبود» نیست، «افشا» است: سیستم می‌داند که ممکن است رویداد گم شود. راه‌حل واقعی، الگوی Outbox و تراکنش واحد است — مرحله ۰۷. الگوی حرفه‌ای: بدهی فنی را در کد و مستندات علامت بزن، نه اینکه آن را فراموش کنی.</p>")
  ),
  ("seq", "🔢", "شماره‌ی سفارش بدون مسابقه", "چرا Read-Modify-Write شکست می‌خورد",
   "<p>دو درخواست هم‌زمان، هر دو شمارنده را ۵ می‌خوانند، هر دو ۶ می‌نویسند → دو سفارش با یک شماره. راه‌حل: یک دستور اتمیک UPSERT که هم‌زمان «درج یا افزایش» می‌کند و مقدار نهایی را برمی‌گرداند.</p>"
   + code_block(S4_SEQ, "src/AftabShop.Infrastructure/Persistence/EfOrderNumberGenerator.cs")
   + table(["روش", "هم‌زمانی امن؟", "توضیح"], [
      ["<code>MAX(Number) + 1</code> در C#", "نه", "مسابقه‌ی کلاسیک؛ شماره‌ی تکراری"],
      ["Sequence دیتابیس (SQL Server)", "بله", "معادل استاندارد، اما مخصوص موتور"],
      ["<code>INSERT … ON CONFLICT … RETURNING</code>", "بله", "همان چیزی که این‌جا استفاده می‌شود"],
      ["GUID به‌جای شماره‌ی انسانی", "بله", "اما شماره‌ی قابل‌گفتن با مشتری را از دست می‌دهیم"]
     ])
   + callout("note", "چرا هم GUID داریم هم شماره؟",
     "<p><code class='i'>OrderId</code> برای سیستم است (کلید، ارجاع، یکتایی)؛ <code class='i'>OrderNumber</code> برای انسان است (تلفن، فاکتور، پیگیری). این دو را قاطی نکنید.</p>")
  ),
  ("tests", "🧪", "تست ماندگاری با SQLite واقعی", "بدون mock کردن DbContext",
   "<p>Mock کردن <code class='i'>DbContext</code> تقریباً همیشه تلاش غلطی است: آن‌چه باید تست شود، نگاشت و رفتار واقعی است. راه‌حل: یک <code class='i'>SqliteTestContext</code> با اتصال درون‌حافظه و اجرای مهاجرت‌ها.</p>"
   + code_block("""await using var context = SqliteTestContext.Create();   // اتصال باز + Migrate

var order = OrderTestData.DraftOrder();
order.AddLine(..., Quantity.Create(2), now);

context.Orders.Add(order);
await context.SaveChangesAsync();
context.ChangeTracker.Clear();

var loaded = await context.Orders.Include(o => o.Lines).SingleAsync(o => o.Id == order.Id);

Assert.Equal(order.Total.Amount, loaded.Total.Amount);          // Owned Type درست بازسازی شد
Assert.Single(loaded.Lines);                                    // فیلد پشتیبان درست پر شد
Assert.Equal(OrderStatus.Draft, loaded.Status);                  // enum به رشته و برگشت""",
      "tests/AftabShop.Infrastructure.Tests/PersistenceMappingTests.cs")
   + callout("warn", "نکته‌ی محیطی واقعی",
     "<p>SQLite وقتی فایل دیتابیس داخل پوشه‌ی پروژه ساخته شود، در برخی محیط‌ها <code class='i'>disk I/O error</code> می‌دهد. در این دوره دیتابیس‌ها همیشه در مسیر موقت (<code class='i'>/tmp</code>) ساخته می‌شوند. جزئیات کوچک، ساعت‌ها وقت می‌گیرند.</p>")
  )
 ],
 "files": """stages/04-persistence-efcore/
├─ src/AftabShop.Infrastructure/
│  ├─ Persistence/
│  │  ├─ AftabShopDbContext.cs
│  │  ├─ AftabShopDbContextFactory.cs     ← برای dotnet ef
│  │  ├─ Configurations/OrderConfiguration.cs
│  │  ├─ EfUnitOfWork.cs
│  │  ├─ EfOrderNumberGenerator.cs        ← UPSERT اتمیک
│  │  ├─ Repositories/EfOrderRepository.cs
│  │  ├─ Models/OrderNumberSequence.cs
│  │  └─ Migrations/20261226062140_InitialCreate.cs
│  ├─ Events/InProcessDomainEventPublisher.cs
│  └─ DependencyInjection/DependencyInjection.cs
├─ src/AftabShop.Domain/                  ← Money/ProductRef/Address → class
└─ tests/AftabShop.Infrastructure.Tests/
   ├─ Infrastructure/SqliteTestContext.cs
   └─ PersistenceMappingTests.cs""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۶۵ تست سبز.",
  "<code class='i'>dotnet ef migrations has-pending-model-changes</code> می‌گوید «No changes» (مدل و مهاجرت هم‌خوان).",
  "تست نگاشت: ساخت → ذخیره → پاک‌کردن ChangeTracker → بارگذاری مجدد → مقادیر برابر.",
  "دو سفارش هم‌زمان در یک روز، دو شماره‌ی متفاوت می‌گیرند.",
  "هیچ پراپرتی محاسبه‌شده‌ای در دیتابیس ستون ندارد.",
  "هیچ setter عمومی به‌خاطر EF اضافه نشده است (چک با grep)."
 ],
 "pitfalls": [
  "<b>public setter برای راحتی EF</b>: کپسوله‌سازی می‌رود و ناورداها می‌شکنند.",
  "<b>Ignore نکردن پراپرتی‌های محاسبه‌شده</b>: خطای مدل‌سازی یا ستون‌های بی‌معنی.",
  "<b>Include نکردن اقلام</b>: <code class='i'>Lines</code> خالی بارگذاری می‌شود و Aggregate ناقص ساخته می‌شود.",
  "<b>Read-Modify-Write برای شمارنده</b>: شماره‌ی تکراری زیر بار هم‌زمانی.",
  "<b>DbContext Singleton</b>: نشت داده بین درخواست‌ها و خطاهای عجیب هم‌زمانی.",
  "<b>ذخیره‌ی DateTimeOffset بدون تبدیل در SQLite</b>: <code class='i'>ORDER BY</code> روی تاریخ، نتیجه‌ی غلط می‌دهد."
 ],
 "refs": ["ms_ef", "ms_owned", "ms_conv", "ms_di", "ms_ef_sqlite_types", "vernon", "evans"]
})

# ================================================================ STAGE 05
S5_PROBLEM = """/// <summary>تنها جایی که ErrorType به کد وضعیت HTTP تبدیل می‌شود.</summary>
public static class ResultHttpExtensions
{
    public static IResult ToHttpResult<TValue>(this Result<TValue> result, Func<TValue, IResult> onSuccess)
        => result.IsSuccess ? onSuccess(result.Value) : ToProblem(result.Error);

    public static IResult ToHttpResult(this Result result, int successStatusCode = StatusCodes.Status204NoContent)
        => result.IsSuccess ? Results.StatusCode(successStatusCode) : ToProblem(result.Error);

    public static IResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound   => StatusCodes.Status404NotFound,
            ErrorType.Conflict   => StatusCodes.Status409Conflict,
            ErrorType.Forbidden  => StatusCodes.Status403Forbidden,
            _                    => StatusCodes.Status500InternalServerError,
        };

        return TypedResults.Problem(
            title: TitleFor(error.Type),
            detail: error.Message,
            statusCode: statusCode,
            extensions: new Dictionary<string, object?> { ["code"] = error.Code });
    }
}"""
S5_ENDPOINT = """public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}

/// <summary>هر پایانه بدنه را می‌گیرد، Command می‌سازد، نتیجه را به HTTP نگاشت می‌کند. بس.</summary>
public sealed class OrderEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var orders = app.MapGroup("/api/orders").WithTags("سفارش‌ها");

        orders.MapPost("/", async (
                CreateOrderRequest request,
                CreateOrderHandler handler,
                CancellationToken cancellationToken) =>
            {
                var result = await handler.HandleAsync(
                    new CreateOrderCommand(request.CustomerId, request.CurrencyCode), cancellationToken);

                return result.ToHttpResult(value => TypedResults.Created(
                    $"/api/orders/{value.OrderId}",
                    new { orderId = value.OrderId, number = value.Number }));
            })
            .WithName("CreateOrder")
            .WithSummary("ساخت سفارش پیش‌نویس جدید");
    }
}

// ثبت خودکار در Program.cs — بدون پکیج اضافه
foreach (var endpointType in typeof(Program).Assembly.GetTypes()
             .Where(type => typeof(IEndpoint).IsAssignableFrom(type) && type is { IsAbstract: false }))
{
    ((IEndpoint)Activator.CreateInstance(endpointType)!).MapEndpoint(app);
}"""
S5_DI = """var builder = WebApplication.CreateBuilder(args);

// ۱) زیرساخت: پورت‌ها به پیاده‌سازی‌های EF Core وصل می‌شوند
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("AftabShop") ?? "Data Source=aftabshop.db");

// ۲) ثبت خودکار هندلرها با اسکن اسمبلی — همیشه «با واسط پایه»، نه با نوع کلاس
foreach (var type in typeof(ISender).Assembly.GetTypes().Where(IsConcrete))
{
    foreach (var serviceType in type.GetInterfaces().Where(IsApplicationService))
        builder.Services.AddScoped(serviceType, type);
}

// ۳) سیاست تخفیف از تنظیمات: تغییر سیاست بدون کامپایل مجدد
var discountPercent = builder.Configuration.GetValue("Pricing:DiscountPercent", 10);
builder.Services.AddSingleton<IDiscountPolicy>(_ => new PercentageDiscountPolicy(discountPercent));

// ۴) ProblemDetails + نگاشت خطای دامنه + OpenAPI توکار .NET 10
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();   // /openapi/v1.json

public partial class Program;   // برای WebApplicationFactory در مرحله ۰۹"""
S5_HANDLER_EXC = """/// <summary>تور نجات آخر: خطای دامنه‌ای که به Result تبدیل نشده، این‌جا ProblemDetails می‌شود.</summary>
public sealed class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DomainException domainException)
            return false;   // بگذار بقیه‌ی زنجیره رسیدگی کند

        logger.LogWarning("خطای دامنه در {Path}: {Code} — {Message}",
            httpContext.Request.Path, domainException.Code, domainException.Message);

        await ResultHttpExtensions.ToProblem(domainException.ToError()).ExecuteAsync(httpContext);
        return true;
    }
}"""

STAGES.append({
 "n": "05", "num": "۰۵", "slug": "web-api", "folder": "05-web-api",
 "title": "وب‌ای‌پی‌آی با Minimal API", "focus": "ProblemDetails · IEndpoint · OpenAPI",
 "accent": "#ec4899", "accent2": "#f43f5e",
 "tagline": "لایه‌ی ورودی باید نازک و قابل تعویض باشد. این مرحله نشان می‌دهد چطور در .NET 10 با Minimal API، یک خطای دامنه به ۴۰۹ با کد ماشین‌خوان تبدیل می‌شود — بدون اینکه حتی یک خط قاعده‌ی کسب‌وکار وارد پروژه‌ی API شود.",
 "stats": [("۶۵", "تست خودکار"), ("۱۷", "پایانه‌ی HTTP"), ("۱", "نقطه‌ی ترجمه به HTTP"), ("۰", "قاعده‌ی کسب‌وکار در API")],
 "overview": [
  "تا این‌جا همه‌چیز در حافظه بود. این مرحله یک تصمیم مهم می‌گیرد: <b>ورودی برنامه با Minimal API</b>، نه Controller. دلیل عملی است: هر پایانه یک تابع است که یک Command می‌سازد و یک نتیجه را به HTTP نگاشت می‌کند؛ همین. بدون ActionFilter، بدون ModelState، بدون پایه‌ی کلاس.",
  "مهم‌ترین دستاورد این مرحله یک فایل کوچک است: <code class='i'>ResultHttpExtensions.cs</code>. کل برنامه تنها <b>یک نقطه</b> دارد که در آن <code class='i'>ErrorType</code> به کد وضعیت تبدیل می‌شود. نتیجه: کدهای ۴۰۰/۴۰۴/۴۰۹ در همه‌ی مسیرها یکسان‌اند و شکل پاسخ (ProblemDetails مطابق RFC 9457) یکی است.",
  "همچنین قراردادهای HTTP (<code class='i'>CreateOrderRequest</code>) از Commandها جدا نگه داشته می‌شوند. اگر فردا gRPC یا یک کلاینت داخلی اضافه شود، Commandها دست‌نخورده می‌مانند و فقط لایه‌ی ترجمه عوض می‌شود."
 ],
 "built": [
  "<b>پروژه‌ی <code class='i'>AftabShop.Api</code></b> با <code class='i'>Program.cs</code> حدود ۹۰ خط — شامل سیم‌کشی، نه منطق.",
  "<b><code class='i'>ResultHttpExtensions</code></b>: نگاشت یکتای <code class='i'>ErrorType</code> → کد HTTP + <code class='i'>ProblemDetails</code> با فیلد <code class='i'>code</code>.",
  "<b><code class='i'>DomainExceptionHandler</code></b>: تور نجات برای خطای دامنه‌ای که به <code class='i'>Result</code> تبدیل نشده.",
  "<b><code class='i'>IEndpoint</code> + ثبت خودکار</b>: افزودن قابلیت جدید = افزودن یک کلاس، بدون تغییر <code class='i'>Program.cs</code>.",
  "<b>۱۷ پایانه</b>: سفارش‌ها (چرخه‌ی کامل) + کالاها + سلامت + OpenAPI.",
  "<b>تنظیمات به‌جای ثابت‌ها</b>: <code class='i'>Pricing:DiscountPercent</code> در <code class='i'>appsettings.json</code>.",
  "<b>اجرای واقعی روی <code class='i'>0.0.0.0:5080</code></b> و تست دودی با <code class='i'>curl</code>."
 ],
 "keywords": [
  ("پایانه", "IEndpoint", "قراردادی که هر کلاس پایانه خودش را ثبت می‌کند.", "افزودن قابلیت جدید <code class='i'>Program.cs</code> را تغییر نمی‌دهد (اصل Open/Closed در سطح ثبت).", "ms_minimal"),
  ("گروه مسیر", "MapGroup", "گروه‌بندی مسیرها با تگ و فیلتر مشترک.", "ساختار URL و مستندات، یک‌جا تعریف می‌شود.", "ms_minimal"),
  ("خروجی نوع‌دار", "TypedResults", "پاسخ‌های تایپ‌شده که در تست و OpenAPI بهتر توصیف می‌شوند.", "جای <code class='i'>Results.Ok</code> مبهم؛ قرارداد قابل استنتاج است.", "ms_minimal"),
  ("جزئیات مسئله", "ProblemDetails (RFC 9457)", "شکل استاندارد خطا در HTTP با title/detail/status/extensions.", "کلاینت یک شکل ثابت می‌بیند؛ فیلد <code class='i'>code</code> قابل برنامه‌نویسی است.", "ms_problem"),
  ("قالب مسئله", "AddProblemDetails", "ثبت سرویس تولید پاسخ خطای استاندارد.", "بدون آن، برخی خطاها بدنه‌ی خالی برمی‌گردانند.", "ms_problem"),
  ("رسیدگی‌کننده‌ی استثنا", "IExceptionHandler", "نقطه‌ی مرکزی گرفتن استثناها و تبدیل به پاسخ.", "جلوگیری از ۵۰۰ خالی و StackTrace نشت‌کرده.", "ms_problem"),
  ("قرارداد درخواست", "CreateOrderRequest", "DTO ورودی HTTP، جدا از Command.", "جدایی قرارداد انتقال از قرارداد استفاده؛ تکامل مستقل.", "evans"),
  ("OpenAPI توکار", "AddOpenApi / MapOpenApi", "تولید مستندات API بدون Swashbuckle، در .NET 9+.", "یک وابستگی کمتر و مستندات در مسیر <code class='i'>/openapi/v1.json</code>.", "ms_openapi"),
  ("تنظیمات", "appsettings.json", "پیکربندی رفتار (مثل درصد تخفیف) بدون کامپایل مجدد.", "تغییر سیاست کسب‌وکار عملیاتی می‌شود، نه یک دیپلوی جدید.", "ms_di"),
  ("سلامت سرویس", "/health", "پایانه‌ی بررسی حیات برای Docker و Kubernetes.", "بدون آن، ارکستریتور نمی‌داند سرویس آماده است یا نه.", "ms_minimal")
 ],
 "applied_rules": [
  ("R-01", "نام پایانه‌ها و تگ‌ها فارسی/دامنه‌ای است: «سفارش‌ها»، <code class='i'>CreateOrder</code>", None),
  ("R-02", "پروژه‌ی API هیچ منطقی از دامنه ندارد؛ فقط ترجمه‌ی ورودی/خروجی", None),
  ("R-17", "هیچ قاعده‌ی کسب‌وکاری در پایانه‌ها نیست؛ فقط ساخت Command و نگاشت Result", None),
  ("R-21", "پایانه‌ی خواندن از <code class='i'>GetOrderQuery</code> استفاده می‌کند، نه از بارگذاری Aggregate", None),
  ("R-22", "شکست‌های قابل انتظار به <code class='i'>ProblemDetails</code> با <code class='i'>code</code> تبدیل می‌شوند، نه ۵۰۰", None)
 ],
 "topics": [
  ("problem", "🩺", "یک نقطه برای ترجمه به HTTP", "ErrorType → StatusCode → ProblemDetails",
   "<p>این فایل کوچک، بیشترین ارزش را در کل لایه‌ی وب دارد. هر جای دیگر، هر تصمیمی درباره‌ی کد HTTP، تکرار و در نهایت ناسازگاری است.</p>"
   + code_block(S5_PROBLEM, "src/AftabShop.Api/Http/ResultHttpExtensions.cs")
   + table(["منشأ", "کد خطا (نمونه)", "HTTP", "بدنه"], [
      ["<code>InvariantViolationException</code>", "<code>quantity.max</code>", "۴۰۰", "ProblemDetails + <code>code</code>"],
      ["سفارش یافت نشد", "<code>order.not_found</code>", "۴۰۴", "ProblemDetails + <code>code</code>"],
      ["<code>BusinessRuleViolationException</code>", "<code>order.status.shipped</code>", "۴۰۹", "ProblemDetails + <code>code</code>"],
      ["خطای غیرمنتظره", "—", "۵۰۰", "ProblemDetails بدون جزئیات داخلی"]
     ])
   + callout("good", "چرا فیلد `code` مهم است؟",
     "<p>کلاینت موبایل می‌تواند پیام فارسی را نمایش دهد ولی منطقش را روی <code class='i'>code</code> بگذارد: <code class='i'>order.status.placed</code> یعنی «دکمه‌ی ثبت را ببند». پیام عوض می‌شود، قرارداد نه.</p>")
  ),
  ("endpoint", "🚪", "پایانه‌ها: نازک، اما نه بی‌ساختار", "IEndpoint و ثبت خودکار",
   "<p>یک پایانه باید در حد یک تابع چهارخطی باشد. اگر پایانه‌ای طولانی شد، بدانید که منطق جابه‌جا شده و باید به Command یا دامنه برگردد.</p>"
   + code_block(S5_ENDPOINT, "src/AftabShop.Api/Endpoints/OrderEndpoints.cs")
   + table(["فایل", "مسیر", "مسئولیت"], [
      ["<code>OrderEndpoints.cs</code>", "<code>/api/orders…</code>", "چرخه‌ی کامل سفارش"],
      ["<code>CatalogEndpoints.cs</code>", "<code>/api/products</code>", "فهرست کالاها (مرحله ۰۸ به کاتالوگ منتقل می‌شود)"],
      ["<code>IEndpoint.cs</code>", "—", "قرارداد ثبت خودکار"],
      ["<code>Contracts/OrderContracts.cs</code>", "—", "DTOهای ورودی HTTP"]
     ])
  ),
  ("di", "🧵", "سیم‌کشی برنامه", "Program.cs به‌عنوان نقشه‌ی معماری",
   "<p><code class='i'>Program.cs</code> تنها جایی است که همه‌ی اجزا به هم وصل می‌شوند. اگر این فایل را بخوانید، باید بتوانید کل معماری را بازسازی کنید — همین یکی از معیارهای خوب بودن آن است.</p>"
   + code_block(S5_DI, "src/AftabShop.Api/Program.cs")
   + callout("bad", "دام ثبت هندلرها",
     "<p>در مرحله ۰۶ (CQRS) هندلرها با <b>واسط پایه</b> ثبت می‌شوند. اگر با نوع کلاس ثبت شوند، <code class='i'>Sender</code> آن‌ها را پیدا نمی‌کند و خطای «هیچ هندلری برای X ثبت نشده است» رخ می‌دهد — یکی از رایج‌ترین خطاهای این سبک معماری.</p>")
  ),
  ("exception", "🛟", "تور نجات آخر", "چرا با Result باز هم به IExceptionHandler نیاز داریم",
   "<p>Result برای شکست‌های <b>قابل انتظار</b> است. اما اگر یک باگ باعث شود خطای دامنه از مسیر تبدیل‌نشده بیرون بزند، نباید کاربر ۵۰۰ خالی ببیند.</p>"
   + code_block(S5_HANDLER_EXC, "src/AftabShop.Api/Http/DomainExceptionHandler.cs")
   + callout("note", "معماری دفاعی درست",
     "<p>سه لایه دفاع: (۱) Handler خطای دامنه را به Result تبدیل می‌کند؛ (۲) پایانه Result را به ProblemDetails نگاشت می‌کند؛ (۳) <code class='i'>IExceptionHandler</code> هر چیز فراری را می‌گیرد. نتیجه: هیچ مسیری به StackTrace ختم نمی‌شود.</p>")
  ),
  ("smoke", "🔥", "تست دودی واقعی", "اجرا روی 0.0.0.0 و curl",
   "<p>تست واحد، مدل را می‌آزماید؛ تست دودی، <b>سیم‌کشی</b> را. این‌جا خطاهایی مثل «هندلر ثبت نشده» یا «مسیر اشتباه» لو می‌روند.</p>"
   + code_block("""export ConnectionStrings__AftabShop=/tmp/aftab-smoke.db
dotnet run --project src/AftabShop.Api          # http://localhost:5080

curl -s localhost:5080/health
curl -s -X POST localhost:5080/api/orders -H 'content-type: application/json' \\
     -d '{"customerId":"11111111-1111-1111-1111-111111111111","currencyCode":"IRR"}'
# 201 Created + Location: /api/orders/{id}

curl -s -o- -w '%{http_code}' -X POST localhost:5080/api/orders/{id}/place \\
     -H 'content-type: application/json' -d '{ ... }'
# 409 + {"title":"تعارض با وضعیت فعلی","detail":"سفارش بدون کالا قابل ثبت نیست.","code":"order.empty"}""",
      "terminal")
   + callout("warn", "دو دام محیطی این مرحله",
     "<p>(۱) <code class='i'>launchSettings.json</code> روی <code class='i'>ASPNETCORE_URLS</code> اولویت دارد؛ آدرس را همان‌جا هم تنظیم کنید. (۲) فایل دیتابیس را در پوشه‌ی پروژه نسازید؛ مسیر <code class='i'>/tmp</code> امن‌تر است.</p>")
  )
 ],
 "files": """stages/05-web-api/
├─ src/AftabShop.Api/
│  ├─ Program.cs                  ← سیم‌کشی کامل + ثبت خودکار
│  ├─ Contracts/OrderContracts.cs ← DTOهای ورودی
│  ├─ Endpoints/
│  │  ├─ IEndpoint.cs
│  │  ├─ OrderEndpoints.cs        ← ۱۲ پایانه‌ی سفارش
│  │  └─ CatalogEndpoints.cs
│  ├─ Http/
│  │  ├─ ResultHttpExtensions.cs  ← تنها نقطه‌ی ترجمه به HTTP
│  │  └─ DomainExceptionHandler.cs
│  ├─ appsettings.json            ← Pricing:DiscountPercent
│  └─ Properties/launchSettings.json  ← 0.0.0.0:5080
└─ (بقیه‌ی پروژه‌ها بدون تغییر)""",
 "checks": [
  "<code class='i'>dotnet run</code> بالا می‌آید و <code class='i'>/health</code> پاسخ ۲۰۰ می‌دهد.",
  "<code class='i'>/openapi/v1.json</code> در محیط Development قابل دریافت است.",
  "کد ۴۰۹ برای «سفارش بدون کالا» با <code class='i'>code = order.empty</code> برمی‌گردد.",
  "کد ۴۰۰ برای <code class='i'>quantity</code> نامعتبر برمی‌گردد (ناوردا) و ۴۰۴ برای شناسه‌ی ناموجود.",
  "هیچ پایانه‌ای بیش از ~۱۵ خط نیست و هیچ‌کدام <code class='i'>DbContext</code> تزریق نمی‌کند.",
  "افزودن یک پایانه‌ی جدید فقط یک کلاس جدید در <code class='i'>Endpoints/</code> است."
 ],
 "pitfalls": [
  "<b>Controller-سازی افراطی</b>: لایه‌ی وب تبدیل به محل منطق می‌شود.",
  "<b>سریال‌سازی موجودیت دامنه</b>: مدل دامنه به قرارداد عمومی بدل می‌شود و تغییرش API را می‌شکند.",
  "<b>کد وضعیت پراکنده</b>: <code class='i'>return Results.BadRequest(...)</code> در چند پایانه با شکل‌های مختلف.",
  "<b>نشت استثنا</b>: نمایش StackTrace به کاربر در محیط تولید.",
  "<b>Register کردن هندلر با نوع کلاس</b>: خطای «هندلر ثبت نشده» در زمان اجرا.",
  "<b>وابستگی پایانه به DbContext</b>: پرش کامل لایه‌ی اپلیکیشن."
 ],
 "refs": ["ms_minimal", "ms_problem", "ms_openapi", "ms_di", "evans", "fowler_cqrs", "khorikov"]
})

# ================================================================ STAGE 06
S6_REQ = """public interface IRequest<TResponse>;                                  // نشانگر
public interface ICommand<TResponse> : IRequest<TResponse>;           // تغییر وضعیت
public interface IQuery<TResponse> : IRequest<TResponse>;             // فقط خواندن

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken = default);
}

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;

public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

public interface IPipelineBehavior<in TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next);
}

// استفاده در یک مورد استفاده:
public sealed record PlaceOrderCommand(Guid OrderId, string Province, ...) : ICommand<Result<PlaceOrderResult>>;"""
S6_PIPE = """var requestType = request.GetType();
var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));

var handler = serviceProvider.GetService(handlerType)
    ?? throw new InvalidOperationException($"هیچ هندلری برای «{requestType.Name}» ثبت نشده است.");

var handleMethod = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.HandleAsync))!;

RequestHandlerDelegate<TResponse> pipeline = () =>
    (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken])!;

// Behaviorها از آخر به اول پیچیده می‌شوند ⇒ اولین Behavior، بیرونی‌ترین لایه است
var behaviors = ((IEnumerable?)serviceProvider.GetService(typeof(IEnumerable<>).MakeGenericType(behaviorType)))
    ?.Cast<object>().Reverse().ToList() ?? [];

foreach (var behavior in behaviors)
{
    var next = pipeline;
    pipeline = () => (Task<TResponse>)behaviorMethod.Invoke(behavior, [request, cancellationToken, next])!;
}

return pipeline();"""
S6_BEHAVIOR = """public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var name = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();
        logger.LogInformation("شروع {Request}", name);

        var response = await next().ConfigureAwait(false);

        logger.LogInformation("پایان {Request} در {Elapsed} میلی‌ثانیه", name,
            Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);

        return response;
    }
}

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IRequestValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var errors = validators.SelectMany(validator => validator.Validate(request)).ToList();

        return errors.Count == 0 ? next() : Task.FromResult(ResultFactory.Failure<TResponse>(errors[0]));
    }
}"""
S6_READ = """// مدل خواندن: داده‌ی آماده‌ی نمایش، بدون رفتار و بدون Aggregate
public sealed record OrderSummaryView(Guid Id, string Number, string Status, decimal PayableTotal, int TotalItems, DateTimeOffset CreatedAt);

public sealed record GetOrderQuery(Guid OrderId) : IQuery<Result<OrderDetailsView>>;

public sealed class GetOrderHandler(IOrderReadModel readModel) : IQueryHandler<GetOrderQuery, Result<OrderDetailsView>>
{
    public async Task<Result<OrderDetailsView>> HandleAsync(GetOrderQuery query, CancellationToken cancellationToken = default)
    {
        var view = await readModel.FindAsync(query.OrderId, cancellationToken);

        return view is null
            ? Result.Failure<OrderDetailsView>(OrderErrors.NotFound(query.OrderId))
            : Result.Success(view);
    }
}

// پیاده‌سازی سمت خواندن با EF: بدون Aggregate، بدون ردیابی تغییرات
var row = await dbContext.Orders
    .AsNoTracking()
    .Where(order => order.Id == id)
    .Select(order => new OrderDetailsRow { ... })   // ردیف خام شامل اشیاء ارزشی
    .FirstOrDefaultAsync(cancellationToken);"""

STAGES.append({
 "n": "06", "num": "۰۶", "slug": "cqrs-pipeline", "folder": "06-cqrs-pipeline",
 "title": "CQRS و خط لوله‌ی رفتارها", "focus": "Sender · Behavior · Read Model",
 "accent": "#8b5cf6", "accent2": "#d946ef",
 "tagline": "دو مسیر جدا برای خواندن و نوشتن: مسیر نوشتن Aggregate را بارگذاری می‌کند و قاعده را تضمین می‌کند؛ مسیر خواندن مستقیم از دیتابیس گزارش می‌سازد. و در این میان، یک خط لوله‌ی سبک‌وزن که لاگ و اعتبارسنجی را بدون یک خط تغییر در هندلرها اضافه می‌کند.",
 "stats": [("۷۰", "تست خودکار"), ("۲", "مدل جدا (خواندن/نوشتن)"), ("۲", "Behavior"), ("۰", "پکیج MediatR")],
 "overview": [
  "در مرحله ۰۳، <code class='i'>GetOrderHandler</code> هم برای نمایش استفاده می‌شد و هم Aggregate بارگذاری می‌کرد. این کار برای یک صفحه‌ی «سفارش‌های من» یعنی بارگذاری ده‌ها Aggregate، فعال‌کردن ChangeTracker و محاسبه‌ی مقادیر مشتق — همه برای خواندنِ صرف. CQRS همین را حل می‌کند: <b>مدل نوشتن، قاعده را تضمین می‌کند؛ مدل خواندن، داده را سریع می‌دهد</b>.",
  "نکته‌ی مهم: CQRS در این دوره یعنی «دو مدل»، نه «دو دیتابیس». یک دیتابیس، دو مسیر. جداکردن دیتابیس‌ها یک تصمیم مقیاس‌پذیری است و در این پروژه لازم نیست (و به همین دلیل انجام نشده).",
  "بخش دوم مرحله یک تصمیم جسورانه است: به‌جای MediatR، یک <code class='i'>Sender</code> صدخطی نوشته شده که با Reflection هندلر را پیدا می‌کند و Behaviorها را دور آن می‌پیچد. سود: صفر وابستگی بیرونی. هزینه: کمی Reflection و یک نکته‌ی ریز در ثبت DI (هندلرها باید با واسط پایه ثبت شوند)."
 ],
 "built": [
  "<b><code class='i'>IRequest&lt;T&gt;</code>, <code class='i'>ICommand&lt;T&gt;</code>, <code class='i'>IQuery&lt;T&gt;</code></b> و هندلرهای متناظر — مرز CQRS در خود نوع‌ها دیده می‌شود.",
  "<b><code class='i'>ISender</code> + <code class='i'>Sender</code></b>: Dispatcher بدون وابستگی، با کش‌نشدنی اما ناچیز Reflection.",
  "<b>دو Behavior</b>: <code class='i'>LoggingBehavior</code> (زمان و نام درخواست) و <code class='i'>ValidationBehavior</code> (اعتبارسنجی پیش از هندلر).",
  "<b><code class='i'>IRequestValidator&lt;T&gt;</code></b> با مرز دقیق: «شکل ورودی» نه «قاعده‌ی کسب‌وکار».",
  "<b>مدل‌های خواندن</b>: <code class='i'>OrderDetailsView</code>، <code class='i'>OrderSummaryView</code>، <code class='i'>OrderLineView</code>، <code class='i'>AddressView</code>.",
  "<b><code class='i'>IOrderReadModel</code></b> + <code class='i'>EfOrderReadModel</code> با <code class='i'>AsNoTracking</code> و پروجکشن دو مرحله‌ای.",
  "<b>۷۰ تست</b>: تست Sender و ترتیب Behaviorها، تست ReadModel روی SQLite."
 ],
 "keywords": [
  ("CQRS", "Command / Query Separation", "جداکردن مسیر تغییر داده از مسیر خواندن داده.", "سود اصلی: گزارش‌ها Aggregate را بارگذاری نمی‌کنند و منطق نوشتن ساده می‌ماند.", "fowler_cqrs"),
  ("فرستنده", "ISender", "نقطه‌ی ورود یکپارچه‌ی پایانه‌ها به لایه‌ی اپلیکیشن.", "پایانه نباید بداند کدام کلاس هندلر است؛ فقط می‌گوید «این را اجرا کن».", "bogard_vsa"),
  ("رفتار خط لوله", "IPipelineBehavior", "Middleware برای موارد استفاده: لاگ، اعتبارسنجی، تراکنش، سنجش زمان.", "افزودن رفتار عرضی، صفر تغییر در هندلرها.", "bogard_vsa"),
  ("اعتبارسنج", "IRequestValidator&lt;T&gt;", "بررسی «شکل ورودی»: مقدار منفی، GUID خالی، طول رشته.", "قاعده‌ی کسب‌وکار جای دیگری است؛ این‌جا فقط چیزهایی که هرگز معتبر نیستند.", "khorikov"),
  ("مدل خواندن", "Read Model / View", "شیء داده‌ی نمایش، بدون رفتار.", "سبک، سریال‌پذیر و مخصوص یک صفحه؛ آزاد برای تکامل.", "fowler_cqrs"),
  ("بدون ردیابی", "AsNoTracking", "خاموش‌کردن ChangeTracker در کوئری خواندن.", "تا ۲ برابر سریع‌تر و حافظه‌ی کمتر برای گزارش‌ها.", "ms_ef"),
  ("پروجکشن دو مرحله‌ای", "Row → View", "اول ردیف خام با اشیاء ارزشی، بعد تبدیل در حافظه به View.", "چون EF نمی‌تواند <code class='i'>money.Amount</code> را داخل <code class='i'>Select</code> ترجمه کند؛ راه‌حل امن و صریح.", "ms_conv"),
  ("کارخانه‌ی نتیجه", "ResultFactory", "ساخت <code class='i'>Result&lt;T&gt;</code> ناموفق از یک <code class='i'>Error</code> در کدهای عمومی (Behavior).", "چون Behavior با <code class='i'>TResponse</code> نامعلوم کار می‌کند و نمی‌تواند مستقیم <code class='i'>Result.Failure&lt;T&gt;</code> را صدا بزند.", "khorikov")
 ],
 "applied_rules": [
  ("R-17", "Commandها فقط هماهنگی می‌کنند؛ اعتبارسنجی شکل ورودی در Behavior، قاعده در دامنه", None),
  ("R-21", "مسیر خواندن <code class='i'>IOrderReadModel</code> است و هیچ Aggregate ای بازسازی نمی‌شود", None),
  ("R-12", "ReadModel متدهای معنادار دارد (<code class='i'>FindAsync</code>, <code class='i'>ListRecentAsync</code>) و نه <code class='i'>IQueryable</code>", None),
  ("R-02", "<code class='i'>Sender</code> و Behaviorها فقط از BCL و پروژه‌ی Application استفاده می‌کنند", None),
  ("R-25", "مرز CQRS با تست پوشش داده شد: Behavior قبل از هندلر اجرا می‌شود و Aggregate بارگذاری نمی‌شود", None)
 ],
 "topics": [
  ("contracts", "📜", "قراردادهای CQRS در حد یک نشانگر", "چرا interfaceهای نازک کافی‌اند",
   "<p>وسوسه‌ی اول: یک پایه‌ی سنگین با <code class='i'>Validate()</code>، <code class='i'>Authorize()</code>، <code class='i'>Handle()</code>. نتیجه: هر درخواست مجبور است همه‌ی آن‌ها را پیاده کند. این‌جا قراردادها «نشانگر» (Marker) هستند و رفتار در خط لوله می‌نشیند.</p>"
   + code_block(S6_REQ, "src/AftabShop.Application/Cqrs/IRequest.cs · IRequestHandler.cs · ISender.cs")
   + table(["نوع", "کاربرد", "مثال در پروژه"], [
      ["<code>ICommand&lt;T&gt;</code>", "تغییر وضعیت؛ نام امری", "<code>PlaceOrderCommand</code>, <code>AddOrderLineCommand</code>"],
      ["<code>IQuery&lt;T&gt;</code>", "خواندن؛ نام پرسشی", "<code>GetOrderQuery</code>, <code>ListRecentOrdersQuery</code>"],
      ["<code>IPipelineBehavior</code>", "رفتار عرضی", "<code>LoggingBehavior</code>, <code>ValidationBehavior</code>"],
      ["<code>IRequestValidator</code>", "شکل ورودی", "<code>PlaceOrderCommandValidator</code>"]
     ])
  ),
  ("sender", "🛰", "Sender: چهل خط به‌جای یک پکیج", "Reflection چگونه کار می‌کند و چه دامی دارد",
   "<p>چرا Reflection؟ چون C# نمی‌تواند در زمان کامپایل <code class='i'>MakeGenericType</code> با نوع متغیر انجام دهد. هزینه ناچیز است، اما یک نکته‌ی حیاتی دارد: <b>ترتیب ثبت Behaviorها</b>.</p>"
   + code_block(S6_PIPE, "src/AftabShop.Application/Cqrs/Sender.cs")
   + callout("warn", "ترتیب Behaviorها = ترتیب ثبت در DI",
     "<p><code class='i'>Reverse()</code> باعث می‌شود اولین Behavior ثبت‌شده، بیرونی‌ترین لایه باشد. یعنی با ثبت <code class='i'>Logging</code> و سپس <code class='i'>Validation</code>، ترتیب اجرا این است: لاگ → اعتبارسنجی → هندلر. اگر برعکس شود، درخواست‌های نامعتبر در لاگ ثبت نمی‌شوند و ردیابی سخت می‌شود.</p>")
  ),
  ("behaviors", "🔗", "دو Behavior، دو نقش", "لاگ و اعتبارسنجی بدون لمس هندلرها",
   "<p>این‌جاست که ارزش واقعی خط لوله دیده می‌شود: هیچ‌یک از ۹ هندلر مرحله ۰۳ تغییر نکرد و همه‌شان لاگ و اعتبارسنجی گرفتند.</p>"
   + code_block(S6_BEHAVIOR, "src/AftabShop.Application/Cqrs/LoggingBehavior.cs · ValidationBehavior.cs")
   + callout("bad", "مرز خطرناک: اعتبارسنجی کسب‌وکار در Validator",
     "<p>اگر در Validator بنویسید «مبلغ سفارش باید از حداقل بیشتر باشد»، قاعده‌ی کسب‌وکار از دامنه بیرون رفته است. فردا کسی دامنه را مستقیم صدا می‌زند (مثلاً یک Job) و قاعده دور زده می‌شود. Validator فقط «شکل» را می‌بیند.</p>")
  ),
  ("readmodel", "📊", "سمت خواندن", "بدون Aggregate، بدون ردیابی، با پروجکشن دومرحله‌ای",
   "<p>اینجا یک واقعیت فنی مهم است: EF نمی‌تواند <code class='i'>order.Discount.Amount</code> را داخل <code class='i'>Select</code> ترجمه کند، چون Owned Type با مبدل مقدار ترکیب شده است. راه‌حل: اول ردیف خام را بگیر، بعد در حافظه تبدیل کن.</p>"
   + code_block(S6_READ, "src/AftabShop.Application/Ordering/ReadModels/*.cs · Infrastructure/Persistence/ReadModels/EfOrderReadModel.cs")
   + table(["معیار", "مسیر نوشتن (Aggregate)", "مسیر خواندن (Read Model)"], [
      ["بارگذاری Aggregate", "بله", "نه"],
      ["ردیابی تغییرات", "بله", "خیر (<code>AsNoTracking</code>)"],
      ["قواعد دامنه", "تضمین‌شده", "هیچ (فقط داده)"],
      ["سرعت برای فهرست‌های بزرگ", "کند", "سریع"],
      ["هدف", "تغییر معتبر", "نمایش سریع"]
     ])
   + callout("note", "آیا این «دیتابیس مشترک» مشکل دارد؟",
     "<p>در این مرحله، خواندن و نوشتن روی یک دیتابیس‌اند — و این کاملاً درست است. CQRS یعنی دو <b>مدل</b>، نه دو دیتابیس. اگر روزی مقیاس ایجاب کرد، می‌توان یک Read Store جدا اضافه کرد، بدون تغییر در دامنه.</p>")
  ),
  ("tests", "🧪", "تست‌های خط لوله و مدل خواندن", "چه چیزی را باید قفل کنیم",
   "<p>دو چیز حیاتی در این مرحله باید تست شود: (۱) ترتیب اجرای Behaviorها، (۲) اینکه خواندن، Aggregate را بارگذاری نمی‌کند.</p>"
   + code_block("""[Fact]
public async Task اعتبارسنجی_قبل_از_هندلر_اجرا_می_شود()
{
    var repository = new FakeOrderRepository();
    var sender = TestSender.Build(repository, new PlaceOrderValidator());

    var result = await sender.SendAsync(new PlaceOrderCommand(Guid.Empty, "", ...));

    Assert.True(result.IsFailure);
    Assert.Equal("order.id.required", result.Error.Code);
    Assert.Equal(0, repository.FindCalls);          // ← هندلر هرگز اجرا نشد
}

[Fact]
public async Task مدل_خواندن_بدون_بارگذاری_Aggregate_کار_می_کند()
{
    var readModel = new FakeOrderReadModel();
    readModel.Seed(orderId, OrderSummaryView(...));

    var result = await new GetOrderHandler(readModel).HandleAsync(new GetOrderQuery(orderId));

    Assert.True(result.IsSuccess);
    Assert.Single(readModel.Calls);                 // ← هیچ IOrderRepository در مسیر نیست
}""", "tests/AftabShop.Application.Tests/SenderAndBehaviorTests.cs · ReadModelTests.cs")
  )
 ],
 "files": """stages/06-cqrs-pipeline/
├─ src/AftabShop.Application/
│  ├─ Cqrs/                    ← ← جدید: IRequest, ICommand, IQuery, ISender, Sender,
│  │                              IPipelineBehavior, LoggingBehavior, ValidationBehavior, ResultFactory
│  ├─ Ordering/ReadModels/     ← ← جدید: IOrderReadModel, OrderViews
│  └─ Ordering/Orders/Queries/GetOrderQuery.cs  ← ← بازنویسی: بدون Aggregate
├─ src/AftabShop.Infrastructure/
│  └─ Persistence/ReadModels/EfOrderReadModel.cs ← ← جدید (+ OrderDetailsRow)
├─ src/AftabShop.Api/Program.cs ← ثبت Sender، Behaviorها و اسکن اسمبلی
└─ tests/AftabShop.Application.Tests/
   ├─ SenderAndBehaviorTests.cs  ← ← جدید (۵ تست)
   └─ ReadModelTests.cs          ← ← جدید (۳ تست)""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۷۰ تست سبز.",
  "اعتبارسنجی قبل از هندلر اجرا می‌شود و در صورت خطا، هندلر هرگز صدا زده نمی‌شود.",
  "پایانه‌ها فقط <code class='i'>ISender</code> (یا هندلر مستقیم) را می‌شناسند، نه پیاده‌سازی.",
  "هیچ کوئری خواندنی، <code class='i'>IOrderRepository</code> را تزریق نمی‌کند.",
  "همه‌ی کوئری‌های نمایشی <code class='i'>AsNoTracking</code> دارند.",
  "بدون هیچ پکیج MediatR یا AutoMapper در پروژه."
 ],
 "pitfalls": [
  "<b>Validator چاق</b>: قاعده‌ی کسب‌وکار در لایه‌ی اعتبارسنجی و دور زدن دامنه.",
  "<b>ثبت هندلر با نوع کلاس</b>: <code class='i'>Sender</code> آن را پیدا نمی‌کند.",
  "<b>Behavior با state</b>: Behavior باید بی‌حالت باشد؛ در غیر این صورت بین درخواست‌ها نشت می‌کند.",
  "<b>Read Model با رفتار</b>: اگر View متد دارد، دوباره مدل دامنه ساخته‌ایم.",
  "<b>کوئری‌های Aggregate-محور برای نمایش</b>: کندی و قفل‌های بی‌دلیل روی مسیر نوشتن."
 ],
 "refs": ["fowler_cqrs", "bogard_vsa", "ms_ef", "ms_conv", "khorikov", "vernon", "ms_di"]
})

# ================================================================ STAGE 07
S7_TABLE = """/// <summary>هر رویداد یکپارچه‌سازی، پیش از ارسال، در همان تراکنش این‌جا ثبت می‌شود.</summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; }               // = EventId رویداد
    public string Type { get; set; } = string.Empty;   // نام کامل نوع CLR
    public string Payload { get; set; } = string.Empty; // JSON
    public DateTimeOffset OccurredOn { get; set; }
    public DateTimeOffset? ProcessedOn { get; set; }    // null = در انتظار
    public int Attempts { get; set; }
    public string? Error { get; set; }
}

/// <summary>نوشتن در Outbox: فقط Add به ChangeTracker — هیچ SaveChanges ای این‌جا نیست.</summary>
public sealed class EfOutbox(AftabShopDbContext dbContext) : IOutbox
{
    public async Task EnqueueAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var message = new OutboxMessage
        {
            Id = integrationEvent.EventId,
            Type = integrationEvent.GetType().FullName ?? integrationEvent.GetType().Name,
            Payload = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), SerializerOptions),
            OccurredOn = integrationEvent.OccurredOn,
        };

        await dbContext.OutboxMessages.AddAsync(message, cancellationToken);
        // ← عمداً SaveChanges نمی‌زنیم؛ Unit of Work آن را در همان تراکنش ذخیره می‌کند
    }
}"""
S7_UOW = """public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var aggregates = dbContext.ChangeTracker.Entries<IHasDomainEvents>()
        .Select(entry => entry.Entity)
        .Where(aggregate => aggregate.DomainEvents.Count > 0)
        .ToList();

    var domainEvents = aggregates.SelectMany(aggregate => aggregate.DomainEvents).ToList();

    if (domainEvents.Count == 0)
        return await dbContext.SaveChangesAsync(cancellationToken);

    await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

    try
    {
        var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);   // ۱) تغییرات Aggregateها

        await domainEventPublisher.PublishAsync(domainEvents, cancellationToken); // ۲) هندلرها پیام Outbox را Add می‌کنند

        await dbContext.SaveChangesAsync(cancellationToken);                      // ۳) ذخیره‌ی پیام‌های Outbox

        await transaction.CommitAsync(cancellationToken);                          // ۴) همه یا هیچ

        foreach (var aggregate in aggregates)
            aggregate.ClearDomainEvents();

        return affectedRows;
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "تراکنش واحد کار شکست خورد و برگردانده شد.");
        await transaction.RollbackAsync(cancellationToken);
        throw;
    }
}"""
S7_PROC = """public sealed class OutboxProcessor(IServiceScopeFactory scopeFactory, TimeProvider clock, ILogger<OutboxProcessor> logger)
    : BackgroundService
{
    private const int BatchSize = 20;
    private const int MaxAttempts = 5;
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(5);

    public async Task<int> ProcessPendingAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();      // Handlerها Scopedاند → Scope در هر چرخه
        var dbContext = scope.ServiceProvider.GetRequiredService<AftabShopDbContext>();
        var eventBus = scope.ServiceProvider.GetRequiredService<IIntegrationEventBus>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOn == null && message.Attempts < MaxAttempts)
            .OrderBy(message => message.OccurredOn)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await eventBus.PublishAsync(Deserialize(message), cancellationToken);   // ۱) انتشار
                message.ProcessedOn = clock.GetUtcNow();                                // ۲) علامت‌گذاری
            }
            catch (Exception exception)
            {
                message.Attempts++;
                message.Error = exception.Message.Length > 500 ? exception.Message[..500] : exception.Message;
                logger.LogWarning(exception, "انتشار پیام {Id} شکست خورد (تلاش {Attempts}).", message.Id, message.Attempts);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return messages.Count;
    }
}"""
S7_BUG = """// باگ واقعی این مرحله: هنگام بازخوانی JSON، رویداد با «شناسه‌ی جدید» ساخته می‌شد
// ⇒ کلید idempotency در مصرف‌کننده عوض می‌شد ⇒ پیام تکراری، تکراری تشخیص داده نمی‌شد.

public sealed record OrderPlacedIntegrationEvent : IntegrationEvent
{
    // سازنده‌ی دامنه‌ای: شناسه خودکار
    public OrderPlacedIntegrationEvent(Guid orderId, ..., DateTimeOffset occurredOn)
        : this(Guid.CreateVersion7(), orderId, ..., occurredOn) { }

    // سازنده‌ی کامل برای Deserialization — بدون [JsonConstructor]، System.Text.Json
    // با دو سازنده‌ی عمومی خطا می‌دهد یا سازنده‌ی اشتباه را انتخاب می‌کند
    [JsonConstructor]
    public OrderPlacedIntegrationEvent(Guid eventId, Guid orderId, ..., DateTimeOffset occurredOn)
        : base(eventId, occurredOn) { ... }
}"""

STAGES.append({
 "n": "07", "num": "۰۷", "slug": "outbox-integration-events", "folder": "07-outbox-integration-events",
 "title": "Outbox و رویدادهای یکپارچه‌سازی", "focus": "اتمیک بودن · At-least-once · BackgroundService",
 "accent": "#14b8a6", "accent2": "#06b6d4",
 "tagline": "مرحله‌ی ۰۴ یک نقص داشت: اگر پروسه بین Commit و انتشار از کار می‌افتاد، رویداد گم می‌شد. این مرحله آن نقص را با الگوی Outbox می‌بندد: «تغییر دامنه» و «ثبت رویداد» در یک تراکنش، و انتشار مطمئن با یک سرویس پس‌زمینه.",
 "stats": [("۷۵", "تست خودکار"), ("۵", "گام‌های واحد کار"), ("۵", "تلاش حداکثر"), ("۲", "باگ واقعی کشف‌شده")],
 "overview": [
  "مسئله‌ی کلاسیک «دو نوشتن» (Dual Write): باید هم دیتابیس را تغییر دهیم و هم پیامی به دنیای بیرون بفرستیم. این دو سیستم جدا هستند، پس هر ترتیبی یک شکاف دارد: اگر اول دیتابیس را Commit کنیم و بعد انتشار شکست بخورد، رویداد گم می‌شود؛ اگر اول منتشر کنیم و بعد Commit شکست بخورد، مصرف‌کننده خبری می‌گیرد که هرگز اتفاق نیفتاده.",
  "الگوی Outbox شکاف را حذف می‌کند: پیام <b>در همان دیتابیس و همان تراکنش</b> ذخیره می‌شود. یک سرویس پس‌زمینه پیام‌های پردازش‌نشده را برمی‌دارد، منتشر می‌کند و علامت می‌زند. تضمین نهایی: <b>At-least-once</b> — هرگز گم نمی‌شود، اما ممکن است تکرار شود. تکرار، مسئله‌ی مرحله‌ی ۰۸ است (idempotency در مصرف‌کننده).",
  "این مرحله همچنین دو باگ واقعی و آموزنده دارد که در همین دوره کشف و مستند شدند: بازتولید <code class='i'>EventId</code> هنگام Deserialization، و خطای <code class='i'>Cannot resolve scoped service from root provider</code> وقتی گذرگاه Singleton بود."
 ],
 "built": [
  "<b><code class='i'>IOutbox</code> و <code class='i'>OutboxMessage</code></b> + مهاجرت <code class='i'>AddOutboxMessages</code>.",
  "<b><code class='i'>EfOutbox</code></b> که عمداً <code class='i'>SaveChanges</code> نمی‌زند — اتمیک بودن از همین‌جا می‌آید.",
  "<b><code class='i'>EfUnitOfWork</code> بازنویسی‌شده</b>: تراکنش → Save → انتشار → Save → Commit.",
  "<b><code class='i'>OrderPlacedOutboxHandler</code></b>: پل رویداد دامنه به رویداد یکپارچه‌سازی (ترجمه، نه افشا).",
  "<b><code class='i'>OutboxProcessor</code></b>: <code class='i'>BackgroundService</code> با چرخه‌ی ۵ ثانیه، دسته‌ی ۲۰ و حداکثر ۵ تلاش.",
  "<b><code class='i'>OutboxTypeRegistry</code></b>: نگاشت نام نوع → نوع، با اسکن اسمبلی (نه ثبت دستی).",
  "<b>۷۵ تست</b> شامل ۵ تست Outbox: ذخیره، عدم ذخیره‌ی نابهنگام، پردازش، شکست و تلاش مجدد."
 ],
 "keywords": [
  ("صندوق خروجی", "Outbox", "جدولی که رویدادهای یکپارچه‌سازی در همان تراکنش تغییرات دامنه ذخیره می‌شوند.", "تنها راه شناخته‌شده برای حذف شکاف «دو نوشتن» بدون تراکنش توزیع‌شده.", "richardson_outbox"),
  ("اتمیک بودن", "Atomicity", "یا هر دو تغییر (دامنه + پیام) ثبت می‌شوند یا هیچ‌کدام.", "بدون آن، ناسازگاری بین دیتابیس و پیام‌ها اجتناب‌ناپذیر است.", "richardson_outbox"),
  ("حداقل یک‌بار", "At-least-once", "تضمین تحویل، به قیمت احتمال تکرار.", "دقیقاً یک‌بار، بدون هماهنگی توزیع‌شده ممکن نیست؛ پس طراحی مصرف‌کننده باید تکرارپذیر باشد.", "richardson_outbox"),
  ("نتیجه‌ی تکرارپذیر", "Idempotency", "پردازش دوباره‌ی یک پیام، اثر اضافی ندارد.", "مصرف‌کننده با <code class='i'>EventId</code> تکرار را تشخیص می‌دهد (پیاده‌سازی مرحله ۰۸).", "richardson_outbox"),
  ("رویداد یکپارچه‌سازی", "Integration Event", "قرارداد عمومی و پایدار بین Bounded Contextها؛ فقط انواع ابتدایی.", "رویداد دامنه داخلی است و می‌تواند تغییر کند؛ افشای آن، آزادی بازآرایی را می‌کشد.", "vernon"),
  ("ترجمه‌ی رویداد", "Domain → Integration", "یک هندلر رویداد دامنه را به قرارداد عمومی تبدیل می‌کند.", "مرز ترجمه، همان مرز آزادی: مدل درون آزاد می‌ماند.", "vernon"),
  ("سرویس پس‌زمینه", "BackgroundService", "کار طولانی و نامتصل به درخواست HTTP.", "شکست بروکر نباید درخواست کاربر را بشکند؛ زمان پاسخ هم بالا نمی‌رود.", "ms_hosted"),
  ("دامنه‌ی سرویس", "IServiceScopeFactory", "ساخت Scope تازه در هر چرخه‌ی کار پس‌زمینه.", "BackgroundService Singleton است؛ Handlerها Scoped. بدون Scope، خطای «scoped from root».", "ms_di"),
  ("نقشه‌ی انواع", "OutboxTypeRegistry", "نگاشت نام نوع به <code class='i'>Type</code> برای بازسازی رویداد از JSON.", "ثبت دستی، روزی فراموش می‌شود و پیام‌ها بی‌صدا در Outbox می‌مانند.", "ms_ef"),
  ("حداکثر تلاش", "Attempts < 5", "پیام سمی بعد از ۵ تلاش کنار گذاشته می‌شود.", "جلوگیری از حلقه‌ی بی‌پایان روی پیام همیشه‌شکست‌خورده.", "richardson_outbox")
 ],
 "applied_rules": [
  ("R-14", "رویداد دامنه درون تراکنش، رویداد یکپارچه با <code class='i'>OrderPlacedOutboxHandler</code> به قرارداد عمومی ترجمه می‌شود", None),
  ("R-15", "ترتیب: BeginTransaction → Save → Publish(Outbox) → Save → Commit", None),
  ("R-16", "At-least-once پذیرفته شد و <code class='i'>EventId</code> پایدار نگه داشته شد تا مصرف‌کننده dedupe کند", None),
  ("R-13", "رویداد یکپارچه هم <code class='i'>EventId</code> و <code class='i'>OccurredOn</code> دارد و تغییرناپذیر است", None),
  ("R-02", "لایه‌ی اپلیکیشن فقط <code class='i'>IOutbox</code> را می‌شناسد؛ <code class='i'>OutboxMessage</code> و EF در زیرساخت‌اند", None),
  ("R-06", "رویداد یکپارچه فقط انواع ابتدایی دارد (Guid، decimal، string) و هیچ شیء دامنه‌ای را حمل نمی‌کند", None)
 ],
 "topics": [
  ("problem", "🕳", "شکافی که باید بسته شود", "دو نوشتن، یک حقیقت",
   "<p>سه سناریو، هر سه خراب: (الف) Commit سپس انتشار → احتمال گم‌شدن رویداد؛ (ب) انتشار سپس Commit → مصرف‌کننده خبری می‌گیرد که رخ نداده؛ (ج) تراکنش توزیع‌شده بین دیتابیس و بروکر → پیچیدگی بالا و در عمل شکستنی.</p>"
   + table(["الگو", "گم‌شدن رویداد", "پیام دروغین", "پیچیدگی"], [
      ["Commit → Publish", "ممکن", "نه", "کم"],
      ["Publish → Commit", "نه", "ممکن", "کم"],
      ["تراکنش توزیع‌شده (2PC)", "نه", "نه", "بسیار بالا"],
      ["<b>Outbox</b>", "نه", "نه", "متوسط — و کنترل‌شده"]
     ])
  ),
  ("outbox", "📮", "Outbox: ذخیره در همان تراکنش", "چرا EfOutbox نباید SaveChanges بزند",
   "<p>این جزئیات کوچک، تمام ارزش الگو است. اگر <code class='i'>EfOutbox</code> خودش <code class='i'>SaveChanges</code> بزند، یک تراکنش جدا ساخته می‌شود و اتمیک بودن از بین می‌رود.</p>"
   + code_block(S7_TABLE, "src/AftabShop.Infrastructure/Outbox/OutboxMessage.cs · EfOutbox.cs")
   + code_block(S7_UOW, "src/AftabShop.Infrastructure/Persistence/EfUnitOfWork.cs (نسخه‌ی مرحله ۰۷)")
   + callout("good", "قاعده‌ی کلیدی برای بازبینی کد",
     "<p>در بازبینی، بپرسید: «چند <code class='i'>SaveChanges</code> و چند تراکنش داریم؟» پاسخ درست: یک تراکنش، دو <code class='i'>SaveChanges</code> (یکی برای داده، یکی برای پیام‌ها)، هر دو درون همان تراکنش.</p>")
  ),
  ("processor", "⏱", "پردازشگر پس‌زمینه", "انتشار، علامت‌گذاری و تلاش مجدد",
   "<p>ترتیب «انتشار → علامت‌گذاری» عمدی و صادقانه است: اگر بین این دو، پروسه بمیرد، پیام دوباره ارسال می‌شود. این همان At-least-once است.</p>"
   + code_block(S7_PROC, "src/AftabShop.Infrastructure/Outbox/OutboxProcessor.cs")
   + table(["تنظیم", "مقدار در این پروژه", "دلیل انتخاب"], [
      ["چرخه‌ی بررسی", "۵ ثانیه", "تعادل بین تأخیر و بار دیتابیس"],
      ["اندازه‌ی دسته", "۲۰ پیام", "کنترل حافظه و زمان هر چرخه"],
      ["حداکثر تلاش", "۵", "جلوگیری از حلقه‌ی پیام سمی"],
      ["ترتیب", "<code>OccurredOn</code> صعودی", "حفظ ترتیب تقریبی رویدادها"],
      ["محل Scope", "هر چرخه", "Handlerها Scoped هستند"]
     ])
  ),
  ("events", "🔀", "از رویداد دامنه تا قرارداد عمومی", "مرز ترجمه",
   "<p>اگر <code class='i'>OrderPlacedDomainEvent</code> را مستقیم منتشر کنیم، هر بازآرایی در دامنه، مصرف‌کننده‌های بیرونی را می‌شکند. پس یک هندلر، آن را به <code class='i'>OrderPlacedIntegrationEvent</code> ترجمه می‌کند.</p>"
   + code_block("""/// <summary>پل «رویداد دامنه → رویداد یکپارچه‌سازی»؛ مرز ترجمه.</summary>
public sealed class OrderPlacedOutboxHandler(IOutbox outbox) : IDomainEventHandler<OrderPlacedDomainEvent>
{
    public Task HandleAsync(OrderPlacedDomainEvent domainEvent, CancellationToken cancellationToken = default)
        => outbox.EnqueueAsync(
            new OrderPlacedIntegrationEvent(
                domainEvent.OrderId.Value,
                domainEvent.CustomerId.Value,
                domainEvent.Total.Amount,
                domainEvent.Total.Currency.Code,
                domainEvent.Items.Select(item => new OrderItemPayload(item.ProductId, item.Quantity)).ToList(),
                domainEvent.OccurredOn),
            cancellationToken);
}""", "src/AftabShop.Application/Ordering/EventHandlers/OrderPlacedOutboxHandler.cs")
   + table(["", "رویداد دامنه", "رویداد یکپارچه‌سازی"], [
      ["دامنه‌ی کاربرد", "درون یک BC", "بین BCها"],
      ["زمان انتشار", "درون تراکنش", "پس از Commit (با Outbox)"],
      ["قرارداد", "آزاد برای تغییر", "عمومی و پایدار"],
      ["نوع فیلدها", "می‌تواند شیء دامنه باشد", "فقط انواع ابتدایی"]
     ])
  ),
  ("bugs", "🐞", "دو باگ واقعی این مرحله", "چیزهایی که فقط در اجرای واقعی دیده می‌شوند",
   "<p>این بخش، ارزشمندترین بخش دوره است: باگ‌هایی که از اجرای واقعی درآمدند، نه از کتاب.</p>"
   + code_block(S7_BUG, "src/AftabShop.Application/IntegrationEvents/OrderPlacedIntegrationEvent.cs")
   + table(["باگ", "نشانه", "ریشه", "درست"], [
      ["EventId بازتولید می‌شد", "مصرف‌کننده پیام تکراری را تکراری تشخیص نمی‌داد", "سازنده‌ی JSON شناسه‌ی جدید می‌ساخت", "<code>[JsonConstructor]</code> + سازنده‌ی کامل"],
      ["Cannot resolve scoped service from root provider", "خطا در چرخه‌ی OutboxProcessor", "گذرگاه/ناشر Singleton بود و Handlerها Scoped", "گذرگاه Scoped + Scope در هر چرخه"]
     ])
   + callout("warn", "درس عمومی",
     "<p>هر بار که یک انتزاع را ثبت می‌کنید، بپرسید: «چرخه‌ی عمر چه چیزی را می‌شکند؟» Singleton که Scoped می‌گیرد، بزرگ‌ترین منبع خطای زمان اجرا در .NET DI است.</p>")
  )
 ],
 "files": """stages/07-outbox-integration-events/
├─ src/AftabShop.Application/
│  ├─ Abstractions/IOutbox.cs               ← ← جدید: IOutbox, IIntegrationEventBus, IIntegrationEventHandler
│  ├─ IntegrationEvents/
│  │  ├─ IIntegrationEvent.cs               ← ← جدید (+ IntegrationEvent پایه)
│  │  └─ OrderPlacedIntegrationEvent.cs     ← ← جدید (+ [JsonConstructor])
│  └─ Ordering/EventHandlers/OrderPlacedOutboxHandler.cs ← ← جدید
├─ src/AftabShop.Infrastructure/
│  ├─ Outbox/
│  │  ├─ OutboxMessage.cs + OutboxMessageConfiguration.cs
│  │  ├─ EfOutbox.cs                        ← بدون SaveChanges، عمداً
│  │  ├─ OutboxProcessor.cs                 ← BackgroundService
│  │  ├─ OutboxTypeRegistry.cs
│  │  └─ InProcessIntegrationEventBus.cs
│  ├─ Persistence/EfUnitOfWork.cs           ← بازنویسی کامل با تراکنش
│  └─ Persistence/Migrations/20261226062914_AddOutboxMessages.cs
└─ tests/AftabShop.Infrastructure.Tests/OutboxTests.cs  ← ۵ تست""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۷۵ تست سبز.",
  "اگر هندلر Outbox خطا بدهد، تغییر دامنه هم برمی‌گردد (تراکنش یکتاست).",
  "پس از ثبت سفارش، دقیقاً یک ردیف <code class='i'>OutboxMessages</code> با <code class='i'>ProcessedOn = null</code> وجود دارد.",
  "پس از اجرای <code class='i'>ProcessPendingAsync</code>، <code class='i'>ProcessedOn</code> پر و <code class='i'>Attempts</code> صفر است.",
  "پیام شکست‌خورده <code class='i'>Attempts</code> را افزایش می‌دهد و پس از ۵ تلاش دیگر برداشته نمی‌شود.",
  "شناسه‌ی رویداد پس از Deserialize با شناسه‌ی ذخیره‌شده برابر است (تست اختصاصی)."
 ],
 "pitfalls": [
  "<b>SaveChanges در EfOutbox</b>: تراکنش جدا → اتمیک بودن از بین می‌رود.",
  "<b>انتشار هم‌زمان (In-Request)</b>: زمان پاسخ HTTP به بروکر گره می‌خورد و شکست بروکر، درخواست کاربر را می‌شکند.",
  "<b>Singleton کردن گذرگاه</b>: خطای «scoped from root» یا نشت DbContext.",
  "<b>افشای رویداد دامنه به بیرون</b>: قرارداد عمومی شما قابل تغییر نمی‌شود.",
  "<b>نادیده‌گرفتن At-least-once</b>: مصرف‌کننده بدون idempotency → موجودی دو بار کم می‌شود.",
  "<b>ثبت دستی انواع Outbox</b>: رویداد جدید فراموش می‌شود و بی‌صدا در جدول می‌ماند."
 ],
 "refs": ["richardson_outbox", "ms_hosted", "ms_di", "vernon", "fowler_devent", "ms_ef"]
})

# ================================================================ STAGE 08
S8_CTX = """/// <summary>DbContext اختصاصی کاتالوگ — با پایگاه‌داده‌ی مستقل.</summary>
public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProcessedIntegrationEvent> ProcessedIntegrationEvents => Set<ProcessedIntegrationEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
}

// در Program.cs: دو اتصال مستقل، دو مهاجرت مستقل، دو مجموعه‌ی داده
var orderingConnection = builder.Configuration.GetConnectionString("AftabShop") ?? "Data Source=aftabshop.db";
var catalogConnection   = builder.Configuration.GetConnectionString("AftabCatalog") ?? "Data Source=aftabshop-catalog.db";

builder.Services.AddInfrastructure(orderingConnection);
builder.Services.AddCatalog(catalogConnection);"""
S8_PRODUCT = """/// <summary>Aggregate کالا: مالک «موجودی انبار» و نادان به وجود سفارش.</summary>
public sealed class Product : AggregateRoot<ProductId>
{
    public int AvailableStock { get; private set; }

    public bool IsActive { get; private set; }

    /// <summary>
    /// تلاش برای رزرو موجودی.
    /// «کمبود موجودی» یک اتفاق عادی کسب‌وکار است، نه استثنا:
    /// false برمی‌گردانیم و رویداد <see cref="StockShortageDomainEvent"/> ثبت می‌کنیم
    /// تا سیاست بالادست (پیش‌فروش، اعلان، لغو سفارش) تصمیم بگیرد.
    /// </summary>
    public bool TryReserve(int quantity, DateTimeOffset now)
    {
        if (quantity < 1)
            throw new InvariantViolationException("stock.quantity", "مقدار رزرو باید دست‌کم ۱ باشد.");

        if (!IsActive || AvailableStock < quantity)
        {
            Raise(new StockShortageDomainEvent(Id, quantity, AvailableStock, now));
            return false;
        }

        AvailableStock -= quantity;
        Raise(new StockReservedDomainEvent(Id, quantity, AvailableStock, now));
        return true;
    }

    public void Release(int quantity, DateTimeOffset now)    // عملیات جبرانی
    {
        AvailableStock += quantity;
        Raise(new StockReservedDomainEvent(Id, -quantity, AvailableStock, now));
    }
}"""
S8_IDEMPOTENT = """public sealed class OrderPlacedStockReservationHandler(
    CatalogDbContext dbContext, TimeProvider clock, ILogger<OrderPlacedStockReservationHandler> logger)
    : IIntegrationEventHandler<OrderPlacedIntegrationEvent>
{
    public async Task HandleAsync(OrderPlacedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        // ۱) تکرار را تشخیص بده (At-least-once ⇒ تکرار اجتناب‌ناپذیر است)
        var alreadyProcessed = await dbContext.ProcessedIntegrationEvents
            .AnyAsync(processed => processed.EventId == integrationEvent.EventId, cancellationToken);

        if (alreadyProcessed)
        {
            logger.LogInformation("رویداد {EventId} قبلاً پردازش شده بود؛ تکرار نادیده گرفته شد.", integrationEvent.EventId);
            return;
        }

        foreach (var item in integrationEvent.Items)
        {
            var product = await dbContext.Products
                .FirstOrDefaultAsync(p => p.Id == ProductId.From(item.ProductId), cancellationToken);

            if (product is null) { logger.LogWarning("کالا یافت نشد…"); continue; }

            if (!product.TryReserve(item.Quantity, clock.GetUtcNow()))
                logger.LogWarning("کمبود موجودی برای {Sku}: درخواست {Requested}، موجود {Available}", 
                    product.Sku, item.Quantity, product.AvailableStock);
        }

        // ۲) تغییر موجودی و ثبت شناسه‌ی رویداد، در یک SaveChanges و یک تراکنش
        dbContext.ProcessedIntegrationEvents.Add(new ProcessedIntegrationEvent
        {
            EventId = integrationEvent.EventId,
            EventName = integrationEvent.EventName,
            ProcessedOn = clock.GetUtcNow(),
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}"""
S8_ACL = """/// <summary>
/// لایه‌ی مبدل (ACL) — تنها جایی که دو Bounded Context به هم می‌رسند.
/// کار: ترجمه‌ی قرارداد کاتالوگ (decimal + string) به مدل دامنه‌ی سفارش (Money + Sku + ProductPrice).
/// اگر فردا کاتالوگ به سرویس جدا تبدیل شود، فقط همین کلاس عوض می‌شود.
/// </summary>
public sealed class CatalogProductPriceProvider(ICatalogApi catalogApi) : IProductPriceProvider
{
    public async Task<ProductPrice?> FindAsync(Guid productId, Currency currency, CancellationToken cancellationToken = default)
    {
        var price = await catalogApi.GetPriceAsync(productId, currency.Code, cancellationToken);

        if (price is null)
            return null;

        return new ProductPrice(
            price.ProductId,
            Sku.Create(price.Sku),
            price.Title,
            Money.Create(price.Amount, currency));
    }
}"""

STAGES.append({
 "n": "08", "num": "۰۸", "slug": "bounded-contexts-acl", "folder": "08-bounded-contexts-acl",
 "title": "Bounded Context و لایه‌ی مبدل", "focus": "SharedKernel · دو دیتابیس · ACL · Idempotency",
 "accent": "#ef4444", "accent2": "#f97316",
 "tagline": "تا این‌جا «کالا» فقط یک ردیف در دیتابیس سفارش بود. این مرحله جدی‌ترین تصمیم معماری دوره را می‌گیرد: کالا مالِ Bounded Context خودش است، با دیتابیس خودش، مدل خودش و قرارداد عمومی خودش. و «کمبود موجودی» تبدیل به یک اتفاق کسب‌وکار می‌شود، نه استثنا.",
 "stats": [("۸۹", "تست خودکار"), ("۲", "Bounded Context"), ("۲", "پایگاه‌داده"), ("۱", "لایه‌ی مبدل")],
 "overview": [
  "در مراحل قبل، کالا در همان دیتابیس سفارش بود و <code class='i'>EfProductPriceProvider</code> مستقیم جدول <code class='i'>Products</code> را می‌خواند. این کار در مقیاس کوچک راحت است، اما یک پیام دارد: <b>دو مدل کسب‌وکار در یک مدل داده قفل شده‌اند</b>. تغییر در کالا، سفارش را تهدید می‌کند و برعکس.",
  "این مرحله <code class='i'>AftabShop.SharedKernel</code> را از دامنه جدا می‌کند (فقط بلوک‌های سازنده و استثناها) و یک پروژه‌ی مستقل <code class='i'>AftabShop.Catalog</code> می‌سازد: Aggregate <code class='i'>Product</code>، موجودی انبار، مهاجرت خودش، Seeder خودش. جدول <code class='i'>Products</code> از دیتابیس سفارش حذف می‌شود (مهاجرت <code class='i'>RemoveProductsTable</code>).",
  "پل بین دو دنیا، دو چیز است: <b>رویداد یکپارچه‌سازی</b> <code class='i'>OrderPlacedIntegrationEvent</code> (سفارش خبر می‌دهد، کاتالوگ تصمیم می‌گیرد) و <b>لایه‌ی مبدل</b> <code class='i'>AftabShop.Integration</code> (قیمت را از قرارداد کاتالوگ به مدل سفارش ترجمه می‌کند). همچنین برای اولین بار <b>idempotency واقعی</b> پیاده می‌شود، چون At-least-once مرحله‌ی ۰۷ بدون آن یک باگ مالی است."
 ],
 "built": [
  "<b><code class='i'>AftabShop.SharedKernel</code></b>: فقط BuildingBlocks و Exceptions؛ هیچ مدل کسب‌وکاری ندارد.",
  "<b><code class='i'>AftabShop.Catalog</code></b>: Aggregate <code class='i'>Product</code>، <code class='i'>CatalogPrice</code>، رویدادهای موجودی، <code class='i'>CatalogDbContext</code>، مهاجرت <code class='i'>InitialCatalog</code>، <code class='i'>CatalogSeeder</code>.",
  "<b>قرارداد عمومی <code class='i'>ICatalogApi</code></b>: تنها راه دسترسی بیرونی؛ بدون نشت <code class='i'>Product</code>.",
  "<b>مصرف‌کننده‌ی idempotent</b>: <code class='i'>OrderPlacedStockReservationHandler</code> + جدول <code class='i'>ProcessedIntegrationEvents</code>.",
  "<b><code class='i'>AftabShop.Integration</code></b>: <code class='i'>CatalogProductPriceProvider</code> — تنها پروژه‌ای که هر دو طرف را می‌بیند.",
  "<b>مهاجرت <code class='i'>RemoveProductsTable</code></b>: جدول کالا از دیتابیس سفارش حذف شد.",
  "<b>۸۹ تست</b> شامل ۱۴ تست اختصاصی کاتالوگ (دامنه + ماندگاری + idempotency)."
 ],
 "keywords": [
  ("مرز محدود", "Bounded Context", "مرزی که در آن یک مدل، یک زبان و یک معنا معتبر است.", "کلمه‌ی «کالا» در کاتالوگ یعنی موجودی و قیمت؛ در سفارش یعنی عکس فوری قیمت. دو مدل، دو معنا.", "fowler_bc"),
  ("هسته‌ی مشترک", "SharedKernel", "کوچک‌ترین مجموعه‌ای که همه‌ی BCها می‌توانند مشترک داشته باشند: بلوک‌های سازنده و استثناها.", "به‌اشتراک‌گذاشتن مدل کسب‌وکار = کوپل پنهان؛ فقط انتزاع‌های فنی مشترک‌اند.", "evans"),
  ("قرارداد عمومی", "ICatalogApi", "تنها درِ ورودی به ماژول کاتالوگ.", "مرز بدون قرارداد صریح، فقط یک قرار اجتماعی است و روزی نقض می‌شود.", "fowler_bc"),
  ("لایه‌ی مبدل", "Anti-Corruption Layer", "ترجمه‌ی مدل BC دیگر به نیاز این BC.", "جلوگیری از نشت مدل بیرونی به دامنه‌ی شما؛ این‌جا قیمت کاتالوگ به <code class='i'>Money</code> ترجمه می‌شود.", "evans"),
  ("دیتابیس به‌ازای سرویس", "Database per Service", "هر ماژول مالک داده‌ی خودش است.", "مرز فیزیکی، مرز منطقی را تضمین می‌کند؛ JOIN بین دو BC ممکن نیست.", "richardson_dbper"),
  ("تکرارپذیری", "Idempotency", "پردازش دوباره‌ی یک رویداد، اثر اضافی ندارد.", "بدون آن، At-least-once یعنی «موجودی دو بار کم می‌شود».", "richardson_outbox"),
  ("جدول پردازش‌شده‌ها", "ProcessedIntegrationEvents", "کلید اصلی = <code class='i'>EventId</code>؛ اثبات پردازش در همان تراکنش.", "اثر و اثبات، اتمیک می‌شوند؛ نه اثر بدون ثبت، نه ثبت بدون اثر.", "richardson_outbox"),
  ("کمبود موجودی", "TryReserve → false", "یک نتیجه‌ی کسب‌وکار، نه استثنا.", "استثنا یعنی «نمی‌توانستم تصمیم بگیرم»؛ این‌جا می‌توانیم و تصمیم می‌گیریم.", "khorikov"),
  ("عملیات جبرانی", "Release", "برگرداندن اثر یک عملیات قبلی (لغو سفارش).", "در سیستم‌های توزیع‌شده، جبران جای rollback تراکنشی را می‌گیرد.", "richardson_outbox"),
  ("شناسه‌ی ثابت نمونه", "1111… / 4444…", "GUIDهای ثابت داده‌ی اولیه برای تست و مستندات.", "کلاینت و مستندات می‌توانند به شناسه‌ی مشخص ارجاع دهند.", "ms_ef")
 ],
 "applied_rules": [
  ("R-18", "دو مدل مستقل برای «کالا»: <code class='i'>Catalog.Product</code> و <code class='i'>Ordering.ProductRef</code>", None),
  ("R-19", "تنها <code class='i'>ICatalogApi</code> از کاتالوگ دیده می‌شود؛ <code class='i'>Product</code> و <code class='i'>CatalogDbContext</code> پنهان‌اند", None),
  ("R-16", "<code class='i'>ProcessedIntegrationEvents</code> با کلید <code class='i'>EventId</code> در همان <code class='i'>SaveChanges</code>", None),
  ("R-14", "کاتالوگ فقط رویداد یکپارچه می‌شناسد؛ هیچ ارجاعی به مدل سفارش ندارد", None),
  ("R-06", "سفارش موجودی را «رزرو نمی‌کند»؛ فقط تقاضا می‌فرستد و کاتالوگ تصمیم می‌گیرد", None),
  ("R-22", "کمبود موجودی با <code class='i'>false</code> + رویداد گزارش می‌شود، نه استثنا", None),
  ("R-25", "تست معماری: <code class='i'>Catalog</code> نباید به <code class='i'>Ordering</code> ارجاع دهد (مرحله ۰۹ این را قفل می‌کند)", None)
 ],
 "topics": [
  ("contexts", "🧭", "چرا دو دیتابیس؟", "مرز باید فیزیکی باشد، نه قرار اجتماعی",
   "<p>وسوسه: «مونولیت است، پس یک دیتابیس». مشکل: با یک دیتابیس، فردا یک JOIN ساده بین سفارش و کالا نوشته می‌شود و مدل‌ها به هم گره می‌خورند. جدایی فیزیکی، این امکان را حذف می‌کند — و این حذف، هدف است.</p>"
   + code_block(S8_CTX, "src/AftabShop.Catalog/Persistence/CatalogDbContext.cs · src/AftabShop.Api/Program.cs")
   + table(["گزینه", "مرز", "هزینه", "مناسب چه زمانی"], [
      ["یک دیتابیس، یک schema", "منطقی", "کم", "تیم کوچک، شروع سریع"],
      ["یک دیتابیس، schema جدا به‌ازای BC", "نیمه‌فیزیکی", "کم", "مونولیت ماژولار جدی"],
      ["<b>دیتابیس جدا به‌ازای BC</b>", "فیزیکی", "متوسط", "همان چیزی که این دوره انتخاب کرد"],
      ["سرویس جدا", "شبکه‌ای", "بالا", "مقیاس و تیم مستقل"]
     ])
  ),
  ("stock", "📦", "کمبود موجودی: نتیجه، نه استثنا", "طراحی یک تصمیم دامنه‌ای",
   "<p>دو انتخاب بد و یک انتخاب خوب: (۱) استثنا پرتاب کنیم → مصرف‌کننده نمی‌تواند تصمیم بگیرد و پیام شکست‌خورده تکرار می‌شود؛ (۲) موجودی منفی شود → داده‌ی بی‌معنی؛ (۳) <code class='i'>false</code> برگردانیم و رویداد ثبت کنیم → سیاست بالادست تصمیم می‌گیرد.</p>"
   + code_block(S8_PRODUCT, "src/AftabShop.Catalog/Domain/Product.cs")
   + callout("good", "چرا این تصمیم درست است",
     "<p>موجودی کم شدن، یک <b>وضعیت کسب‌وکار</b> است: می‌توان پیش‌فروش کرد، به مشتری خبر داد، سفارش را نیمه‌تأیید کرد. اگر استثنا پرتاب کنیم، این گزینه‌ها را از دست می‌دهیم و پیام در Outbox می‌چرخد و شکست می‌خورد.</p>")
  ),
  ("idempotent", "🔁", "Idempotency واقعی", "اثر و اثبات در یک تراکنش",
   "<p>مرحله‌ی ۰۷ گفت At-least-once. این‌جا آن بدهی پرداخت می‌شود: مصرف‌کننده باید تکرار را تشخیص دهد و تشخیص باید <b>در همان تراکنشِ تغییر</b> ثبت شود.</p>"
   + code_block(S8_IDEMPOTENT, "src/AftabShop.Catalog/Application/OrderPlacedStockReservationHandler.cs")
   + table(["الگوی غلط", "چرا غلط است"], [
      ["چک <code>EventId</code> در حافظه", "با ری‌استارت از بین می‌رود"],
      ["ثبت <code>EventId</code> بعد از <code>SaveChanges</code> جدا", "بین دو Save پروسه می‌میرد → اثر بدون ثبت"],
      ["<code>EventId</code> بازتولید‌شده در Deserialize", "کلید عوض می‌شود و تکرار تشخیص داده نمی‌شود (باگ مرحله ۰۷)"],
      ["<b>کلید اصلی <code>EventId</code> + همان <code>SaveChanges</code></b>", "درست: اتمیک، پایدار، دارای قید یکتایی"]
     ])
   + callout("warn", "آزمون واقعی این مرحله",
     "<p>رویداد را دو بار منتشر کنید. اگر موجودی دو بار کم شد، idempotency خراب است. در این دوره تست، همین حالت را مستقیم می‌آزماید.</p>")
  ),
  ("acl", "🌉", "لایه‌ی مبدل", "کجای معماری باید بنشیند؟",
   "<p>در ماژول سفارش نباشد (سفارش به کاتالوگ وابسته می‌شود)؛ در کاتالوگ نباشد (کاتالوگ از وجود سفارش باخبر می‌شود). پس یک پروژه‌ی سوم: <code class='i'>AftabShop.Integration</code>.</p>"
   + code_block(S8_ACL, "src/AftabShop.Integration/CatalogProductPriceProvider.cs")
   + code_block("""// قرارداد عمومی ماژول — تنها چیزی که بیرون دیده می‌شود
public interface ICatalogApi
{
    Task<CatalogProductPrice?> GetPriceAsync(Guid productId, string currencyCode, CancellationToken ct = default);
    Task<IReadOnlyList<CatalogProductSummary>> ListAsync(CancellationToken ct = default);
    Task<int> GetAvailableStockAsync(Guid productId, CancellationToken ct = default);
}""", "src/AftabShop.Catalog/Contracts/ICatalogApi.cs")
   + table(["پروژه", "مرجع‌ها", "می‌بیند"], [
      ["<code>AftabShop.Domain</code>", "SharedKernel", "فقط مدل سفارش"],
      ["<code>AftabShop.Catalog</code>", "SharedKernel, Application", "فقط مدل کالا"],
      ["<code>AftabShop.Integration</code>", "Domain, Catalog", "هر دو — و فقط ترجمه می‌کند"],
      ["<code>AftabShop.Api</code>", "همه", "سیم‌کشی نهایی"]
     ])
  ),
  ("shared", "🧱", "SharedKernel: چه چیزی مشترک باشد؟", "قاعده‌ی «کوچک بمان»",
   "<p>SharedKernel وسوسه‌انگیز است: اول یک <code class='i'>Money</code> مشترک، بعد یک <code class='i'>Address</code>، بعد یک <code class='i'>Customer</code>… و ناگهان دو BC یک مدل مشترک دارند و مرز بی‌معنی می‌شود.</p>"
   + table(["در SharedKernel هست", "نیست"], [
      ["<code>Entity</code>, <code>AggregateRoot</code>, <code>ValueObject</code>", "<code>Order</code>, <code>Product</code>, <code>Customer</code>"],
      ["<code>DomainEvent</code>, <code>BusinessRule</code>, <code>Specification</code>", "<code>Money</code> اگر معنا در دو BC متفاوت است"],
      ["<code>DomainException</code> و زیرنوع‌ها", "قواعد کسب‌وکار مشترک"],
      ["<code>Guard</code>, <code>IHasDomainEvents</code>", "هر چیزی که فقط «شاید بعداً لازم شود»"]
     ])
  )
 ],
 "files": """stages/08-bounded-contexts-acl/
├─ src/AftabShop.SharedKernel/           ← ← جدید (از Domain جدا شد)
│  ├─ BuildingBlocks/                    Entity, AggregateRoot, ValueObject, DomainEvent, …
│  └─ Exceptions/                        DomainException, Invariant, BusinessRule
├─ src/AftabShop.Catalog/                ← ← ماژول جدید
│  ├─ Domain/                            Product, ProductId, CatalogPrice, Events/
│  ├─ Contracts/ICatalogApi.cs           ← تنها قرارداد عمومی
│  ├─ Application/OrderPlacedStockReservationHandler.cs
│  ├─ Persistence/                       CatalogDbContext, CatalogApi, Seeder,
│  │                                     ProcessedIntegrationEvent, Migrations/InitialCatalog
│  └─ DependencyInjection.cs
├─ src/AftabShop.Integration/            ← ← پروژه‌ی ACL
│  └─ CatalogProductPriceProvider.cs
├─ src/AftabShop.Infrastructure/Persistence/Migrations/…_RemoveProductsTable.cs
└─ tests/AftabShop.Catalog.Tests/        ProductTests (دامنه) + CatalogPersistenceTests (۱۴ تست)""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۸۹ تست سبز (۷۵ + ۱۴ کاتالوگ).",
  "دو فایل دیتابیس جدا ساخته می‌شود و هیچ JOIN بین آن‌ها ممکن نیست.",
  "جدول <code class='i'>Products</code> از دیتابیس سفارش حذف شده است.",
  "ارسال دوباره‌ی یک <code class='i'>OrderPlacedIntegrationEvent</code> موجودی را دو بار کم نمی‌کند.",
  "کاتالوگ هیچ ارجاع اسمبلی به <code class='i'>AftabShop.Domain</code> ندارد.",
  "تست دودی: موجودی ۱۲ → ثبت سفارش با ۳ عدد → موجودی ۹."
 ],
 "pitfalls": [
  "<b>SharedKernel چاق</b>: مدل کسب‌وکار مشترک → مرز بی‌معنی.",
  "<b>ارجاع مستقیم به DbContext دیگر BC</b>: مرز فیزیکی را دور می‌زند.",
  "<b>مصرف‌کننده‌ی بدون idempotency</b>: موجودی دو بار کم می‌شود.",
  "<b>استثنا برای کمبود موجودی</b>: پیام در Outbox می‌چرخد و شکست می‌خورد.",
  "<b>نشت مدل دامنه از قرارداد</b>: <code class='i'>ICatalogApi</code> که <code class='i'>Product</code> برمی‌گرداند.",
  "<b>مشترک‌کردن یک جدول کالا</b>: دو مالک برای یک داده = دو حقیقت."
 ],
 "refs": ["fowler_bc", "evans", "vernon", "richardson_dbper", "richardson_outbox", "khononov", "ms_ef"]
})

# ================================================================ STAGE 09
S9_ARCH = """/// <summary>قواعدی که هیچ کامپایلری نمی‌گیرد، اما نابودی مرزها را زودتر از تولید نشان می‌دهد.</summary>
public class ArchitectureRuleTests
{
    private static IEnumerable<string> ReferencedAssemblyNames(Assembly assembly)
        => assembly.GetReferencedAssemblies().Select(reference => reference.Name ?? string.Empty);

    [Fact]
    public void هسته_ی_مشترک_به_هیچ_پروژه_ای_وابسته_نیست()
    {
        var forbidden = new[] { "AftabShop.Domain", "AftabShop.Application", "AftabShop.Infrastructure", "AftabShop.Catalog", "AftabShop.Api" };
        Assert.DoesNotContain(ReferencedAssemblyNames(SharedKernel), name => forbidden.Contains(name));
    }

    [Fact]
    public void دامنه_ی_سفارش_به_زیرساخت_و_اپلیکیشن_وابسته_نیست()
    {
        var references = ReferencedAssemblyNames(OrderingDomain).ToList();

        Assert.Contains("AftabShop.SharedKernel", references);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", references);
        Assert.DoesNotContain("Microsoft.AspNetCore", references);
    }

    [Fact]
    public void کاتالوگ_به_دامنه_و_زیرساخت_سفارش_وابسته_نیست() { /* ... */ }

    [Fact]
    public void تنها_پروژه_ی_مبدل_هر_دو_طرف_را_می_بیند() { /* ... */ }

    [Fact]
    public void هیچ_Aggregate_ای_setter_عمومی_ندارد()
    {
        var aggregates = new[] { typeof(Order), typeof(Product) };

        var publicSetters = aggregates
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Where(property => property.SetMethod is { IsPublic: true })
            .Select(property => $"{property.DeclaringType?.Name}.{property.Name}")
            .ToList();

        Assert.Empty(publicSetters);
    }
}"""
S9_API = """/// <summary>برنامه‌ی واقعی در حافظه؛ دو دیتابیس واقعی SQLite در مسیر موقت.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _orderingDatabase = Path.Combine(Path.GetTempPath(), $"aftab-order-{Guid.NewGuid():N}.db");
    private readonly string _catalogDatabase  = Path.Combine(Path.GetTempPath(), $"aftab-catalog-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:AftabShop"]     = $"Data Source={_orderingDatabase}",
                ["ConnectionStrings:AftabCatalog"]  = $"Data Source={_catalogDatabase}",
                ["Pricing:DiscountPercent"]         = "10",
            }));
    }
}

[Fact]
public async Task چرخه_ی_کامل_سفارش_با_کدهای_HTTP_درست()
{
    var client = factory.CreateClient();

    var created = await client.PostAsJsonAsync("/api/orders",
        new CreateOrderRequest(CustomerId, "IRR"));
    Assert.Equal(HttpStatusCode.Created, created.StatusCode);

    var orderId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("orderId").GetGuid();

    // ۴۰۹: ثبت سفارش خالی
    var place = await client.PostAsJsonAsync($"/api/orders/{orderId}/place", new PlaceOrderRequest(...));
    Assert.Equal(HttpStatusCode.Conflict, place.StatusCode);
    Assert.Equal("order.empty", (await place.Content.ReadFromJsonAsync<JsonElement>())
        .GetProperty("code").GetString());

    // ۴۰۰: مقدار نامعتبر
    var badQuantity = await client.PostAsJsonAsync($"/api/orders/{orderId}/lines",
        new AddOrderLineRequest(ProductId, 0));
    Assert.Equal(HttpStatusCode.BadRequest, badQuantity.StatusCode);
}"""
S9_DOCKER = """# ---------- مرحله ۱: ساخت ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ابتدا فقط csprojها را کپی می‌کنیم تا لایه‌ی Restore در کش بماند
COPY global.json Directory.Build.props AftabShop.slnx ./
COPY src/AftabShop.Api/AftabShop.Api.csproj src/AftabShop.Api/
RUN dotnet restore src/AftabShop.Api/AftabShop.Api.csproj

COPY src/ src/
RUN dotnet publish src/AftabShop.Api/AftabShop.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---------- مرحله ۲: اجرا ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \\
    ConnectionStrings__AftabShop="Data Source=/data/aftabshop.db" \\
    ConnectionStrings__AftabCatalog="Data Source=/data/aftabshop-catalog.db"

RUN mkdir -p /data && chown -R app:app /data
USER app                       # ← اجرای غیر root

COPY --from=build /app/publish .
VOLUME ["/data"]
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=15s --retries=3 \\
    CMD ["/bin/sh", "-c", "curl -fsS http://localhost:8080/health || exit 1"]

ENTRYPOINT ["dotnet", "AftabShop.Api.dll"]"""
S9_CI = """name: CI
on:
  push: { branches: [ main ] }
  pull_request: { branches: [ main ] }

jobs:
  build-and-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '10.0.x' }

      - name: Restore
        run: dotnet restore AftabShop.slnx

      - name: Build (هشدار = خطا)
        run: dotnet build AftabShop.slnx -c Release --no-restore /p:TreatWarningsAsErrors=true

      - name: تست‌ها
        run: dotnet test AftabShop.slnx -c Release --no-build

      - name: هم‌خوانی مهاجرت‌ها با مدل
        run: |
          dotnet tool install --global dotnet-ef --version 10.*
          dotnet ef migrations has-pending-model-changes -p src/AftabShop.Infrastructure
          dotnet ef migrations has-pending-model-changes -p src/AftabShop.Catalog

      - name: ساخت تصویر Docker
        run: docker build -t aftabshop-api:ci ."""

STAGES.append({
 "n": "09", "num": "۰۹", "slug": "testing-and-delivery", "folder": "09-testing-and-delivery",
 "title": "تست معماری و تحویل", "focus": "Architecture Tests · Integration Tests · Docker · CI",
 "accent": "#22c55e", "accent2": "#84cc16",
 "tagline": "قدم آخر: قواعد را از «توصیه» به «تست» تبدیل کنیم. تست‌های معماری، مرزها را قفل می‌کنند؛ تست‌های یکپارچه، سیم‌کشی واقعی را می‌آزمایند؛ و Docker + CI تضمین می‌کنند که این پروژه روی ماشین شما فقط کار نمی‌کند.",
 "stats": [("۱۰۵", "تست خودکار"), ("۸", "تست معماری"), ("۶", "تست API"), ("۱", "فرمان اجرا")],
 "overview": [
  "معماری خوب، بی‌نگهبان می‌پوسد. ماه اول همه یادشان هست که «دامنه نباید به EF وابسته شود»؛ ماه سوم، یک <code class='i'>using Microsoft.EntityFrameworkCore</code> اضافه می‌شود و کسی متوجه نمی‌شود. راه‌حل، مستندسازی بیشتر نیست: <b>تست</b> است. تستی که در CI اجرا می‌شود و قرمز می‌شود.",
  "بخش دوم، تست انتها-به-انتها با <code class='i'>WebApplicationFactory&lt;Program&gt;</code> است: برنامه‌ی واقعی در حافظه، دو دیتابیس واقعی SQLite در مسیر موقت. این‌جا خطاهای سیم‌کشی (هندلر ثبت‌نشده، مهاجرت ناقص، مسیر اشتباه) لو می‌روند — چیزهایی که هیچ تست واحدی نمی‌بیند.",
  "بخش سوم، تحویل است: <code class='i'>Dockerfile</code> چندمرحله‌ای با کاربر غیر root، <code class='i'>docker-compose.yml</code> با یک فرمان، و <code class='i'>.github/workflows/ci.yml</code> که بیلد با «هشدار = خطا»، تست‌ها، و بررسی <b>هم‌خوانی مهاجرت با مدل</b> را اجرا می‌کند. آخرین مورد، بخشنده‌ترین خط CI است: جلوی باگ «مدل عوض شد، مهاجرت نشد» را در محیط تولید می‌گیرد."
 ],
 "built": [
  "<b>پروژه‌ی <code class='i'>AftabShop.ArchitectureTests</code></b>: ۸ تست Reflection روی قانون وابستگی، جدایی BCها، <code class='i'>sealed</code> بودن Aggregateها، نبود setter عمومی و الگوی نام‌گذاری هندلرها.",
  "<b>پروژه‌ی <code class='i'>AftabShop.Api.Tests</code></b>: <code class='i'>ApiFactory</code> + ۶ تست انتها-به-انتها (سلامت، چرخه‌ی کامل، ۴۰۰، ۴۰۴، ۴۰۹، کاهش موجودی).",
  "<b><code class='i'>Dockerfile</code> چندمرحله‌ای</b>: لایه‌ی Restore در کش، کاربر <code class='i'>app</code>، حجم <code class='i'>/data</code>، <code class='i'>HEALTHCHECK</code>.",
  "<b><code class='i'>docker-compose.yml</code></b>: پورت ۵۰۸۰ → ۸۰۸۰، دو دیتابیس، حجم پایدار.",
  "<b><code class='i'>.github/workflows/ci.yml</code></b>: restore، build با <code class='i'>TreatWarningsAsErrors</code>، تست، <code class='i'>has-pending-model-changes</code> برای هر دو DbContext، و <code class='i'>docker build</code>.",
  "<b>۱۰۵ تست سبز</b> در ۶ پروژه‌ی تست."
 ],
 "keywords": [
  ("تست معماری", "Architecture Test", "تستی که قانون وابستگی و شکل کد را (نه رفتار) می‌سنجد.", "قانونی که تست ندارد، وجود ندارد؛ فقط یک آرزو است.", "netarch"),
  ("قانون وابستگی", "Dependency Rule", "دامنه به بیرون وابسته نیست؛ بیرون به دامنه وابسته است.", "این تنها قانونی است که کل معماری روی آن ایستاده.", "evans"),
  ("تست یکپارچه", "Integration Test", "اجرای برنامه‌ی واقعی در حافظه و آزمودن مسیر کامل.", "خطاهای سیم‌کشی را می‌گیرد که تست واحد نمی‌بیند.", "ms_inttest"),
  ("کارخانه‌ی برنامه", "WebApplicationFactory&lt;Program&gt;", "اجرای <code class='i'>Program.cs</code> واقعی در تست.", "بدون پورت و بدون سرور خارجی؛ سرعت بالا با واقعیت بالا.", "ms_inttest"),
  ("دیتابیس موقت", "Temp SQLite per run", "هر اجرا، دو فایل تازه در مسیر موقت.", "ایزوله بودن تست‌ها و نزدیکی به رفتار واقعی.", "ms_inttest"),
  ("چندمرحله‌ای", "Multi-stage Docker", "لایه‌ی SDK برای ساخت، لایه‌ی runtime برای اجرا.", "تصویر نهایی کوچک‌تر و سطح حمله کمتر.", "ms_net10"),
  ("کاربر غیر root", "USER app", "اجرا با کمترین دسترسی.", "اگر کسی از آسیب‌پذیری رد شد، دسترسی root نداشته باشد.", "ms_net10"),
  ("سلامت", "HEALTHCHECK", "بررسی دوره‌ای <code class='i'>/health</code> در تصویر.", "ارکستریتور می‌فهمد سرویس سالم است یا نه.", "ms_minimal"),
  ("بررسی مهاجرت", "has-pending-model-changes", "دستوری که می‌گوید مدل با مهاجرت هم‌خوان است یا نه.", "جلوگیری از خطای تولید «ستون وجود ندارد».", "ms_ef"),
  ("هشدار به‌عنوان خطا", "TreatWarningsAsErrors", "هر هشدار کامپایلر، بیلد را می‌شکند.", "هشدارها در تیم‌های شلوغ، همیشه نادیده گرفته می‌شوند.", "ms_net10")
 ],
 "applied_rules": [
  ("R-25", "قانون وابستگی، نبود setter عمومی و نام‌گذاری هندلرها با ۸ تست Reflection قفل شده است", None),
  ("R-01", "نام‌گذاری و زبان در تست‌ها و مستندات یکدست است (فارسی دامنه، شناسه‌ی انگلیسی)", None),
  ("R-02", "تست معماری مستقیماً بررسی می‌کند که Domain/Application به EF و AspNetCore وابسته نیستند", None),
  ("R-04", "تست کاهش موجودی، مرز Aggregate/BC را در عمل می‌آزماید (کاتالوگ جداست)", None),
  ("R-16", "کاهش موجودی در تست یکپارچه، با رویداد یکپارچه و idempotency انجام می‌شود", None),
  ("R-24", "کل چرخه‌ی سفارش، بدون زیرساخت برونی جز SQLite، در ۱۰۵ تست پوشش داده شده است", None)
 ],
 "topics": [
  ("arch", "🏛", "تست معماری: قفل کردن مرزها", "Reflection در برابر NetArchTest",
   "<p>هر قانون معماری که در README نوشته می‌شود، باید یک تست مقابلش باشد. وگرنه ماه سوم پروژه، کسی یک <code class='i'>using</code> اضافه می‌کند و مرز می‌شکند.</p>"
   + code_block(S9_ARCH, "tests/AftabShop.ArchitectureTests/ArchitectureRuleTests.cs")
   + table(["تست", "چه چیزی را قفل می‌کند"], [
      ["هسته به هیچ پروژه‌ای وابسته نیست", "SharedKernel مستقل است"],
      ["دامنه به Application/Infrastructure وابسته نیست", "دامنه بی‌طرف از فناوری"],
      ["Application به Infrastructure/API وابسته نیست", "جهت وابستگی یک‌طرفه"],
      ["کاتالوگ به دامنه/زیرساخت سفارش وابسته نیست", "جدایی دو Bounded Context"],
      ["تنها Integration هر دو طرف را می‌بیند", "مرز ACL"],
      ["Aggregateها <code>sealed</code> و بدون setter عمومی", "کپسوله‌سازی مدل"],
      ["الگوی نام‌گذاری هندلرها", "یکدستی قابل پیش‌بینی"]
     ])
   + callout("good", "چرا بدون NetArchTest؟",
     "<p>همان قواعد با ۱۵۰ خط Reflection خوانا نوشته می‌شوند و وابستگی اضافه تحمیل نمی‌کنند. برای پروژه‌های بزرگ‌تر، NetArchTest یا ArchUnitNET گزینه‌های خوبی هستند — این‌جا انتخاب با آگاهی بوده است، نه از سر تنبلی.</p>")
  ),
  ("integration", "🕸", "تست یکپارچه‌ی واقعی", "برنامه‌ی واقعی، دیتابیس واقعی",
   "<p>وسوسه: استفاده از InMemory provider. مشکل: رفتار SQLite (محدودیت نوع، قید یکتا، Transaction) را شبیه‌سازی نمی‌کند و اعتماد کاذب می‌دهد.</p>"
   + code_block(S9_API, "tests/AftabShop.Api.Tests/ApiFactory.cs · OrderApiTests.cs")
   + table(["تست", "چه چیزی را می‌گیرد که تست واحد نمی‌گیرد"], [
      ["<code>GET /health</code>", "سیم‌کشی پایه و شروع برنامه"],
      ["چرخه‌ی کامل سفارش", "مهاجرت‌ها، DI، هندلرها، Outbox، کاتالوگ"],
      ["<code>400</code> برای <code>quantity=0</code>", "اعتبارسنجی و نگاشت به HTTP"],
      ["<code>404</code> برای شناسه‌ی ناموجود", "مسیر NotFound"],
      ["<code>409</code> برای ثبت سفارش خالی", "کد خطای دامنه تا لبه‌ی HTTP"],
      ["کاهش موجودی پس از انتشار", "Outbox + idempotency + دو دیتابیس"]
     ])
  ),
  ("delivery", "🚢", "تحویل: از کد تا اجرا", "Docker و CI",
   "<p>پروژه‌ای که فقط روی ماشین سازنده‌اش اجرا می‌شود، پروژه‌ی کامل نیست. این‌جا سه فایل، این شکاف را می‌بندند.</p>"
   + code_block(S9_DOCKER, "Dockerfile")
   + code_block(S9_CI, ".github/workflows/ci.yml")
   + table(["فرمان", "کارکرد"], [
      ["<code>dotnet test</code>", "۱۰۵ تست در ۶ پروژه"],
      ["<code>docker compose up --build</code>", "سرویس روی <code>localhost:5080</code>"],
      ["<code>docker build -t aftabshop-api .</code>", "تصویر نهایی با کاربر غیر root"],
      ["<code>dotnet ef migrations has-pending-model-changes</code>", "هم‌خوانی مدل و مهاجرت"]
     ])
   + callout("warn", "بخشنده‌ترین گام CI",
     "<p>گام <code class='i'>has-pending-model-changes</code> جلوی رایج‌ترین باگ انتشار را می‌گیرد: کسی پراپرتی اضافه می‌کند و مهاجرت نمی‌سازد. برنامه در تست‌ها کار می‌کند (چون دیتابیس از نو ساخته می‌شود)، اما در تولید روی دیتابیس موجود می‌شکند.</p>")
  ),
  ("soul", "🧠", "جمع‌بندی دوره", "DDD = مدیریت مرز",
   "<p>در نُه مرحله، الگوهای زیادی دیدیم: Aggregate، Value Object، Repository، Domain Event، Outbox، ACL. اما همه‌ی این‌ها یک ایده‌ی واحد را دنبال می‌کنند:</p>"
   + callout("good", "جمله‌ی آخر",
     "<p><b>DDD مدیریت مرز است</b>: مرز داده، مرز معنا، مرز تراکنش، مرز تغییر. هر جا مرزی شکسته شود، مدل آنمیک می‌شود، قاعده‌ها تکرار می‌شوند و داده ناسازگار می‌شود. هر جا مرز درست باشد، بقیه‌ی الگوها فقط جزئیات‌اند.</p>")
   + table(["مرحله", "مرزی که ساخته شد"], [
      ["۰۱", "مرز Aggregate و ناوردا"],
      ["۰۲", "مرز قاعده و سیاست"],
      ["۰۳", "مرز اپلیکیشن و دامنه"],
      ["۰۴", "مرز مدل و دیتابیس"],
      ["۰۵", "مرز دامنه و HTTP"],
      ["۰۶", "مرز خواندن و نوشتن"],
      ["۰۷", "مرز تراکنش و پیام"],
      ["۰۸", "مرز Bounded Context"],
      ["۰۹", "مرز معماری و تغییر آینده"]
     ])
  )
 ],
 "files": """stages/09-testing-and-delivery/
├─ tests/AftabShop.ArchitectureTests/
│  └─ ArchitectureRuleTests.cs        ← ۸ تست Reflection
├─ tests/AftabShop.Api.Tests/
│  ├─ ApiFactory.cs                   ← WebApplicationFactory + دو DB موقت
│  └─ OrderApiTests.cs                ← ۶ تست انتها-به-انتها
├─ Dockerfile                         ← چندمرحله‌ای، USER app، HEALTHCHECK
├─ .dockerignore
├─ docker-compose.yml                 ← یک فرمان برای اجرا
├─ .github/workflows/ci.yml           ← build + test + migration guard + docker build
├─ AftabShop.slnx
├─ Directory.Build.props              ← Nullable، تحلیل هشدارها
└─ global.json                        ← SDK 10.0.40x""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۱۰۵ تست سبز (۴۵ دامنه، ۱۸ اپلیکیشن، ۱۴ زیرساخت، ۱۴ کاتالوگ، ۸ معماری، ۶ API).",
  "حذف یک ارجاع به EF از پروژه‌ی Domain، تست معماری را قرمز می‌کند (آزمون واقعی تست!).",
  "افزودن setter عمومی به <code class='i'>Order</code> تست را قرمز می‌کند.",
  "<code class='i'>docker compose up --build</code> سرویس را روی ۵۰۸۰ بالا می‌آورد و <code class='i'>/health</code> پاسخ می‌دهد.",
  "<code class='i'>has-pending-model-changes</code> برای هر دو DbContext «No changes» می‌دهد.",
  "بیلد با <code class='i'>/p:TreatWarningsAsErrors=true</code> بدون هشدار سبز است."
 ],
 "pitfalls": [
  "<b>تست معماری تعارفی</b>: تستی که چیزی را که مهم است نمی‌سنجد (مثلاً فقط یک اسمبلی).",
  "<b>InMemory provider برای تست یکپارچه</b>: اعتماد کاذب؛ رفتار دیتابیس واقعی را نمی‌بیند.",
  "<b>دیتابیس مشترک بین تست‌ها</b>: تست‌ها با هم تداخل می‌کنند و ترتیب اجرا مهم می‌شود.",
  "<b>اجرای کانتینر با root</b>: سطح حمله‌ی بی‌دلیل بزرگ.",
  "<b>CI بدون بررسی مهاجرت</b>: باگ «ستون وجود ندارد» در تولید.",
  "<b>تست‌های کند</b>: اگر تست‌ها دقیقه‌ها طول بکشند، کسی اجرایشان نمی‌کند."
 ],
 "refs": ["netarch", "ms_inttest", "ms_ef", "ms_net10", "ms_minimal", "evans", "vernon", "xunit"]
})

# ---------------------------------------------------------------- stage 10 snippets
S10_REPO = """/// <summary>قرارداد مخزن کالا — فقط برای Aggregate Root، بدون IQueryable.</summary>
public interface IProductRepository
{
    Task<Product?> FindAsync(ProductId id, CancellationToken cancellationToken = default);

    /// قاعده‌ی یکتایی در دامنه است، ولی «چگونه پرسیده شود» کار مخزن است.
    Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default);

    Task AddAsync(Product product, CancellationToken cancellationToken = default);
}"""

S10_HANDLER = """public sealed record RegisterProductCommand(
    string Sku, string Title, decimal PriceAmount, string CurrencyCode, int InitialStock) : ICommand<Result<Guid>>;

public sealed class RegisterProductHandler(
    IProductRepository repository, ICatalogUnitOfWork unitOfWork, TimeProvider clock)
    : ICommandHandler<RegisterProductCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(RegisterProductCommand command, CancellationToken cancellationToken = default)
        => DomainErrorMapper.TryAsync(async () =>
        {
            var price = CatalogPrice.Create(command.PriceAmount, command.CurrencyCode);
            var sku = command.Sku.Trim().ToUpperInvariant();

            if (await repository.ExistsBySkuAsync(sku, cancellationToken))
                return Result.Failure<Guid>(ProductErrors.DuplicateSku(sku));

            var product = Product.Register(sku, command.Title, price, command.InitialStock, clock.GetUtcNow());

            await repository.AddAsync(product, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(product.Id.Value);
        });
}"""

S10_PRODUCT = """/// مرحله ۱۰: قاعده‌ی تازه — واحد پول کالا پس از ثبت عوض نمی‌شود.
public void ChangePrice(CatalogPrice price, DateTimeOffset now)
{
    Guard.NotNull(price, nameof(price));

    if (!string.Equals(Price.CurrencyCode, price.CurrencyCode, StringComparison.OrdinalIgnoreCase))
        throw new BusinessRuleViolationException(
            "product.currency_immutable",
            $"واحد پول کالا ({Price.CurrencyCode}) قابل تغییر نیست؛ برای واحد پول دیگر کالای جدید ثبت کنید.");

    if (Price == price) return;

    Price = price;
    Raise(new PriceChangedDomainEvent(Id, price.Amount, price.CurrencyCode, now));
}

/// شارژ انبار: خطاها از InvalidOperationException به استثناهای دامنه منتقل شدند
/// تا در API به ۴۰۰/۴۰۹ ترجمه شوند، نه ۵۰۰.
public void Restock(int quantity, DateTimeOffset now)
{
    if (quantity is < 1 or > MaxRestockPerOperation)
        throw new InvariantViolationException("stock.restock_range", "...");

    if (AvailableStock + quantity > MaxStock)
        throw new BusinessRuleViolationException("stock.overflow", "...");

    AvailableStock += quantity;
    Raise(new StockReservedDomainEvent(Id, -quantity, AvailableStock, now));
}"""

S10_UOW = """public sealed class EfCatalogUnitOfWork(
    CatalogDbContext dbContext, IDomainEventPublisher domainEventPublisher, ILogger<EfCatalogUnitOfWork> logger)
    : ICatalogUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // رویدادها را قبل از Save جمع می‌کنیم؛ چون پس از Save موجودیت‌ها پاک می‌شوند.
        var domainEvents = dbContext.ChangeTracker.Entries<Product>()
            .Select(entry => entry.Entity)
            .OfType<IHasDomainEvents>()
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        var affectedRows = await dbContext.SaveChangesAsync(cancellationToken);

        if (domainEvents.Count > 0)
            await domainEventPublisher.PublishAsync(domainEvents, cancellationToken);   // پس از ذخیره

        foreach (var entry in dbContext.ChangeTracker.Entries<Product>())
            entry.Entity.ClearDomainEvents();

        return affectedRows;
    }
}"""

S10_AUTH = """// ۵) احراز هویت JWT + مجوز نقش‌محور
var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
{
    // در تولید، برنامه بدون کلید بالا نمی‌آید: fail fast بهتر از اجرای ناامن است.
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException("Auth:SigningKey تنظیم نشده است؛ ...");

    jwtOptions.SigningKey = "aftabshop-development-only-signing-key-32bytes!";
}

if (Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32)
    throw new InvalidOperationException("Auth:SigningKey باید حداقل ۳۲ بایت (۲۵۶ بیت) باشد.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,      ValidIssuer = jwtOptions.Issuer,
        ValidateAudience = true,    ValidAudience = jwtOptions.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
        ValidateLifetime = true,               // توکن منقضی، مرده است
        ClockSkew = TimeSpan.FromSeconds(30),  // تحمل کوچک برای اختلاف ساعت
        RoleClaimType = ClaimTypes.Role,
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy(CatalogEndpoints.AdminPolicy, policy => policy.RequireRole("Admin")));

app.UseAuthentication();   // اول شناخت هویت
app.UseAuthorization();    // بعد تصمیم مجوز"""

S10_ENDPOINTS = """// ProductAdminEndpoints.cs — همه‌ی نوشتن‌ها زیر یک مسیر جدا، با یک سیاست
var admin = app.MapGroup("/api/admin/products")
    .WithTags("مدیریت کاتالوگ")
    .RequireAuthorization(AuthorizationPolicies.Admin);   // "Admin"

admin.MapPost("/", async (
        RegisterProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
    {
        var result = await catalogApi.RegisterAsync(
            new RegisterProductInput(request.Sku, request.Title, request.PriceAmount,
                request.CurrencyCode, request.InitialStock),
            cancellationToken);

        return result.ToHttpResult(productId => Results.Created($"/api/admin/products/{productId}", new { productId }));
    })
    .WithName("RegisterProduct");

admin.MapPost("/{productId:guid}/restock", async (
        Guid productId, RestockProductRequest request, ICatalogApi catalogApi, CancellationToken cancellationToken) =>
    {
        var result = await catalogApi.RestockAsync(productId, request.Quantity, cancellationToken);
        return result.ToHttpResult(availableStock => Results.Ok(new { productId, availableStock }));
    })
    .WithName("RestockProduct");

// CatalogEndpoints.cs — خواندن، عمومی و بدون توکن
var catalog = app.MapGroup("/api/products").WithTags("کاتالوگ");
catalog.MapGet("/", ...).AllowAnonymous();"""

S10_TESTHOST = """foreach (var type in typeof(ICatalogUnitOfWork).Assembly.GetTypes()
             .Where(type => type is { IsClass: true, IsAbstract: false } && !type.IsGenericTypeDefinition))
{
    foreach (var serviceType in type.GetInterfaces().Where(IsPipelineContract))
        services.AddScoped(serviceType, type);        // همان اسکن DI واقعی
}

[Fact]
public async Task رویدادهای_دامنه_پس_از_ذخیره_منتشر_و_سپس_پاک_می‌شوند()
{
    using var host = new CatalogTestHost();
    var productId = await host.SeedProductAsync();
    Assert.Single(host.Publisher.Published.OfType<ProductRegisteredDomainEvent>());

    await host.Api.ChangePriceAsync(productId, 500_000m, "IRR");
    await host.Api.DeactivateAsync(productId);

    Assert.Single(host.Publisher.Published.OfType<PriceChangedDomainEvent>());
    Assert.Single(host.Publisher.Published.OfType<ProductDeactivatedDomainEvent>());
}"""

S10_SECURITY = """[Theory]
[InlineData("Admin",    HttpStatusCode.Created)]
[InlineData("Customer", HttpStatusCode.Forbidden)]
public async Task فقط_مدیر_می_تواند_کالا_ثبت_کند(string role, HttpStatusCode expected)
{
    var client = CreateClient(await GetTokenAsync(role));

    var response = await client.PostAsJsonAsync("/api/admin/products", NewProduct($"SEC-{Guid.NewGuid():N}"[..12]));

    Assert.Equal(expected, response.StatusCode);
}

[Fact]
public async Task بدون_توکن_۴۰۱_و_با_توکن_منقضی_هم_۴۰۱()
{
    var anonymous = CreateClient(token: null);
    Assert.Equal(HttpStatusCode.Unauthorized,
        (await anonymous.PostAsJsonAsync("/api/admin/products", NewProduct("SEC-ANON"))).StatusCode);

    var options = factory.Services.GetRequiredService<IOptions<JwtOptions>>().Value;
    var expired = CreateToken(options.SigningKey, DateTime.UtcNow.AddMinutes(-10));

    Assert.Equal(HttpStatusCode.Unauthorized,
        (await CreateClient(expired).PostAsJsonAsync("/api/admin/products", NewProduct("SEC-OLD"))).StatusCode);
}"""

STAGES.append({
 "n": "10", "num": "۱۰", "slug": "catalog-management", "folder": "10-catalog-management",
 "title": "مدیریت کاتالوگ و محصولات", "focus": "Product Commands · Repository · JWT + Admin Policy",
 "accent": "#0ea5e9", "accent2": "#6366f1",
 "tagline": "مدل کامل بود، اما راه ورود نداشت: هیچ‌کس نمی‌توانست کالایی ثبت کند یا قیمتش را عوض کند. این مرحله «سمت نوشتن» کاتالوگ را می‌سازد و آن را با یک مرز امنیتی واقعی — JWT و سیاست نقش Admin — باز می‌کند.",
 "stats": [("۱۳۵", "تست خودکار"), ("۶", "فرمان مدیریتی"), ("۹", "پایانه‌ی کاتالوگ"), ("۱", "سیاست امنیتی")],
 "overview": [
  "در پایان مرحله ۰۹ پروژه ۱۰۵ تست سبز داشت و هیچ‌کس نمی‌توانست موجودی یک کتاب را یک عدد زیاد کند. علتش روشن است: کاتالوگ فقط <b>قرارداد خواندن</b> داشت. <code class='i'>Product</code> کامل بود، ولی هیچ فرمانی، هیچ مخزنی و هیچ پایانه‌ای به آن نمی‌رسید. Aggregate‌ای که use case ندارد، کد مرده‌ی گران‌قیمت است.",
  "این مرحله ابتدا <b>سمت نوشتن</b> را کامل می‌کند: <code class='i'>IProductRepository</code>، <code class='i'>ICatalogUnitOfWork</code>، شش فرمان با اعتبارسنج و کد خطای ماشین‌خوان، و دو رویداد دامنه‌ی درست به‌جای یک رویداد تقلبی. سپس شکاف دوم را می‌بندد: بدون احراز هویت، «مدیریت محصول» یعنی هر کسی با <code class='i'>curl</code> می‌تواند قیمت‌ها را عوض کند.",
  "مرز امنیتی با <b>JWT و سیاست <code class='i'>Admin</code></b> ساخته می‌شود: خواندن عمومی می‌ماند، نوشتن به نقش مدیر محدود می‌شود، و پایانه‌ی صدور توکن توسعه <b>فقط در محیط Development</b> سیم‌کشی می‌شود. نتیجه: ۱۳۵ تست سبز، از ناوردای دامنه تا ۴۰۱/۴۰۳/۴۰۹ در لبه‌ی HTTP."
 ],
 "built": [
  "<b><code class='i'>Domain/Product.cs</code></b>: ناورداهای تازه (طول کد کالا، سقف انبار ۱٬۰۰۰٬۰۰۰، تغییرناپذیری واحد پول) + <code class='i'>ChangeTitle</code>, <code class='i'>Activate</code>, <code class='i'>Deactivate(now)</code> که تکرارش بی‌اثر است.",
  "<b>رویدادهای درست:</b> <code class='i'>ProductRegisteredDomainEvent</code> جای <code class='i'>StockReservedDomainEvent(…, 0, …)</code> تقلبی، و <code class='i'>ProductDeactivatedDomainEvent</code>.",
  "<b><code class='i'>IProductRepository</code> + <code class='i'>EfProductRepository</code></b>: سه متد معنادار، بدون افشای <code class='i'>IQueryable</code>.",
  "<b><code class='i'>ICatalogUnitOfWork</code> + <code class='i'>EfCatalogUnitOfWork</code></b>: ذخیره، بعد انتشار رویداد دامنه، بعد پاک‌سازی — بدون Outbox و با دلیل مستند.",
  "<b>۶ فرمان مدیریتی</b>: ثبت، تغییر قیمت، تغییر عنوان، شارژ انبار، خروج از فروش، بازگشت به فروش — هر کدام با <code class='i'>IRequestValidator</code> و کد خطای یکتا.",
  "<b><code class='i'>ICatalogApi</code> نوشتنی</b>: قرارداد عمومی ماژول حالا با <code class='i'>Result</code> کار می‌کند تا لبه‌ی HTTP بدون <code class='i'>try/catch</code> پاسخ بسازد.",
  "<b>احراز هویت JWT</b>: <code class='i'>JwtOptions</code>, <code class='i'>JwtTokenService</code>, <code class='i'>AddJwtBearer</code>, سیاست <code class='i'>Admin</code> و پایانه‌ی <code class='i'>/api/auth/dev-token</code> فقط برای Development.",
  "<b>۹ پایانه‌ی کاتالوگ</b>: سه پایانه‌ی خواندن عمومی (فهرست، جزئیات، موجودی) و شش پایانه‌ی مدیریتی در گروه <code class='i'>RequireAuthorization(\"Admin\")</code>.",
  "<b>۲۷ تست تازه</b>: کاتالوگ ۱۴ → ۳۴، API ۶ → ۱۶ (۴۰۱ بدون توکن، ۴۰۳ با نقش مشتری، ۴۰۱ با توکن جعلی و منقضی)."
 ],
 "keywords": [
  ("سمت نوشتن", "Write Side", "فرمان‌هایی که مدل را تغییر می‌دهند؛ مکمل مسیر خواندن.", "قابلیت، یعنی فرمان + مرز + مجوز + تست.", "vernon"),
  ("فرمان", "Command", "قصد تغییر وضعیت، همراه با اعتبارسنج شکل ورودی.", "بدون Command، Aggregate فقط یک نمایش است.", "fowler_cqrs"),
  ("مخزن کالا", "IProductRepository", "قرارداد دامنه برای بارگذاری و افزودن Aggregate کالا.", "دامنه می‌گوید «چه می‌خواهم»، زیرساخت می‌گوید «چگونه».", "vernon"),
  ("واحد کار کاتالوگ", "ICatalogUnitOfWork", "مرز تراکنش و انتشار رویداد، مخصوص همین BC.", "هر BC، مرز تراکنش خودش را دارد.", "richardson_dbper"),
  ("ناوردا", "Invariant", "قاعده‌ای که در هر لحظه باید برقرار باشد (سقف انبار، یکتایی کد).", "ناوردا در دامنه، شکل ورودی در اعتبارسنج.", "evans"),
  ("تعارض", "Conflict (409)", "شکستن قاعده‌ی کسب‌وکار به‌خاطر وضعیت فعلی.", "«موجودی از سقف بیشتر می‌شود» خطای کاربر است، نه خطای سرور.", "khorikov"),
  ("توکن دسترسی", "Access Token (JWT)", "توکن امضاشده با هویت، نقش و انقضا.", "کلید ثابت هویت ندارد؛ توکن دارد.", "rfc7519"),
  ("سیاست مجوز", "Authorization Policy", "قاعده‌ی دسترسی به‌صورت یک نام (مثل Admin).", "تصمیم دسترسی یک‌جا، نه در هر پایانه.", "ms_auth"),
  ("نقش", "Role Claim", "ادعای امضاشده در توکن که نقش کاربر را می‌گوید.", "نقش را نمی‌توان با پارامتر درخواست جعل کرد.", "ms_jwtbearer"),
  ("شکست سریع", "Fail Fast", "برنامه در Production بدون کلید امضا بالا نمی‌آید.", "اجرای ناامن، بدتر از اجرا نشدن است.", "ms_di")
 ],
 "applied_rules": [
  ("R-01", "زبان فراگیر: Deactivate / Activate / Restock — نه SetActive(false)", None),
  ("R-03", "همه‌ی گذارها متد Aggregate‌اند؛ هندلر فقط بارگذاری، تصمیم، ذخیره", None),
  ("R-08", "ناورداهای تازه: سقف انبار، طول کد کالا، یکتایی SKU، تغییرناپذیری واحد پول", None),
  ("R-11", "IProductRepository فقط برای Aggregate Root، نه برای اجزای درونی", None),
  ("R-12", "FindAsync / ExistsBySkuAsync / AddAsync — بدون افشای IQueryable", None),
  ("R-14", "رویداد دامنه‌ی کاتالوگ درون‌پروسه‌ای می‌ماند؛ رویداد یکپارچه جای دیگری است", None),
  ("R-17", "«واحد پول عوض نمی‌شود» در Product است، نه در Handler", None),
  ("R-19", "پایانه‌ها فقط ICatalogApi را می‌بینند؛ Commandها در ماژول می‌مانند", None),
  ("R-22", "خطاهای قابل انتظار با Result تا لبه‌ی HTTP: ۴۰۴/۴۰۹ به‌جای try/catch", None),
  ("R-23", "TimeProvider در همه‌ی هندلرهای تازه؛ تست‌ها با ساعت ثابت", None),
  ("R-24", "۳ تست دامنه‌ی تازه بدون دیتابیس و بدون DI", None),
  ("R-25", "مرز امنیتی و مرز ماژول با ۵۰ تست کاتالوگ/API قفل شده است", None)
 ],
 "topics": [
  ("write", "✍️", "مدل کامل، بدون راه ورود", "از ناوردا تا فرمان",
   "<p>مرحله ۰۸ کاتالوگ را به یک BC مستقل تبدیل کرد، اما فقط درِ خواندن داشت. بستن این شکاف سه تصمیم دارد: فرمان‌ها درون ماژول بمانند، مخزن فقط برای Aggregate Root باشد، و واحد کار، مرز انتشار رویداد را نگه دارد.</p>"
   + code_block(S10_REPO, "src/AftabShop.Catalog/Domain/IProductRepository.cs")
   + code_block(S10_HANDLER, "src/AftabShop.Catalog/Application/Products/RegisterProduct/RegisterProduct.cs")
   + table(["تصمیم", "چرا"], [
      ["فرمان داخل ماژول", "قرارداد عمومی پایدار می‌ماند؛ جزئیات آزادانه تغییر می‌کند"],
      ["مخزن بدون <code>IQueryable</code>", "مدل دامنه به مدل دیتابیس گره نمی‌خورد"],
      ["یکتایی SKU در دامنه/use case", "«چگونه پرسیده شود» کار مخزن است، «که یکتاست» کار دامنه"],
      ["<code>Result</code> در قرارداد عمومی", "لبه‌ی HTTP بدون استثنا و بدون دانش دامنه پاسخ می‌سازد"]
     ])
   + callout("good", "بدهی پرداخت‌شده",
     "<p><code class='i'>Restock</code> قبلاً <code class='i'>InvalidOperationException</code> پرتاب می‌کرد؛ هیچ نگاشتی به <code class='i'>Error</code> نداشت، پس در API به <b>۵۰۰</b> تبدیل می‌شد. حالا <code class='i'>InvariantViolationException</code> ⇒ ۴۰۰ و <code class='i'>BusinessRuleViolationException</code> ⇒ ۴۰۹.</p>")
  ),
  ("invariants", "🧱", "ناورداهای تازه و قاعده‌ی تغییرناپذیری واحد پول", "قاعده در دامنه، نه در Handler",
   "<p>هر قاعده‌ای که به <b>وضعیت فعلی</b> Aggregate وابسته است، جای‌اش دامنه است. اعتبارسنج لایه‌ی اپلیکیشن فقط شکل ورودی را می‌بیند (منفی نبودن، سه‌حرفی بودن کد پول).</p>"
   + code_block(S10_PRODUCT, "src/AftabShop.Catalog/Domain/Product.cs")
   + table(["کد خطا", "نوع استثنا", "HTTP"], [
      ["<code>stock.restock_range</code>", "InvariantViolationException", "۴۰۰"],
      ["<code>stock.overflow</code>", "BusinessRuleViolationException", "۴۰۹"],
      ["<code>product.currency_immutable</code>", "BusinessRuleViolationException", "۴۰۹"],
      ["<code>product.sku_exists</code>", "Error.Conflict", "۴۰۹"],
      ["<code>product.not_found</code>", "Error.NotFound", "۴۰۴"]
     ])
   + callout("warn", "چرا واحد پول تغییر نمی‌کند؟",
     "<p>سفارش‌های قبلی با قیمت و واحد پول قدیم ثبت شده‌اند. عوض‌کردن واحد پول یعنی بازنویسی تاریخ. در DDD این یک ناوردای Aggregate است، نه یک تصمیم UI: برای واحد پول دیگر، کالای جدید ثبت می‌شود.</p>")
  ),
  ("uow", "🔁", "واحد کار کاتالوگ: ذخیره، بعد انتشار", "و چرا این‌جا Outbox نداریم",
   "<p>الگوی مرحله ۰۴ تکرار می‌شود، با یک تفاوت آگاهانه: این‌جا Outbox نیست. دلیلش پیامد است، نه تنبلی — از دست رفتن «تغییر قیمت» با از دست رفتن «سفارش ثبت‌شده» یکی نیست.</p>"
   + code_block(S10_UOW, "src/AftabShop.Catalog/Persistence/EfCatalogUnitOfWork.cs")
   + table(["مرحله", "چه چیزی تضمین می‌شود"], [
      ["جمع‌آوری رویدادها پیش از <code>Save</code>", "رویدادهای <code>Save</code> نشده از دست نمی‌روند"],
      ["<code>SaveChanges</code>", "تغییر و رویداد در یک تراکنش می‌مانند"],
      ["انتشار پس از ذخیره", "مصرف‌کننده خبری نمی‌گیرد که ثبت نشده است"],
      ["<code>ClearDomainEvents</code>", "ذخیره‌ی بعدی رویدادهای قدیمی را تکرار نمی‌کند"]
     ])
   + callout("info", "درس اصلی",
     "<p>الگو را در هر مرزی که سود دارد تکرار می‌کنیم؛ یک «الگوی مرکزی مشترک» نمی‌سازیم که همه‌ی BCها به آن وابسته شوند. اگر روزی BC دیگری به تغییر قیمت وابسته شد، همان جدول Outbox و همان At-least-once این‌جا هم تکرار می‌شود.</p>")
  ),
  ("auth", "🔐", "JWT و سیاست نقش Admin", "چرا کلید ثابت در هدر کافی نیست",
   "<p>بدون احراز هویت، «مدیریت محصول» یعنی هر کسی با <code class='i'>curl</code> قیمت‌ها را عوض می‌کند. کلید ثابت در هدر هویت ندارد: نمی‌فهمیم چه کسی، با چه نقشی، تا کِی.</p>"
   + code_block(S10_AUTH, "src/AftabShop.Api/Program.cs")
   + table(["کلید ثابت در هدر", "JWT"], [
      ["هویت معلوم نیست", "هویت (<code>sub</code>, <code>name</code>) همراه توکن است"],
      ["نقش، پارامتر درخواست است", "نقش، ادعای امضاشده است"],
      ["لغو = عوض‌کردن کلید و شکستن همه", "انقضا (<code>exp</code>) بخشی از اعتبارسنجی است"],
      ["نیاز به مقایسه‌ی مکرر با دیتابیس", "بی‌حالت (stateless) و بدون I/O"]
     ])
   + code_block(S10_ENDPOINTS, "src/AftabShop.Api/Endpoints/CatalogEndpoints.cs")
   + callout("warn", "پایانه‌ی توکن توسعه",
     "<p><code class='i'>POST /api/auth/dev-token</code> با هدر <code class='i'>X-Dev-Key</code> توکن می‌دهد. برای آموزش و تست لازم است، ولی در تولید یعنی «هر کسی می‌تواند Admin شود». به همین دلیل سیم‌کشی‌اش مشروط به <code class='i'>IsDevelopment()</code> است و کلیدش در <code class='i'>appsettings.Development.json</code> می‌نشیند، نه در کد. در تولید، IdP واقعی جای <code class='i'>JwtTokenService</code> را می‌گیرد.</p>")
  ),
  ("endpoints", "🚏", "پایانه‌های مدیریتی", "مسیر، متد و کد وضعیت",
   "<p>خواندن عمومی می‌ماند، نوشتن محدود به نقش مدیر می‌شود — و از نسخه‌ی بازبینی‌شده، مسیرها هم جدا شده‌اند: <code class='i'>/api/products</code> برای خواندن، <code class='i'>/api/admin/products</code> برای نوشتن. سه انتخاب طراحی که ارزش توضیح دارند: مسیر جدا (مرز امنیتی از URL خوانا می‌شود)، <code class='i'>PATCH</code> به‌جای <code class='i'>PUT</code>، و <code class='i'>POST …/deactivate</code> به‌جای <code class='i'>PATCH { isActive }</code>.</p>"
   + table(["متد و مسیر", "دسترسی", "موفق", "خطا"], [
      ["<code>GET /api/products</code>", "عمومی", "۲۰۰", "—"],
      ["<code>GET /api/products/{id}</code>", "عمومی", "۲۰۰", "۴۰۴"],
      ["<code>GET /api/products/{id}/stock</code>", "عمومی", "۲۰۰", "—"],
      ["<code>GET /api/admin/products</code>", "Admin", "۲۰۰", "۴۰۱/۴۰۳"],
      ["<code>GET /api/admin/products/{id}</code>", "Admin", "۲۰۰", "۴۰۱/۴۰۳، ۴۰۴"],
      ["<code>POST /api/admin/products</code>", "Admin", "۲۰۱ + Location", "۴۰۰، ۴۰۹"],
      ["<code>PATCH /api/admin/products/{id}</code>", "Admin", "۲۰۴", "۴۰۰، ۴۰۴، ۴۰۹"],
      ["<code>POST /api/admin/products/{id}/restock</code>", "Admin", "۲۰۰", "۴۰۰، ۴۰۴، ۴۰۹"],
      ["<code>POST /api/admin/products/{id}/deactivate</code>", "Admin", "۲۰۴", "۴۰۴"],
     ])
   + callout("good", "چرا گذار، نه پرچم؟",
     "<p><code class='i'>isActive: false</code> یک پرچم است؛ <code class='i'>deactivate</code> یک قصد کسب‌وکار با مجوز، پیامد و رویداد جداگانه. همان درس مرحله ۰۳ درباره‌ی وضعیت سفارش، این‌بار روی کالا.</p>")
  ),
  ("tests", "🧪", "تست‌ها: ۱۰۵ → ۱۳۵", "از ناوردا تا مرز امنیتی",
   "<p>تست هندلر با <code class='i'>new RegisterProductHandler(fakeRepo, fakeUow)</code> زنجیره را نمی‌آزماید: اگر هندلر در DI ثبت نشود، همه سبز می‌مانند و برنامه در اجرا می‌شکند. پس بستر تست، همان اسکن DI واقعی را تکرار می‌کند.</p>"
   + code_block(S10_TESTHOST, "tests/AftabShop.Catalog.Tests/CatalogTestHost.cs · ProductManagementTests.cs")
   + code_block(S10_SECURITY, "tests/AftabShop.Api.Tests/ProductAdminApiTests.cs")
   + table(["پروژه", "قبل", "بعد"], [
      ["<code>AftabShop.Catalog.Tests</code>", "۱۴", "<b>۳۴</b>"],
      ["<code>AftabShop.Api.Tests</code>", "۶", "<b>۱۶</b>"],
      ["مجموع", "۱۰۵", "<b>۱۳۵</b>"]
     ])
   + callout("warn", "دو تست شکننده که اصلاح شدند",
     "<p><b>۱)</b> تست موجودی به ترتیب اجرا وابسته بود؛ حالا کالای اختصاصی خودش را می‌سازد. "
     "<b>۲)</b> کشف مهم‌تر: <code class='i'>Program</code> تنظیمات را پیش از <code class='i'>ConfigureAppConfiguration</code> کارخانه‌ی تست می‌خواند، "
     "پس تست‌ها روی فایل <code class='i'>aftabshop-catalog.db</code> در پوشه‌ی <code class='i'>bin</code> اجرا می‌شدند و داده‌ی اجرای قبلی می‌ماند. "
     "راه‌حل، همان راه‌حل تولید است: متغیر محیطی (<code class='i'>ConnectionStrings__…</code>, <code class='i'>Auth__…</code>) + یک Collection با یک کارخانه‌ی مشترک.</p>")
   + callout("info", "دو قاعده‌ی بین‌BC که در تست لو رفتند",
     "<p>دامنه‌ی سفارش قالب کد کالا را <code class='i'>ABK-####</code> می‌خواهد و حداقل مبلغ سفارش دارد؛ کاتالوگ هیچ‌کدام را نمی‌داند. "
     "کالایی که در کاتالوگ معتبر است می‌تواند در سبد خرید رد شود — این باگ نیست؛ تفاوت مدل‌ها در دو Bounded Context است و ACL دقیقاً همین‌جا خودش را نشان می‌دهد.</p>")
  ),
  ("wrap", "🎯", "جمع‌بندی: قابلیت = فرمان + مرز + مجوز + تست", "مرحله ۱۰ چه چیزی را واقعاً کامل کرد",
   "<p>این مرحله الگوی تازه‌ای به معماری اضافه نکرد؛ آن را <b>کامل</b> کرد. دامنه‌ای که فرمان ندارد، مرز امنیتی ندارد و تست ندارد، در نمودار زیباست و در عمل بی‌فایده.</p>"
   + table(["قبلاً", "الان"], [
      ["<code>ICatalogApi</code> فقط خواندن", "خواندن + شش فرمان نوشتن با <code>Result</code>"],
      ["بدون <code>IProductRepository</code>", "مخزن + واحد کار مستقل ماژول"],
      ["<code>InvalidOperationException</code> در Restock", "استثناهای دامنه با کد ماشین‌خوان ⇒ ۴۰۰/۴۰۹"],
      ["رویداد تقلبی <code>StockReserved(…, 0, …)</code>", "<code>ProductRegistered</code> / <code>ProductDeactivated</code>"],
      ["پایانه‌های مدیریتی: هیچ", "شش پایانه با JWT + سیاست Admin"],
      ["۱۰۵ تست", "۱۳۵ تست"]
     ])
   + callout("good", "یک جمله برای بردن",
     "<p><b>قابلیت، یعنی فرمان + مرز + مجوز + تست.</b> اگر یکی از این چهار نباشد، چیزی که ساخته‌اید کد است، نه قابلیت.</p>")
  )
 ],
 "files": """stages/10-catalog-management/
├─ src/AftabShop.Catalog/
│  ├─ Domain/
│  │  ├─ Product.cs                        ← ناورداهای تازه، ChangeTitle، Activate/Deactivate
│  │  ├─ IProductRepository.cs             ← پورت مخزن
│  │  ├─ ICatalogUnitOfWork.cs             ← پورت واحد کار ماژول
│  │  └─ Events/ProductLifecycleEvents.cs  ← ProductRegistered / ProductDeactivated
│  ├─ Application/Products/
│  │  ├─ ProductErrors.cs                  ← خطاهای ماژول با کد یکتا
│  │  ├─ ProductValidators.cs              ← اعتبارسنج شکل ورودی (۴ فرمان)
│  │  ├─ RegisterProduct/ ChangeProductPrice/ ChangeProductTitle/
│  │  ├─ RestockProduct/ ProductActivation/ ← شش فرمان + هندلرها
│  │  └─ ...
│  ├─ Contracts/ICatalogApi.cs             ← قرارداد عمومی، حالا نوشتنی
│  └─ Persistence/
│     ├─ Repositories/EfProductRepository.cs
│     ├─ EfCatalogUnitOfWork.cs            ← ذخیره، بعد انتشار، بعد پاک‌سازی
│     └─ CatalogApi.cs                     ← ترجمه‌ی قرارداد به Command
├─ src/AftabShop.Api/
│  ├─ Auth/JwtOptions.cs · JwtTokenService.cs · AuthEndpoints.cs
│  ├─ Contracts/CatalogContracts.cs        ← DTOهای HTTP
│  ├─ Endpoints/CatalogEndpoints.cs        ← ۳ پایانه‌ی خواندن عمومی
│  ├─ Endpoints/ProductAdminEndpoints.cs   ← ۷ پایانه‌ی مدیریتی (/api/admin/products)
│  ├─ Auth/AuthorizationPolicies.cs        ← نام سیاست‌ها در یک ثابت
│  ├─ Http/ResultHttpExtensions.cs         ← میان‌بر ToProblem
│  └─ Program.cs                           ← AddJwtBearer + سیاست Admin
├─ tests/AftabShop.Catalog.Tests/
│  ├─ CatalogTestHost.cs                   ← DI واقعی + ساعت ثابت + ناشر ثبت‌کننده
│  ├─ ProductTests.cs                      ← ۱۷ تست دامنه (۳ تازه)
│  └─ ProductManagementTests.cs            ← ۱۷ تست use case
├─ tests/AftabShop.Api.Tests/
│  ├─ ApiTestAuth.cs                       ← توکن از مسیر رسمی
│  └─ ProductAdminApiTests.cs              ← ۱۰ تست امنیت و جریان مدیریت
└─ docs/10-catalog-management.md           ← همان مستند، نسخه‌ی متنی""",
 "checks": [
  "<code class='i'>dotnet test</code> → ۱۳۵ تست سبز (۴۵ دامنه، ۱۸ اپلیکیشن، ۱۴ زیرساخت، ۳۴ کاتالوگ، ۸ معماری، ۱۶ API).",
  "<code class='i'>POST /api/admin/products</code> بدون توکن → ۴۰۱؛ با نقش <code class='i'>Customer</code> → ۴۰۳؛ با <code class='i'>Admin</code> → ۲۰۱.",
  "کد کالای تکراری → ۴۰۹ با <code class='i'>code = product.sku_exists</code>.",
  "شارژ انبار بیش از سقف → ۴۰۹ با <code class='i'>code = stock.overflow</code> (نه ۵۰۰).",
  "تغییر واحد پول → ۴۰۹ با <code class='i'>code = product.currency_immutable</code>.",
  "پنج فرمان مدیریتی روی کالای ناموجود → ۴۰۴ با <code class='i'>code = product.not_found</code>.",
  "خروج از فروش: حذف از فهرست عمومی، ماندن در <code class='i'>GET /api/admin/products</code>؛ بازگشت، آن را برمی‌گرداند.",
  "رویدادهای <code class='i'>ProductRegistered</code> و <code class='i'>ProductDeactivated</code> پس از ذخیره منتشر و سپس پاک می‌شوند.",
  "بیلد بدون هشدار (<code class='i'>0 Warning(s)</code>)؛ آسیب‌پذیری گذرای <code class='i'>Microsoft.Bcl.Cryptography</code> با پین صریح بسته شد.",
  "تگ <code class='i'>stage-10</code> روی همین وضعیت."
 ],
 "pitfalls": [
  "<b>فرمان ثبت‌نشده در DI</b>: «هیچ هندلری برای X ثبت نشده است» در زمان اجرا — با اسکن اسمبلی و تست مسیر کامل ببندید.",
  "<b><code>InvalidOperationException</code> در دامنه</b>: ورودی نامعتبر به ۵۰۰ تبدیل می‌شود؛ از استثناهای دامنه استفاده کنید.",
  "<b>کلید امضا در کد</b>: هر کسی که کد را ببیند می‌تواند توکن جعل کند؛ پیکربندی + fail fast.",
  "<b>پایانه‌ی توکن توسعه در تولید</b>: هر کسی Admin می‌شود؛ سیم‌کشی مشروط به Development.",
  "<b>فراموش‌کردن <code>ClearDomainEvents</code></b>: رویدادها در ذخیره‌ی بعدی دوباره منتشر می‌شوند.",
  "<b>پایانه‌ی مدیریتی بدون تست ۴۰۳</b>: ۴۰۱ را می‌گیرید، اما سیاست نقش را هرگز نمی‌آزمایید.",
  "<b>تست وابسته به ترتیب</b>: هر تست باید وضعیت خودش را بسازد، نه به باقی‌مانده‌ی تست قبلی تکیه کند.",
  "<b>تنظیمات بی‌اثر در کارخانه‌ی تست</b>: Program پیش از ConfigureAppConfiguration تنظیمات را می‌خواند؛ از متغیر محیطی استفاده کنید.",
  "<b>دو کارخانه‌ی موازی با یک متغیر محیطی</b>: تست‌ها روی یک دیتابیس می‌نویسند؛ یک Collection با یک ICollectionFixture بسازید.",
  "<b>کد کالای معتبر در کاتالوگ، نامعتبر در سفارش</b>: قالب ABK-#### قاعده‌ی دامنه‌ی سفارش است؛ در تست همان قالب را بسازید."
 ],
 "refs": ["evans", "vernon", "khorikov", "fowler_cqrs", "richardson_dbper", "rfc7519", "ms_auth", "ms_jwtbearer", "ms_minimal", "ms_inttest", "ms_timeprovider", "xunit"]
})

# ---------------------------------------------------------------- index page
def build_index() -> str:
    cards = []
    for s in STAGES:
        cards.append(f'''<a class="stagecard" href="{s["n"]}-{s["slug"]}.html" style="--accent:{s["accent"]};--accent2:{s["accent2"]}">
          <div class="num">{s["num"]}</div>
          <div class="ttl">{s["title"]}</div>
          <div class="focus">{s["focus"]}</div>
          <p>{s["tagline"]}</p>
          <div class="meta"><span>{s["stats"][0][0]} تست</span><code dir="ltr">{s["folder"]}</code></div>
        </a>''')

    law_rows = [[f"<code>{rid}</code>", LAWS[rid][0], LAWS[rid][1]] for rid in LAW_ORDER]
    all_refs = refs_block(list(REFS.keys()))
    totals = "".join(f'<span class="chip"><b>{s["num"]}</b>{s["stats"][0][0]} تست</span>' for s in STAGES)

    glossary = table(["فارسی", "انگلیسی", "در کد این دوره", "مرحله"], [
        ["ریشه‌ی تجمیع", "Aggregate Root", "<code>Order</code>, <code>Product</code>", "۰۱"],
        ["موجودیت", "Entity", "<code>OrderLine</code>", "۰۱"],
        ["شیء ارزشی", "Value Object", "<code>Money</code>, <code>Quantity</code>, <code>Sku</code>", "۰۱"],
        ["ناوردا", "Invariant", "<code>InvariantViolationException</code>", "۰۱"],
        ["قاعده‌ی کسب‌وکار", "Business Rule", "<code>BusinessRule&lt;T&gt;</code>, <code>OrderPlacementRules</code>", "۰۲"],
        ["سیاست", "Policy / Strategy", "<code>IDiscountPolicy</code>", "۰۲"],
        ["سرویس دامنه", "Domain Service", "<code>OrderPricingService</code>", "۰۲"],
        ["مورد استفاده", "Use Case / Handler", "<code>PlaceOrderHandler</code>", "۰۳"],
        ["پورت", "Port", "<code>IUnitOfWork</code>, <code>IProductPriceProvider</code>", "۰۳"],
        ["مخزن", "Repository", "<code>IOrderRepository</code> / <code>EfOrderRepository</code>", "۰۳/۰۴"],
        ["مدل خواندن", "Read Model", "<code>OrderDetailsView</code>", "۰۶"],
        ["رویداد یکپارچه‌سازی", "Integration Event", "<code>OrderPlacedIntegrationEvent</code>", "۰۷"],
        ["صندوق خروجی", "Outbox", "<code>OutboxMessage</code>, <code>EfOutbox</code>", "۰۷"],
        ["مرز محدود", "Bounded Context", "<code>AftabShop.Catalog</code>", "۰۸"],
        ["لایه‌ی مبدل", "Anti-Corruption Layer", "<code>CatalogProductPriceProvider</code>", "۰۸"],
        ["تکرارپذیری", "Idempotency", "<code>ProcessedIntegrationEvents</code>", "۰۸"],
        ["تست معماری", "Architecture Test", "<code>ArchitectureRuleTests</code>", "۰۹"],
        ["فرمان مدیریتی", "Product Command", "<code>RegisterProductCommand</code>", "۱۰"],
        ["مخزن کالا", "Product Repository", "<code>EfProductRepository</code>", "۱۰"],
        ["توکن دسترسی", "JWT Access Token", "<code>JwtTokenService</code>", "۱۰"],
        ["سیاست مجوز", "Authorization Policy", "RequireAuthorization(&quot;Admin&quot;)", "۱۰"]
    ])

    return f'''<!doctype html>
<html lang="fa" dir="rtl" data-theme="light">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>دوره‌ی DDD کدمحور در .NET 10 · کتاب مرجع</title>
<meta name="description" content="مرجع کامل و آفلاین دوره‌ی DDD کدمحور در .NET 10 — ده مرحله، از هسته‌ی دامنه تا مدیریت محصولات">
<style>:root{{--accent:#6366f1;--accent2:#a855f7}}{CSS}</style>
</head>
<body>
<div id="progress"></div>
<div class="topbar"><div class="topbar-in">
  <a class="brand" href="index.html"><span class="dot"></span> DDD کدمحور · .NET 10</a>
  <span class="spacer"></span>
  <button class="btn" data-act="theme">🌗 تم</button>
  <button class="btn" data-act="print">🖨 چاپ/PDF</button>
</div></div>

<header class="hero"><div class="wrap">
  <div class="kicker">مرجع کامل دوره · ۱۰ مرحله · ۱۳۵ تست · .NET 10</div>
  <h1>DDD کدمحور در <span class="num">.NET&nbsp;10</span></h1>
  <p class="lead">یک دوره‌ی کاملاً کدمحور: در ده مرحله‌ی تجمعی، از یک پروژه‌ی دامنه‌ی بدون هیچ فریم‌ورک شروع می‌کنیم و به یک سامانه‌ی دو‌Bounded‌Context با Outbox، لایه‌ی مبدل، تست معماری، مدیریت محصولات با JWT و Docker می‌رسیم. هر مرحله یک مرجع مستقل و آفلاین دارد.</p>
  <div class="stats">
    <div class="stat"><b>۹</b><span>مرحله‌ی تجمعی</span></div>
    <div class="stat"><b>۱۳۵</b><span>تست خودکار</span></div>
    <div class="stat"><b>۲۵</b><span>قانون DDD با شناسه</span></div>
    <div class="stat"><b>{len(REFS)}</b><span>منبع مرجع</span></div>
  </div>
</div></header>

<div class="wrap layout">
  <aside class="toc">
    <h4>فهرست</h4>
    <div class="toc-links"></div>
    <hr>
    <h4>پیوندها</h4>
    <a href="../00-roadmap.md">◂ نقشه‌ی راه (Markdown)</a>
    <a href="../../README.md">◂ README دوره</a>
    <a href="../../stages/">◂ کد مرحله‌ها</a>
  </aside>
  <main>
    <section class="card" id="start">
      {h2("start","◈","از کجا شروع کنیم","سه مسیر مطالعه، بسته به وقت و هدف شما")}
      <p>این مجموعه دو کارکرد دارد: <b>درس</b> (به ترتیب بخوانید و کد بزنید) و <b>مرجع</b> (هر زمان سؤالی داشتید، مستقیم سراغ همان سند بروید). هر فایل HTML مستقل است: بدون شبکه، بدون CDN، قابل چاپ و قابل PDF گرفتن.</p>
      <div class="grid3">
        <div class="mini"><b>مسیر سریع (۲ ساعت)</b><p>کلیات ۰۱ → کلیات ۰۳ → کلیات ۰۷ → کلیات ۰۸ → قوانین ۲۵گانه.</p></div>
        <div class="mini"><b>مسیر کامل (۲–۳ هفته)</b><p>هر مرحله: سند را بخوانید، کد <code class="i">stages/NN-*</code> را باز کنید، تست‌ها را بشکنید و درست کنید.</p></div>
        <div class="mini"><b>مسیر مرجع (روزمره)</b><p>جدول قوانین پایین همین صفحه + کلیدواژه‌های هر مرحله؛ برای جزئیات، سند مرحله را باز کنید.</p></div>
      </div>
      <div class="note"><b>خط داستانی دوره</b>
      <p>پروژه‌ی «آفتاب‌شاپ» یک فروشگاه اینترنتی است که از یک مدل آنمیک و ناسازگار رنج می‌برد. هر مرحله یک درد واقعی را حل می‌کند: مدل غیرقابل‌اعتماد → قواعد پراکنده → منطق در Controller → نگاشت سخت → خطای مبهم HTTP → گزارش کند → رویداد گم‌شده → کوپل دو دامنه. مراحل، پشت سر هم و تجمعی‌اند: هر پوشه‌ی <code class="i">stages/NN</code> شامل همه‌ی مراحل قبلی است.</p></div>
    </section>

    <section class="card" id="stages">
      {h2("stages","🗺","ده مرحله","هر کارت، یک مرجع کامل و مستقل است")}
      <div class="chipline">{totals}</div>
      <div class="stagegrid">{''.join(cards)}</div>
    </section>

    <section class="card" id="laws">
      {h2("laws","⚖","قوانین و قواعد DDD — فهرست مرجع","۲۵ قانون با شناسه‌ی پایدار، قابل ارجاع در کد و بازبینی")}
      <p>هر قانون در سند مرحله‌ی مربوطه با شناسه (مثلاً <code class="i">R-04</code>) و محل اعمال در کد آمده است. این جدول، نسخه‌ی فشرده‌ی مرجع است.</p>
      <div class="tw"><table><thead><tr><th>کد</th><th>قانون</th><th>بیان قاعده</th></tr></thead><tbody>
      {''.join("<tr>" + ''.join(f"<td>{c}</td>" for c in row) + "</tr>" for row in law_rows)}
      </tbody></table></div>
      <div class="warn"><b>هشدار صادقانه</b>
      <p>DDD برای «پیچیدگی دامنه» است، نه برای همه‌ی پروژه‌ها. اگر سیستم شما CRUD ساده است، مدل غنی و Outbox و دو دیتابیس فقط هزینه است. تشخیص درستِ «این دامنه ارزش مدل‌سازی دارد یا نه»، اولین مهارت است.</p></div>
    </section>

    <section class="card" id="glossary">
      {h2("glossary","🔤","واژه‌نامه فارسی ↔ کد","تا در گفتگو و کد، یک کلمه برای یک مفهوم داشته باشیم")}
      {glossary}
      <p class="muted">قاعده: در گفتار فارسی، در کد انگلیسی. اگر مفهومی در این جدول نیست، یعنی هنوز در دوره معرفی نشده است.</p>
    </section>

    <section class="card" id="refs">
      {h2("refs","📚","کتابخانه‌ی مراجع","منابع اصلی DDD، .NET و الگوهای توزیع‌شده")}
      {all_refs}
    </section>

    <section class="card" id="howto">
      {h2("howto","🛠","اجرای پروژه","همین حالا، با سه فرمان")}
      {code_block("""# ۱) تست همه‌ی مراحل (پروژه‌ی نهایی)
cd stages/09-testing-and-delivery
dotnet test                       # ۱۳۵ تست

# ۲) اجرای API
dotnet run --project src/AftabShop.Api
# → http://localhost:5080/health  ·  /api/products  ·  /openapi/v1.json

# ۳) اجرا با Docker
docker compose up --build         # → http://localhost:5080""", "terminal")}
      <p>نیازمندی‌ها: .NET SDK 10.0.4xx (فایل <code class="i">global.json</code> نسخه را قفل می‌کند) و اختیاری Docker. هیچ بسته‌ی خارجی اضافه‌ای لازم نیست؛ کل پروژه فقط از بسته‌های رسمی مایکروسافت استفاده می‌کند.</p>
      <p class="muted">هر مرحله را می‌توانید مستقل اجرا کنید: <code class="i">cd stages/03-application-layer &amp;&amp; dotnet test</code>.</p>
    </section>

    <footer class="foot">
      دوره‌ی DDD کدمحور با .NET 10 · پروژه‌ی آفتاب‌شاپ · {TODAY}<br>
      همه‌ی صفحات مستقل، آفلاین و قابل چاپ‌اند. کد کامل: <code class="i">stages/01…09</code> · مستندات متنی: <code class="i">docs/00…09</code>
    </footer>
  </main>
</div>
<button class="totop" title="بازگشت به بالا">↑</button>
{JS}
</body></html>'''

# ---------------------------------------------------------------- main
def main() -> None:
    OUT_DIR.mkdir(parents=True, exist_ok=True)

    for stage in STAGES:
        path = OUT_DIR / f'{stage["n"]}-{stage["slug"]}.html'
        path.write_text(render_page(stage), encoding="utf-8")
        print(f"نوشته شد: {path.relative_to(OUT_DIR.parent.parent)}  ({path.stat().st_size // 1024} KB)")

    index_path = OUT_DIR / "index.html"
    index_path.write_text(build_index(), encoding="utf-8")
    print(f"نوشته شد: {index_path.relative_to(OUT_DIR.parent.parent)}  ({index_path.stat().st_size // 1024} KB)")
    print(f"\nمجموع: {len(STAGES) + 1} فایل HTML در {OUT_DIR}")


if __name__ == "__main__":
    main()
