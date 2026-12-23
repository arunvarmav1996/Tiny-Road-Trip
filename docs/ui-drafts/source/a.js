const {INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,padlock,car,out,f}=require('./lib');const r=R(7);let s='';
// sky, sun haze, sea
let[d1,sky]=grad([[0,'#3fa9b8'],[.45,'#8fd3c4'],[.8,'#fbe3a4'],[1,'#ffd083']]);s+=d1+p('M0 0H1080V900H0Z',sky);
s+=daubs(r,-60,0,1200,520,['#2f97ab','#6fc3bf','#b5e2cb'],70,420,46,-.12,.28);
s+=p(S(circ(800,770,115,115,14,.01)),'#fff3c4')+p(S(circ(800,770,190,180,14,.03)),'#fff3c4','opacity=".35"');
const cloud=(x,y,k,o)=>g(p(S([[0,40],[30,12],[70,18],[100,-20],[160,-28],[200,4],[250,-4],[290,26],[330,40],[200,50],[90,52]]),'#fff6dc')+p(S([[20,42],[90,30],[170,36],[250,24],[320,41],[200,52],[90,54]]),'#f3cf9f','opacity=".8"'),`transform="translate(${x} ${y}) scale(${k})" opacity="${o}"`);
s+=cloud(-90,560,1.2,.9)+cloud(760,500,1,.85)+cloud(420,650,.7,.7);
let[d2,sea]=grad([[0,'#4fbcb5'],[1,'#157f93']]);s+=d2+p('M0 800C300 792 700 806 1080 798V1500H0Z',sea);
s+=daubs(r,-50,815,1180,420,['#8fe0cf','#0f7288','#c9f3dd','#2a9da6'],150,170,13,0,.55);
s+=daubs(r,700,805,200,260,['#fff1b8'],34,110,12,0,.8);
// headland + road
s+=g(p(S([[-60,860],[-40,640],[60,600],[150,618],[230,690],[330,716],[400,790],[470,812],[300,850]]),'#5e9e6a')+p(S([[-60,860],[-40,720],[60,690],[160,730],[250,770],[380,808],[300,850]]),'#3d7f62')+p(S([[-60,860],[80,790],[200,800],[330,800],[470,815],[300,850]]),'#d9a45e'),'filter="url(#hand)"');
s+=g(ink(S([[545,805],[560,760],[590,752],[625,770],[640,806]]),'#7d8a86',0)+p(S([[560,806],[575,768],[592,762],[596,806]]),'#aab5a8'),'opacity=".9"');
// sand
let[d3,sand]=grad([[0,'#ffd98d'],[.4,'#f3b65c'],[1,'#dd8f3e']]);
const shore=[[-60,1120],[120,1100],[300,1150],[470,1180],[640,1160],[820,1100],[1000,1075],[1160,1080],[1160,2000],[-60,2000]];
s+=p(S(shore.map(([x,y])=>[x,y<1900?y-46:y])),'#eafbe6','filter="url(#rough)"')+p(S(shore.map(([x,y])=>[x,y<1900?y-22:y])),'#c99a5b','filter="url(#hand)"')+d3+p(S(shore),sand,'filter="url(#hand)"');
s+=daubs(r,-60,1200,1200,720,['#ffe3a0','#d98a3c','#f9c876','#e39c48'],130,230,30,.08,.38);
for(let i=0;i<60;i++){const x=r()*1080,y=1200+r()*700;s+=p(S(circ(x,y,4+r()*7,3+r()*4,7,.2,r)),r()>.5?'#b66f30':'#fff0c0','opacity=".6"')}
// road coming up from bottom left behind the post
const road='M-80 1960C60 1700 380 1560 760 1400C900 1340 1010 1290 1120 1190L1120 1290C1030 1380 940 1440 830 1500C560 1650 460 1760 420 1960Z';
s+=p(road,'#a8713a','transform="translate(0 12)" filter="url(#hand)"')+p(road,'#6d5f5c','filter="url(#hand)"')+clip(road,daubs(r,-80,1200,1200,760,['#7f706a','#584b4b','#8d7c70'],90,200,18,-.5,.5));
s+=line('M170 1940C290 1740 520 1610 800 1452C930 1380 1040 1320 1120 1240','#ffe9b0',13,'stroke-dasharray="74 52" filter="url(#hand)"');
// pebbles, tufts
// palms
function palm(x,y,h,lean,k,seed){const q=R(seed);const tx=x+lean,ty=y-h;let t='';const c=u=>[x+lean*u*u,y-h*u];const lft=[],rgt=[];for(let i=0;i<=9;i++){const u=i/9,a=c(u),w=(30-15*u)*k+(i%2?4:0);lft.push([a[0]-w,a[1]]);rgt.unshift([a[0]+w,a[1]])}const tr=S([...lft,...rgt],true,7);
 t+=ink(tr,'#a5683a',9)+clip(tr,(()=>{let o='';for(let i=0;i<16;i++){const a=c(i/16);o+=line(`M${a[0]-34*k} ${a[1]-8}Q${a[0]} ${a[1]+10} ${a[0]+34*k} ${a[1]-6}`,'#6d3d25',4)+p(`M${a[0]+4} ${a[1]-26}h40v60h-36z`,'#7d4a2b','opacity=".55"')}return o})());
 const fr=(a,len,col,lit)=>{const n=9,up=[],dn=[];const pt=u=>[Math.cos(a)*len*u,Math.sin(a)*len*u*.75+len*.62*u*u];for(let i=0;i<=n;i++){const u=i/n,b=pt(u),w=Math.sin(Math.min(1,u*1.08+.06)*Math.PI)*len*.17+3;up.push([b[0]+(i%2?6:0),b[1]-w*.55]);dn.unshift([b[0]-(Math.cos(a)*12),b[1]+w*(i%2?1.5:.55)])}
  const all=[...up,...dn].map(([X,Y])=>[tx+X*k+(q()-.5)*4,ty+Y*k]);const mid=S(Array.from({length:7},(_,i)=>{const b=pt(i/6);return[tx+b[0]*k,ty+b[1]*k]}),false);return ink(L(all),col,8)+clip(L(all),line(mid,lit,20*k,'transform="translate(0 -12)"'))+line(mid,'#2c5a3a',4)};
 for(const[a,l,c1,c2]of[[-2.5,250,'#3b7f45','#4f9a4e'],[-.7,250,'#3b7f45','#4f9a4e'],[3.0,240,'#5aa344','#8cc850'],[.1,250,'#5aa344','#8cc850'],[-2.05,240,'#6fb748','#a9dc5c'],[-1.1,235,'#6fb748','#a9dc5c'],[2.4,170,'#4d9745','#7fc04f'],[.75,170,'#4d9745','#7fc04f']])t+=fr(a,l,c1,c2);
 t+=ink(S(circ(tx-14,ty+16,17,17,8,.05)),'#7b4527',7)+ink(S(circ(tx+18,ty+20,18,18,8,.05)),'#8e5530',7);return t}
