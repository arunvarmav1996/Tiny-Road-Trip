const {INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,padlock,out,f}=require('./lib');const r=R(21);let s='';
// top-down: road under a loaded car, sand and sea either side
s+=p('M0 0H1080V1920H0Z','#6d5f5c')+daubs(r,-50,0,1180,1920,['#7d6e68','#5a4d4d','#867670'],170,60,170,0,.4);
for(let i=0;i<3;i++)s+=line(`M${[330,470,900][i]} ${[200,1300,700][i]}l-24 70l30 60l-18 90`,'#453a3c',5);
const edge=(x0,j,seed)=>{const q=R(seed);return Array.from({length:14},(_,i)=>[x0+(q()-.5)*2*j,-60+i*158])};
const lw=edge(74,16,3),rw=edge(1012,16,5);
s+=p(S([...lw.map(([a,b])=>[a+12,b]),[-80,2000],[-80,-60]]),'#c98a45')+p(S([...lw,[-80,2000],[-80,-60]]),'#f5bd64','filter="url(#hand)"');
s+=p(S([...rw.map(([a,b])=>[a-10,b]),[1200,2000],[1200,-60]]),'#c98a45')+p(S([...rw,[1200,2000],[1200,-60]]),'#f5bd64','filter="url(#hand)"');
s+=daubs(r,-40,0,90,1920,['#ffdc92','#e09c49'],40,50,60,1.5,.6)+daubs(r,1030,0,90,1920,['#ffdc92','#e09c49'],40,50,60,1.5,.6);
s+=line('M100 -20V1940','#ffeab8',9,'filter="url(#rough)"')+line('M984 -20V1940','#ffeab8',9,'filter="url(#rough)"');
const pal=(x,y,k,a)=>{let o='';const q=R(x+y|0);for(let i=0;i<9;i++){const b=a+i*.698,len=(150+q()*40)*k,u=Math.cos(b),v=Math.sin(b),pt=(m,w)=>[x+u*m-v*w,y+v*m+u*w],P=[pt(0,-8*k)];for(let z=1;z<7;z++){P.push(pt(len*z/7,-(26-z*2)*k),pt(len*(z+.35)/7,-(13)*k))}P.push(pt(len,0));for(let z=6;z>0;z--){P.push(pt(len*(z+.35)/7,13*k),pt(len*z/7,(26-z*2)*k))}P.push(pt(0,8*k));
 o+=ink(L(P),i%2?'#5aa344':'#3f8746',8)+line(`M${f(x)} ${f(y)}L${pt(len*.92,0).map(f).join(' ')}`,'#a9dc5c',5)}return g(o,`transform="translate(22 34)" opacity=".28" style="filter:brightness(0)"`)+o+ink(S(circ(x-9,y,14*k,14*k,7,.1)),'#8e5530',6)+ink(S(circ(x+12,y+8,14*k,14*k,7,.1)),'#7b4527',6)};
