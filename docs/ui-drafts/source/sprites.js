const lib=require('./lib'),{INK,R,L,S,rect,circ,p,line,g,clip,ink,grad,daubs,word,wd,chunky,icon,coin,car,f}=lib;
const {palm,board,paint,tuft,T1,T2,deco,cloud}=require('./parts');const fs=require('fs'),cp=require('child_process');
const OUT=process.argv[2],only=process.argv[3];fs.mkdirSync(OUT,{recursive:true});fs.mkdirSync('html',{recursive:true});
const DEFS=fs.readFileSync('a.svg','utf8').match(/<defs>\n([\s\S]*?)<\/defs>/)[1]+`<filter id="grain" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".35 .5" numOctaves="3" seed="12"/><feColorMatrix values="0 0 0 0 .2  0 0 0 0 .12  0 0 0 0 .08  .45 0 0 0 -.19"/><feComposite in2="SourceAlpha" operator="in" result="n"/><feMerge><feMergeNode in="SourceGraphic"/><feMergeNode in="n"/></feMerge></filter>`;
function shot(name,x,y,w,h,body,k=1.5,opaque=false){if(only&&!name.match(only))return;const W=Math.ceil(w),H=Math.ceil(h);
 fs.writeFileSync('html/'+name+'.html',`<body style="margin:0;background:transparent;overflow:hidden"><svg xmlns="http://www.w3.org/2000/svg" style="display:block" width="${W}" height="${H}" viewBox="${x} ${y} ${W} ${H}"><defs>${DEFS}</defs><g filter="url(#grain)">${opaque?'':`<rect x="${x}" y="${y}" width="${W}" height="${H}" fill="#fff" opacity="0"/>`}${body}</g></svg>`);
 // headless Chrome refuses windows under ~500 px wide, so small sprites are cropped from a larger shot
 cp.spawnSync('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--disable-gpu','--hide-scrollbars','--default-background-color=00000000','--force-device-scale-factor='+k,`--window-size=${Math.max(W,600)},${Math.max(H,600)}`,'--user-data-dir='+__dirname+'/prof','--screenshot='+__dirname+'/html/'+name+'.png','file:///'+__dirname.replace(/\\/g,'/')+'/html/'+name+'.html'],{timeout:90000});
 list.push([name,Math.round(W*k),Math.round(H*k)])}