s+=p(S(circ(1075,1246,120,20,10)),'#8a4f26','opacity=".35"')+p(S(circ(110,1338,130,20,10)),'#8a4f26','opacity=".35"');s+=palm(1010,1240,640,-20,.95,3);s+=palm(40,1330,560,-25,1.05,5);
// signpost
const post=S([[506,560],[540,548],[576,560],[582,900],[576,1300],[588,1640],[500,1642],[508,1300],[502,900]],true,9);
s+=p(S([[430,1650],[560,1620],[800,1600],[960,1622],[760,1660],[560,1676]]),'#7d4a2b','opacity=".35"');
s+=ink(post,'#94592f',11)+clip(post,p('M548 500h60v1200h-60z','#6b3c22','opacity=".6"')+line('M520 560C516 900 526 1200 516 1640M534 560C540 800 530 1100 540 1640','#c98c50',5));
function board(y,h,x1,x2,tilt,o){const q=R(o.seed),cx=(x1+x2)/2;let pts=[];const J=v=>(q()-.5)*2*v;for(let i=0;i<=7;i++)pts.push([x1+(x2-x1)*i/7,y+J(6)]);
 if(o.end=='r')pts.push([x2+26,y+h*.16],[x2+86,y+h*.5],[x2+22,y+h*.88]);else pts.push([x2+14+J(8),y+h*.25],[x2-14,y+h*.38],[x2+22,y+h*.55],[x2-2,y+h*.7]);
 for(let i=7;i>=0;i--)pts.push([x1+(x2-x1)*i/7,y+h+J(6)]);
 if(o.end=='l')pts.push([x1-22,y+h*.88],[x1-86,y+h*.5],[x1-26,y+h*.14]);else pts.push([x1-18,y+h*.72],[x1+12,y+h*.6],[x1-22,y+h*.4],[x1-4,y+h*.22]);
 const d=L(pts);let gr='';for(let i=0;i<11;i++){const yy=y+h*(i+.5)/11+J(4);gr+=line(S([[x1-90,yy],[x1+(x2-x1)*.3,yy+J(9)],[x1+(x2-x1)*.65,yy+J(9)],[x2+90,yy+J(4)]],false),i%3?o.dk:o.lt,2+q()*4,'opacity=".55"')}
 let ch='';for(let i=0;i<16;i++){const e=q()>.5,X=e?(q()>.5?x1+J(30):x2+J(30)):x1+q()*(x2-x1),Y=e?y+q()*h:(q()>.5?y+q()*8:y+h-q()*8);const a=circ(X,Y,14+q()*34,4+q()*9,7,.35,q);ch+=p(L(a),'#c98f52')+p(L(a.map(([u,v])=>[u+3,v+4])),'#8b5530','opacity=".35"')}
 return g(p(d,INK,`stroke="${INK}" stroke-width="13" stroke-linejoin="round" transform="translate(3 20)"`)+p(d,'#7a4526','transform="translate(2 17)"')+ink(d,o.c,11)+clip(d,gr+p(`M${x1-100} ${y+h*.72}L${x2+100} ${y+h*.66}V${y+h+20}H${x1-100}Z`,o.dk,'opacity=".32"')+ch+line(L(pts.map(([a,b])=>[a+2,b+7])),o.lt,7,'opacity=".75"'))
 +(o.nail||[540]).map(X=>[X,y+17]).map(([a,b])=>ink(S(circ(a,b,9,9,7,.05)),'#c7c2b4',5)+p(S(circ(a-2,b-3,3,3,6)),'#fff')).join('')+(o.in||''),`transform="rotate(${tilt} ${cx} ${y+h/2})"`)}
