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
  await browser.close();
  console.log(icons.length+' ikon, '+rows+' wierszy');
})();
