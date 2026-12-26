// Every icon is drawn in a 96 × 96 box. Order here is the order in the sheet, so only append.
// The first 80 match equipment ids, the next 6 levels, the next 5 flavours, then Icon in Paint.cs.
const O='#3a2216', W=3.6;
const st=`stroke="${O}" stroke-width="${W}" stroke-linejoin="round" stroke-linecap="round"`;
const p=(d,f)=>`<path d="${d}" fill="${f}" ${st}/>`;
const c=(x,y,r,f)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${f}" ${st}/>`;
const e=(x,y,a,b,f)=>`<ellipse cx="${x}" cy="${y}" rx="${a}" ry="${b}" fill="${f}" ${st}/>`;
const r=(x,y,w,h,q,f)=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${q}" fill="${f}" ${st}/>`;
const l=(d,s=O,w=W)=>`<path d="${d}" fill="none" stroke="${s}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"/>`;
const f=(d,q,o=1)=>`<path d="${d}" fill="${q}" opacity="${o}"/>`;
const dot=(x,y,a,q,o=1)=>`<circle cx="${x}" cy="${y}" r="${a}" fill="${q}" opacity="${o}"/>`;
const g=(x,y,s,a,...q)=>`<g transform="translate(${x} ${y}) rotate(${a}) scale(${s})">${q.join('')}</g>`;
const arc=(d,s,w)=>l(d,O,w+W*1.7)+l(d,s,w);            // an outlined tube
const hi=(d,w=3.5)=>l(d,'rgba(255,255,255,.6)',w);
const txt=(x,y,s,t,q='#fff3d6')=>`<text x="${x}" y="${y}" font-family="Baloo" font-weight="800" font-size="${s}" text-anchor="middle" fill="${q}" stroke="${O}" stroke-width="5" paint-order="stroke" stroke-linejoin="round">${t}</text>`;

const red='#d8452f',teal='#2f9a86',tealD='#1f7365',blue='#4fb4e0',water='#8fdcf5',gold='#ffc23c',goldD='#e8932a',
  leaf='#6cb644',leafD='#4a8f34',soil='#8a5532',soilD='#6b3e24',wood='#c98a4b',woodD='#a4672f',steel='#d5dde0',steelD='#9fb0b8',
  pot='#dca45c',potD='#bd803c',cream='#fff0cf',dark='#54483f';

// Parts, centred on 0,0.
const potato=(k=pot,s=potD)=>p('M-24 4C-27-12-12-21 3-19C19-18 28-8 26 5C24 18 10 21-3 19C-15 19-23 15-24 4Z',k)
  +f('M-20 7C-12 15 10 17 24 4C22 16 9 19-3 17C-13 17-19 14-20 7Z',s,.8)
  +dot(-7,-6,2.2,s)+dot(8,-3,2.4,s)+dot(-1,6,2,s)+hi('M-15-7C-11-12-5-13-2-13',3);
const slice=(k='#ffd766',s='#efae3a')=>e(0,0,21,16,k)+`<ellipse rx="14" ry="10" fill="none" stroke="${s}" stroke-width="3"/>`+hi('M-13-6C-9-10-3-11 1-11',3);
const drop=(k=water)=>p('M0-16C8-5 12 1 12 7A12 12 0 0 1-12 7C-12 1-8-5 0-16Z',k)+hi('M-6 7A6 6 0 0 0-2 13',3);
const gear=(k=steel,n=8,R=22)=>{let d='';for(let i=0;i<n*4;i++){const a=(i+.5)*Math.PI/(n*2),q=(i%4<2)?R+7:R-1;d+=(i?'L':'M')+(Math.cos(a)*q).toFixed(1)+' '+(Math.sin(a)*q).toFixed(1);}
  return p(d+'Z',k)+c(0,0,R*.38,'#6d5a4b')+hi(`M${-R*.62} ${-R*.2}A${R*.66} ${R*.66} 0 0 1 ${-R*.1} ${-R*.64}`,3);};
const coin=()=>c(0,2,23,goldD)+c(0,-2,23,gold)+`<circle cy="-2" r="16" fill="none" stroke="${goldD}" stroke-width="3"/>`+l('M-7-8H7L-7 5H7',O,4.4)+l('M-6 1L6-5',O,3.4)+hi('M-17-9A19 19 0 0 1-8-18',3);
const lf=(k=leaf)=>p('M0 0C-4-16 6-28 22-28C24-12 14 0 0 0Z',k)+l('M2-3L14-18',leafD,3);
const sprout=()=>l('M0 4V-14',O,8)+l('M0 4V-14',leafD,4)+g(0,-10,.8,0,lf())+g(0,-8,-.75,0).replace('</g>','')+'</g>'+`<g transform="translate(0 -8) scale(-.75 .75)">${lf('#86c957')}</g>`;
const bag=(k=red,m='',b='#fff0cf')=>p('M-20-30H20L18-22C22-6 22 12 18 24L20 32H-20L-18 24C-22 12-22-6-18-22Z',k)
  +l('M-18-23H18M-18 25H18',O,2.6)+f('M-16-19C-19-5-19 10-16 21H-10C-13 8-13-6-10-19Z','#fff',.28)+e(0,2,13,12,b)+m;
const chipM=g(0,2,.42,-12,slice());
const crate=(k=wood)=>r(-24,-18,48,38,3,k)+l('M-24-5H24M-24 7H24',woodD,3)+r(-24,-18,9,38,2,'#e0a765')+r(15,-18,9,38,2,'#e0a765');
const bolt=(k=gold)=>p('M5-24L-15 4H-3L-7 24L15-6H3Z',k);
const star=(k=gold)=>p('M0-22L6.5-7.5L22-6L10.5 4.5L14 20L0 12L-14 20L-10.5 4.5L-22-6L-6.5-7.5Z',k)+hi('M-9-3L-4-5L-1-12',3);
const van=(k=red)=>r(-38,-22,46,38,4,cream)+p('M8-14H22L34 0V16H8Z',k)+p('M13-9H20L28 1H13Z','#bfe9f5')+f('M-36 6H6V14H-36Z',k)+g(-15,-6,.4,0,slice())
  +c(-22,18,9,dark)+dot(-22,18,3.5,steel)+c(20,18,9,dark)+dot(20,18,3.5,steel);
const clock=(k=cream)=>c(0,0,20,k)+l('M0-11V0L8 5',O,4)+dot(0,0,2.5,O);
const moon=(k='#ffe08a')=>p('M8-24A25 25 0 1 0 24 10A20 20 0 0 1 8-24Z',k);
const field=(k=soil)=>p('M0-20L42 0L0 22L-42 0Z',k)+p('M-42 0V9L0 31L42 9V0L0 22Z',wood)+l('M-28 0L4 15M-14-7L18 8M0-13L31 1',soilD,4);
const belt=()=>r(-38,-7,76,16,8,dark)+[-26,-9,9,26].map(x=>c(x,1,4.4,steel)).join('')+l('M-28 10V24M28 10V24',O,7)+l('M-28 10V24M28 10V24',steelD,3);
const arrowR=(k=gold)=>p('M-20-7H2V-19L22 0L2 19V7H-20Z',k)+hi('M-15-2H3',3);
const mouse=(L,R)=>p('M0-28C16-28 21-19 21-6V8C21 22 12 29 0 29S-21 22-21 8V-6C-21-19-16-28 0-28Z',cream)
  +(L?p('M0-28C-16-28-21-19-21-6V-3H0Z',gold):'')+(R?p('M0-28C16-28 21-19 21-6V-3H0Z',gold):'')+l('M-21-3H21M0-28V-3')+r(-4,-20,8,13,4,'#6d5a4b');
