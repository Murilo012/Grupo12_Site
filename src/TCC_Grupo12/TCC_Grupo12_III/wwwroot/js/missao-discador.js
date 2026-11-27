(() => {
    'use strict';
    // Objetos do cenário recebem toque direto, mesmo em navegadores que não
    // geram o clique de compatibilidade depois de um gesto no jogo.
    let press=null, lastTouch=null, suppressUntil=0;
    document.addEventListener('pointerdown', event=>{
        const button=event.target.closest('.ec-hidden-trapper');
        if(event.pointerType==='touch'&&button&&!button.disabled)press={button,id:event.pointerId,x:event.clientX,y:event.clientY};
    });
    document.addEventListener('pointercancel',()=>{press=null;});
    document.addEventListener('pointerup',event=>{
        if(!press||event.pointerId!==press.id)return;
        const tap=press;press=null;
        if(Math.hypot(event.clientX-tap.x,event.clientY-tap.y)>8||tap.button.disabled)return;
        event.preventDefault();lastTouch=tap.button;suppressUntil=performance.now()+700;
        tap.button.form.requestSubmit(tap.button);
    });
    document.addEventListener('click',event=>{
        if(event.detail&&event.target.closest('.ec-hidden-trapper')===lastTouch&&performance.now()<suppressUntil){event.preventDefault();event.stopImmediatePropagation();}
    },true);
    document.addEventListener('click', event => {
        const button = event.target.closest('[data-dial-digit],[data-dial-clear]');
        if (!button) return;
        const input = button.closest('[data-dialer]').querySelector('input');
        input.value = button.hasAttribute('data-dial-clear') ? input.value.slice(0,-1) : (input.value + button.dataset.dialDigit).slice(0,3);
        input.dispatchEvent(new Event('input',{bubbles:true}));
    });
    document.addEventListener('input', event => {
        if (event.target.matches('[data-dialer] input')) event.target.value=event.target.value.replace(/\D/g,'').slice(0,3);
    });
})();