// car body
const body=S([[165,190],[210,70],[330,28],[540,16],[750,28],[870,70],[916,190],[930,420],[912,640],[906,900],[912,1250],[930,1500],[918,1760],[868,1868],[730,1900],[540,1908],[350,1900],[212,1868],[162,1760],[150,1500],[168,1250],[174,900],[168,640],[150,420]],true,6.5);
const wheel=(x,y)=>ink(S(rect(x,y,74,220,{r:22,step:60,j:3,rnd:r})),'#352c30',10)+[0,1,2,3,4,5].map(i=>line(`M${x+8} ${y+30+i*32}l58 ${i%2?8:-6}`,'#554a4c',7)).join('');
s+=p(body,'#241a1c','transform="translate(26 34)" opacity=".42"');
s+=wheel(112,250)+wheel(894,250)+wheel(112,1500)+wheel(894,1500);
// side mirrors
s+=ink(S([[170,640],[96,612],[74,640],[84,684],[164,690]]),'#5fa9b5',10)+ink(S([[910,640],[984,612],[1006,640],[996,684],[916,690]]),'#5fa9b5',10);
let bi='';bi+=p(body,'#5fa9b5')+daubs(r,140,0,800,1920,['#6cb7be','#559baa','#7cc6c8'],150,300,34,1.5,.45);
bi+=p('M150 0H214C186 500 206 1300 206 1920H140Z','#8fd2d0','opacity=".75"')+p('M940 0H862C896 500 876 1300 868 1920H950Z','#3b7889','opacity=".8"');
const rust=(x,y,k,q)=>{const a=circ(x,y,60*k,38*k,11,.35,q);return p(L(a),'#8f3f28')+p(L(a.map(([u,v])=>[x+(u-x)*.8-3,y+(v-y)*.8-3])),'#c7653a')+p(L(circ(x-8*k,y-6*k,22*k,12*k,8,.4,q)),'#e08a52')};
bi+=rust(210,470,1,r)+rust(880,120,1.1,r)+rust(884,1240,.7,r)+rust(186,1010,.7,r)+rust(214,1850,1.3,r)+rust(740,1880,.8,r);
s+=ink(body,'#5fa9b5',16)+clip(body,bi);
// bumper + lamps
s+=ink(S(rect(230,2,620,34,{r:14,step:150,j:3,rnd:r})),'#ded6c4',9)+line('M250 13H820','#fff',5);
s+=ink(S(circ(262,74,46,30,10,.04)),'#ffe58a',9)+ink(S(circ(818,74,46,30,10,.04)),'#ffe58a',9)+line('M238 66l30 -8M794 66l30 -8','#fff',7);
// hood
const hood=S([[232,150],[330,104],[540,90],[750,104],[850,150],[866,360],[840,556],[540,530],[240,556],[214,360]],true,7);
s+=line(hood,INK,9)+line(hood,'#a6dfd8',4,'transform="translate(3 6)" opacity=".8"');
// racing stripes, worn
s+=clip(hood,g(p('M396 80H446L436 560H380ZM636 80H686L700 560H646Z','#f4e6c6'),'filter="url(#wear)" opacity=".75"'));
// title painted on the hood
const warp=(x,y)=>[540+(x-540)*(1+(y-320)*.0003),y+((x-540)/330)**2*22];
const dk=c=>l=>p(`M${l.x-10} ${l.y+l.h*.6}Q${l.x+l.w/2} ${l.y+l.h*.48} ${l.x+l.w+10} ${l.y+l.h*.62}V${l.y+l.h+20}H${l.x-10}Z`,c)+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),'#fff6cf',7);
s+=chunky(word('TINY',{size:158,x:540,y:178,track:8,seed:2,j:1.5,rot:i=>[-5,3,-2,5][i],dy:i=>[4,-4,4,-6][i],warp}),{ex:4,ey:18,side:'#d9542f',side2:'#8f2c22',face:()=>'#fff0cc',deco:dk('#f4cf93'),iw:13});
s+=chunky(word('ROAD',{size:206,x:370,y:330,track:0,fit:330,seed:4,j:1.5,rot:i=>[-6,3,-3,4][i],dy:i=>[6,-4,4,-4][i],warp}).concat(word('TRIP',{size:206,x:722,y:330,track:0,fit:330,seed:9,j:1.5,rot:i=>[-4,3,-3,6][i],dy:i=>[-4,5,-6,2][i],warp})),{ex:5,ey:26,side:'#e0641a',side2:'#a83c17',face:()=>'#ffcf33',deco:dk('#f79a1f')});
const plate=S(rect(396,452,288,58,{r:10,step:90,j:2,rnd:r}));
s+=ink(plate,'#f6ecd4',8)+(()=>p(wd(word('BEST 2140 M',{size:42,x:540,y:482,track:3,seed:7,j:.6})),'#2f6e7c'))();
// windscreen
const ws=S([[226,604],[540,572],[854,604],[812,724],[540,706],[268,724]],true,9);
s+=ink(ws,'#274550',12)+clip(ws,p('M200 560L470 560L330 760L200 760Z','#4d8590','opacity=".9"')+p('M520 560H590L460 760H390Z','#4d8590','opacity=".7"')+p(S([[600,740],[620,668],[690,650],[752,672],[770,740]]),'#152a33')+p(S([[320,730],[350,690],[430,684],[456,730]]),'#152a33'));
s+=line('M530 716L330 624M790 716L620 612',INK,8)
// roof deck + rack
const roof=S(rect(222,740,636,866,{r:60,step:200,j:4,rnd:r}),true,7);
s+=ink(roof,'#4d95a3',9)+clip(roof,p('M222 740H300V1610H222Z','#7cc6c8','opacity=".7"')+daubs(r,240,740,600,860,['#5fa9b5','#3f8493'],50,220,40,1.5,.5));
for(const y of[800,985,1172,1340,1530])s+=p(L(rect(196,y+8,688,24,{r:8,step:200,j:2,rnd:r})),'#1d3640','opacity=".45" transform="translate(8 14)"')+ink(L(rect(190,y,700,24,{r:8,step:200,j:2,rnd:r})),'#b8bab2',8)+line(`M206 ${y+7}H870`,'#f1efe2',4);
for(const x of[204,852])s+=ink(L(rect(x,758,24,830,{r:8,step:200,j:2,rnd:r})),'#c8c8be',8)+line(`M${x+7} 776V1570`,'#f7f3e6',4);
// luggage
const lab=(t,x,y,sz,c,sh,seed,o={})=>{const w=word(t,{size:sz,x,y,track:4,seed,j:1.3,rot:i=>[-3,2,-1,3,-2,1][i%6],dy:i=>[0,-3,3,-2,3,0][i%6],...o});return p(wd(w),sh,'transform="translate(3 6)"')+p(wd(w),c)};
function bag(x,y,w,h,tilt,c,lt,dk,seed,inner,rr=26){const q=R(seed),d=S(rect(x,y,w,h,{r:rr,step:130,j:4,rnd:q}),true,7);return g(p(d,'#16282e','transform="translate(14 30)" opacity=".5"')+p(d,INK,`stroke="${INK}" stroke-width="13" transform="translate(3 18)"`)+p(d,dk,'transform="translate(2 15)"')+ink(d,c,11)+clip(d,p(`M${x-20} ${y+h*.68}L${x+w+20} ${y+h*.62}V${y+h+30}H${x-20}Z`,dk,'opacity=".4"')+daubs(q,x,y,w,h,[lt,dk],40,120,12,0,.35)+line(`M${x+22} ${y+9}H${x+w-30}`,lt,8))+inner,`transform="rotate(${tilt} ${x+w/2} ${y+h/2})"`)}
const stitch=(x,y,w,h,c)=>line(S(rect(x+17,y+16,w-34,h-32,{r:16,step:140,j:2,rnd:R(3)}),true,7),c,4,'stroke-dasharray="13 10"');
const corner=(x,y,w,h,c)=>[[x,y,1,1],[x+w,y,-1,1],[x+w,y+h,-1,-1],[x,y+h,1,-1]].map(([a,b,u,v])=>ink(S([[a+2*u,b+4*v],[a+50*u,b],[a+42*u,b+30*v],[a+28*u,b+44*v],[a,b+50*v]]),c,7)+p(S(circ(a+18*u,b+18*v,5,5,6)),'#ffe9a8')).join('');
const strap=(x,y,h,c,dk)=>ink(S(rect(x,y-6,34,h+26,{r:5,step:90,j:2,rnd:R(x)}),true,9),c,8)+line(`M${x+9} ${y+4}V${y+h}`,dk,3,'stroke-dasharray="9 7"')+ink(S(rect(x-7,y+h*.62,48,34,{r:7,step:60,j:1.5,rnd:R(5)})),'#e4b444',7)+p(`M${x+6} ${y+h*.62+10}h22v14h-22z`,c);
// PLAY: big tan suitcase
s+=bag(236,768,608,200,-2.2,'#e9a13b','#ffd27a','#a95c22',31,
 stitch(236,768,608,200,'#7c3f1b')+corner(236,768,608,200,'#8a4a26')+lab('PLAY',556,872,150,'#fff3d2','#6d3216',4)
 +g(ink(S(circ(300,858,40,40,12,.02)),'#e2583e',6)+p(L(circ(300,858,24,24,5)),'#fff0cc'),'transform="rotate(-14 300 858)"')
 +g(ink(S(rect(724,790,76,56,{r:6,step:60,j:2,rnd:R(8)})),'#f3ead2',6)+p('M730 838l22 -28l14 16l10 -10l18 22z','#3f9f9a'),'transform="translate(14 84) rotate(9 762 818)"'));
