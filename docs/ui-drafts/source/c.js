const {INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,padlock,car,out,f}=require('./lib');const r=R(33);let s='';
let[d1,sky]=grad([[0,'#5b5a8c'],[.35,'#b06f93'],[.7,'#f29a7c'],[1,'#ffd08a']]);s+=d1+p('M0 0H1080V1100H0Z',sky);
s+=daubs(r,-60,0,1200,620,['#6f6a9c','#c97f98','#8d6796','#eaa08f'],80,480,50,-.1,.3)+daubs(r,-60,520,1200,420,['#ffc48a','#f7a27e','#ffe0a0'],50,420,34,-.05,.4);
s+=p(S(circ(250,850,170,165,14,.02)),'#ffe9ae','opacity=".35"')+p(S(circ(250,850,104,102,14,.01)),'#fff0c0');
const cloud=(x,y,k)=>g(p(S([[0,44],[40,14],[90,18],[130,-26],[200,-34],[250,4],[310,-8],[360,26],[420,44],[250,56],[100,56]]),'#ffd9b0')+p(S([[40,48],[120,30],[220,36],[320,28],[400,46],[250,55],[100,55]]),'#d98391','opacity=".75"'),`transform="translate(${x} ${y}) scale(${k})" opacity=".92"`);
s+=cloud(-110,170,.9)+cloud(800,560,1)+cloud(-80,640,.8)+cloud(860,90,.6);
// mountains to hills, near ones darker
const hill=(pts,c,lt,dk,seed,n=50)=>{const q=R(seed),d=S([...pts,[1200,2050],[-120,2050]],true,7);const top=Math.min(...pts.map(a=>a[1]));return g(p(d,c)+clip(d,daubs(q,-60,top,1200,520,[lt,dk,lt],n,260,42,.12,.45)+line(S(pts,false,7),lt,16,'opacity=".7" transform="translate(0 9)"')),'filter="url(#hand)"')};
s+=hill([[-120,900],[60,820],[190,880],[330,790],[470,870],[640,760],[800,850],[960,770],[1200,860]],'#a56f8c','#d08f97','#855a80',1,40);
s+=hill([[-120,1010],[120,930],[330,980],[560,900],[800,965],[1010,890],[1200,930]],'#7d8a62','#b3a868','#5b6f5c',2);
const farpine=(x,y,k,c)=>p(L([[x,y-70*k],[x+16*k,y-40*k],[x+9*k,y-40*k],[x+24*k,y-14*k],[x+12*k,y-14*k],[x+30*k,y+12*k],[x-30*k,y+12*k],[x-12*k,y-14*k],[x-24*k,y-14*k],[x-9*k,y-40*k],[x-16*k,y-40*k]]),c);
for(let i=0;i<22;i++){const x=r()*1080;s+=farpine(x,955+Math.sin(x*.012)*26+r()*20,.5+r()*.4,'#4c6355')}
s+=hill([[-120,1130],[90,1070],[360,1120],[620,1040],[880,1100],[1200,1020]],'#6f9a4a','#b6c25a','#4b7a45',3,70);
// road winding down through the hills
const far='M560 1062C640 1080 800 1090 850 1130C900 1180 640 1200 420 1270C160 1350 40 1440 220 1540C420 1640 900 1640 1120 1800L1120 2000L600 2000C560 1840 200 1760 40 1620C-120 1470 40 1320 340 1230C540 1170 760 1160 760 1136C750 1110 620 1090 552 1070Z';
s+=p(far,'#8a5c3a','transform="translate(0 12)" filter="url(#hand)"')+p(far,'#6b5c61','filter="url(#hand)"')+clip(far,daubs(r,-50,1060,1200,900,['#82707a','#554a52','#947c78'],80,190,18,.2,.5));
s+=line('M700 1110C860 1130 830 1160 560 1220C260 1290 -40 1430 130 1580C330 1720 760 1720 860 1960','#ffe2a0',11,'stroke-dasharray="58 44" filter="url(#hand)"');
// trees in the scenery style, outlined
const round=(x,y,k,c,lt,dk,seed)=>{const q=R(seed),a=circ(x,y-120*k,92*k,86*k,11,.09,q),d=S(a);return p(S(circ(x+30*k,y+4*k,100*k,18*k,10)),'#2d4634','opacity=".4"')+ink(L([[x-13*k,y-60*k],[x+13*k,y-60*k],[x+18*k,y+4*k],[x-18*k,y+4*k]]),'#7a4a30',8)+ink(d,c,10)+clip(d,p(S(circ(x+30*k,y-80*k,100*k,70*k,10,.08,q)),dk,'opacity=".75"')+p(S(circ(x-26*k,y-150*k,48*k,38*k,9,.12,q)),lt)+daubs(q,x-90*k,y-210*k,180*k,180*k,[lt,dk],16,44*k,20*k,-.4,.5))};
const pine=(x,y,k)=>{let o=p(S(circ(x+30*k,y+2,90*k,16*k,10)),'#2d4634','opacity=".4"')+ink(L([[x-11*k,y-40*k],[x+11*k,y-40*k],[x+14*k,y],[x-14*k,y]]),'#6d4330',7);[[0,96],[62,78],[120,56]].forEach(([u,w])=>{const b=y-(24+u)*k,d=S([[x,b-120*k],[x+w*.5*k,b-46*k],[x+w*k,b],[x+w*.45*k,b+12*k],[x,b+2*k],[x-w*.5*k,b+12*k],[x-w*k,b-2*k],[x-w*.5*k,b-46*k]],true,9);o+=ink(d,'#2f6b56',9)+clip(d,p(`M${x-w*k} ${b-130*k}H${x-6*k}L${x-18*k} ${b+20*k}H${x-w*1.2*k}Z`,'#5a9f70','opacity=".8"'))});return o};
s+=pine(1010,1190,1.05)+pine(930,1240,.72)+round(66,1290,1.05,'#5f9f46','#a7cf5c','#3b7644',4)+pine(168,1330,.7);
s+=round(1010,1600,1.1,'#dd8aa6','#f9c6cf','#a9557f',6);
// a slab of broken road: cracked asphalt on top, soil and roots below
function tufts(x1,x2,y,q,n,k=1){let o='';for(let i=0;i<n;i++){const x=x1+(x2-x1)*(i+.5)/n+(q()-.5)*16,h=(16+q()*18)*k;for(let j=-1;j<2;j++)o+=p(`M${f(x+j*7-6)} ${y+6}Q${f(x+j*9)} ${f(y-h*.5)} ${f(x+j*15)} ${f(y-h*(j?0.8:1))}Q${f(x+j*11+4)} ${f(y-h*.3)} ${f(x+j*7+7)} ${y+6}`,['#7fb045','#a6cd55','#5c8f3d'][j+1],`stroke="${INK}" stroke-width="3" stroke-linejoin="round"`);o+=p(S([[x-19,y+5],[x-8,y+1],[x+6,y+2],[x+19,y+5],[x+9,y+13],[x-3,y+10],[x-13,y+14]]),'#7fb045')}return o}
function slab(x,y,w,h,o){const q=R(o.seed),J=v=>(q()-.5)*2*v,th=o.th||34;const top=[];const N=6;for(let i=0;i<=N;i++)top.push([x+w*i/N+J(12),y+J(8)+(i==0||i==N?14:0)]);top.push([x+w+18+J(10),y+h*.36],[x+w+4+J(12),y+h*.72]);const bot=[];for(let i=N;i>=0;i--)bot.push([x+w*i/N+J(12),y+h+J(8)-(i==0||i==N?10:0)]);const pts=[...top,...bot,[x-16+J(10),y+h*.66],[x-6+J(12),y+h*.3]],d=L(pts);
 const under=[...bot.map(([a,b])=>[a,b-6]),...bot.slice().reverse().map(([a,b],i)=>[a+J(8)+(i==0?26:i==N?-26:0),b+th*(.7+q()*.6)])],u=L(under);
 let cr='';for(let i=0;i<4;i++){let X=x+w*(.08+q()*.86),Y=q()>.5?y-4:y+h+4,dy=Y<y+5?1:-1,D=`M${f(X)} ${f(Y)}`;for(let k=0;k<4;k++){X+=J(20);Y+=dy*(8+q()*13);D+=`L${f(X)} ${f(Y)}`}cr+=line(D,o.dk,5)+line(D,o.lt,2,'transform="translate(3 2)"')}
 let sp='';for(let i=0;i<70;i++)sp+=p(L(circ(x+q()*w,y+q()*h,2+q()*4,1.5+q()*3,5,.3,q)),q()>.5?o.lt:o.dk,'opacity=".6"');
 let st='';for(let i=0;i<9;i++){const X=x+w*(i+.6)/9.4+J(12);st+=ink(S(circ(X,y+h+th*.45+J(5),9+q()*8,6+q()*5,7,.2,q)),['#b9a58e','#8f7f78','#d2bb96'][i%3],4)}
 return g(p(u,INK,`stroke="${INK}" stroke-width="13" stroke-linejoin="round" transform="translate(2 5)"`)+p(u,'#80502f')+clip(u,p(`M${x-40} ${y+h+th*.6}H${x+w+40}V${y+h+th*2}H${x-40}Z`,'#54331f')+st)
 +ink(d,o.c,11)+clip(d,daubs(q,x,y,w,h,[o.lt,o.dk],34,90,13,0,.35)+p(L(pts.map(([a,b])=>[a+4,b+h*.74])),o.dk,'opacity=".35"')+sp+(o.paint||'')+cr+line(L(pts.map(([a,b])=>[a+3,b+7])),o.lt,8,'opacity=".9"'))+tufts(x+w*(o.g?.[0]??.02),x+w*(o.g?.[1]??.3),y+4,q,o.gn||4)+tufts(x+w*.82,x+w*.98,y+h+4,q,2,.8)+(o.in||''),`transform="rotate(${o.t||0} ${x+w/2} ${y+h/2})"`)}
