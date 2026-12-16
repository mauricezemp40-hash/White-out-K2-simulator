"""Export the same 20 climbs, 4 studies and 200 field notes as an offline atlas."""
import html
import json
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED, ZIP_STORED

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "SourceData" / "Atlas"
OUT = ROOT.parent / "docs" / "Veyra-Routenatlas"

TEMPLATE = r"""<!doctype html>
<html lang="de"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Veyra · Routenatlas</title>
<style>
:root{color-scheme:dark;--paper:#e6f0f2;--blue:#72e2df;--ice:#a4bbc6;--sun:#ffb25b;--grain:#213c4d;--base:#091925;--page:#102532;--line:#2d4350}
*{box-sizing:border-box}
body{margin:0;background:var(--base);color:var(--paper);font:16px/1.55 "Segoe UI",system-ui,sans-serif}
a{color:var(--blue)}button,input,select{font:inherit;color:inherit;background:var(--page);border:1px solid var(--line);border-radius:5px;padding:.55em .82em;cursor:pointer}button:hover,select:hover,button[aria-pressed=true]{background:#224655;border-color:var(--blue)}button[aria-pressed=true]{color:var(--blue)}:focus-visible{outline:2px solid var(--sun);outline-offset:4px}button:disabled{opacity:.4;cursor:auto}
h1,h2,h3,p,figure{margin:0}p{max-width:65ch}h1,h2,h3{line-height:1.1}h1{font-size:clamp(34px,5vw,82px);letter-spacing:-.04em;font-weight:650}h2{font-size:24px;margin:35px 0 16px}h3{font-size:18px}small,.folio,.grade,.bar,.over{font:600 12px/1.6 Consolas,monospace;letter-spacing:.14em;text-transform:uppercase;color:var(--ice)}
header,main,footer{width:min(1560px,92vw);margin:auto}
header{min-height:84px;display:flex;align-items:center;gap:18px;flex-wrap:wrap;border-bottom:1px solid var(--line);padding:12px 0}
header svg{width:60px;color:var(--sun)}header b{font-weight:700;font-size:19px;letter-spacing:.08em}
.bar{margin-left:auto;color:var(--blue)}nav{display:flex;gap:8px;align-items:center;flex-wrap:wrap;margin:20px 0 25px}
nav select{min-width:185px;max-width:100%;flex:1}.stage{display:grid;grid-template-columns:1.55fr 1fr;gap:3.7vw;align-items:center}
figure{position:relative;background:#1a3243;border-radius:6px;overflow:hidden}figure img{display:block;width:100%;aspect-ratio:1.55;object-fit:cover}
figure a{position:absolute;right:12px;bottom:12px;background:#071522e8;color:white;text-decoration:none;padding:8px 13px;font-size:14px;border-radius:4px}
figure img.study{object-fit:contain;background:#0d202b}
.over{color:var(--sun)}.grade{margin-top:14px;display:flex;align-items:center;gap:12px;color:var(--blue)}
.grade:before{content:"";display:block;width:28px;height:2px;background:currentColor}
.stage h1{margin:13px 0 19px}.copy{color:#bfd0d7;font-size:clamp(16px,1.28vw,21px)}.question{padding:19px 0 0;font-style:italic;color:#edf7fa}
#scale{width:100%;height:48px;display:flex;align-items:end;gap:5px;margin:16px 0 0}#scale button{flex:1;min-width:0;display:block;position:relative;border:none;border-radius:2px;background:#355261;padding:0}
#scale button::before{content:"";position:absolute;inset:-8px -2px 0}#scale button:last-child{margin-left:0}#scale button:hover{background:var(--blue)}#scale button.chosen{background:var(--sun)}
.search{display:flex;gap:8px;flex-wrap:wrap;margin-bottom:14px}input{cursor:text;flex:1;min-width:170px}
#status{margin-bottom:10px;color:var(--ice);font-size:14px}.cards{display:grid;grid-template-columns:repeat(2,1fr);gap:13px}article{position:relative;display:flex;flex-direction:column;gap:12px;border-radius:6px;padding:21px;background:var(--page);border-top:1px solid #375062}
article h3{padding-right:36px}article p{color:#bbced7}article .save{position:absolute;right:12px;top:13px;padding:1px 11px;font-size:22px;background:none;color:var(--sun)}
.exercise{margin-top:auto;padding-top:16px;color:var(--paper);font-size:15px;border-top:1px solid var(--line)}
.exercise small{display:block;color:var(--blue)}.folio{background:none;text-align:left;margin-right:44px;border:none;padding:0;color:var(--ice)}
footer{margin:48px auto 0;padding:22px 0 46px;color:var(--ice);border-top:1px solid var(--line);font-size:14px}footer p{max-width:90ch}
@media(max-width:900px){.stage{grid-template-columns:1fr}.cards{grid-template-columns:1fr}.stage h1{margin:6px 0 10px}.stage{gap:22px}header{gap:8px}header svg{width:44px}.bar{font-size:11px}figure img{aspect-ratio:auto}header b{font-size:15px}}
@media(max-width:540px){header{min-height:48px}.bar{width:100%;margin:0}.search>input{width:100%;flex:auto}nav select{order:-1;flex:1 0 100%}nav button{flex:1}#scale{gap:3px}article{padding:17px}nav, .search{font-size:14px}}
</style></head>
<body>
<header><svg viewBox="0 0 70 43" fill="none" stroke="currentColor" stroke-width="3" aria-hidden="true"><path d="M3 35 16 20 21 24 35 4 51 27 55 21 67 35M22 34 35 17 40 25 44 23"/><path d="M4 40H66"/></svg>
<b>SUMMIT WHITEOUT</b><span class="bar">Veyra &nbsp; / &nbsp; Tourenatlas &nbsp; 0.20</span></header>
<main>
<nav aria-label="Blättern"><button id="prev" aria-label="Zurück">←</button><select aria-label="Kapitel" id="chapter"></select><button id="next" aria-label="Weiter">→</button><button id="gear">Ausrüstung</button></nav>
<div class="stage"><figure><img id="art" alt=""><a id="full" target="_blank" rel="noopener">Vollbild ↗</a></figure>
<div><div class="over" id="category"></div><h1 id="headline"></h1><p id="copy" class="copy"></p><p id="question" class="question"></p><div id="grade" class="grade"></div><div id="scale" aria-label="Höhenprofil"></div></div></div>
<section><h2>Tourenideen</h2><div class="search">
<input id="search" type="search" placeholder="Alle 200 Ideen durchsuchen" aria-label="Suche">
<select id="filter" aria-label="Thema"><option value="">Alle Themen</option></select>
<button id="starred" aria-pressed="false">★ Merkliste</button><button id="export">Liste speichern</button><button id="clear">Zurücksetzen</button></div>
<div id="status" role="status"></div><div class="cards" id="notes"></div></section>
</main><footer><p>Die Bilder sind Konzeptstudien für das Spiel. Zu jeder Idee steht die Aufgabe aus dem Spielatlas. In der Windows-Fassung öffnet F4 im Hauptmenü die freie Übung. A und D blättern, F3 startet den Abschnitt. Die Veyra ist ein fiktiver Berg.</p><p>Die Merkliste bleibt in diesem Browser. Mit „Liste speichern“ erstellst du eine Textdatei. Die Merkliste ist vom Unreal-Spielstand getrennt.</p></footer>
<script>
'use strict';
const pages=__PAGES__;
const $=id=>document.getElementById(id), pad=(n,d=2)=>('00'+n).slice(-d);
const all=pages.flatMap((p,i)=>(p.ideas||[]).map(([kind,title,concept,task],j)=>({kind,title,concept,task,i,id:10*i+1+j})));
let page=0, last=0, showing=false, stars=new Set(), storage=true;
try{stars=new Set(JSON.parse(localStorage.getItem('veyra-favorites-v20')||'[]').filter(n=>n>=1&&n<=200))}catch(e){storage=false}
const node=(tag,txt,cls)=>{const el=document.createElement(tag);el.textContent=txt;if(cls)el.className=cls;return el};
function choose(i,reset=true){
 page=(i+24)%24;
 if(reset){$('search').value='';$('filter').value='';showing=false}
 if(page<20)last=page;
 const p=pages[page];
 $('art').src=$('full').href=p.img;$('art').alt=p.name;$('art').className=p.ideas?'':'study';
 $('category').textContent=(p.ideas?'Routenentwurf':'Ausrüstungsstudie')+'   /   '+pad(page+1)+' von 24';
 $('copy').textContent=p.d;$('headline').textContent=p.name;
 $('question').textContent=p.q||p.usage;
 $('grade').textContent=p.alt?p.alt+' m':'Ausrüstung';
 $('chapter').value=page;
 $('gear').textContent=p.ideas?'Ausrüstung':'Zur Route';
 Array.from($('scale').children).forEach((el,j)=>el.classList.toggle('chosen',page===j));
 try{history.replaceState(null,'','#'+pad(page+1))}catch(e){}
 show();
}
function show(){
 const key=$('search').value.toLocaleLowerCase('de').trim(), kind=$('filter').value;
 let results=all.filter(x=>(!showing||stars.has(x.id))&&(!kind||x.kind===kind)&&
   (key||kind||showing||page>=20||page===x.i)&&(!key||[pages[x.i].name,x.task,x.concept,x.title,x.kind,pad(x.id,3)].join(' ').toLocaleLowerCase('de').includes(key)));
 $('status').textContent=results.length+' von 200   ·   '+stars.size+' gemerkt'+(storage?'':'   ·   Nur in diesem Fenster verfügbar');
 $('starred').setAttribute('aria-pressed',showing?'true':'false');$('export').disabled=!stars.size;
 $('notes').replaceChildren();
 if(!results.length)$('notes').append(node('p',showing?'Merke dir Ideen mit dem Stern.':'Kein Treffer. Versuche ein anderes Wort oder Thema.'));
 for(const x of results){
   const item=node('article','');
   const star=node('button',stars.has(x.id)?'★':'☆','save');
   star.setAttribute('aria-label','Merken · '+x.title);star.setAttribute('aria-pressed',stars.has(x.id));
   star.onclick=()=>{if(stars.has(x.id))stars.delete(x.id);else stars.add(x.id);try{localStorage.setItem('veyra-favorites-v20',JSON.stringify([...stars]))}catch(e){storage=false}show()};
   const jump=node('button',pad(x.id,3)+'   /   '+pages[x.i].name+'   ·   '+x.kind,'folio');jump.onclick=()=>{choose(x.i);scrollTo(0,0)};
   const activity=node('div',x.task,'exercise');activity.prepend(node('small','Im Spiel'));
   item.append(jump,star,node('h3',x.title),node('p',x.concept),activity);$('notes').append(item);
 }
}
pages.forEach((p,i)=>{
 $('chapter').add(new Option(pad(i+1)+'    '+p.name,i));
 if(p.ideas){
  const b=node('button','');b.setAttribute('aria-label',p.name);b.title=p.name;
  b.style.height=(24+76*(parseInt((i===0?'4120':p.alt).replace('.',''),10)-4120)/3366)+'%';
  b.onclick=()=>choose(i);$('scale').append(b);
 }
});
for(const t of [...new Set(all.map(x=>x.kind))].sort())$('filter').add(new Option(t,t));
$('chapter').onchange=e=>choose(Number(e.target.value));$('prev').onclick=()=>choose(page-1);$('next').onclick=()=>choose(page+1);
$('gear').onclick=()=>choose(page<20?20:last);$('search').oninput=show;$('filter').onchange=show;
$('starred').onclick=()=>{showing=!showing;show()};$('clear').onclick=()=>choose(page);
$('export').onclick=()=>{
 const text=all.filter(x=>stars.has(x.id)).map(x=>pad(x.id,3)+' · '+pages[x.i].name+' · '+x.title+'\n'+x.concept+'\nIm Spiel    '+x.task).join('\n\n');
 const link=node('a','');link.href=URL.createObjectURL(new Blob(['\ufeff'+text],{type:'text/plain;charset=utf-8'}));
 link.download='Veyra-Merkliste.txt';link.click();setTimeout(()=>URL.revokeObjectURL(link.href),1000)
};
addEventListener('keydown',e=>{if(e.target.matches('input,select')||e.altKey||e.ctrlKey||e.metaKey)return;if(e.key==='ArrowLeft')choose(page-1);if(e.key==='ArrowRight')choose(page+1)});
choose(Math.max(0,Math.min(23,(parseInt(location.hash.slice(1),10)||1)-1)));
</script></body></html>"""