// NIGHT DRIVE: locked trunk
s+=bag(256,998,572,150,1.6,'#7d2c3c','#b9505a','#4a1628',37,
 [310,752].map(x=>strap(x,998,150,'#c98b45','#7c4a20')).join('')+lab('NIGHT DRIVE',552,1050,74,'#ffd98a','#3d0f20',5,{fit:386})+lab('0/2000',524,1113,42,'#ffd98a','#3d0f20',6)+coin(640,1112,20),18);
s+=padlock(262,1086,1.25);
// GARAGE: metal toolbox
s+=bag(230,1186,616,146,-1.1,'#d9432f','#ff8a62','#8c2020',41,
 ink(L(rect(420,1168,236,28,{r:12,step:80,j:2,rnd:R(4)})),'#c8c8be',8)+line('M236 1226H842','#8c2020',5)+line('M236 1231H842','#ff8a62',3)
 +[262,776].map(x=>ink(S(rect(x,1208,40,44,{r:6,step:50,j:1,rnd:R(x)})),'#d8d2c2',7)+line(`M${x+12} 1220h16M${x+12} 1236h16`,INK,4)).join('')+lab('GARAGE',540,1272,112,'#fff3d2','#6b1518',7),12);
// MISSIONS: rolled sleeping bag
const roll=S([[268,1378],[400,1366],[540,1372],[690,1364],[816,1380],[838,1432],[814,1486],[690,1498],[540,1492],[400,1500],[266,1484],[246,1430]],true,7);
s+=g(p(roll,'#16282e','transform="translate(14 28)" opacity=".5"')+ink(roll,'#6f9a45',12)+clip(roll,p('M200 1450Q540 1470 900 1446V1520H200Z','#46702f','opacity=".7"')+p('M200 1366Q540 1392 900 1366V1392Q540 1412 200 1396Z','#a5cb63','opacity=".8"')+daubs(r,240,1370,600,120,['#5d8839','#8ab653'],50,40,9,1.4,.6))
 +ink(S(circ(262,1431,25,50,12,.04)),'#c9d88e',8)+line('M262 1400C246 1410 246 1454 262 1456C274 1454 274 1418 263 1418C256 1424 257 1440 263 1438','#46702f',5)+[318,752].map(x=>strap(x,1366,122,'#8a4a26','#e0a868')).join('')+lab('MISSIONS',554,1430,78,'#fff8dc','#33521f',8,{fit:374}),'transform="rotate(1.4 540 1430)"');