const paint=(t,x,y,sz,c,sh,seed,o={})=>{const w=word(t,{size:sz,x,y,track:4,seed,j:1.4,rot:i=>[-3,2,-1,3,-2,1][i%6],dy:i=>[0,-4,3,-2,4,0][i%6],...o});return p(wd(w),sh,'transform="translate(3 6)"')+p(wd(w),c,o.clean?'':'filter="url(#wear)"')};
const dash=(y,x1,x2,c)=>{let o='';for(let X=x1;X<x2;X+=92)o+=`M${X} ${y}h54`;return line(o,c,10)};
s+=slab(268,646,544,164,{seed:3,t:-1.8,c:'#6f6268',lt:'#9a8a8a',dk:'#463b45',g:[.02,.26],paint:g(line('M240 668H850M240 790H850','#ffcf3f',9),'filter="url(#wear)"'),in:paint('PLAY',540,732,142,'#fff3d2','#3a2f38',4)});
s+=slab(290,874,520,134,{seed:14,t:1.6,c:'#a8453c',lt:'#dd7a5e',dk:'#6b2430',g:[.66,.94],paint:`<g opacity=".3">${[0,1,2,3,4,5,6].map(i=>p(`M${270+i*92} 860h44l-60 170h-44z`,'#ffe2b0')).join('')}</g>`,in:paint('NIGHT DRIVE',586,922,78,'#ffdf98','#4f1620',5,{fit:420,clean:1})+paint('0/2000',560,976,42,'#ffdf98','#4f1620',6,{clean:1})+coin(678,975,20)});
s+=padlock(284,948,1.3);
s+=slab(282,1066,516,130,{seed:25,t:-1.2,c:'#4f8f86',lt:'#92ccb0',dk:'#28595f',g:[.72,.98],paint:g(dash(1078,290,800,'#d9f0d4'),'filter="url(#wear)" opacity=".5"'),in:paint('GARAGE',540,1134,104,'#fff3d2','#20494f',7)});
s+=slab(306,1250,472,108,{seed:39,t:1.8,th:28,c:'#cdbb9b',lt:'#f4e7c8',dk:'#957e68',g:[.02,.24],in:paint('MISSIONS',542,1307,76,'#5a3436','#f7ecd2',8)});
// five kerb blocks
const ks=[['share',130,1712,'#8f7fa0','#c4b2c8','#54456a','#fff0d2'],['cup',335,1734,'#dda34c','#ffd98a','#97602c','#4c2818'],['rank',540,1718,'#6fae9f','#b5dfc4','#38706f','#1c3f46'],['gear',745,1738,'#77707e','#ada5ab','#443c4c','#ffe2a0'],['sound',950,1716,'#86a746','#c3d86c','#4c6f35','#23371f']];
ks.forEach(([k,x,y,c,lt,dk,ic],i)=>{const q=R(80+i),J=()=>(q()-.5)*14,w=82,h=78,sk=i<2?22:i>2?-22:0,D=30;const F=[[x-w+J(),y-h+J()],[x-w*.3,y-h-4+J()],[x+w+J(),y-h+J()],[x+w+4+J(),y+4],[x+w+J(),y+h+J()],[x+4,y+h+4+J()],[x-w+J(),y+h+J()],[x-w-5,y+J()]];
 const T=[F[0],F[1],F[2],[F[2][0]+sk,F[2][1]-D],[F[0][0]+sk,F[0][1]-D-3]];const sd=sk>0?[F[2],F[3],F[4],[F[4][0]+sk,F[4][1]-D],[F[2][0]+sk,F[2][1]-D]]:sk<0?[F[0],F[7],F[6],[F[6][0]+sk,F[6][1]-D],[F[0][0]+sk,F[0][1]-D-3]]:null;
 s+=p(S(circ(x+8,y+h+4,w+30,22,10)),'#2a2630','opacity=".45"')+(sd?ink(L(sd),dk,11):'')+ink(L(T),lt,11)+ink(L(F),c,11)+clip(L(F),daubs(q,x-w,y-h,2*w,2*h,[lt,dk],16,60,12,.1,.35)+p(`M${x-100} ${y+44}L${x+100} ${y+30}V${y+100}H${x-100}Z`,dk,'opacity=".4"')+line(L(F.map(([a,b])=>[a+4,b+6])),lt,7,'opacity=".8"')+line(`M${x+w-8} ${y-h}l-16 22l8 14l-14 16`,dk,4))+icon(k,x,y,98,ic,[-3,2,-2,4,-2][i])+(i%2==0?tufts(x-w+6+sk,x-w+70+sk,y-h-D+4,q,2,.9):tufts(x+20,x+w-6,y+h+10,q,2,.9))});
