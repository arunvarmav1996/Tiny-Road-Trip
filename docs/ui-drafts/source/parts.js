const {INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,padlock,car,out,f}=require('./lib');function palm(x,y,h,lean,k,seed){const q=R(seed);const tx=x+lean,ty=y-h;let t='';const c=u=>[x+lean*u*u,y-h*u];const lft=[],rgt=[];for(let i=0;i<=9;i++){const u=i/9,a=c(u),w=(30-15*u)*k+(i%2?4:0);lft.push([a[0]-w,a[1]]);rgt.unshift([a[0]+w,a[1]])}const tr=S([...lft,...rgt],true,7);
 t+=ink(tr,'#a5683a',9)+clip(tr,(()=>{let o='';for(let i=0;i<16;i++){const a=c(i/16);o+=line(`M${a[0]-34*k} ${a[1]-8}Q${a[0]} ${a[1]+10} ${a[0]+34*k} ${a[1]-6}`,'#6d3d25',4)+p(`M${a[0]+4} ${a[1]-26}h40v60h-36z`,'#7d4a2b','opacity=".55"')}return o})());
 const fr=(a,len,col,lit)=>{const n=9,up=[],dn=[];const pt=u=>[Math.cos(a)*len*u,Math.sin(a)*len*u*.75+len*.62*u*u];for(let i=0;i<=n;i++){const u=i/n,b=pt(u),w=Math.sin(Math.min(1,u*1.08+.06)*Math.PI)*len*.17+3;up.push([b[0]+(i%2?6:0),b[1]-w*.55]);dn.unshift([b[0]-(Math.cos(a)*12),b[1]+w*(i%2?1.5:.55)])}
  const all=[...up,...dn].map(([X,Y])=>[tx+X*k+(q()-.5)*4,ty+Y*k]);const mid=S(Array.from({length:7},(_,i)=>{const b=pt(i/6);return[tx+b[0]*k,ty+b[1]*k]}),false);return ink(L(all),col,8)+clip(L(all),line(mid,lit,20*k,'transform="translate(0 -12)"'))+line(mid,'#2c5a3a',4)};
 for(const[a,l,c1,c2]of[[-2.5,250,'#3b7f45','#4f9a4e'],[-.7,250,'#3b7f45','#4f9a4e'],[3.0,240,'#5aa344','#8cc850'],[.1,250,'#5aa344','#8cc850'],[-2.05,240,'#6fb748','#a9dc5c'],[-1.1,235,'#6fb748','#a9dc5c'],[2.4,170,'#4d9745','#7fc04f'],[.75,170,'#4d9745','#7fc04f']])t+=fr(a,l,c1,c2);
 t+=ink(S(circ(tx-14,ty+16,17,17,8,.05)),'#7b4527',7)+ink(S(circ(tx+18,ty+20,18,18,8,.05)),'#8e5530',7);return t}