const list=[];
// ---------- background, larger than any screen needs: 1480 x 2560 units, design area 0..1080 x 0..1920
{const r=R(7);let s='';
let[d1,sky]=grad([[0,'#2f98ab'],[.26,'#3fa9b8'],[.6,'#8fd3c4'],[.86,'#fbe3a4'],[1,'#ffd083']]);s+=d1+p('M-200 -320H1280V900H-200Z',sky);
s+=daubs(r,-260,-320,1600,840,['#2f97ab','#6fc3bf','#b5e2cb','#2a8ca1'],110,420,46,-.12,.26);
s+=p(S(circ(800,770,190,180,14,.03)),'#fff3c4','opacity=".35"')+p(S(circ(800,770,115,115,14,.01)),'#fff3c4');
s+=cloud(-90,560,1.2,.9)+cloud(760,500,1,.85)+cloud(420,650,.7,.7)+cloud(-190,40,1,.55)+cloud(820,-170,1.1,.5)+cloud(1130,640,.8,.8);
let[d2,sea]=grad([[0,'#4fbcb5'],[1,'#157f93']]);s+=d2+p('M-200 800C300 792 700 806 1280 798V1500H-200Z',sea);
s+=daubs(r,-250,815,1580,420,['#8fe0cf','#0f7288','#c9f3dd','#2a9da6'],200,170,13,0,.55)+daubs(r,700,805,200,260,['#fff1b8'],34,110,12,0,.8);
s+=g(p(S([[-320,860],[-240,560],[-120,590],[-40,640],[60,600],[150,618],[230,690],[330,716],[400,790],[470,812],[300,850]]),'#5e9e6a')+p(S([[-320,860],[-200,690],[-40,720],[60,690],[160,730],[250,770],[380,808],[300,850]]),'#3d7f62')+p(S([[-320,860],[-100,800],[80,790],[200,800],[330,800],[470,815],[300,850]]),'#d9a45e'),'filter="url(#hand)"');
s+=g(p(S([[545,805],[560,760],[590,752],[625,770],[640,806]]),'#7d8a86')+p(S([[560,806],[575,768],[592,762],[596,806]]),'#aab5a8'),'opacity=".9"');
let[d3,sand]=grad([[0,'#ffd98d'],[.35,'#f3b65c'],[.8,'#dd8f3e'],[1,'#cf7f34']]);
const shore=[[-320,1150],[-60,1120],[120,1100],[300,1150],[470,1180],[640,1160],[820,1100],[1000,1055],[1160,1000],[1360,960],[1420,2400],[-320,2400]],sh=k=>S(shore.map(([x,y])=>[x,y<1900?y-k:y]));
s+=p(sh(46),'#eafbe6','filter="url(#rough)"')+p(sh(22),'#c99a5b','filter="url(#hand)"')+d3+p(sh(0),sand,'filter="url(#hand)"');
s+=daubs(r,-260,1210,1600,1040,['#ffe3a0','#d98a3c','#f9c876','#e39c48'],200,230,30,.08,.36);
for(let i=0;i<110;i++){const x=-200+r()*1480,y=1200+r()*1040;s+=p(S(circ(x,y,4+r()*7,3+r()*4,7,.2,r)),r()>.5?'#b66f30':'#fff0c0','opacity=".6"')}
const road='M-420 2300C-120 1840 340 1580 760 1400C900 1340 1060 1260 1360 1060L1360 1180C1080 1360 940 1440 830 1500C560 1650 440 1830 330 2300Z';
s+=p(road,'#a8713a','transform="translate(0 12)" filter="url(#hand)"')+p(road,'#6d5f5c','filter="url(#hand)"')+clip(road,daubs(r,-260,1100,1600,1200,['#7f706a','#584b4b','#8d7c70'],130,200,18,-.5,.5));
s+=line('M-10 2300C200 1840 520 1610 800 1452C950 1370 1070 1310 1360 1118','#ffe9b0',13,'stroke-dasharray="74 52" filter="url(#hand)"');
s+=p(S(circ(1075,1246,120,20,10)),'#8a4f26','opacity=".35"')+p(S(circ(110,1338,130,20,10)),'#8a4f26','opacity=".35"');
s+=palm(1010,1240,640,-20,.95,3)+palm(40,1330,560,-25,1.05,5)+palm(-150,1500,520,40,1.05,9);
const post=S([[506,560],[540,548],[576,560],[582,900],[576,1300],[588,1640],[500,1642],[508,1300],[502,900]],true,9);
s+=p(S([[430,1650],[560,1620],[800,1600],[960,1622],[760,1660],[560,1676]]),'#7d4a2b','opacity=".35"')+ink(post,'#94592f',11)+clip(post,p('M548 500h60v1200h-60z','#6b3c22','opacity=".6"')+line('M520 560C516 900 526 1200 516 1640M534 560C540 800 530 1100 540 1640','#c98c50',5));
s+=tuft(500,1662,1.1,r)+tuft(600,1668,.8,r)+tuft(945,1290,.9,r)+tuft(120,1372,1,r)+tuft(860,1960,1,r)+tuft(-90,1720,1,r)+tuft(1190,1560,1,r);
shot('menu_background',-200,-320,1480,2560,s,1,true)}
// ---------- title, car
{let s=chunky(T1,{ex:5,ey:26,side:'#2f8f95',side2:'#1b5f70',face:()=>'#fff0cc',deco:l=>p(`M${l.x-10} ${l.y+l.h*.62}Q${l.x+l.w/2} ${l.y+l.h*.5} ${l.x+l.w+10} ${l.y+l.h*.6}V${l.y+l.h+20}H${l.x-10}Z`,'#f4cf93')+line(L(l.pts[0].map(([a,b])=>[a+4,b+6])),'#fff',8)})+chunky(T2,{ex:6,ey:34,side:'#e0641a',side2:'#a83c17',face:()=>'#ffcf33',deco});
shot('menu_title',40,160,1010,500,s);shot('menu_car',630,30,430,260,car(650,132,1.2,-12))}
// ---------- boards
const W={yellow:{c:'#f6c343',lt:'#ffe58c',dk:'#d58a1e'},red:{c:'#a63a35',lt:'#d8655a',dk:'#6b1f27'},teal:{c:'#3f9f9a',lt:'#86d6c4',dk:'#1f6a72'},cream:{c:'#e7d9bd',lt:'#fffaf0',dk:'#b99f7b'},raw:{c:'#c98f52',lt:'#edc083',dk:'#8b5530'}};
const T={yellow:['#4a2316','#ffe9a0'],red:['#ffe0ae','#5b1a21'],teal:['#fff1cf','#1d5a62'],cream:['#5a3626','#fffdf2']};
const btn=(name,col,end,label,w,h,sz,seed)=>{const x0=100,x1=100+w;shot(name,0,60,w+200,h+80,board(80,h,x0,x1,[-1.1,.9,-.8,1.2][seed%4],{...W[col],seed,end,nail:[x0+34,x1-34],in:paint(label,(x0+x1)/2+(end=='l'?-6:end=='r'?8:0),80+h*.53,sz,...T[col],seed+2,{fit:w-90})}))};
shot('board_play',185,600,740,270,board(640,176,265,800,-2.5,{seed:11,...W.yellow,end:'r',in:paint('PLAY',540,733,150,...T.yellow,4)}));
btn('button_resume','yellow','r','RESUME',500,146,112,52);btn('button_drive_again','yellow','r','DRIVE AGAIN',540,146,104,56);
btn('button_restart','teal','l','RESTART',430,122,88,61);btn('button_main_menu','cream','x','MAIN MENU',430,122,80,66);
btn('button_stay','teal','l','STAY',300,126,92,71);btn('button_leave','red','r','LEAVE',300,126,86,78);
// information planks, unpainted so they do not read as buttons; live text goes on top
shot('plank_info',0,60,570,190,board(84,116,60,500,1,{seed:83,...W.raw,end:'x',nail:[92,470]}));
shot('plank_hud',0,56,410,156,board(76,96,36,364,-.6,{seed:91,...W.cream,end:'x',nail:[]}));
shot('plank_powerup',0,54,360,130,board(72,78,30,322,.5,{seed:97,...W.raw,end:'x',nail:[]}));
// ---------- popup panels: planks nailed side by side, painted header board, optional paper
function panel(name,w,h,title,col,seed,{paper,sz=110}={}){const q=R(seed),x=60,y=150,n=Math.round(h/128),ph=h/n;let s='';
 s+=p(S(rect(x+14,y+26,w,h,{r:30,step:200,j:6,rnd:q})),'#2c1a14','opacity=".35"');
 for(const X of[x+120,x+w-120])s+=ink(S([[X-28,y-20],[X+28,y-24],[X+30,y+h/2],[X+27,y+h+34],[X-27,y+h+38],[X-30,y+h/2]],true,9),'#7d4a2b',11);
 for(let i=0;i<n;i++)s+=board(y+i*ph+3,ph-8,x+16+(q()-.5)*20,x+w-16+(q()-.5)*20,(q()-.5)*.7,{seed:seed*7+i,c:['#b9793f','#c18548','#ad6f3a'][i%3],lt:'#e3ac6b',dk:'#7a4526',end:'x',nail:[x+120,x+w-120]});
 if(paper){const[a,b,c,e]=paper,k=rect(a,b,c,e,{r:12,step:80,j:5,rnd:q}),d=L(k);s+=g(p(d,'#3b2118','opacity=".45" transform="translate(7 11)"')+ink(d,'#f6ead0',8)+clip(d,daubs(q,a,b,c,e,['#fff8e4','#e6d2a8'],40,200,26,0,.45)+line(`M${a+c*.5} ${b}V${b+e}M${a} ${b+e*.5}H${a+c}`,'#d9c293',4)+line(`M${a+c*.5+4} ${b}V${b+e}M${a} ${b+e*.5+4}H${a+c}`,'#fffaf0',3)),`transform="rotate(-.6 ${a+c/2} ${b+e/2})"`)+[[a+26,b+24],[a+c-26,b+22]].map(([u,v])=>ink(S(circ(u,v,13,13,9,.04)),'#d9432f',5)+p(S(circ(u-4,v-4,4,4,6)),'#ffb39a')).join('')}
 const hw=w*.78,hx=x+(w-hw)/2;s+=board(56,164,hx,hx+hw,-1.5,{seed:seed+5,...W[col],end:'x',nail:[hx+34,hx+hw-34],in:paint(title,x+w/2,142,sz,...T[col],seed+1,{fit:hw-110})});
 shot(name,0,20,w+120,h+220,s)}