const bucket=(k=teal)=>l('M-24-8C-22-36 22-36 24-8',O,7)+l('M-24-8C-22-36 22-36 24-8',steelD,3)+p('M-26-8H26L20 28H-20Z',k)+e(0,-8,26,8,tealD)+f('M-20 2L-16 24H-9L-13 3Z','#fff',.3);
// The vacuum: a cage for potatoes and a pipe with a horn.
const tank=(k=teal)=>f('M-22-24H22V22H-22Z','#d9f1f4',.55)+at(-9,10,.52,-10,potato())+at(10,11,.52,16,potato())+at(-2,-3,.52,6,potato())+at(13,-6,.46,-20,potato())+l('M-22-20V22M-8-22V24M8-22V24M22-20V22',steelD,3)+r(-26,-30,52,11,5,cream)+r(-26,20,52,12,5,k)+l('M-14-30C-14-42 14-42 14-30',O,8)+l('M-14-30C-14-42 14-42 14-30',wood,3.6);
const horn=(k=blue)=>l('M0 38V0',O,17)+l('M0 38V0',steel,9.5)+r(-9,14,18,10,3,dark)+p('M-9 2L-25-28H25L9 2Z',k)+r(-29,-37,58,12,5,gold)+hi('M-10-20L-5-4');
const gust=(k='#9fe3f2')=>l('M-22 0C-10-10-4 8 8-2S22-8 24 2',O,7.5)+l('M-22 0C-10-10-4 8 8-2S22-8 24 2',k,3.6);
const golem=()=>p('M-23 2C-25-22-10-32 3-31C20-30 27-16 25 4C23 22 11 29-1 28C-14 28-22 18-23 2Z',gold)+hi('M-15-10C-12-19-5-23 1-24',3)+[-8,9].map(x=>e(x,-6,5.4,7,'#fff')+dot(x+1.4,-5,2.6,O)).join('')+p('M-5 9C-1 7 5 7 8 9C7 16-3 16-5 9Z','#8e2f1d')+l('M0-31C-2-39-8-42-12-41M1-31C3-40 9-43 13-41',O,6.5)+l('M0-31C-2-39-8-42-12-41M1-31C3-40 9-43 13-41',leaf,3);
const flame=()=>p('M0 38C-24 38-32 18-26 2C-22-8-16-10-16-22C-6-18-2-10-2-4C4-12 6-26-2-40C18-34 34-12 30 12C28 30 16 38 0 38Z',red)+p('M2 36C-12 36-17 24-13 13C-10 6-6 5-5-3C6 3 8 10 8 15C11 12 13 8 12 3C20 10 22 34 2 36Z',gold)+f('M2 34C-5 34-8 27-5 20C-2 24 4 20 3 14C10 20 11 33 2 34Z','#fff3c4');
const arm=()=>r(-26,22,34,12,4,dark)+arc('M-10 20L-18-8L8-24',gold,9)+c(-18,-8,7,steel)+c(8,-24,6,steel)+l('M10-22L22-14',O,9)+l('M10-22L22-14',steelD,4)+l('M22-14L18-3M22-14L32-8',O,5);
const at=(x,y,s,a,...q)=>g(x,y,s,a,...q);
const copter=(k=teal,eye=water)=>l('M-26-18L-8-8M26-18L8-8',O,8)+e(-28,-22,18,5,steel)+e(28,-22,18,5,steel)+r(-31,-22,6,10,2,dark)+r(25,-22,6,10,2,dark)+r(-18,-16,36,22,10,k)+c(0,-5,6,eye);
const beetle=()=>l('M-16-8L-28-16M-18 4H-31M-15 14L-26 23M16-8L28-16M18 4H31M15 14L26 23',O,5)+c(0,-19,11,'#d8622f')+e(0,5,19,23,gold)+l('M0-17V27M-9-13C-12 0-12 10-8 23M9-13C12 0 12 10 8 23',dark,4)+dot(-4,-22,2.2,O)+dot(4,-22,2.2,O);
const plus=(x,y,k=leaf)=>at(x,y,.8,0,p('M-5-16H5V-5H16V5H5V16H-5V5H-16V-5H-5Z',k));

// A hired person: shirt, skin, hair, hat, the tool of their favourite job.
const person=(shirt,skin,hair,hat,tool,long)=>p('M16 92C16 74 30 70 44 70S72 74 72 92Z',shirt)+
 (long?p('M22 46C14 68 20 80 28 78C28 64 28 54 32 48ZM66 46C74 68 68 80 60 78C60 64 60 54 56 48Z',hair):p('M23 44C22 60 26 64 30 62V44ZM65 44C66 60 62 64 58 62V44Z',hair))+
 e(44,52,20,21,skin)+dot(36,53,2.8,O)+dot(52,53,2.8,O)+l('M37 62C41 66 47 66 51 62',O,3)+dot(30,60,3.4,'#e98a70',.8)+dot(58,60,3.4,'#e98a70',.8)+hat+tool;
