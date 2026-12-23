const ot=require('opentype.js'),fs=require('fs'),cp=require('child_process');
const font=ot.loadSync(__dirname+'/lg.ttf');
const INK='#33201a';let uid=0;const id=()=>'i'+(++uid);const f=n=>(+n).toFixed(1);
function R(s){return()=>{s|=0;s=s+0x6D2B79F5|0;let t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
const L=p=>'M'+p.map(a=>f(a[0])+' '+f(a[1])).join('L')+'Z';
function S(p,closed=true,k=6){const n=p.length,g=i=>closed?p[(i+n)%n]:p[Math.max(0,Math.min(n-1,i))];let d='M'+f(p[0][0])+' '+f(p[0][1]);
 for(let i=0;i<(closed?n:n-1);i++){const a=g(i-1),b=g(i),c=g(i+1),e=g(i+2);d+=`C${f(b[0]+(c[0]-a[0])/k)} ${f(b[1]+(c[1]-a[1])/k)} ${f(c[0]-(e[0]-b[0])/k)} ${f(c[1]-(e[1]-b[1])/k)} ${f(c[0])} ${f(c[1])}`}return d+(closed?'Z':'')}
// points round a rectangle, corners cut, jittered
function rect(x,y,w,h,{r=20,step=70,j=4,rnd=R(1)}={}){const o=[],J=()=>(rnd()-.5)*2*j;const seg=(x1,y1,x2,y2)=>{const n=Math.max(1,Math.round(Math.hypot(x2-x1,y2-y1)/step));for(let i=0;i<=n;i++)o.push([x1+(x2-x1)*i/n+J(),y1+(y2-y1)*i/n+J()])};
 seg(x+r,y,x+w-r,y);seg(x+w,y+r,x+w,y+h-r);seg(x+w-r,y+h,x+r,y+h);seg(x,y+h-r,x,y+r);return o}
const circ=(x,y,rx,ry=rx,n=12,j=0,rnd=R(1))=>Array.from({length:n},(_,i)=>{const a=i/n*Math.PI*2,k=1+(rnd()-.5)*2*j;return[x+Math.cos(a)*rx*k,y+Math.sin(a)*ry*k]});
const p=(d,fill,x='')=>`<path d="${d}" fill="${fill}" ${x}/>`;
const line=(d,c,w,x='')=>`<path d="${d}" fill="none" stroke="${c}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round" ${x}/>`;
const g=(s,x='')=>`<g ${x}>${s}</g>`;
const clip=(d,s)=>{const i=id();return`<clipPath id="${i}"><path d="${d}"/></clipPath><g clip-path="url(#${i})">${s}</g>`};
const ink=(d,fill,w=9)=>p(d,INK,`stroke="${INK}" stroke-width="${w}" stroke-linejoin="round" transform="translate(1.5 3)"`)+p(d,fill,`stroke="${INK}" stroke-width="${w*.55}" stroke-linejoin="round"`);
const grad=(stops,x2=0,y2=1,x1=0,y1=0)=>{const i=id();return[`<linearGradient id="${i}" x1="${x1}" y1="${y1}" x2="${x2}" y2="${y2}">${stops.map(s=>`<stop offset="${s[0]}" stop-color="${s[1]}" stop-opacity="${s[2]??1}"/>`).join('')}</linearGradient>`,`url(#${i})`]};
// brush daubs: short tapered strokes
function daubs(rnd,x,y,w,h,cols,n,len,th,ang=0,op=.5){let s='';for(let i=0;i<n;i++){const a=x+rnd()*w,b=y+rnd()*h,l=len*(.4+rnd()),t=th*(.4+rnd()),q=ang+(rnd()-.5)*.35;const c=Math.cos(q),e=Math.sin(q),P=(u,v)=>[a+u*c-v*e,b+u*e+v*c];
 s+=p(S([P(-l/2,0),P(-l/4,-t/2),P(l/4,-t*.4),P(l/2,t*.1),P(l/5,t/2),P(-l/4,t*.4)]),cols[Math.floor(rnd()*cols.length)],`opacity="${f(op*(.4+rnd()*.6))}"`)}return s}
// lettering: glyph outlines, bent and jittered so no two repeats match
function word(t,{size=100,x=0,y=0,track=0,rot=()=>0,dy=()=>0,scale=()=>1,warp=null,fit=0,poly=0,seed=1,j=0}={}){const rnd=R(seed);let adv=[...t].map((c,i)=>font.charToGlyph(c).advanceWidth/font.unitsPerEm*size*scale(i)+track);let W=adv.reduce((a,b)=>a+b,0)-track;if(fit&&W>fit){const k=fit/W;return word(t,{size:size*k,x,y,track:track*k,rot,dy,scale,warp,poly,seed,j})}
 let cx=x-W/2;const out=[];[...t].forEach((c,i)=>{const sz=size*scale(i),gl=font.charToGlyph(c),w=adv[i]-track;const path=gl.getPath(0,0,sz);const cs=[];let cur,px,py;const add=(X,Y)=>{cur.push([X,Y])};
  for(const m of path.commands){if(m.type=='M'){cur=[];cs.push(cur);add(m.x,m.y)}else if(m.type=='L'){const n=Math.max(1,Math.round(Math.hypot(m.x-px,m.y-py)/(poly||22)));for(let k=1;k<=n;k++)add(px+(m.x-px)*k/n,py+(m.y-py)*k/n)}else if(m.type=='Q'||m.type=='C'){const n=poly?2:6;for(let k=1;k<=n;k++){const u=k/n,v=1-u;m.type=='Q'?add(v*v*px+2*v*u*m.x1+u*u*m.x,v*v*py+2*v*u*m.y1+u*u*m.y):add(v**3*px+3*v*v*u*m.x1+3*v*u*u*m.x2+u**3*m.x,v**3*py+3*v*v*u*m.y1+3*v*u*u*m.y2+u**3*m.y)}}if(m.type!='Z'){px=m.x;py=m.y}}
  const a=rot(i)*Math.PI/180,ox=w/2,oy=-sz*.36;const T=([X,Y])=>{X-=ox;Y-=oy;if(poly){X+=(rnd()-.5)*2*j;Y+=(rnd()-.5)*2*j}else{const h=(seed*7+i*31);X+=Math.sin(Y*.035+h)*j*2;Y+=Math.sin(X*.04+h*1.7)*j*2}let u=X*Math.cos(a)-Y*Math.sin(a)+cx+ox,v=X*Math.sin(a)+Y*Math.cos(a)+y+dy(i);return warp?warp(u,v):[u,v]};
  const chip=q=>{if(!poly)return q;const o=[];q.forEach((c,k)=>{const a=q[(k-1+q.length)%q.length],b=q[(k+1)%q.length],l=o[o.length-1];let t=Math.abs(Math.atan2(b[1]-c[1],b[0]-c[0])-Math.atan2(c[1]-a[1],c[0]-a[0]));t=Math.min(t,Math.PI*2-t);if(!l||t>.7||Math.hypot(c[0]-l[0],c[1]-l[1])>=poly*.9)o.push(c)});return o.length>3?o:q};
  const pts=cs.filter(q=>q.length>2).map(chip).map(q=>q.map(T));if(pts.length){const all=pts.flat(),xs=all.map(q=>q[0]),ys=all.map(q=>q[1]);out.push({c,i,pts,d:pts.map(L).join(''),x:Math.min(...xs),y:Math.min(...ys),w:Math.max(...xs)-Math.min(...xs),h:Math.max(...ys)-Math.min(...ys)})}cx+=adv[i]});return out}
const wd=ls=>ls.map(l=>l.d).join('');
function chunky(ls,{ex=6,ey=26,side='#c0560f',side2='#8a3410',face=()=>'#ffd23e',deco=()=>'',iw=14}){return ls.map(l=>{let a='',b='';const n=Math.ceil(Math.max(Math.abs(ex),Math.abs(ey))/2);for(let k=n;k>=0;k--){const t=`transform="translate(${f(ex*k/n)} ${f(ey*k/n)})"`;a+=p(l.d,INK,`stroke="${INK}" stroke-width="${iw}" stroke-linejoin="round" ${t}`);if(k)b+=p(l.d,k>n*.55?side2:side,t)}
 return a+b+p(l.d,face(l),`stroke="${INK}" stroke-width="3" stroke-linejoin="round"`)+clip(l.d,deco(l))}).join('')}
const icons={// 100x100, single colour paths
 share:c=>p('M14 34C24 30 38 31 46 30L45 42C38 43 31 42 26 44L28 78L71 76L70 62L82 60L84 88C62 90 38 89 16 90C13 72 15 52 14 34Z',c)+p('M58 10L93 36L61 61L60 47C50 47 42 52 36 63C36 44 44 28 59 25Z',c),
 cup:c=>p('M26 12L75 11C75 18 75 20 74 22L90 21C92 40 84 52 68 54C64 60 60 63 56 64L57 76L70 79L71 90L30 91L30 80L43 76L44 64C39 63 35 59 32 54C16 52 8 40 10 22L26 23ZM27 32L19 31C19 38 22 43 29 45ZM73 31L72 45C78 43 81 38 82 31Z',c,'fill-rule="evenodd"'),
 rank:c=>p('M36 34L64 33L65 88L36 89ZM6 55L32 54L32 89L7 89ZM69 63L94 62L94 88L69 88Z',c)+p('M50 4L55 14L66 15L58 22L60 32L50 27L41 32L43 22L35 15L46 14Z',c),
 gear:c=>{let o=[];for(let i=0;i<8;i++){const a=i*Math.PI/4+.06;for(const[q,r]of[[-.26,31],[-.19,44],[.18,45],[.27,31]])o.push([50+Math.cos(a+q)*r,50+Math.sin(a+q)*r])}return p(L(o)+S(circ(50,50,14,15,9,.05).reverse()),c,'fill-rule="evenodd"')},
 sound:c=>p('M8 36L26 35L50 13L52 88L27 66L8 66Z',c)+line('M63 36C70 45 70 57 63 66',c,9)+line('M76 23C90 40 90 62 77 79',c,9)};
const icon=(k,x,y,s,c,r=0)=>g(icons[k](c),`transform="translate(${x-s/2} ${y-s/2}) rotate(${r} ${s/2} ${s/2}) scale(${s/100})"`);
const coin=(x,y,r)=>ink(S(circ(x,y,r,r,11,.03)),'#e9a21b',7)+p(S(circ(x-r*.05,y-r*.06,r*.72,r*.72,9,.03)),'#ffd552')+p(S([[x-r*.2,y-r*.42],[x+r*.12,y-r*.44],[x+r*.14,y+r*.4],[x-r*.18,y+r*.42]]),'#c87a12');
function padlock(x,y,s){const T=`transform="translate(${x} ${y}) scale(${s})"`;return g(line('M-24 -18C-26 -66 26 -68 25 -18',INK,27)+line('M-24 -18C-26 -66 26 -68 25 -18','#a9b0b5',14)+line('M-27 -24C-26 -56 0 -60 8 -55','#e4e8e6',4)+ink('M-42 -20C-20 -25 22 -25 43 -19C47 4 45 30 40 46C16 53 -20 53 -40 47C-46 26 -46 2 -42 -20Z','#d99a2b',10)+p('M-37 -14C-18 -19 14 -19 36 -15C38 -8 38 0 37 5C14 -2 -16 -2 -39 6C-40 -2 -39 -8 -37 -14Z','#f7c95a')+p('M0 2C10 2 13 14 5 20L9 37L-9 37L-5 20C-13 14 -10 2 0 2Z',INK),T)}
// the game's rusty blue car, side view, facing right, about 300x150
function car(x,y,s,r=0,extra=''){const body='M8 92C6 74 12 66 34 62L70 57C82 36 92 21 108 17C136 12 176 13 194 19C208 25 220 42 230 57C254 60 276 64 284 74C290 84 290 96 286 104C200 112 90 112 12 106Z';
 const wheel=q=>ink(S(circ(q,106,27,27,12,.02)),'#3a3336',8)+p(S(circ(q,106,14,14,9,.05)),'#d8d2c2')+p(S(circ(q+1,107,6,6,7,.05)),'#7a6d62');
 return g(extra+line('M96 10L206 10',INK,9)+line('M112 18L112 8M190 18L190 8',INK,8)+ink(S([[70,0],[110,-14],[190,-13],[262,-2],[190,7],[110,8]]),'#f6e2b4',8)+line('M84 -1C140 -4 200 -4 248 -2','#e2583e',5)
 +ink(body,'#5fa9b5',10)+clip(body,p('M0 86C90 76 200 80 300 84L300 130L0 130Z','#3f7f90')+p('M10 66L76 60L230 62L290 76L290 80C200 68 90 68 6 78Z','#93d0d2')+p('M22 88C32 80 44 90 52 84C62 92 50 104 34 104C24 102 18 96 22 88ZM206 92C222 84 236 92 244 100L240 112L204 112Z','#b9552f')+p('M120 80C128 76 134 82 142 80C144 88 130 92 122 90Z','#c8683a'))
 +ink('M86 56C94 40 102 29 112 27L142 25L142 56Z','#dff1e6',6)+ink('M152 25L186 27C198 32 206 44 213 57L152 56Z','#dff1e6',6)+p('M98 52L116 30L126 29L110 53ZM166 53L176 29L184 30L182 54Z','#fff','opacity=".8"')
 +line('M147 60L146 100',INK,4)+line('M156 70L170 70',INK,5)+ink(S(circ(276,82,9,10,8,.04)),'#ffe58a',6)+ink('M4 98L30 98L30 108L4 107Z','#e8e0cc',6)+ink('M262 98L294 97L294 107L262 108Z','#e8e0cc',6)+wheel(66)+wheel(228),`transform="translate(${x} ${y}) rotate(${r}) scale(${s})"`)}
function out(name,body,bg){const svg=`<svg xmlns="http://www.w3.org/2000/svg" width="1080" height="1920" viewBox="0 0 1080 1920"><defs>
<filter id="hand" x="-5%" y="-5%" width="110%" height="110%"><feTurbulence type="fractalNoise" baseFrequency=".018" numOctaves="2" seed="4"/><feDisplacementMap in="SourceGraphic" scale="7" xChannelSelector="R" yChannelSelector="G"/></filter>
<filter id="rough" x="-5%" y="-5%" width="110%" height="110%"><feTurbulence type="fractalNoise" baseFrequency=".06" numOctaves="3" seed="9"/><feDisplacementMap in="SourceGraphic" scale="9" xChannelSelector="R" yChannelSelector="G"/></filter>
<filter id="soft"><feGaussianBlur stdDeviation="10"/></filter>
<filter id="wear" x="-5%" y="-5%" width="110%" height="110%"><feTurbulence type="fractalNoise" baseFrequency=".045 .09" numOctaves="4" seed="3"/><feColorMatrix values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 -14 10.6"/><feComposite in="SourceGraphic" operator="in"/></filter>
<filter id="paper" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".35 .5" numOctaves="3" seed="12"/><feColorMatrix values="0 0 0 0 .2  0 0 0 0 .12  0 0 0 0 .08  .9 0 0 0 -.38"/></filter>
</defs><rect width="1080" height="1920" fill="${bg}"/>${body}<rect width="1080" height="1920" filter="url(#paper)" opacity=".5"/></svg>`;
 fs.writeFileSync(name+'.svg',svg);fs.writeFileSync(name+'.html','<body style="margin:0;background:#000">'+svg);
 cp.spawnSync('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--disable-gpu','--hide-scrollbars','--window-size=1080,1920','--user-data-dir='+__dirname+'/prof','--screenshot='+__dirname+'/'+name+'.png','file:///'+__dirname.replace(/\\/g,'/')+'/'+name+'.html'],{timeout:90000});console.log(name,svg.length)}
module.exports={INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,padlock,car,out,f,id};