panel('panel_pause',820,860,'PAUSED','teal',101);
panel('panel_game_over',860,980,'GAME OVER','red',113,{paper:[130,250,720,440]});
panel('panel_settings',860,850,'SETTINGS','teal',127,{paper:[130,250,720,660]});
panel('panel_exit',820,520,'LEAVING ALREADY?','yellow',131,{sz:84});
panel('panel_leave_run',820,520,'LEAVE THIS RUN?','yellow',137,{sz:84});
// ---------- stones
const stone=(name,c,dk,q0,inner,s=1)=>{const q=R(q0),x=110,y=100,d=S(circ(x,y,88+q()*8,76+q()*8,9,.06,q));shot(name,0,0,220,220,p(S(circ(x+10,y+64,90,30,10,.05)),'#6b3a1e','opacity=".38"')+p(d,INK,`stroke="${INK}" stroke-width="12" transform="translate(2 14)"`)+p(d,dk,'transform="translate(1 12)"')+ink(d,c,10)+clip(d,p(S(circ(x+34,y+58,120,56,10,.06)),dk,'opacity=".55"')+p(S(circ(x-28,y-50,52,18,9,.1)),'#fff','opacity=".45"')+daubs(q,x-90,y-80,180,160,[dk,'#fff'],14,30,5,.4,.4))+inner(x,y-2),s)};
stone('stone_settings','#a7adb5','#666c7b',63,(x,y)=>icon('gear',x,y,98,'#2c2b3a',5),1.5);
stone('stone_sound','#ef8f6a','#b4512f',64,(x,y)=>icon('sound',x,y,96,'#fff1cf',-3),1.5);
stone('stone_sound_off','#b9aaa0','#7a6a64',64,(x,y)=>icon('sound',x,y,96,'#6a5a55',-3)+line(`M${x-52} ${y+44}L${x+50} ${y-46}`,INK,20)+line(`M${x-52} ${y+44}L${x+50} ${y-46}`,'#d9432f',11),1.5);
stone('stone_pause','#7fc7bb','#3c8785',65,(x,y)=>p(S(rect(x-36,y-42,26,84,{r:7,step:50,j:1.6,rnd:R(2)}))+S(rect(x+9,y-43,27,85,{r:7,step:50,j:1.6,rnd:R(6)})),'#123f4a'),1.5);
stone('stone_close','#d9583f','#8c2a22',66,(x,y)=>line(`M${x-32} ${y-30}L${x+33} ${y+32}M${x+31} ${y-33}L${x-34} ${y+31}`,'#fff1cf',22),1.5);
// power-up stones
const pu={slow:['#5aa7e0','#2c5f9b',(x,y)=>ink(S(circ(x,y,48,48,12,.02)),'#fff6dc',7)+line(`M${x} ${y-28}L${x+1} ${y+2}L${x+20} ${y+14}`,INK,10)],
 shield:['#59c27a','#25744f',(x,y)=>ink(S([[x-44,y-36],[x,y-52],[x+44,y-36],[x+38,y+18],[x,y+54],[x-38,y+18]]),'#fff6dc',7)+line(`M${x-20} ${y}L${x-4} ${y+18}L${x+23} ${y-17}`,'#25744f',12)],
 nitro:['#f08a3c','#a8431c',(x,y)=>ink(S([[x-4,y-60],[x+26,y-22],[x+40,y+14],[x+18,y+48],[x-18,y+48],[x-40,y+16],[x-24,y-10],[x-16,y-22]]),'#d9432f',7)+p(S([[x+2,y-14],[x+20,y+16],[x+10,y+40],[x-12,y+40],[x-20,y+18]]),'#ffd552')],
 magnet:['#e58bc0','#93477f',(x,y)=>line(`M${x-30} ${y-34}V${y+4}C${x-30} ${y+48} ${x+30} ${y+48} ${x+30} ${y+4}V${y-34}`,INK,38)+line(`M${x-30} ${y-30}V${y+4}C${x-30} ${y+46} ${x+30} ${y+46} ${x+30} ${y+4}V${y-30}`,'#d9432f',24)+line(`M${x-30} ${y-32}v12M${x+30} ${y-32}v12`,'#fff6dc',24)]};
