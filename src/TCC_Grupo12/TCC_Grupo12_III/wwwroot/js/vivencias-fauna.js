(() => {
 'use strict';
 let lastLife=null,drag=null,suppressClick=0;
 const busy=root=>!!root.closest('#atividade[aria-busy]')||!!root.closest('fieldset[disabled]');
 const movementAllowed=()=>document.documentElement.dataset.gameMotion!=='off'&&!matchMedia('(prefers-reduced-motion: reduce)').matches;
 function move(root,id){if(!root||busy(root))return;const form=root.closest('form');form.querySelector('[name=alvo]').value=id;form.requestSubmit(form.querySelector('[data-life-submit]'));}
 function direction(root,dir){
  if(!root||busy(root))return;
  const points=[...root.querySelectorAll('[data-life-node]')],pos=points.find(p=>p.dataset.lifeNode===root.dataset.current);if(!pos)return;
  const candidates=points.filter(p=>pos.dataset.neighbors.split(' ').includes(p.dataset.lifeNode)).map(p=>({p,dx:Number(p.dataset.x)-Number(pos.dataset.x),dy:Number(p.dataset.y)-Number(pos.dataset.y)}));
  const possible=candidates.filter(v=>dir==='left'?v.dx<-.5:dir==='right'?v.dx>.5:dir==='up'?v.dy<-.5:v.dy>.5);
  possible.sort((a,b)=>{const score=v=>(dir==='left'||dir==='right'?Math.abs(v.dx):Math.abs(v.dy))/Math.hypot(v.dx,v.dy);return score(b)-score(a);});
  if(possible.length)move(root,possible[0].p.dataset.lifeNode);else root.querySelector('.ec-life-location').textContent='Não há passagem nessa direção. Observe os galhos e o caminho.';
 }
 function follow(root,id){if(!root||busy(root))return;const form=root.closest('form');form.querySelector('[name=alvo]').value=id;form.requestSubmit(form.querySelector('[data-track-submit]'));}
 function inspect(button){
  const root=button.closest('[data-track]');if(busy(root))return;
  root.querySelectorAll('[data-evidence]').forEach(b=>{b.classList.toggle('is-examined',b===button);b.setAttribute('aria-pressed',String(b===button));});
  root.querySelector('[data-evidence-title]').textContent=button.querySelector('.ec-evidence-label').textContent.replace(/^✓\s*/, '');
  root.querySelector('[data-evidence-text]').textContent=button.querySelector('[data-evidence-description]').textContent;
  root.querySelector('[data-evidence-preview]').replaceChildren(button.querySelector('svg').cloneNode(true));
  root.closest('form').querySelector('[name=alvo]').value=button.dataset.evidence;root.querySelector('[data-evidence-save]').disabled=false;
 }
 function init(){
  document.querySelectorAll('[data-life]:not([data-initialized])').forEach(root=>{
   root.dataset.initialized='true';const pos=root.querySelector(`[data-life-node="${root.dataset.current}"]`);const actor=root.querySelector('.ec-life-actor');
   if(lastLife&&lastLife.phase===root.dataset.phase&&(lastLife.x!==pos.dataset.x||lastLife.y!==pos.dataset.y)&&movementAllowed()){
    actor.classList.add('is-travelling');actor.animate([{left:lastLife.x+'%',top:lastLife.y+'%'},{left:pos.dataset.x+'%',top:pos.dataset.y+'%'}],{duration:330,easing:'ease-in-out'}).finished.catch(()=>{}).then(()=>actor.classList.remove('is-travelling'));
   }
   lastLife={phase:root.dataset.phase,x:pos.dataset.x,y:pos.dataset.y};
  });
 }
 document.addEventListener('click',event=>{
  const step=event.target.closest('[data-life-direction]');if(step){direction(step.closest('[data-life]'),step.dataset.lifeDirection);return;}
  const point=event.target.closest('[data-life-node]');if(point&&!point.disabled){move(point.closest('[data-life]'),point.dataset.lifeNode);return;}
  const clue=event.target.closest('[data-evidence]');if(clue){inspect(clue);return;}
  const mark=event.target.closest('[data-track-mark]');if(mark&&!mark.disabled&&Date.now()>suppressClick)follow(mark.closest('[data-track]'),mark.dataset.trackMark);
 });
 document.addEventListener('keydown',event=>{
  const root=event.target.closest('#atividade[data-game=pele]')?.querySelector('[data-life]');if(!root||event.target.matches('input,textarea,select')||event.ctrlKey||event.altKey||event.metaKey)return;
  const dir={ArrowLeft:'left',ArrowRight:'right',ArrowUp:'up',ArrowDown:'down'}[event.key];
  if(dir){event.preventDefault();if(!event.repeat)direction(root,dir);}
  else if(event.code==='Space'&&!event.target.closest('button,a')){event.preventDefault();if(!event.repeat&&!busy(root))root.querySelector('[value=interagir-animal]')?.click();}
 });
 document.addEventListener('pointermove',event=>{
  if(drag){const r=drag.world.getBoundingClientRect();drag.ink.setAttribute('x2',String((event.clientX-r.left)*100/r.width));drag.ink.setAttribute('y2',String((event.clientY-r.top)*100/r.height));return;}
  const world=event.target.closest('[data-track-world]'),lens=world?.querySelector('.ec-investigation-lens');if(!lens||event.pointerType==='touch')return;
  const r=world.getBoundingClientRect();lens.hidden=false;lens.style.left=(event.clientX-r.left)+'px';lens.style.top=(event.clientY-r.top)+'px';
 });
 document.addEventListener('pointerout',event=>{const w=event.target.closest('[data-track-world]');if(w&&!w.contains(event.relatedTarget)){const lens=w.querySelector('.ec-investigation-lens');if(lens)lens.hidden=true;}});
 document.addEventListener('pointerdown',event=>{
  const mark=event.target.closest('[data-track-mark][data-current=true]');if(!mark||mark.disabled||event.button!==0||busy(mark.closest('[data-track]')))return;
  const world=mark.closest('[data-track-world]'),ink=world.querySelector('[data-track-ink]');if(!ink)return;
  event.preventDefault();mark.setPointerCapture(event.pointerId);ink.removeAttribute('hidden');ink.setAttribute('x1',mark.dataset.x);ink.setAttribute('y1',mark.dataset.y);ink.setAttribute('x2',mark.dataset.x);ink.setAttribute('y2',mark.dataset.y);drag={mark,world,ink,pointer:event.pointerId};
 });
 document.addEventListener('pointerup',event=>{
  if(!drag)return;const current=drag;drag=null;current.ink.setAttribute('hidden','');try{current.mark.releasePointerCapture(current.pointer);}catch{}
  const target=document.elementFromPoint(event.clientX,event.clientY)?.closest('[data-track-mark]');suppressClick=Date.now()+350;
  if(target&&!target.disabled&&target!==current.mark)follow(current.mark.closest('[data-track]'),target.dataset.trackMark);
 });
 document.addEventListener('pointercancel',()=>{if(drag)drag.ink.setAttribute('hidden','');drag=null;});
 init();const region=document.getElementById('atividade');if(region)new MutationObserver(init).observe(region.parentElement,{childList:true,subtree:true});
})();