// title: letters cut from the road
const warp=(x,y)=>[x,y-64*Math.cos((x-540)/540*1.3)+58];
const cut=(lt,dk,band)=>l=>{const q=R(l.i*17+l.w|0);let o=daubs(q,l.x,l.y,l.w,l.h,[lt,dk],14,70,13,-.3,.4)+(band?p(`M${l.x-9} ${l.y+l.h*.64}L${l.x+l.w+9} ${l.y+l.h*.58}V${l.y+l.h+20}H${l.x-9}Z`,dk,'opacity=".45"'):'');for(let i=0;i<2;i++){let X=l.x+l.w*(.2+q()*.6),Y=i?l.y+l.h:l.y,D=`M${f(X)} ${f(Y)}`;for(let k=0;k<4;k++){X+=(q()-.5)*30;Y+=(i?-1:1)*(8+q()*16);D+=`L${f(X)} ${f(Y)}`}o+=line(D,'#5a3524',5)}return o+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),lt,9)};
const T1=word('TINY',{size:190,x:400,y:190,track:10,seed:3,j:3,poly:30,rot:i=>[-6,3,-4,7][i],dy:i=>[8,-8,4,-8][i],warp}),T2=word('ROAD TRIP',{size:260,x:540,y:410,track:4,fit:960,seed:8,j:3.2,poly:34,rot:i=>[-6,3,-3,4,0,-4,3,-3,7][i],dy:i=>[16,-6,8,-6,0,4,-8,8,-4][i],scale:i=>[1.12,1,1,1.04,.5,1.06,1,1,1.12][i],warp});
s+=chunky(T1,{ex:8,ey:28,side:'#5c5060',side2:'#3d3345',face:()=>'#a79ca4',deco:cut('#ded0cc','#6d6070',1)});
s+=chunky(T2,{ex:8,ey:40,side:'#a3602f',side2:'#6c3a22',face:()=>'#f6c65a',deco:cut('#fff0ae','#cf8432',1)});
// painted centre line across the big letters + growth on the ledges
[0,3,5,7].forEach(n=>{const l=T2[n];if(l){const q=R(n+90);s+=tufts(l.x+l.w*.12,l.x+l.w*.62,l.y+16,q,2,1)}});{const l=T1[1];s+=tufts(l.x+6,l.x+l.w-6,l.y+12,R(5),2,.9)}
const vine=(x,y,len,seed)=>{const q=R(seed);let o='',D=`M${x} ${y}`,X=x,Y=y,lf='';for(let i=0;i<len;i++){X+=(q()-.5)*16;Y+=19;D+=`L${f(X)} ${f(Y)}`;lf+=ink(S([[X,Y],[X+(i%2?17:-17),Y-9],[X+(i%2?25:-25),Y+3],[X+(i%2?12:-12),Y+10]]),i%3?'#8fbb4b':'#6a9c40',4)}return line(D,'#3f5f34',6)+lf};
s+=vine(T2[7].x+T2[7].w*.3,T2[7].y+T2[7].h+34,6,2)+vine(T2[0].x+34,T2[0].y+T2[0].h+34,4,6);
s+=car(690,96,1.02,-9);
s+=g(p(S(circ(0,0,24,16,9,.12)),'#ffe2c0')+p(S(circ(-34,12,16,11,9,.12)),'#ffe2c0'),'transform="translate(690 232)"');
out('c',s,'#b06f93');