function board(y,h,x1,x2,tilt,o){const q=R(o.seed),cx=(x1+x2)/2;let pts=[];const J=v=>(q()-.5)*2*v;for(let i=0;i<=7;i++)pts.push([x1+(x2-x1)*i/7,y+J(6)]);
 if(o.end=='r')pts.push([x2+26,y+h*.16],[x2+86,y+h*.5],[x2+22,y+h*.88]);else pts.push([x2+14+J(8),y+h*.25],[x2-14,y+h*.38],[x2+22,y+h*.55],[x2-2,y+h*.7]);
 for(let i=7;i>=0;i--)pts.push([x1+(x2-x1)*i/7,y+h+J(6)]);
 if(o.end=='l')pts.push([x1-22,y+h*.88],[x1-86,y+h*.5],[x1-26,y+h*.14]);else pts.push([x1-18,y+h*.72],[x1+12,y+h*.6],[x1-22,y+h*.4],[x1-4,y+h*.22]);
 const d=L(pts);let gr='';for(let i=0;i<11;i++){const yy=y+h*(i+.5)/11+J(4);gr+=line(S([[x1-90,yy],[x1+(x2-x1)*.3,yy+J(9)],[x1+(x2-x1)*.65,yy+J(9)],[x2+90,yy+J(4)]],false),i%3?o.dk:o.lt,2+q()*4,'opacity=".55"')}
 let ch='';for(let i=0;i<16;i++){const e=q()>.5,X=e?(q()>.5?x1+J(30):x2+J(30)):x1+q()*(x2-x1),Y=e?y+q()*h:(q()>.5?y+q()*8:y+h-q()*8);const a=circ(X,Y,14+q()*34,4+q()*9,7,.35,q);ch+=p(L(a),'#c98f52')+p(L(a.map(([u,v])=>[u+3,v+4])),'#8b5530','opacity=".35"')}
 return g(p(d,INK,`stroke="${INK}" stroke-width="13" stroke-linejoin="round" transform="translate(3 20)"`)+p(d,'#7a4526','transform="translate(2 17)"')+ink(d,o.c,11)+clip(d,gr+p(`M${x1-100} ${y+h*.72}L${x2+100} ${y+h*.66}V${y+h+20}H${x1-100}Z`,o.dk,'opacity=".32"')+ch+line(L(pts.map(([a,b])=>[a+2,b+7])),o.lt,7,'opacity=".75"'))
 +(o.nail||[540]).map(X=>[X,y+17]).map(([a,b])=>ink(S(circ(a,b,9,9,7,.05)),'#c7c2b4',5)+p(S(circ(a-2,b-3,3,3,6)),'#fff')).join('')+(o.in||''),`transform="rotate(${tilt} ${cx} ${y+h/2})"`)}
const paint=(t,x,y,sz,c,sh,seed,o={})=>{const w=word(t,{size:sz,x,y,track:4,seed,j:1.4,rot:i=>[-3,2,-1,3,-2,1][i%6],dy:i=>[0,-4,3,-2,4,0][i%6],...o});return p(wd(w),sh,'transform="translate(4 6)"')+p(wd(w),c,'filter="url(#wear)"')};
function tuft(x,y,k,q){let o='';for(let i=0;i<11;i++){const a=(i-5)*9*k,h=(50+q()*46)*k;o+=p(`M${x+a*.6-6*k} ${y}Q${x+a} ${y-h*.6} ${x+a*1.9} ${y-h}Q${x+a*1.3} ${y-h*.4} ${x+a*.6+7*k} ${y}Z`,['#5e8f3c','#83b24a','#3f7440'][i%3],`stroke="${INK}" stroke-width="3" stroke-linejoin="round"`)}return o}
const warp=(x,y)=>[x,y-70*Math.cos((x-540)/540*1.35)+62];
const deco=l=>{const q=R(l.i*13+l.x|0);return p(`M${l.x-10} ${l.y+l.h*.6}Q${l.x+l.w/2} ${l.y+l.h*.5} ${l.x+l.w+10} ${l.y+l.h*.62}V${l.y+l.h+20}H${l.x-10}Z`,'#f79a1f','opacity=".8"')+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),'#fff3b0',9)+daubs(q,l.x,l.y,l.w,l.h,['#fff0a0','#f08a18'],9,50,7,-.5,.5)};
const T1=word('TINY',{size:205,x:338,y:262,track:6,seed:3,j:1.6,rot:i=>[-7,4,-3,6][i],dy:i=>[8,-6,4,-10][i],warp});
const T2=word('ROAD TRIP',{size:252,x:540,y:475,track:2,fit:960,seed:5,j:1.6,rot:i=>[-5,3,-3,4,0,-4,3,-2,6][i],dy:i=>[14,-6,6,-6,0,4,-8,6,-2][i],scale:i=>[1.12,1,.97,1.04,.5,1.06,.98,.98,1.12][i],warp});

const cloud=(x,y,k,o)=>g(p(S([[0,40],[30,12],[70,18],[100,-20],[160,-28],[200,4],[250,-4],[290,26],[330,40],[200,50],[90,52]]),'#fff6dc')+p(S([[20,42],[90,30],[170,36],[250,24],[320,41],[200,52],[90,54]]),'#f3cf9f','opacity=".8"'),`transform="translate(${x} ${y}) scale(${k})" opacity="${o}"`);

module.exports={palm,board,paint,tuft,T1,T2,deco,cloud};