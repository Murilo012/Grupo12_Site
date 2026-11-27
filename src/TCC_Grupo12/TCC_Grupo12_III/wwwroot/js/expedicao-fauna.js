(() => {
    'use strict';
    const dirs=['norte','leste','sul','oeste'];
    function draftKey(board){return 'ecocanta.path.'+board.closest('#atividade').dataset.attempt+'.'+board.dataset.boardId;}
    function ports(tile) {
        if(tile.classList.contains('is-fixed'))return Number(tile.dataset.ports);
        let mask=tile.dataset.kind==='curva'?3:tile.dataset.kind==='reta'?10:0;
        for(let i=0;i<Number(tile.dataset.turn);i++)mask=((mask<<1)&15)|(mask>>3);
        return mask;
    }
    function updatePath(board) {
        const tiles=[...board.querySelectorAll('[data-tile]')];
        const found=new Set([Number(board.dataset.start)]),queue=[Number(board.dataset.start)];
        for(let q=0;q<queue.length;q++){
            const index=queue[q],row=Math.floor(index/4),col=index%4,mask=ports(tiles[index]);
            for(let d=0;d<4;d++){
                const r=row+(d===0?-1:d===2?1:0),c=col+(d===3?-1:d===1?1:0);
                if(r<0||r>3||c<0||c>3||!(mask&(1<<d)))continue;
                const next=r*4+c;
                if(!found.has(next)&&(ports(tiles[next])&(1<<((d+2)%4)))){found.add(next);queue.push(next);}
            }
        }
        tiles.forEach((tile,i)=>{
            tile.classList.toggle('is-connected',found.has(i));
            if(!tile.classList.contains('is-fixed'))tile.setAttribute('aria-label',`Trecho ${i+1}. Saídas: ${dirs.filter((_,d)=>ports(tile)&(1<<d)).join(' e ')}. Ative para girar.`);
        });
        board.closest('form').querySelector('[name=alvo]').value=JSON.stringify(tiles.map(t=>Number(t.dataset.turn)));
        try{if(board.dataset.complete==='true')localStorage.removeItem(draftKey(board));else localStorage.setItem(draftKey(board),JSON.stringify({revision:board.closest('form').querySelector('[name=revisao]').value,turns:tiles.map(t=>Number(t.dataset.turn))}));}catch{}
        const message=board.dataset.complete==='true'?'✓ Habitat conectado!':found.has(Number(board.dataset.end))?'Os fragmentos estão ligados. Teste sua conexão!':'O destaque mostra a vegetação ligada ao animal.';
        const live=board.querySelector('[data-path-status]');if(live.textContent!==message)live.textContent=message;
    }
    function init(){document.querySelectorAll('[data-path-board]:not([data-initialized])').forEach(board=>{
        board.dataset.initialized='true';
        try{
            const draft=JSON.parse(localStorage.getItem(draftKey(board))||'null');
            if(board.dataset.complete!=='true'&&draft?.revision===board.closest('form').querySelector('[name=revisao]').value&&Array.isArray(draft.turns)&&draft.turns.length===16&&draft.turns.every(n=>Number.isInteger(n)&&n>=0&&n<4)){
                board.querySelectorAll('[data-tile]').forEach((t,i)=>{if(!t.classList.contains('is-fixed')){t.dataset.turn=String(draft.turns[i]);t.style.setProperty('--turn',draft.turns[i]*90+'deg');}});
            }
        }catch{}
        updatePath(board);
    });}
    document.addEventListener('click',event=>{
        const animal=event.target.closest('[data-photo-target]');
        if(animal&&!animal.disabled){
            const form=animal.closest('form'),scene=animal.closest('[data-photo-scene]');
            scene.querySelectorAll('[data-photo-target]').forEach(a=>{a.classList.toggle('is-framed',a===animal);a.setAttribute('aria-pressed',String(a===animal));});
            form.querySelector('[name=alvo]').value=animal.dataset.photoTarget;
            form.querySelector('[data-camera-shutter]').disabled=false;
            const frame=scene.querySelector('.ec-photo-reticle');frame.hidden=false;frame.style.left=animal.style.getPropertyValue('--x');frame.style.top=animal.style.getPropertyValue('--y');
            scene.querySelector('[data-camera-status]').textContent='Animal enquadrado. Toque em Fotografar animal.';
        }
        const tile=event.target.closest('[data-tile]');
        if(tile&&!tile.disabled){const angle=Number(tile.dataset.angle??Number(tile.dataset.turn)*90)+90;tile.dataset.angle=String(angle);tile.dataset.turn=String((angle/90)%4);tile.style.setProperty('--turn',angle+'deg');updatePath(tile.closest('[data-path-board]'));}
        const reset=event.target.closest('[data-reset-path]');
        if(reset){const board=reset.closest('[data-path-board]');board.querySelectorAll('[data-tile]').forEach(t=>{t.dataset.turn=t.dataset.initialTurn;t.dataset.angle=String(Number(t.dataset.turn)*90);t.style.setProperty('--turn',t.dataset.angle+'deg');});updatePath(board);}
    });
    document.addEventListener('submit',event=>{
        if(event.submitter?.value!=='fotografar')return;
        const scene=event.target.querySelector('[data-photo-scene]');if(scene)scene.classList.add('is-shooting');
    });
    init();
    const region=document.getElementById('atividade');if(region)new MutationObserver(init).observe(region.parentElement,{childList:true,subtree:true});
})();