Object.entries(pu).forEach(([k,[c,d,fn]],i)=>stone('stone_'+k,c,d,70+i,fn,1));
shot('icon_coin',0,0,110,110,coin(55,54,44));
// ---------- toggles, bar, badge
const tog=(name,on)=>{const c=on?'#3f9f9a':'#a08d80',dk=on?'#1f6a72':'#6d5b52',d=S([...Array(9)].map((_,i)=>[62+Math.cos(Math.PI*(.5+i/8))*42,66+Math.sin(Math.PI*(.5+i/8))*42]).concat([[115,23]],[...Array(9)].map((_,i)=>[168+Math.cos(Math.PI*(1.5+i/8))*42,66+Math.sin(Math.PI*(1.5+i/8))*42]),[[115,109]])),x=on?164:66;shot(name,0,0,230,140,ink(d,dk,10)+clip(d,p('M10 44H230V130H10Z',c))+line(on?'M62 48V84':'M152 66a14 15 0 1 0 28 0a14 15 0 1 0 -28 0','#fff1cf',9)+p(S(circ(x,72,46,43,9,.05,R(8))),INK,`stroke="${INK}" stroke-width="8" transform="translate(1 8)"`)+ink(S(circ(x,66,46,43,9,.05,R(8))),on?'#f6c343':'#d8cbb8',9)+p(S(circ(x-12,48,20,8,8,.08)),'#fff','opacity=".6"'))};tog('toggle_on',1);tog('toggle_off',0);
shot('bar_back',0,0,210,34,ink(S(rect(6,6,198,20,{r:9,step:90,j:1,rnd:R(2)})),'#5b3524',6),1);
shot('bar_fill',0,0,190,14,p(S(rect(1,1,188,12,{r:5,step:90,j:.6,rnd:R(3)})),'#ffffff'),1);
{const pts=Array.from({length:28},(_,i)=>{const a=i*Math.PI/14,k=i%2?.86:1.02;return[230+Math.cos(a)*212*k,100+Math.sin(a)*86*k]});const d=L(pts);shot('badge_new_best',0,0,460,210,g(p(d,INK,`stroke="${INK}" stroke-width="13" stroke-linejoin="round" transform="translate(3 9)"`)+ink(d,'#ffcf33',10)+clip(d,p('M0 112Q230 90 460 116V220H0Z','#f79a1f','opacity=".7"'))+paint('NEW BEST!',230,100,68,'#a8231c','#fff3b0',4,{fit:330}),'transform="rotate(-4 230 100)"'))}
shot('splash_logo',0,40,900,330,board(80,230,90,810,-1.5,{seed:151,...W.yellow,end:'x',nail:[124,776],in:paint('PANDORA',450,152,118,...T.yellow,5)+paint('KREATIONS',450,254,82,...T.yellow,9)}),1);
fs.writeFileSync('html/list.txt',list.map(a=>a.join('|')).join('\n'));