const paint=(t,x,y,sz,c,sh,seed,o={})=>{const w=word(t,{size:sz,x,y,track:4,seed,j:1.4,rot:i=>[-3,2,-1,3,-2,1][i%6],dy:i=>[0,-4,3,-2,4,0][i%6],...o});return p(wd(w),sh,'transform="translate(4 6)"')+p(wd(w),c,'filter="url(#wear)"')};
s+=board(640,176,265,800,-2.5,{seed:11,c:'#f6c343',lt:'#ffe58c',dk:'#d58a1e',end:'r',in:paint('PLAY',538,733,150,'#4a2316','#ffe9a0',4)});
s+=board(868,150,300,835,1.8,{seed:23,nail:[800],c:'#a63a35',lt:'#d8655a',dk:'#6b1f27',end:'x',in:paint('NIGHT DRIVE',598,934,78,'#ffd98a','#5b1a21',5,{fit:430})+paint('0/2000',572,990,42,'#ffd98a','#5b1a21',6)+coin(690,989,20)});
s+=padlock(282,950,1.35);
s+=board(1074,146,290,800,-1.4,{seed:31,c:'#3f9f9a',lt:'#86d6c4',dk:'#1f6a72',end:'l',in:paint('GARAGE',545,1150,108,'#fff1cf','#1d5a62',7)});
s+=board(1270,118,318,770,2.2,{seed:47,c:'#e7d9bd',lt:'#fffaf0',dk:'#b99f7b',end:'r',in:paint('MISSIONS',548,1331,80,'#5a3626','#fffdf2',8)});
// grass at post foot
function tuft(x,y,k,q){let o='';for(let i=0;i<11;i++){const a=(i-5)*9*k,h=(50+q()*46)*k;o+=p(`M${x+a*.6-6*k} ${y}Q${x+a} ${y-h*.6} ${x+a*1.9} ${y-h}Q${x+a*1.3} ${y-h*.4} ${x+a*.6+7*k} ${y}Z`,['#5e8f3c','#83b24a','#3f7440'][i%3],`stroke="${INK}" stroke-width="3" stroke-linejoin="round"`)}return o}
s+=tuft(500,1662,1.1,r)+tuft(600,1668,.8,r)+tuft(945,1290,.9,r)+tuft(120,1372,1,r);
// painted beach stones
const st=[['share',128,1770,'#e8dcc6','#b7a58b','#b5452f'],['cup',334,1790,'#f0bf52','#b97c22','#5a2d16'],['rank',541,1772,'#7fc7bb','#3c8785','#123f4a'],['gear',748,1792,'#a7adb5','#666c7b','#2c2b3a'],['sound',950,1768,'#ef8f6a','#b4512f','#fff1cf']];
st.forEach(([k,x,y,c,dk,ic],i)=>{const q=R(60+i),pt=circ(x,y,88+q()*10,74+q()*10,9,.07,q),d=S(pt);s+=p(S(circ(x+16,y+62,96,34,10,.05)),'#6b3a1e','opacity=".38"')+p(d,INK,`stroke="${INK}" stroke-width="12" transform="translate(2 14)"`)+p(d,dk,'transform="translate(1 12)"')+ink(d,c,10)+clip(d,p(S(circ(x+34,y+58,120,56,10,.06)),dk,'opacity=".55"')+p(S(circ(x-28,y-50,52,18,9,.1)),'#fff','opacity=".45"')+daubs(q,x-90,y-80,180,160,[dk,'#fff'],14,30,5,.4,.4))+icon(k,x,y-2,96,ic,[-4,3,-2,5,-3][i])});
// title
const warp=(x,y)=>[x,y-70*Math.cos((x-540)/540*1.35)+62];
const deco=l=>{const q=R(l.i*13+l.x|0);return p(`M${l.x-10} ${l.y+l.h*.6}Q${l.x+l.w/2} ${l.y+l.h*.5} ${l.x+l.w+10} ${l.y+l.h*.62}V${l.y+l.h+20}H${l.x-10}Z`,'#f79a1f','opacity=".8"')+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),'#fff3b0',9)+daubs(q,l.x,l.y,l.w,l.h,['#fff0a0','#f08a18'],9,50,7,-.5,.5)};
const T1=word('TINY',{size:205,x:338,y:262,track:6,seed:3,j:1.6,rot:i=>[-7,4,-3,6][i],dy:i=>[8,-6,4,-10][i],warp});
const T2=word('ROAD TRIP',{size:252,x:540,y:475,track:2,fit:960,seed:5,j:1.6,rot:i=>[-5,3,-3,4,0,-4,3,-2,6][i],dy:i=>[14,-6,6,-6,0,4,-8,6,-2][i],scale:i=>[1.12,1,.97,1.04,.5,1.06,.98,.98,1.12][i],warp});
s+=chunky(T1,{ex:5,ey:26,side:'#2f8f95',side2:'#1b5f70',face:()=>'#fff0cc',deco:l=>p(`M${l.x-10} ${l.y+l.h*.62}Q${l.x+l.w/2} ${l.y+l.h*.5} ${l.x+l.w+10} ${l.y+l.h*.6}V${l.y+l.h+20}H${l.x-10}Z`,'#f4cf93')+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),'#fff',8)});
s+=chunky(T2,{ex:6,ey:34,side:'#e0641a',side2:'#a83c17',face:()=>'#ffcf33',deco});
s+=g(p(S(circ(-36,120,30,22,9,.12)),'#fff6dc')+p(S(circ(-82,136,20,15,9,.12)),'#fff6dc')+p(S(circ(-6,142,18,13,9,.12)),'#fff6dc'),'transform="translate(668 186)" opacity=".95"')+car(650,132,1.2,-12);
out('a',s,'#8fd3c4');