// bungee cords
s+=line('M216 1556C400 1530 640 1580 864 1550',INK,15)+line('M216 1556C400 1530 640 1580 864 1550','#f0b53a',8)+line('M216 1556C400 1530 640 1580 864 1550','#d9432f',8,'stroke-dasharray="12 20"');
// rear window lip and bumper stickers on the tailgate
const rw2=S([[246,1622],[540,1612],[834,1622],[850,1668],[540,1682],[230,1668]],true,9);s+=ink(rw2,'#274550',10)+clip(rw2,p('M300 1600H420L380 1700H260Z','#4d8590'));
const st=[['share',246,1788,'#fff3d6','#c23f31',0],['cup',392,1802,'#ffcf4a','#5a2d16',1],['rank',540,1790,'#d9432f','#fff3d6',2],['gear',688,1802,'#2d4658','#ffd98a',3],['sound',834,1788,'#8cc15a','#25432a',4]];
st.forEach(([k,x,y,c,ic,n],i)=>{const q=R(70+i),sh=[S(rect(x-64,y-58,128,116,{r:22,step:80,j:4,rnd:q})),S(circ(x,y,68,66,12,.03,q)),L(Array.from({length:16},(_,m)=>{const a=m*Math.PI/8,z=m%2?62:76;return[x+Math.cos(a)*z,y+Math.sin(a)*z]})),L([[x-30,y-66],[x+30,y-66],[x+66,y-28],[x+66,y+28],[x+28,y+66],[x-30,y+66],[x-66,y+28],[x-66,y-30]]),S([[x-62,y-50],[x,y-62],[x+62,y-50],[x+58,y+18],[x,y+70],[x-58,y+18]])][n];
 s+=g(p(sh,'#1d3640','stroke="#1d3640" stroke-width="18" stroke-linejoin="round" opacity=".45" transform="translate(5 9)"')+p(sh,'#fffaf0','stroke="#fffaf0" stroke-width="18" stroke-linejoin="round"')+p(sh,c,`stroke="${INK}" stroke-width="5" stroke-linejoin="round"`)+clip(sh,p(`M${x-90} ${y+20}L${x+90} ${y+4}V${y+90}H${x-90}Z`,INK,'opacity=".12"'))+icon(k,x,y-2,84,ic),`transform="rotate(${[-8,5,-3,7,-5][i]} ${x} ${y})"`)});
s+=pal(-6,900,1,.3)+pal(1100,1330,1.05,.9)+pal(1086,130,.8,.1);
s+=ink(S([[884,752],[918,744],[926,850],[922,958],[886,950],[892,850]],true,8),'#274550',9);
// dog leaning out, ears in the wind
s+=g(ink(S([[4,-20],[60,-34],[92,0],[70,44],[10,40]]),'#c98548',10)+ink(S([[70,-34],[128,-30],[150,2],[126,34],[74,38],[56,2]]),'#dd9c58',10)+ink(S([[82,30],[106,34],[112,78],[92,112],[74,84]]),'#8d5230',9)+ink(S([[74,-26],[96,-38],[92,2],[78,46],[62,20]]),'#8d5230',9)
 +ink(S([[104,-56],[122,-78],[142,-56],[142,-28],[104,-26]]),'#f3dcb0',9)+ink(S(circ(124,-72,13,10,8,.04)),INK,3)+p(S(circ(106,-14,6,7,8)),INK)+p(S(circ(140,-14,6,7,8)),INK)+ink(S([[134,-44],[156,-34],[168,-4],[156,14],[144,-12]]),'#e8697a',7),'transform="translate(900 838) scale(.98)"');
out('b',s,'#6d5f5c');
