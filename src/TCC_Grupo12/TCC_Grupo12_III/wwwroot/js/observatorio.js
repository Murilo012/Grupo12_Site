(() => {
    'use strict';
    const words = { periodo: ['Dia','Noite'], altura: ['Solo','Tronco','Copa'], distancia: ['Distante','Discreta','Muito perto'] };
    function update(root) {
        if (!root || root.dataset.confirmed === 'true') return;
        for (const name of Object.keys(words)) {
            const input=root.querySelector(`[name=${name}]`); if (!input) return;
            root.dataset[name==='periodo'?'period':name==='altura'?'height':'distance']=input.value;
            const text=words[name][Number(input.value)];
            const output=root.querySelector(`[data-value-for=${name}]`);if(output.textContent!==text)output.textContent=text;input.setAttribute('aria-valuetext',text);
        }
        const close=root.dataset.distance==='2';
        const ready=!close&&root.dataset.period===root.dataset.targetPeriod&&root.dataset.height===root.dataset.targetHeight;
        root.dataset.ready=String(ready);
        const label='Visor · '+words.altura[Number(root.dataset.height)];const viewLabel=root.querySelector('[data-view-label]');if(viewLabel.textContent!==label)viewLabel.textContent=label;
        const status=close?'O animal se afasta. Recue para observar.':ready?'Animal enquadrado. Registre sem perturbar.':'Observe a cena e ajuste a lente usando as pistas.';
        const live=root.querySelector('[data-observe-status]');if(live.textContent!==status)live.textContent=status;
        const sky=root.querySelector('.ec-observe-sky');const symbol=root.dataset.period==='1'?'☾':'☀';if(sky.textContent!==symbol)sky.textContent=symbol;
    }
    document.addEventListener('input',event=>{if(event.target.matches('[data-observe] input[type=range]'))update(event.target.closest('[data-observe]'));});
    const region=document.getElementById('atividade');if(!region)return;
    update(region.querySelector('[data-observe]'));
    new MutationObserver(()=>update(region.isConnected?region.querySelector('[data-observe]'):document.querySelector('[data-observe]'))).observe(region.parentElement,{childList:true,subtree:true});
})();