const capHat=k=>p('M24 40C22 12 66 12 64 40Z',k)+p('M42 34C58 32 76 34 80 42C66 46 50 44 40 42Z',k)+hi('M31 28C34 22 40 20 44 20');
const straw=k=>e(44,38,34,9,k)+p('M28 35C28 10 60 10 60 35C54 40 34 40 28 35Z',k)+l('M29 32C38 37 50 37 59 32',leaf,5);
const chef=()=>p('M28 38V28C16 26 20 10 32 13C36 4 52 4 56 13C68 10 72 26 60 28V38Z',cream);
const equipment=[
 // 0 washer
 r(14,12,68,72,9,teal)+r(14,12,68,17,8,tealD)+dot(26,20.5,3.4,gold)+dot(37,20.5,3.4,cream)+c(48,56,23,steel)+c(48,56,17,water)+f('M31 58C38 50 44 64 52 56S62 54 65 56A17 17 0 0 1 31 58Z',blue)+at(47,54,.48,-15,potato())+dot(38,47,2.5,'#fff')+dot(57,47,3,'#fff')+l('M24 84V89M72 84V89',O,7),
 // 1 peeler
 at(40,58,1.25,-10,potato())+p('M23 47C30 36 44 32 58 36L55 46C44 43 35 47 30 54Z','#ffe19a')+at(66,30,1,40,r(-6,-26,12,32,6,red)+p('M-13 6H13V22C13 28-13 28-13 22Z',steel)+r(-8,12,16,5,2,dark))+l('M22 53C10 58 16 70 10 78',O,8)+l('M22 53C10 58 16 70 10 78',pot,4),
 // 2 slicer
 [70,56,42].map((x,i)=>at(x+4,66-i*2,.86,-14,slice())).join('')+at(38,40,1,-28,p('M-30-6H26C30 6 18 16 6 16H-30Z',steel)+l('M-22 10H8','#fff',3)+r(-46,-9,19,17,5,red)),
 // 3 fryer
 at(38,28,.7,-20,slice())+at(58,26,.7,18,slice())+at(47,22,.7,4,slice('#ffc84f'))+p('M16 32H72L66 62H22Z',steel)+l('M30 34L33 60M44 34V60M58 34L55 60M19 46H69',steelD,3)+l('M16 32H72L66 62H22Z')+arc('M71 36L90 22',dark,6)+r(12,60,64,24,7,red)+dot(24,72,4,gold)+f('M38 80C32 72 42 70 42 62C50 67 54 75 49 80Z',gold)+l('M34 74H62','rgba(0,0,0,0)'),
 // 4 salt
 at(52,38,1,35,p('M-18-12H18L22 26C22 34-22 34-22 26Z',"#e9f6fa")+f('M-19 8H19L21 26C20 31-20 31-21 26Z','#fff')+l('M-18-12H18L22 26C22 34-22 34-22 26Z')+p('M-18-12C-18-32 18-32 18-12Z',steelD)+dot(-7,-20,2.4,O)+dot(1,-22,2.4,O)+dot(8,-18,2.4,O))+'',
 // 5 packer
 at(48,55,1.02,0,bag(red,chipM))+r(12,12,72,16,5,steel)+l('M20 20H76',steelD,4)+r(20,24,56,8,3,gold)+l('M22 12V6M74 12V6',O,7),
 // 6 sprinkler
 l('M48 86V50',O,13)+l('M48 86V50',steelD,6)+r(32,40,32,14,6,teal)+c(48,38,8,gold)+l('M30 36C22 20 12 20 8 30M66 36C74 20 84 20 88 30M42 28C40 14 32 8 24 10M54 28C56 14 64 8 72 10',blue,5)+at(10,44,.5,0,drop())+at(86,44,.5,0,drop())+at(48,12,.5,0,drop())+at(24,58,.45,0,drop())+at(72,58,.45,0,drop())+r(28,80,40,9,4,leafD),
 // 7 Maja
 p('M20 92C20 74 34 70 48 70S76 74 76 92Z',teal)+l('M36 72V92M60 72V92',gold,5)+p('M24 46C18 66 22 76 30 76C28 64 30 54 34 48ZM72 46C78 66 74 76 66 76C68 64 66 54 62 48Z','#7a4426')+e(48,53,20,21,'#f2bd8d')+dot(40,54,2.8,O)+dot(56,54,2.8,O)+l('M41 63C45 67 51 67 55 63',O,3)+dot(34,61,3.4,'#e98a70',.8)+dot(62,61,3.4,'#e98a70',.8)+e(48,38,40,10,gold)+p('M28 36C28 10 68 10 68 36C60 41 36 41 28 36Z',gold)+l('M29 32C40 37 56 37 67 32',red,6),
 // 8 land II
 at(48,56,1,0,field())+at(34,54,.62,0,sprout())+at(50,62,.62,0,sprout())+at(74,24,1,0,plus(0,0)),
 // 9 planter
 p('M22 22H74L62 52H34Z',gold)+at(38,20,.5,-10,potato())+at(56,18,.5,14,potato())+l('M22 22H74')+r(42,50,12,20,3,steelD)+l('M16 58H80',O,8)+l('M16 58H80',red,3.5)+c(20,72,14,dark)+dot(20,72,5,gold)+c(76,72,14,dark)+dot(76,72,5,gold)+at(48,83,.36,0,potato()),
 // 10 fertilizer
 p('M22 26C30 22 66 22 74 26C68 36 82 62 78 84C60 92 36 92 18 84C14 62 28 36 22 26Z',cream)+p('M24 28L18 14L34 18L48 12L62 18L78 14L72 28Z','#efdcae')+l('M24 30H72',red,5)+at(42,76,1.25,0,lf())+dot(30,64,2.6,soil)+dot(66,74,2.6,soil)+dot(33,76,2.6,soil),
 // 11 the crate for the crop
 [[26,42,.5,-14],[48,38,.56,10],[70,42,.5,-6],[37,33,.5,18],[59,32,.5,-10],[48,25,.46,4]].map(([x,y,s,a],n)=>at(x,y,s,a,potato(...(n%2?['#eebd76','#cf9348']:[])))).join('')+r(7,46,82,40,4,wood)+l('M9 59H87M9 73H87',woodD,3)+r(7,46,12,40,3,'#e0a765')+r(77,46,12,40,3,'#e0a765')+r(4,42,88,9,4,steel),
 // 12 silo III
 at(27,70,.88,0,crate())+at(70,70,.88,0,crate())+at(48,38,.88,0,crate('#d79a5a'))+at(38,20,.42,0,potato())+at(56,19,.42,20,potato())+txt(48,70,34,'3'),
 // 13 scoop
 at(60,60,1.02,-45,horn())+at(24,20,.7,45,gust())+at(16,42,.55,40,gust())+at(42,14,.55,50,gust())+at(20,72,.42,10,potato())+at(74,14,.42,-20,potato()),
 // 14 triple grips
 l('M48 14V28M20 44V30H76V44',O,10)+l('M48 14V28M20 44V30H76V44',steelD,4.5)+c(48,13,8,red)+[20,48,76].map((x,i)=>at(x,68,.62,i*14-12,potato())+p(`M${x-13} 58C${x-13} 46 ${x+13} 46 ${x+13} 58L${x+9} 60C${x+8} 52 ${x-8} 52 ${x-9} 60Z`,gold)).join('')+l('M48 30V46',O,10)+l('M48 30V46',steelD,4.5),
 // 15 feeder belt
 at(48,64,1.1,0,belt())+at(24,44,.6,-10,potato())+at(50,42,.62,12,potato())+at(76,46,.55,-6,potato())+at(48,16,.8,0,arrowR(leaf)),
 // 16 drive
 at(38,42,1,8,gear(steel))+at(70,68,.68,0,gear(gold))+at(70,24,.8,8,bolt()),
 // 17 courier
 at(50,48,1.12,0,van()),
 // 18 greenhouse
 r(8,74,80,12,4,wood)+at(34,72,1,0,sprout())+at(62,72,1,0,sprout())+`<path d="M12 74V46C12 4 84 4 84 46V74Z" fill="#bfeef5" fill-opacity=".55" ${st}/>`+l('M36 18V74M60 18V74M12 48H84',O,2.4)+l('M20 44C21 30 27 24 32 22','rgba(255,255,255,.9)',4),
 // 19 seed potato
 at(48,60,1.4,-8,potato())+at(36,38,.95,-14,sprout())+at(62,36,.8,16,sprout()),
 // 20 plough
 p('M6 74C20 62 34 84 48 74S78 66 90 76V88H6Z',soil)+arc('M20 22L58 30L78 24',red,8)+p('M40 30L58 32C62 48 56 66 36 74C44 58 42 46 40 30Z',steel)+c(76,56,13,dark)+dot(76,56,4.5,gold)+l('M76 26V44',O,7)+l('M20 22L10 14M20 22L8 28',O,6)+dot(20,80,3,soilD)+dot(62,82,3,soilD),
 // 21 compost
 p('M18 36H78L72 86H24Z',wood)+l('M20 52H76M22 68H74',O,3)+p('M16 36C22 20 40 26 48 22S76 22 80 36Z',soil)+at(34,28,.75,-24,lf())+at(56,26,.8,6,lf('#86c957'))+at(48,62,.9,0,p('M-13 2A13 13 0 0 1 8-10L11-15L17 1L1-1L5-5A7 7 0 0 0-7 3Z',leaf)+p('M13 4A13 13 0 0 1-8 14L-10 19L-17 4L-2 6L-5 9A7 7 0 0 0 7 3Z',leaf)),
 // 22 selection
 l('M62 62L82 84',O,16)+l('M62 62L82 84',red,9)+c(42,42,30,'#d9f3f7')+at(42,43,.86,-10,potato())+`<circle cx="42" cy="42" r="30" fill="none" stroke="${O}" stroke-width="9"/><circle cx="42" cy="42" r="30" fill="none" stroke="${gold}" stroke-width="4"/>`+at(74,22,.72,8,star()),
 // 23 night lamps
 at(24,28,.62,0,moon())+l('M56 88V34C56 22 76 20 78 32',O,10)+l('M56 88V34C56 22 76 20 78 32',steelD,4.5)+f('M64 44L48 80H94L90 44Z','#ffe98a',.55)+p('M62 44C62 28 92 28 92 44Z',teal)+r(44,84,26,7,3,dark)+e(77,45,8,4,'#fff6c8')+at(20,80,.8,0,sprout()),
 // 24 digger
 p('M4 80C18 66 30 86 46 78S80 70 92 80V90H4Z',soil)+at(60,40,1,34,r(-4.5,-40,9,46,4,wood)+r(-13,-46,26,10,5,red)+p('M-16 4H16V22C16 34 0 44 0 44S-16 34-16 22Z',steel)+l('M0 10V30',steelD,4))+at(24,62,.62,-14,potato())+at(66,76,.45,12,potato()),
 // 25 drone
 l('M22 28L40 38M74 28L56 38',O,8)+e(20,24,18,5,steel)+e(76,24,18,5,steel)+r(17,24,6,10,2,dark)+r(73,24,6,10,2,dark)+r(30,30,36,22,10,teal)+c(48,41,6,water)+l('M38 52L34 64M58 52L62 64',O,5)+at(48,72,.85,-6,potato()),
 // 26 radar
 c(48,48,36,tealD)+`<circle cx="48" cy="48" r="24" fill="none" stroke="#7fd6a8" stroke-width="2.6"/><circle cx="48" cy="48" r="12" fill="none" stroke="#7fd6a8" stroke-width="2.6"/>`+f('M48 48L48 14A34 34 0 0 1 79 34Z','#b7ff9e',.8)+l('M48 48V14','#e6ffd6',4)+dot(63,33,5,gold)+dot(31,58,4.5,gold)+dot(60,66,3.6,gold),
 // 27 quad claw
 l('M48 6V22',O,10)+l('M48 6V22',steelD,4.5)+c(48,26,11,red)+[[-1,0],[1,0]].map(([s])=>`<g transform="translate(48 0) scale(${s} 1)">${arc('M8 30C30 32 36 50 24 70',gold,7)}</g>`).join('')+at(38,56,.5,-10,potato())+at(58,56,.5,10,potato())+at(38,74,.5,10,potato())+at(58,74,.5,-10,potato()),
 // 28 wheelbarrow
 arc('M8 40L30 50L60 74',wood,6)+at(38,34,.55,-10,potato())+at(58,30,.6,12,potato())+at(72,36,.5,-4,potato())+p('M22 38H88L72 66H36Z',red)+hi('M30 44H60')+c(68,76,13,dark)+dot(68,76,4.5,gold)+l('M36 66L32 86',O,7),
 // 29 thermos
 r(24,26,34,62,9,teal)+r(24,46,34,16,0,cream)+r(27,10,28,18,5,red)+hi('M31 68V80',4)+p('M62 58H86V74C86 84 62 84 62 74Z',cream)+l('M86 62C94 62 94 74 86 74',O,4)+e(74,59,12,4,'#7a4426')+l('M69 48C65 42 73 40 69 33M79 48C75 42 83 40 79 33','#fff',4),
 // 30 nozzles
 r(8,30,30,20,5,steelD)+p('M38 26L58 32V48L38 54Z',gold)+l('M62 34L86 22M64 40H90M62 46L86 58',O,8)+l('M62 34L86 22M64 40H90M62 46L86 58',water,4.5)+at(80,76,.65,0,drop())+at(56,72,.5,0,drop())+at(22,72,.8,-10,potato()),
 // 31 brushes
 at(48,34,1,-18,p('M-34-10C-34-22 34-22 34-10V2H-34Z',wood)+l('M-28 4V18M-20 4V20M-12 4V20M-4 4V20M4 4V20M12 4V20M20 4V20M28 4V18',O,6)+l('M-28 4V18M-20 4V20M-12 4V20M-4 4V20M4 4V20M12 4V20M20 4V20M28 4V18','#f7e2a8',3)+hi('M-26-11C-18-15-6-15 2-15'))+at(52,72,.9,-6,potato('#f3cf7e','#d9a94d'))+at(82,58,.42,0,star('#fff'))+at(22,82,.36,0,star('#fff')),
 // 32 double blades
 at(34,42,1.02,0,gear(steel,12,22))+at(64,56,1.02,14,gear('#eef4f5',12,22))+at(22,82,.6,-8,slice())+at(46,86,.5,8,slice()),
 // 33 oil filter
 p('M12 14H84L58 48V66L38 74V48Z',steel)+l('M22 22H74M30 32H66',steelD,4)+at(48,80,.72,0,drop(gold))+at(80,64,.5,0,drop('#8a5a2a'))+l('M16 66C12 74 16 84 26 86',leaf,5)+p('M24 78L34 86L24 93Z',leaf),
 // 34 mill
 c(48,14,8,gold)+p('M34 36C34 22 62 22 62 36L56 44H40Z',red)+p('M40 46H56C58 58 66 64 66 78H30C30 64 38 58 40 46Z',wood)+r(27,76,42,10,4,'#7a4426')+hi('M40 62C37 67 36 70 36 73')+dot(18,84,3,O)+dot(14,74,2.4,red)+dot(78,84,3,O)+dot(82,74,2.6,red)+dot(74,68,2.2,O),
 // 35 foil
 p('M30 58H88V84H48L30 74Z','#e9f3f5')+l('M44 66H80M50 76H82',steelD,3)+at(0,0,1,0,r(26,18,56,40,4,steel))+e(26,38,13,20,'#eef4f5')+e(26,38,5,8,woodD)+e(82,38,6,20,steelD)+hi('M44 26H72',5),
 // 36 field 3
 at(48,62,.98,0,field())+at(30,60,.55,0,sprout())+l('M58 58V22',O,9)+l('M58 58V22',wood,4)+p('M36 8H80V32H36Z',teal)+txt(58,29,26,'3'),
 // 37 field 4
 at(48,66,.98,0,field())+l('M22 60V34',O,11)+l('M22 60V34',woodD,5)+c(22,24,17,leaf)+dot(17,20,3.4,red)+dot(28,27,3.4,red)+l('M64 60V28',O,9)+l('M64 60V28',wood,4)+p('M44 14H86V38H44Z',teal)+txt(65,35,26,'4'),
 // 38 merger
 at(22,34,.62,-8,bag(red,chipM))+at(74,34,.62,8,bag(red,chipM))+at(48,40,.62,90,arrowR(leaf))+at(48,74,.95,0,crate())+at(37,58,.36,0,bag(red))+at(58,58,.36,0,bag(red)),
 // 39 return feeder
 l('M20 62A32 32 0 1 1 74 68',O,17)+l('M20 62A32 32 0 1 1 74 68',leaf,10)+p('M86 60L78 86L56 70Z',leaf)+at(47,52,.72,0,crate())+at(47,36,.4,0,potato()),
 // 40 robot arm
 at(44,54,1.12,0,arm())+at(76,54,.55,-8,slice()),
 // 41 sensors
 r(30,8,36,66,10,dark)+c(48,22,8,red)+c(48,41,8,gold)+c(48,60,8,leaf)+l('M48 74V90',O,9)+l('M48 74V90',steelD,4)+r(32,86,32,7,3,steelD)+l('M20 28C14 36 14 46 20 54M76 28C82 36 82 46 76 54',teal,5),
 // 42 surplus
 p('M16 40C22 30 50 30 56 40C66 58 66 74 58 86C44 92 26 92 14 86C6 74 8 56 16 40Z','#d9b078')+at(26,32,.5,-14,potato())+at(45,31,.5,12,potato())+l('M14 44C26 50 46 50 58 44',woodD,5)+at(36,68,.42,0,potato())+at(74,60,.86,0,coin())+at(74,28,.55,-90,arrowR(leaf)),
 // 43 express
 at(56,56,.94,0,van(gold))+l('M4 40H14M2 52H12M4 64H13',O,5)+at(24,22,.82,0,clock())+l('M24 2V6',O,7),
 // 44 certificate
 p('M30 52L22 90L36 82L46 92L50 58Z',red)+p('M66 52L74 90L60 82L50 92L46 58Z',red)+at(48,38,1.05,0,(()=>{let d='';for(let i=0;i<24;i++){const a=i*Math.PI/12,q=i%2?25:31;d+=(i?'L':'M')+(Math.cos(a)*q).toFixed(1)+' '+(Math.sin(a)*q).toFixed(1)}return p(d+'Z',gold)})()+c(0,0,18,cream)+g(0,0,.62,0,star())),
 // 45 guarantee
 p('M48 6L82 18V46C82 68 66 82 48 90C30 82 14 68 14 46V18Z',blue)+f('M48 10L18 20V46C18 66 32 78 48 86Z','#fff',.22)+at(48,46,.96,0,coin()),
 // 46 pallets
 r(8,74,80,8,2,wood)+r(12,82,12,8,2,woodD)+r(42,82,12,8,2,woodD)+r(72,82,12,8,2,woodD)+[[14,48],[50,48],[14,20],[50,20]].map(([x,y])=>r(x,y,34,26,3,'#e0b070')+l(`M${x+17} ${y}V${y+10}`,red,6)+l(`M${x+6} ${y+18}H${x+14}`,woodD,3)).join(''),
 // 47 vending
 r(16,6,64,82,8,red)+r(23,14,36,50,4,'#cdeef5')+[[32,26],[49,26],[32,47],[49,47]].map(([x,y],i)=>at(x,y,.3,0,bag([gold,teal,teal,gold][i]))).join('')+l('M23 36H59M23 57H59',O,2.5)+r(64,18,10,14,2,cream)+dot(69,42,3.6,gold)+dot(69,52,3,cream)+r(26,70,36,11,3,dark)+l('M24 88V92M72 88V92',O,7),
 // 48 boots
 p('M30 8H60V44C60 52 88 50 88 70V78H28C26 54 32 36 30 8Z',teal)+p('M26 76H90V88H26Z',dark)+p('M27 8H63V20H27Z',gold)+hi('M38 28C39 40 37 50 36 62',4)+l('M4 40H18M2 54H16M6 68H18',O,5),
 // 49 telescopic grabber
 at(48,48,1,45,r(-6,2,12,46,5,red)+r(-4.6,-18,9.2,24,3,steel)+r(-3.4,-32,6.8,16,2,steelD)+l('M0-30C-18-32-18-46-10-52M0-30C18-32 18-46 10-52',O,9)+l('M0-30C-18-32-18-46-10-52M0-30C18-32 18-46 10-52',gold,4))+at(82,16,.42,-10,potato()),
 // 50 chute grate
 p('M14 40H82L92 62H4Z',gold)+l('M26 42L20 60M40 42L37 60M56 42L59 60M70 42L76 60',O,5)+p('M4 62H92V74H4Z',goldD)+p('M30 74H66L58 92H38Z',dark)+at(34,20,.55,-14,potato())+at(60,18,.6,10,potato())+l('M48 26V34M20 24V32M76 26V34',O,4),
 // 51 scanner
 p('M18 16H62C74 16 78 26 74 34L66 40H46L42 72H24L28 40H18Z',teal)+r(12,18,10,20,3,dark)+hi('M32 24H58')+at(0,0,1,0,l('M8 26H2','#ff5a45',4))+r(54,56,36,32,4,cream)+l('M61 63V80M67 63V80M72 63V80M78 63V80M84 63V80',O,3)+l('M50 72H94','#ff5a45',4),
 // 52 thermostat
 r(16,8,20,60,10,cream)+c(26,72,16,cream)+dot(26,72,10,red)+l('M26 70V28',red,7)+l('M40 20H46M40 32H46M40 44H46',O,4)+p('M50 50H88L84 78H54Z',steel)+l('M62 52L64 76M76 52L74 76M53 64H85',steelD,3)+l('M50 50H88L84 78H54Z')+at(62,46,.42,-14,slice())+at(77,45,.42,14,slice())+at(69,22,.68,-90,arrowR(leaf)),
 // 53 pickup arm
 at(40,50,1.1,0,arm())+at(76,62,.62,0,bag(red,chipM)),
 // 54 squad
 at(48,28,.8,0,copter(gold))+at(27,58,.5,-6,copter())+at(69,58,.5,6,copter(red))+at(48,82,.55,-8,potato()),
 // 55 rain drone
 at(48,34,.98,0,copter(blue))+at(26,62,.62,0,drop())+at(48,72,.72,0,drop())+at(70,62,.62,0,drop())+at(48,92,.5,0,sprout()),
 // 56 guard drone
 at(48,30,.98,0,copter(red,gold))+l('M36 40L26 58L34 68M60 40L70 58L62 68',O,6)+at(48,72,.66,-6,golem())+l('M30 60L36 67M66 60L60 67',O,5),
 // 57 cargo drone
 at(48,33,.98,0,copter(gold))+l('M38 38L32 56M58 38L64 56',O,5)+at(48,70,.86,0,crate())+at(48,70,.4,0,bag(red)),
 // 58 station
 r(10,66,76,12,4,wood)+l('M20 78V92M76 78V92',O,9)+l('M20 78V92M76 78V92',woodD,4)+at(34,56,.82,0,copter())+l('M74 66V34',O,9)+l('M74 66V34',steelD,4)+p('M60 14C58 34 74 42 90 36Z',cream)+l('M76 26L86 14',O,4)+dot(87,13,5,red),
 // 59 town
 r(8,40,26,46,3,blue)+r(62,30,26,56,3,teal)+r(32,16,32,70,3,red)+[[40,26],[52,26],[40,42],[52,42],[14,50],[24,50],[14,64],[24,64],[69,40],[79,40],[69,56],[79,56]].map(([x,y])=>r(x-3,y,7,9,1,'#ffe98a')).join('')+r(42,64,12,22,2,dark)+l('M4 87H92',O,6)+at(76,18,.6,8,star()),
 // 60 starch works
 p('M18 18H70L60 46H28Z',steel)+l('M26 26H62',steelD,4)+r(28,46,32,18,4,teal)+c(44,55,6,gold)+l('M34 12C30 4 42 2 40 10M50 12C48 2 62 4 56 12',potD,6)+p('M52 62C56 54 82 54 86 62C92 74 90 86 86 90C76 94 62 94 52 90C48 86 46 74 52 62Z','#fff')+l('M56 64C64 67 74 67 82 64',steelD,4)+at(69,79,.42,0,potato('#ffe08d','#edbd58')),
 // 61 wider belt
 r(20,14,56,68,8,dark)+l('M30 20V76M66 20V76',steelD,3)+l('M22 34H74M22 50H74M22 66H74',steelD,3)+[[34,42],[50,42],[66,42],[42,62],[60,62]].map(([x,y])=>at(x,y,.36,x,potato())).join('')+at(9,48,.5,180,arrowR(leaf))+at(87,48,.5,0,arrowR(leaf)),
 // 62 driver
 at(52,60,1.06,0,van(leaf))+c(66,31,13,'#f2bd8d')+dot(63,31,2.2,O)+dot(71,31,2.2,O)+l('M63 37C66 40 69 40 71 37',O,2.6)+p('M51 27C52 10 78 10 80 25L90 28C88 33 78 31 51 27Z',red)+at(24,20,.62,0,coin()),
 // 63 faster van
 at(58,40,.92,0,van(leaf))+l('M4 28H16M2 40H12M4 52H14',O,5)+at(48,78,.62,0,bolt())+at(26,80,.5,0,p('M0-20L18 0H8V18H-8V0H-18Z',leaf))+at(70,80,.5,0,p('M0-20L18 0H8V18H-8V0H-18Z',leaf)),
 // 64 larger rack
 l('M12 10V88M84 10V88',O,10)+l('M12 10V88M84 10V88',woodD,5)+[[34,24],[62,24],[34,62],[62,62]].map(([x,y],i)=>at(x,y,.62,0,bag(i%3?red:gold,chipM))).join('')+r(6,44,84,9,3,wood)+r(6,82,84,9,3,wood)+at(80,20,.8,0,plus(0,0)),
 // 65 store keeper
 person('#c7792e','#e3a071','#4a2f20',capHat(red),at(76,76,.72,0,crate())),
 // 66 gardener
 person('#5e9a45','#f0b78c','#b9722e',straw('#daa03a'),at(78,74,.85,0,sprout())),
 // 67 belt operator
 person('#2f9a86','#d99468','#2f2320',capHat(gold),at(76,74,.72,0,gear()),1),
 // 68 stall keeper
 person('#b84b7a','#f2be98','#8a3b24',chef(),at(76,74,.8,0,coin()),1),
 // 69 bigger pail
 at(43,55,1.22,0,tank())+at(80,20,.8,0,plus(0,0)),
 // 70 belt from the field
 l('M20 36V88M76 36V88',O,9)+l('M20 36V88M76 36V88',steelD,4)+r(4,28,88,14,7,dark)+[14,32,50,68,83].map(x=>c(x,35,3.6,steel)).join('')+at(24,17,.62,-12,potato())+at(50,15,.62,8,potato('#eebd76','#cf9348'))+at(76,17,.62,-6,potato())+p('M30 60H66L60 88H36Z',wood)+l('M33 70H63M35 79H61',woodD,3)+at(41,57,.42,-10,potato())+at(56,57,.42,14,potato('#eebd76','#cf9348')),
 // 71 store of goods at the end of the belt
 p('M12 8H84V44H12Z','#d9b27a')+l('M13 20H83M13 32H83','#b98a52',3)+r(9,4,78,8,3,teal)+r(26,15,44,20,3,dark)+l('M33 25H56',gold,5)+[[24,red],[40,gold],[56,red],[72,teal]].map(([x,k],n)=>at(x,46,.4,n%2?10:-10,bag(k))).join('')+r(8,54,80,34,4,teal)+l('M10 65H86M10 76H86',tealD,3)+r(8,54,10,34,3,steel)+r(78,54,10,34,3,steel)+r(5,50,86,9,4,gold),
 // 72 to 74 more farmers
 person('#3f6fa8','#e8ae84','#2e221c',straw('#e2b455'),at(78,74,.85,0,sprout())),
 person('#d9733b','#f4c6a0','#d9a441',straw('#eac36a'),at(76,76,.72,0,potato()),1),
 person('#7a5c9a','#db9c74','#b9b4aa',straw('#c98f2e'),at(76,74,.7,0,bucket())),
 // 75 golden bed
 Array.from({length:10},(_,i)=>g(48,42,1,i*36,p('M-4-30L0-42L4-30Z',gold))).join('')+at(48,64,.92,0,p('M0-20L42 0L0 22L-42 0Z',soil)+p('M-42 0V9L0 31L42 9V0L0 22Z',gold)+l('M-28 0L4 15M-14-7L18 8M0-13L31 1',soilD,4))+at(48,40,.95,-10,potato('#ffd24a','#e8a21e'))+at(76,22,.4,0,star('#fff')),
 // 76 hives
 r(20,22,46,18,5,'#ffe2a6')+r(16,40,54,20,5,'#ffd27a')+r(12,60,62,22,5,gold)+r(24,12,38,11,4,wood)+r(33,66,20,9,4.5,dark)+l('M22 82V90M64 82V90',O,7)+at(76,30,1,16,e(-4,-9,7,9,'#e9f7fb')+e(6,-9,7,9,'#e9f7fb')+e(0,3,14,10,gold)+l('M-3-6V12M4-6V12',O,4)+dot(10,0,2,O))+at(84,58,.62,-14,e(-4,-9,7,9,'#e9f7fb')+e(6,-9,7,9,'#e9f7fb')+e(0,3,14,10,gold)+l('M-3-6V12M4-6V12',O,4)),
 // 77 bell
 r(10,10,76,10,4,wood)+l('M48 20V28',O,8)+at(48,54,1,10,p('M-9-28C-6-34 6-34 9-28C22-22 18 4 30 18H-30C-18 4-22-22-9-28Z',gold)+r(-34,16,68,9,4,goldD)+c(0,31,7,dark)+hi('M-11-18C-14-8-13 0-17 9',4))+l('M12 38C6 46 6 56 11 64M84 38C90 46 90 56 85 64',gold,5),
 // 78 thinner slices
 [[18,64,0],[30,57,1],[42,50,2],[54,43,3],[66,36,4]].map(([x,y])=>at(x,y,1,0,`<ellipse rx="9" ry="21" transform="rotate(24)" fill="#ffd766" ${st}/><ellipse rx="4.5" ry="14" transform="rotate(24)" fill="none" stroke="#efae3a" stroke-width="2.6"/>`)).join('')+at(80,28,1,0,l('M0-18V-2',O,2))+at(74,70,.86,0,plus(0,0)),
 // 79 a hall with several belts
 p('M8 40L48 14L88 40V86H8Z',red)+f('M12 42L48 19L84 42V48L48 26L12 48Z','#fff',.25)+r(18,44,60,42,3,dark)+[56,68,80].map((y,i)=>r(12+i*2,y-5,72-i*4+4,9,4.5,steel)+[0,1,2,3].map(k=>`<ellipse cx="${24+i*2+k*(16-i)}" cy="${y-6}" rx="5" ry="3.6" fill="#ffd766" stroke="${O}" stroke-width="2"/>`).join('')).join('')+at(82,26,.86,0,plus(0,0)),
];
// salt grains under the shaker
equipment[4]+=[[22,64],[14,74],[28,78],[18,86],[34,88],[30,66]].map(([x,y])=>`<rect x="${x-3}" y="${y-3}" width="6" height="6" rx="1.5" fill="#fff" stroke="${O}" stroke-width="1.8"/>`).join('');