def export():
    pages=json.loads((ART/"Book.json").read_text(encoding="utf-8-sig"))["pages"]
    assert len(pages)==24 and sum(len(p.get("ideas",())) for p in pages)==200
    OUT.mkdir(exist_ok=True,parents=True)
    (OUT/"Bilder").mkdir(exist_ok=True)
    content=TEMPLATE.replace("__PAGES__",json.dumps(pages,ensure_ascii=False).replace("<",r"\u003c"))
    (OUT/"Routenatlas.html").write_text(content,encoding="utf8")
    lines=["# Veyra · Tourenatlas","",
      "20 Routenbilder und vier Ausrüstungsstudien zeigen die Entwürfe für die Veyra. Unter jedem Bild kannst du die Vorschläge und die zugehörigen Aufgaben aus dem Spiel aufklappen. [Hier stehen die tatsächlichen Spielaufnahmen](../Aufnahmen/README.md).","",
      "Im Hauptmenü öffnet **F4** die Übung. Blättere mit **A/D**, wähle mit **W/S** eine Aufgabe und markiere sie mit **Enter**. **F3** startet die gewählte Region. Während der Expedition dient **F4** zum Nachschlagen. Das Bergtagebuch speichert deine erledigten Aufgaben mit dem Spielstand.","",
      "Mit Python 3 erzeugt [atlas_site.py](../../Tools/atlas_site.py) den lokalen Atlas mit Suche und Merkliste. Öffne danach die Datei "+chr(96)+"docs/Veyra-Routenatlas/Routenatlas.html"+chr(96)+" im Browser. [Bildaufträge](Bildprompts.md)",""]
    for i,p in enumerate(pages):
        num=i+1
        dest=OUT/p["img"]
        img=(ART/p["img"]).read_bytes()
        if not dest.is_file() or dest.read_bytes()!=img:dest.write_bytes(img)
        lines.extend([f"## {num:02} · {p['name']}","",f"![{p['name']}]({p['img']})","",p["d"],"",p.get("q",p.get("usage","")),""])
        if "ideas" in p:
            lines+=["<details><summary>Zehn Ideen und Spielaufgaben</summary>",""]
            for j,(_,name,idea,task) in enumerate(p["ideas"],1):
                lines+=[f"**{10*i+j:03} · {name}**", "",idea,"",f"*Im Spiel*　{task}",""]
            lines.extend(["</details>",""])
    (ART/"README.md").write_text("\n".join(lines),encoding="utf8")
    with ZipFile(OUT.parent/"Veyra-Routenatlas-020.zip","w") as z:
        z.write(OUT/"Routenatlas.html","Routenatlas.html",ZIP_DEFLATED)
        for p in pages:z.write(ART/p["img"],p["img"],ZIP_STORED)
        for name in ["README.md","Bildprompts.md","Book.json"]:
            z.write(ART/name,name,ZIP_DEFLATED)
    print("24 images, 200 ideas, 200 tasks, 1 offline atlas")

if __name__=="__main__":
    export()
