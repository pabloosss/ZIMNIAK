// Draws the interface textures: node Tools/ui/build.js (needs Playwright with Chromium).
const {chromium}=require('playwright'), fs=require('fs'), path=require('path');
const icons=require('./icons.js');
const out=path.join(__dirname,'../../Assets/Potato/Resources/Ui');
const COLS=10, CELL=192, O='#3a2216';
let seed=7;
const rnd=()=>(seed=(seed*16807)%2147483647)/2147483647;

// Planks with grain, joints and nails.
function planks(x,y,w,h,step,base,dark,light,id)
{
  let s=`<clipPath id="${id}"><rect x="${x}" y="${y}" width="${w}" height="${h}" rx="16"/></clipPath><g clip-path="url(#${id})"><rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${base}"/>`;
  for(let t=y,i=0;t<y+h;t+=step,i++)
  {
    s+=`<rect x="${x}" y="${t}" width="${w}" height="${step}" fill="${i%2?dark:light}" opacity="${.12+rnd()*.14}"/>`;
    for(let k=0;k<w/90;k++)
    {
      const a=x+rnd()*w, b=t+6+rnd()*(step-12), len=40+rnd()*150;
      s+=`<path d="M${a} ${b}q${len/4} ${rnd()*6-3} ${len/2} 0t${len/2} 0" fill="none" stroke="${dark}" stroke-width="${1.2+rnd()*1.4}" stroke-linecap="round" opacity=".38"/>`;
    }
    s+=`<rect x="${x}" y="${t}" width="${w}" height="2.6" fill="${O}" opacity=".6"/><rect x="${x}" y="${t+2.6}" width="${w}" height="2" fill="#fff" opacity=".12"/>`;
  }
  return s+'</g>';
}
const nail=(x,y)=>`<circle cx="${x}" cy="${y}" r="5" fill="${O}"/><circle cx="${x}" cy="${y-.6}" r="3.4" fill="#c4ccd0"/><circle cx="${x-1}" cy="${y-1.6}" r="1.2" fill="#fff"/>`;
const frame=(x,y,w,h,q,sw=4)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${q}" fill="none" stroke="${O}" stroke-width="${sw}"/>`;
function paper(x,y,w,h,q)
{
  let s=`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${q}" fill="#ecd3a0"/><rect x="${x+3}" y="${y+3}" width="${w-6}" height="${h-6}" rx="${q-3}" fill="#f7e6c2"/>`;
  for(let i=0;i<w*h/2600;i++) s+=`<circle cx="${x+8+rnd()*(w-16)}" cy="${y+8+rnd()*(h-16)}" r="${.6+rnd()*1.3}" fill="#c79f62" opacity="${.12+rnd()*.25}"/>`;
  return s+frame(x,y,w,h,q,3.4);
}
function awning(x,y,w,h,n)
{
  const step=w/n; let s=`<rect x="${x}" y="${y+10}" width="${w}" height="${h+16}" rx="10" fill="#000" opacity=".2"/>`;
  for(let i=0;i<n;i++)
  {
    const a=x+i*step, col=i%2?'#fff0cf':'#d8452f', sh=i%2?'#e2c793':'#ab3122';
    s+=`<path d="M${a} ${y}h${step}v${h}a${step/2} ${step/2.6} 0 0 1 ${-step} 0Z" fill="${col}"/>`+
      `<path d="M${a} ${y+h-9}h${step}v9a${step/2} ${step/2.6} 0 0 1 ${-step} 0Z" fill="${sh}" opacity=".55"/>`+
      `<path d="M${a} ${y}h${step}v${h}a${step/2} ${step/2.6} 0 0 1 ${-step} 0Z" fill="none" stroke="${O}" stroke-width="3.4" stroke-linejoin="round"/>`;
  }
  return s+`<rect x="${x-5}" y="${y-5}" width="${w+10}" height="13" rx="6.5" fill="#c98a4b" stroke="${O}" stroke-width="3.4"/>`;
}
// The same boxes as Store() in Hud.cs.
function shop()
{
  return `<rect x="16" y="40" width="1174" height="690" rx="22" fill="#000" opacity=".25"/>`+
    planks(12,24,1182,700,58,'#b5783f','#6f4322','#d79a5a','w')+frame(12,24,1182,700,18,5)+
    `<rect x="17" y="116" width="1172" height="9" fill="#000" opacity=".22"/>`+
    `<rect x="22" y="122" width="176" height="592" rx="14" fill="#4a2c19"/><rect x="22" y="122" width="176" height="592" rx="14" fill="none" stroke="${O}" stroke-width="3.4"/>`+
    paper(208,122,684,592,14)+paper(902,122,282,592,14)+
    [[26,106],[1180,106],[200,720],[897,132],[897,704]].map(q=>nail(...q)).join('')+
    awning(8,8,1190,30,22);
}
function menu()
{
  return `<path d="M96 0V44M364 0V44" stroke="${O}" stroke-width="12"/><path d="M96 0V44M364 0V44" stroke="#d9b078" stroke-width="6"/>`+
    `<rect x="10" y="40" width="440" height="602" rx="24" fill="#000" opacity=".25"/>`+
    planks(6,30,448,600,60,'#b5783f','#6f4322','#d79a5a','m')+frame(6,30,448,600,18,5)+
    paper(26,118,408,492,14)+nail(26,50)+nail(434,50)+nail(16,620)+nail(444,620);
}
// The hero of the title screen: a potato with a crown and a bag of its own chips.
function hero(x,y,s)
{
  const st=`stroke="${O}" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"`;
  const chip=(a,b,r)=>`<g transform="translate(${a} ${b}) rotate(${r})"><ellipse rx="25" ry="19" fill="#ffd766" ${st}/><ellipse rx="16" ry="11" fill="none" stroke="#efae3a" stroke-width="3.4"/><path d="M-15-7C-10-12-3-13 2-13" fill="none" stroke="#fff" stroke-opacity=".7" stroke-width="3.4" stroke-linecap="round"/></g>`;
  return `<g transform="translate(${x} ${y}) scale(${s})">`+
    `<ellipse cx="6" cy="92" rx="92" ry="13" fill="#000" opacity=".2"/>`+
    chip(-76,64,-24)+chip(92,74,14)+
    `<path d="M-70 26C-90 30-98 48-92 62M72 22C92 22 104 8 104-8" fill="none" stroke="${O}" stroke-width="17" stroke-linecap="round"/><path d="M-70 26C-90 30-98 48-92 62M72 22C92 22 104 8 104-8" fill="none" stroke="#dca45c" stroke-width="8" stroke-linecap="round"/>`+
    `<path d="M-72 14C-78-38-46-78 4-78C56-78 82-38 76 16C70 66 38 88-2 88C-42 88-68 62-72 14Z" fill="#dca45c" ${st}/>`+
    `<path d="M-66 26C-44 62 34 70 74 24C66 66 36 85-2 85C-40 85-63 62-66 26Z" fill="#bd803c" opacity=".7"/>`+
    `<path d="M-52-24C-44-50-24-64-4-66" fill="none" stroke="#fff" stroke-opacity=".6" stroke-width="7" stroke-linecap="round"/>`+
    [[-46,36,5],[52,-22,5],[46,48,4],[-20,-52,4],[20,66,4]].map(([a,b,r])=>`<circle cx="${a}" cy="${b}" r="${r}" fill="#a06a2e"/>`).join('')+
    [-24,28].map(a=>`<ellipse cx="${a}" cy="-6" rx="11" ry="15" fill="${O}"/><circle cx="${a+4}" cy="-12" r="4.6" fill="#fff"/>`).join('')+
    `<path d="M-22 24C-10 46 16 46 28 22C12 28-8 29-22 24Z" fill="#7a2b1d" ${st}/><path d="M-8 35C0 41 8 41 16 34C8 31 0 31-8 35Z" fill="#ff9d86"/>`+
    `<ellipse cx="-44" cy="16" rx="10" ry="6" fill="#ff8f6b" opacity=".55"/><ellipse cx="50" cy="14" rx="10" ry="6" fill="#ff8f6b" opacity=".55"/>`+
    `<g transform="rotate(7 6 -78)"><path d="M-36-70L-44-116L-18-94L4-126L26-94L52-116L44-70C20-62-14-62-36-70Z" fill="#ffc23c" ${st}/><path d="M-35-76C-12-68 20-68 43-76" fill="none" stroke="#e8932a" stroke-width="7"/>`+
    `<circle cx="4" cy="-84" r="7" fill="#d8452f" ${st}/><circle cx="-24" cy="-86" r="4.5" fill="#4fb4e0"/><circle cx="32" cy="-86" r="4.5" fill="#4fb4e0"/></g></g>`;
}
function logo()
{
  const word=(x,y,size,text,fill,side)=>
    `<text x="${x}" y="${y+9}" font-family="Baloo" font-weight="800" font-size="${size}" text-anchor="middle" fill="${side}" stroke="${O}" stroke-width="19" paint-order="stroke" stroke-linejoin="round">${text}</text>`+
    `<text x="${x}" y="${y}" font-family="Baloo" font-weight="800" font-size="${size}" text-anchor="middle" fill="${fill}" stroke="${O}" stroke-width="15" paint-order="stroke" stroke-linejoin="round">${text}</text>`+
    `<text x="${x}" y="${y}" font-family="Baloo" font-weight="800" font-size="${size}" text-anchor="middle" fill="${fill}">${text}</text>`;
  return `<defs><linearGradient id="a" x1="0" y1="0" x2="0" y2="1"><stop offset=".25" stop-color="#fffdf2"/><stop offset=".85" stop-color="#ffdf9c"/></linearGradient><linearGradient id="b" x1="0" y1="0" x2="0" y2="1"><stop offset=".25" stop-color="#ffe07a"/><stop offset=".85" stop-color="#ffa62b"/></linearGradient></defs>`+
    hero(122,150,1.02)+
    `<g transform="rotate(-3 420 180)">${word(424,146,116,'POTATO','url(#a)','#c98a4b')}${word(424,244,98,'EMPIRE','url(#b)','#b3541e')}</g>`+
    `<path d="M232 280C330 296 510 290 612 264" fill="none" stroke="${O}" stroke-width="13" stroke-linecap="round"/><path d="M232 280C330 296 510 290 612 264" fill="none" stroke="#63ad3c" stroke-width="6.5" stroke-linecap="round"/>`+
    [[322,289,-32],[462,288,-20],[580,272,-40]].map(([a,b,r])=>`<path transform="translate(${a} ${b}) rotate(${r})" d="M0 0C-4-16 6-28 26-28C26-10 14 0 0 0Z" fill="#6cb644" stroke="${O}" stroke-width="4" stroke-linejoin="round"/>`).join('');
}
// Grandpa's letter: a creased sheet with a coffee ring, a torn edge and a pressed potato flower.
function letter()
{
  let edge='M18 22';
  for(let x=18;x<622;x+=14) edge+=`L${x} ${16+rnd()*7}`;
  for(let y=22;y<548;y+=16) edge+=`L${620+rnd()*6} ${y}`;
  for(let x=622;x>18;x-=9) edge+=`L${x} ${548+rnd()*13}`;
  for(let y=548;y>22;y-=16) edge+=`L${14+rnd()*6} ${y}`;
  let s=`<g transform="rotate(-.8 320 290)"><path d="${edge}Z" transform="translate(5 9)" fill="#000" opacity=".35"/><path d="${edge}Z" fill="#f4e4bd" stroke="#8a6334" stroke-width="2.5" stroke-linejoin="round"/>`;
  for(let i=0;i<260;i++) s+=`<circle cx="${26+rnd()*588}" cy="${28+rnd()*510}" r="${.6+rnd()*1.7}" fill="#b98d4f" opacity="${.1+rnd()*.2}"/>`;
  for(let y=92;y<530;y+=29.5) s+=`<path d="M58 ${y}H584" stroke="#7fa0b8" stroke-width="1.1" opacity=".33"/>`;
  s+=`<path d="M20 200H620M20 380H620" stroke="#a87f45" stroke-width="2" opacity=".28"/><path d="M20 203H620M20 383H620" stroke="#fff" stroke-width="2.4" opacity=".5"/>`;
  s+=`<g fill="none" stroke="#9a6a35" opacity=".2"><ellipse cx="548" cy="84" rx="47" ry="44" stroke-width="6"/><ellipse cx="550" cy="86" rx="41" ry="39" stroke-width="2"/></g><circle cx="604" cy="128" r="4" fill="#9a6a35" opacity=".2"/>`;
  const petal=a=>`<ellipse cx="0" cy="-17" rx="11" ry="16" transform="rotate(${a})" fill="#f8f1ff" stroke="#8c6fb0" stroke-width="2"/>`;
  s+=`<g transform="translate(104 490) rotate(-18)"><path d="M0 8C4 24 0 40-10 52" fill="none" stroke="#5f8a3a" stroke-width="4" stroke-linecap="round"/><path d="M-2 34C-22 30-30 40-34 50C-18 54-6 48-2 34Z" fill="#7ba552" stroke="#5f8a3a" stroke-width="2"/>${[0,72,144,216,288].map(petal).join('')}<circle r="7.5" fill="#f4b52e" stroke="#a97815" stroke-width="2"/></g>`;
  return s+'</g>';
}
(async()=>{
  const browser=await chromium.launch(), page=await browser.newPage();
  const font=fs.readFileSync(path.join(out,'Baloo2-Bold.ttf')).toString('base64');
  async function draw(name,w,h,scale,body)
  {
    await page.setViewportSize({width:Math.round(w*scale),height:Math.round(h*scale)});
    await page.setContent(`<style>@font-face{font-family:Baloo;font-weight:800;src:url(data:font/ttf;base64,${font})}body{margin:0}svg{display:block}</style><svg xmlns="http://www.w3.org/2000/svg" width="${w*scale}" height="${h*scale}" viewBox="0 0 ${w} ${h}">${body}</svg>`);
    await page.evaluate(()=>document.fonts.ready);
    await page.screenshot({path:path.join(out,name),omitBackground:true});
  }
  const rows=Math.ceil(icons.length/COLS), s=(CELL-16)/96;
  await draw('Icons.png',COLS*CELL,rows*CELL,1,icons.map((q,i)=>
    `<svg x="${i%COLS*CELL}" y="${Math.floor(i/COLS)*CELL}" width="${CELL}" height="${CELL}" viewBox="0 0 ${CELL} ${CELL}"><g transform="translate(8 8) scale(${s})">${q}</g></svg>`).join(''));
  await draw('Shop.png',1206,736,1.6,shop());
  await draw('Menu.png',460,640,2,menu());
  await draw('Logo.png',680,318,2,logo());
  await draw('Letter.png',640,580,2,letter());
  await draw('Rings.png',5,5,128,Array.from({length:25},(_,i)=>
  {
    const x=i%5+.5, y=Math.floor(i/5)+.5, a=i/24*Math.PI*2;
    if(i===0) return '';
    if(i===24) return `<circle cx="${x}" cy="${y}" r=".44" fill="none" stroke="#fff" stroke-width=".085"/>`;
    return `<path d="M${x} ${y-.44}A.44 .44 0 ${a>Math.PI?1:0} 1 ${x+.44*Math.sin(a)} ${y-.44*Math.cos(a)}" fill="none" stroke="#fff" stroke-width=".085"/>`;
  }).join(''));
  await browser.close();
  console.log(icons.length+' ikon, '+rows+' wierszy');
})();