const levels=[
 // brand
 p('M12 40V60H28L68 80V20L28 40Z',red)+r(8,38,20,24,5,cream)+p('M68 16C80 20 80 80 68 84Z',gold)+l('M20 62L26 82H36L32 64',O,W)+p('M20 62L26 84H38L31 63Z',cream)+l('M82 34L92 28M84 50H94M82 66L92 72',O,5),
 // tuning
 at(40,52,1.25,8,gear(gold,8,22))+at(64,42,1.05,45,p('M-7-6V34C-7 43 7 43 7 34V-6C18-12 18-30 6-34V-20L0-15L-6-20V-34C-18-30-18-12-7-6Z',steel)),
 // compost soil
 p('M8 62C22 52 74 52 88 62C84 86 66 90 48 90S12 86 8 62Z',soil)+dot(28,72,3,soilD)+dot(62,78,3.4,soilD)+dot(46,70,2.6,soilD)+dot(74,68,2.6,soilD)+at(48,58,1.6,0,sprout()),
 // grid
 p('M48 6C24 6 14 24 20 42C24 52 34 56 34 68H62C62 56 72 52 76 42C82 24 72 6 48 6Z','#ffe46b')+hi('M28 32C28 22 34 16 42 14',5)+r(34,68,28,16,5,steelD)+l('M36 76H60')+at(48,40,.86,8,bolt('#fff')),
 // contracts
 p('M18 10H66L80 24V86H18Z',cream)+p('M66 10V24H80Z','#e2c68f')+l('M28 30H54M28 42H68M28 54H60',woodD,4)+l('M28 72C34 62 38 80 44 70S52 74 56 70','#2d5fa8',4)+at(72,72,.72,0,star()),
 // night shift
 at(40,42,1.35,0,moon())+at(70,68,1,0,clock())+at(70,20,.4,0,star('#fff')),
];
const chilli=(k)=>g(0,2,.5,0,p('M-16-6C-4-16 12-10 16 14C2 10-14 8-16-6Z',k)+l('M-15-7C-18-14-14-18-10-18',leafD,5));
const flavors=[
 at(48,48,1.32,0,bag('#c9472f',g(0,2,.5,0,slice()))),
 at(48,48,1.32,0,bag('#ee7a2b',g(0,3,.46,0,p('M0-14C16-22 24-8 18 8C14 20 6 22 0 18C-6 22-14 20-18 8C-24-8-16-22 0-14Z',red)+l('M0-14C0-20 4-24 8-24',leafD,6)))),
 at(48,48,1.32,0,bag('#e9b92f',g(0,3,.5,0,p('M-20 10L14-14C20-10 22 0 20 10Z','#ffd84a')+dot(-2,3,3.4,goldD)+dot(10,-2,3,goldD)))),
 at(48,48,1.32,0,bag('#8e2431',chilli('#ff4b2e'))),
 at(48,48,1.32,0,bag('#5b4466',g(0,3,.5,0,c(0,0,17,'#4a352c')+dot(-6,-4,2.6,'#8c6a56')+dot(5,-7,2.6,'#8c6a56')+dot(2,5,2.6,'#8c6a56')+dot(-7,7,2,'#8c6a56')))),
];
const single=[
 at(48,48,1.6,0,coin()),                                                                            // Coin
 Array.from({length:8},(_,i)=>g(48,48,1,i*45,p('M-6-31L0-44L6-31Z',gold))).join('')+c(48,48,24,gold)+hi('M34 42A15 15 0 0 1 44 33',4), // Sun
 at(48,46,1.5,0,moon()),                                                                            // Moon
 at(33,58,.98,0,tank())+at(74,54,.86,8,horn()),                                                      // Bucket, the vacuum since 0.11.0
 at(48,48,1.55,-10,potato()),                                                                       // Raw
 at(48,54,1.4,-10,potato('#eebd76','#cf9348'))+at(20,28,.7,0,drop())+at(72,22,.8,0,drop())+hi('M30 44L34 40',4), // Washed
 at(48,48,1.5,-10,potato('#ffe08d','#edbd58')),                                                     // Peeled
 at(34,60,1.05,-10,slice('#ffeaa8','#f0ca70'))+at(60,54,1.05,8,slice('#ffeaa8','#f0ca70'))+at(46,34,1.05,-4,slice('#ffeaa8','#f0ca70')), // Sliced
 at(34,60,1.05,-10,slice('#ffc13f','#e2922b'))+at(60,54,1.05,8,slice('#ffc13f','#e2922b'))+at(46,34,1.05,-4,slice('#ffc13f','#e2922b')), // Fried
 at(34,60,1.05,-10,slice('#ffc13f','#e2922b'))+at(60,54,1.05,8,slice('#ffc13f','#e2922b'))+at(46,34,1.05,-4,slice('#ffc13f','#e2922b'))+[[30,56],[42,62],[56,50],[68,58],[40,30],[54,36]].map(([x,y])=>dot(x,y,3,'#fff')).join(''), // Salted
 at(48,48,1.32,0,bag(red,g(0,2,.5,0,slice()))),                                                     // Packed
 at(48,50,1.5,-10,potato('#ffd23f','#ef9f22'))+at(78,20,.62,0,star('#fff'))+at(18,76,.45,0,star('#fff')),  // Golden potato
 l('M32 44V30C32 8 64 8 64 30V44',O,14)+l('M32 44V30C32 8 64 8 64 30V44',steelD,7)+r(20,42,56,44,9,gold)+c(48,60,6.5,O)+l('M48 62V74',O,6), // Lock
 c(48,48,34,leaf)+l('M31 49L43 62L66 35',O,15)+l('M31 49L43 62L66 35','#fff',9),                     // Check
 l('M24 88V12',O,12)+l('M24 88V12',wood,6)+p('M28 12C44 4 56 22 82 14V52C58 60 46 42 28 50Z',red)+hi('M36 20C44 17 50 21 58 24',4), // Goal
 at(48,50,1.45,0,crate()),                                                                          // Crate
 at(48,48,1.75,0,clock()),                                                                          // Clock
 at(48,48,1.4,0,mouse(1,0)),                                                                        // LeftClick
 at(48,48,1.4,0,mouse(0,1)),                                                                        // RightClick
 at(48,48,1.5,0,gear()),                                                                            // Gear
 at(48,48,1.75,0,star()),                                                                           // Star
 r(8,30,80,38,19,leaf)+c(68,49,14,cream),                                                           // Switch
 p('M48 10L90 84H6Z',gold)+l('M48 36V58',O,10)+dot(48,71,5.5,O),                                     // Warning
 l('M8 16H22L32 60H76',O,9)+l('M8 16H22L32 60H76',steelD,4)+p('M24 24H88L78 54H31Z',red)+l('M42 26L45 52M56 26V52M70 26L67 52',cream,3.4)+c(38,76,8,dark)+c(70,76,8,dark), // Shop
 r(12,54,18,32,3,leaf)+r(39,36,18,50,3,gold)+r(66,14,18,72,3,red)+l('M6 88H90',O,6),                 // Chart
 l('M26 26L70 70M70 26L26 70',O,24)+l('M26 26L70 70M70 26L26 70','#fff3d6',14),                      // Cross
 at(48,48,1.7,0,arrowR(cream)),                                                                      // Next
 at(48,48,1.8,-90,arrowR(leaf)),                                                                     // Rise
 r(18,16,60,72,6,wood)+r(26,24,44,56,3,cream)+r(34,8,28,16,5,steelD)+l('M44 40H62M44 53H62M44 66H62',woodD,4)+l('M31 40L34 43L39 36M31 53L34 56L39 49',leafD,4), // Order
 p('M14 14H70L84 28V82H14Z',blue)+r(28,14,34,22,2,steel)+r(50,18,7,13,1,dark)+r(26,48,44,34,3,cream)+l('M34 58H62M34 69H56',woodD,4), // Save
 p('M12 46L48 14L84 46V86H12Z',red)+p('M4 48L48 8L92 48L84 56L48 24L12 56Z',cream)+r(36,54,24,32,2,cream)+l('M36 54L60 86M60 54L36 86',O,3), // Farm
 at(48,46,1.45,0,beetle()),                                                                         // Beetle
 p('M20 34H76L70 88H26Z',wood)+l('M22 50H74M24 70H72',dark,5)+l('M30 34C22 12 44 10 40 26C40 8 62 8 56 28C60 14 78 18 66 34',O,13)+l('M30 34C22 12 44 10 40 26C40 8 62 8 56 28C60 14 78 18 66 34',pot,7), // Peels
 r(18,14,24,68,7,cream)+r(54,14,24,68,7,cream),                                                     // Pause
 at(48,48,1,-38,arc('M22 0H-30M-22 0V14M-10 0V11',gold,8)+c(26,0,17,gold)+c(26,0,7,'#6d4a22')+hi('M17-8C20-12 25-13 29-12',3)),       // Key
 p('M12 20C24 12 38 12 48 20C58 12 72 12 84 20V80C72 72 58 72 48 80C38 72 24 72 12 80Z',cream)+l('M48 20V80')+l('M20 32C28 28 34 28 41 31M20 44C28 40 34 40 41 43M20 56C28 52 34 52 41 55M55 31C62 28 68 28 76 32M55 43C62 40 68 40 76 44',woodD,3.4)+p('M64 14V38L70 33L76 38V15Z',red), // Book
 p('M28 8H44L52 34L38 40Z',red)+p('M68 8H52L44 34L58 40Z','#b53526')+c(48,60,28,goldD)+c(48,58,26,gold)+at(48,58,.78,0,star(cream)),        // Medal
 r(14,14,68,68,12,'#8a6a4c')+r(22,22,52,52,7,'#6d5139')+txt(48,66,50,'?'),                              // Unknown
 // The twelve keepsakes, in the order of Core/Keepsakes.cs.
 p('M12 60C10 30 34 18 54 24C74 28 84 42 82 58C62 52 34 54 12 60Z','#7a6c60')+p('M10 60C30 52 58 52 74 62C60 76 24 78 10 60Z','#51473f')+l('M48 24C46 34 45 44 45 54M30 30C30 42 28 50 26 56M66 30C64 40 63 48 62 54','#5c5148',3)+dot(50,23,4,'#51473f')+hi('M26 36C30 30 36 28 42 27'),
 at(48,48,1.15,45,p('M-8-14H8V14H-8Z',steel)+p('M-12-14C-22-22-18-38-7-40V-28H7V-40C18-38 22-22 12-14Z',steel)+p('M-12 14C-22 22-18 38-7 40V28H7V40C18 38 22 22 12 14Z',steel)+hi('M-3-8V8')),
 l('M52 24C70 10 88 22 84 40C82 50 74 54 78 66',O,9)+l('M52 24C70 10 88 22 84 40C82 50 74 54 78 66',gold,4)+r(40,14,12,12,4,goldD)+c(44,56,31,goldD)+c(44,54,29,gold)+c(44,54,21,cream)+l('M44 40V54L54 60',O,4.4)+dot(44,54,3.4,red),
 at(48,48,1,-14,r(-40,-18,80,36,9,red)+r(-34,-9,68,18,4,cream)+[-28,-18,-8,2,12,22].map(x=>r(x,-6,6.5,12,1.5,dark)).join('')+hi('M-32-14H24',3.4)),
 r(28,8,40,14,5,red)+p('M26 22H70C80 30 80 78 72 86H24C16 78 16 30 26 22Z','#cfe9e6')+p('M20 52H76C78 68 76 80 72 86H24C20 80 18 68 20 52Z','#c9a050')+[[30,62],[42,68],[54,61],[66,69],[36,78],[50,78],[63,79]].map(([x,y])=>dot(x,y,4,'#8a5532')).join('')+r(32,32,32,14,3,cream)+hi('M26 34C24 40 24 44 24 48'),
 arc('M28 84C2 60 14 14 48 14S94 60 68 84','#8d7c70',15)+[[22,66],[20,44],[33,26],[63,26],[76,44],[74,66]].map(([x,y])=>dot(x,y,3.4,O)).join(''),
 at(48,48,1,-5,r(-34,-38,68,76,5,wood)+r(-26,-30,52,60,2,'#ecd9ae')+e(-11,-8,8,9,'#e8b48a')+e(12,-10,8,9,'#e8b48a')+p('M-22 28C-22 8-2 4 0 14V28Z','#5a4135')+p('M24 28C24 6 4 4 0 14V28Z','#c26a5a')+p('M-20-11C-20-22-2-22-2-11Z','#51473f')+p('M4-9C2-24 24-24 20-6L17-12Z','#8a5532')),
 l('M30 14L48 46L66 14M48 46V88',O,17)+l('M30 14L48 46L66 14M48 46V88',wood,10)+l('M30 16C32 40 40 62 56 60C68 58 66 34 66 16',O,8)+l('M30 16C32 40 40 62 56 60C68 58 66 34 66 16',red,3.6)+at(52,60,.7,8,r(-12,-7,24,14,3,'#5a4135')),
 p('M16 20C24 14 34 24 48 20S72 14 80 20V76C72 82 62 72 48 76S24 82 16 76Z','#efd9a6')+[[24,28],[43,30],[62,27],[24,52],[43,54],[62,51]].map(([x,y])=>r(x,y,13,16,2,'#a9744a')).join('')+l('M20 47C36 44 60 48 76 46',leafD,3.4)+at(70,70,.45,0,p('M-16-16L16 16M16-16L-16 16',red)+l('M-14-14L14 14M14-14L-14 14',red,8)),
 l('M26 26C6 22 10 54 34 50M70 26C90 22 86 54 62 50',O,11)+l('M26 26C6 22 10 54 34 50M70 26C90 22 86 54 62 50',goldD,5)+p('M24 14H72C74 44 64 58 48 60C32 58 22 44 24 14Z',gold)+r(43,58,10,14,2,goldD)+r(28,70,40,14,4,wood)+at(48,34,.6,-10,potato())+hi('M30 20C30 34 33 42 38 48'),
 r(10,24,76,52,5,cream)+l('M12 27L48 54L84 27')+l('M12 74L38 48M84 74L58 48',O,3)+c(48,56,12,red)+l('M43 56L47 60L54 52','#ffd9d0',3.4),
 p('M18 14H74C78 14 80 16 80 20V82C80 86 78 88 74 88H18Z','#b04a4c')+p('M24 20H72V82H24Z',cream)+r(14,14,12,74,3,'#8c3638')+at(50,40,.62,0,slice())+l('M34 62H64M34 72H56',woodD,4),
 // What turns up on the farm and has to be caught.
 l('M36 72L28 88H20M56 72L66 84L74 80',O,9)+l('M36 72L28 88H20M56 72L66 84L74 80',goldD,4)+l('M22 50L8 40M72 50L88 58',O,8)+l('M22 50L8 40M72 50L88 58',goldD,3.6)+at(47,48,1.02,8,golem()), // Runner
 at(48,50,1.62,0,potato())+[40,57].map(x=>e(x,42,5.6,7.4,'#fff')+dot(x+1,43,2.8,O)).join('')+l('M42 56C46 60 52 60 56 56',O,3.6)+at(48,28,.9,-14,lf())+at(48,28,.9,-62,lf('#86c957'))+p('M4 76C16 62 28 72 48 68S82 64 92 76V90H4Z',soil)+l('M18 82H28M44 78H56M70 84H80',soilD,4), // Giant
 p('M24 72C20 28 34 14 48 14S76 28 72 72Z','#5d4d62')+p('M34 72C32 48 38 40 48 40S64 48 62 72Z','#84728a')+c(37,38,9.5,'#bfe9f5')+c(59,38,9.5,'#bfe9f5')+l('M46 38H50',O,4)+dot(38,39,3.4,O)+dot(58,39,3.4,O)+e(48,51,7,5.4,'#ff8e9a')+r(43,57,10,7,2,'#fff')+p('M26 20C30 4 66 4 70 20C58 24 38 24 26 20Z',gold)+p('M4 78C18 62 34 72 48 70S80 64 92 78V90H4Z',soil)+l('M14 74L12 64M20 72L20 61M82 74L84 64M76 72L76 61',O,7)+l('M14 74L12 64M20 72L20 61M82 74L84 64M76 72L76 61','#ff8e9a',3.4), // Mole
 p('M10 22H86V66H56L48 78L40 66H10Z',red)+r(16,28,64,32,4,gold)+txt(48,55,30,'×3','#fff')+at(16,16,.5,0,star())+at(82,14,.42,0,star()), // Rush
 at(48,48,1.05,0,flame()), // Flame
 // What the player carries potatoes with, before the vacuum.
 at(35,34,.72,-14,potato())+at(61,34,.72,16,potato())+at(48,24,.72,4,potato())+p('M8 50C8 42 18 42 22 50L30 60H46V80C46 88 22 90 16 78Z',cream)+p('M88 50C88 42 78 42 74 50L66 60H50V80C50 88 74 90 80 78Z',cream)+l('M46 60V80M50 60V80',O,2), // Hands
 l('M22 36C22 4 74 4 74 36',O,10)+l('M22 36C22 4 74 4 74 36',steelD,4)+at(36,34,.62,-14,potato())+at(60,34,.62,16,potato())+at(48,27,.62,4,potato())+p('M16 38H80L72 88H24Z',teal)+r(13,34,70,11,5,gold)+hi('M28 54L32 78',4), // Pail
 at(38,28,.62,-14,potato())+at(60,28,.62,16,potato())+at(49,18,.62,4,potato())+p('M20 32H82L72 62H32Z',teal)+l('M24 36L6 24',O,9)+l('M24 36L6 24',wood,4.5)+l('M38 62L30 84',O,8)+l('M38 62L30 84',wood,4)+c(68,72,15,dark)+c(68,72,6,gold), // Cart
];
module.exports=[...equipment,...levels,...flavors,...single];
if(equipment.length!==80||levels.length!==6||flavors.length!==5) throw Error('Zła liczba ikon '+equipment.length);
