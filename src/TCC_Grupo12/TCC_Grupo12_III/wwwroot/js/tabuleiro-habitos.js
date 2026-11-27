(() => {
    'use strict';
    const root = document.getElementById('atividade'), form = root?.querySelector('[data-habits-form]');
    if (!form) return;
    const initial = JSON.parse(form.querySelector('[data-habits-config]').textContent);
    const pieces = new Map([...form.querySelectorAll('[data-habits-piece]')].map(b => [b.dataset.habitsPiece, b]));
    const slots = [...form.querySelectorAll('[data-habits-slot]')];
    const boards = [...form.querySelectorAll('[data-habits-board]')];
    const animalTabs = [...form.querySelectorAll('[data-habits-animal]')];
    const stageButtons = [...form.querySelectorAll('[data-habits-stage]')];
    const categories = stageButtons.map(b => b.dataset.habitsStage);
    const compact = matchMedia('(max-width: 650px)');
    const selection = form.querySelector('[data-habits-selection]');
    const save = form.querySelector('[data-habits-save]');
    const notice = form.querySelector('[data-habits-stage-notice]');
    const stageCopy = {
        alimentacao: ['O que cada animal come?', 'Conecte um alimento a cada animal. A mesma foto pode ser usada novamente.'],
        locomocao: ['Como eles se locomovem?', 'Conecte uma forma de deslocamento a cada animal.'],
        convivencia: ['Como eles convivem?', 'Conecte uma forma de convivência a cada animal.']
    };
    let connections = { ...initial.conexoes }, completed = initial.concluida;
    const pendingCategory = () => categories.find(c => slots.some(s => s.dataset.category === c && !connections[s.dataset.habitsSlot]));
    let selected = null, category = pendingCategory() || categories.at(-1), pendingSlot = null;
    let activeAnimal = boards.find(b => b.querySelector(`[data-category="${category}"]:not(.is-filled)`))?.dataset.habitsBoard || boards[0].dataset.habitsBoard;
    let saving = false, failed = false, drag = null, scrollFrame = 0, suppressClick = 0;
    const motion = () => document.documentElement.dataset.gameMotion !== 'off';
    function tell(title, message, review = false) {
        selection.classList.toggle('is-review', review);
        selection.textContent = title + ' ' + message;
    }
    function syncBoards() {
        form.querySelector('[data-habits-tabs]').hidden = !compact.matches;
        boards.forEach(board => board.hidden = compact.matches && board.dataset.habitsBoard !== activeAnimal);
        animalTabs.forEach(tab => {
            const active = tab.dataset.habitsAnimal === activeAnimal;
            tab.setAttribute('aria-selected', String(active)); tab.tabIndex = active ? 0 : -1;
            tab.disabled = saving || failed;
        });
    }
    function syncStage() {
        const pending = pendingCategory(), pendingIndex = pending ? categories.indexOf(pending) : categories.length;
        stageButtons.forEach((button, index) => {
            const id = button.dataset.habitsStage, goals = slots.filter(s => s.dataset.category === id);
            const done = goals.filter(s => connections[s.dataset.habitsSlot]).length;
            button.disabled = saving || failed || index > pendingIndex;
            button.classList.toggle('is-complete', done === goals.length);
            if (id === category) button.setAttribute('aria-current', 'step'); else button.removeAttribute('aria-current');
            button.querySelector('[data-stage-count]').textContent = done + ' / ' + goals.length;
            button.querySelector('[data-stage-symbol]').textContent = done === goals.length ? '✓' : String(index + 1);
        });
        slots.forEach(slot => slot.hidden = slot.dataset.category !== category);
        form.querySelectorAll('[data-piece-category]').forEach(piece => piece.hidden = piece.dataset.pieceCategory !== category);
        form.querySelector('[data-habits-stage-title]').textContent = stageCopy[category][0];
        form.querySelector('[data-habits-stage-description]').textContent = stageCopy[category][1];
        form.querySelector('[data-habits-bank-help]').textContent = category !== pending ? 'Etapa concluída. Toque numa conexão para relembrar.' : 'Toque na foto e depois no espaço do animal, ou arraste.';
        form.querySelector('[data-habits-bank-help]').hidden = category === pending;
        syncBoards();
    }
    function select(id) {
        selected = selected === id ? null : id;
        const source = pieces.get(selected);
        pieces.forEach((button, key) => { button.classList.toggle('is-selected', key === selected); button.setAttribute('aria-pressed', String(key === selected)); });
        slots.forEach(slot => {
            slot.classList.toggle('is-ready', !!source && !connections[slot.dataset.habitsSlot] && slot.dataset.category === source.dataset.category);
            slot.classList.toggle('is-target', slot === pendingSlot);
        });
        form.querySelector('[data-habits-cancel]').hidden = !selected && !pendingSlot;
        selection.classList.toggle('has-selection', !!source || !!pendingSlot);
        selection.classList.remove('is-review');
        selection.textContent = source ? source.dataset.pieceName + ': toque num espaço destacado.' : pendingSlot ? pendingSlot.closest('[data-habits-board]').dataset.animalName + ': escolha a foto para conectar.' : category !== pendingCategory() ? 'Você já completou esta etapa.' : 'Escolha uma foto e conecte ao animal.';
    }
    function refresh() {
        const pending = pendingCategory();
        slots.forEach(slot => {
            const key = slot.dataset.habitsSlot, piece = pieces.get(connections[key]);
            slot.classList.toggle('is-filled', !!piece);
            slot.disabled = saving || failed || (!piece && slot.dataset.category !== pending);
            if (piece) {
                const photo = slot.querySelector('[data-slot-photo]');
                if (photo.dataset.piece !== connections[key]) { photo.replaceChildren(piece.querySelector('.ec-habits-photos').cloneNode(true)); photo.dataset.piece = connections[key]; }
                slot.querySelector('[data-slot-value]').textContent = piece.dataset.pieceName;
                slot.setAttribute('aria-label', slot.closest('[data-habits-board]').dataset.animalName + ': ' + slot.querySelector('strong').textContent + ', ' + piece.dataset.pieceName + ', concluído');
            }
        });
        const count = Object.keys(connections).length;
        form.querySelector('[data-habits-count]').textContent = count + ' / ' + initial.total;
        form.querySelector('[data-habits-progress]').value = count;
        boards.forEach(board => {
            const goals = [...board.querySelectorAll('[data-habits-slot]')], done = goals.filter(s => connections[s.dataset.habitsSlot]).length;
            board.classList.toggle('is-complete', done === goals.length);
            board.querySelector('[data-habits-animal-count]').textContent = done + ' de ' + goals.length + ' conexões';
            board.querySelector('[data-habits-animal-done]').hidden = done !== goals.length;
            board.querySelector('[data-habits-protect]').hidden = done !== goals.length;
            const slot = board.querySelector(`[data-category="${category}"]`);
            const tab = animalTabs.find(t => t.dataset.habitsAnimal === board.dataset.habitsBoard);
            tab.querySelector('.ec-habits-tab-check').hidden = !connections[slot.dataset.habitsSlot];
        });
        pieces.forEach(piece => piece.disabled = saving || failed || completed || category !== pending);
        form.querySelector('[data-habits-complete]').hidden = !completed;
        if (saving) root.setAttribute('aria-busy', 'true'); else root.removeAttribute('aria-busy');
        save.textContent = failed ? 'Aguardando retomada' : saving ? 'Salvando conexão…' : 'Progresso salvo · sem limite de tempo';
        syncStage();
    }
    async function connect(pieceId, slot) {
        if (saving || failed || completed) return;
        const piece = pieces.get(pieceId), destination = slot.dataset.habitsSlot;
        if (!piece || connections[destination] || slot.dataset.category !== pendingCategory()) return;
        const beforeCategory = pendingCategory();
        saving = true; slot.classList.add('is-pending'); refresh();
        let changedStage = false;
        try {
            const body = new FormData(form);
            body.set('acao', 'conectar-habito'); body.set('alvo', pieceId); body.set('destino', destination);
            const response = await fetch(form.action, { method: 'POST', body, credentials: 'same-origin', signal: AbortSignal.timeout(12000), headers: { Accept: 'application/json', 'X-Eco-Board': '1' } });
            if (!response.ok || !response.headers.get('content-type')?.includes('application/json')) throw new Error('save');
            const state = await response.json();
            if (state.revisao === undefined) { if (state.url) location.assign(state.url); return; }
            form.elements.revisao.value = state.revisao;
            connections = state.conexoes; completed = state.concluida;
            pendingSlot = null;
            if (motion() && slot.animate) await slot.animate(state.avancou ? [{ transform: 'scale(.97)' }, { transform: 'scale(1.025)' }, { transform: 'scale(1)' }] : [{ transform: 'translateX(0)' }, { transform: 'translateX(-4px)' }, { transform: 'translateX(4px)' }, { transform: 'translateX(0)' }], { duration: state.avancou ? 300 : 240, easing: 'ease-in-out' }).finished.catch(() => {});
            const nextCategory = pendingCategory();
            notice.hidden = false;
            changedStage = !!nextCategory && nextCategory !== beforeCategory;
            if (changedStage) {
                category = nextCategory;
                notice.textContent = ({alimentacao:'Alimentação',locomocao:'Locomoção',convivencia:'Convivência'})[beforeCategory] + ' concluída! Agora: ' + ({alimentacao:'Alimentação',locomocao:'Locomoção',convivencia:'Convivência'})[category] + '.';
                form.querySelector('[data-habits-stage-title]').focus({preventScroll:true});
            } else if (completed) notice.textContent = '✓ Três etapas concluídas. Seu tabuleiro está completo!';
            else notice.textContent = state.avancou ? '✓ Conexão salva. Complete os outros animais desta etapa.' : 'Revise a conexão e tente outra foto.';
            const nextBoard = boards.find(b => b.querySelector(`[data-category="${category}"]`) && !connections[b.querySelector(`[data-category="${category}"]`).dataset.habitsSlot]);
            if (state.avancou && nextBoard) activeAnimal = nextBoard.dataset.habitsBoard;
            select(null); refresh();
            tell(state.avancou ? 'Conexão descoberta!' : 'Vamos rever essa peça.', state.mensagem.replace(/^Conexão descoberta!\s*/, ''), !state.avancou);
            selection.textContent = (state.avancou ? '✓ ' : '↺ ') + state.mensagem;
            selection.classList.toggle('is-review', !state.avancou);
        } catch {
            failed = true; select(null); form.querySelector('[data-habits-error]').hidden = false;
            tell('Vamos retomar o tabuleiro.', 'A conexão com o servidor foi interrompida. Seu progresso anterior continua salvo.', true);
        } finally { saving = false; slot.classList.remove('is-pending'); refresh(); }
        if (completed && !failed) form.querySelector('[data-habits-complete]').scrollIntoView({block:'center',behavior:motion()?'smooth':'instant'});
        else if (changedStage) form.querySelector('.ec-habits-worktop').scrollIntoView({block:'start',behavior:motion()?'smooth':'instant'});
    }
    form.addEventListener('submit', event => event.preventDefault());
    pieces.forEach((piece, id) => piece.addEventListener('click', event => {
        if ((event.detail !== 0 && performance.now() < suppressClick) || saving || failed || completed) return;
        if (pendingSlot) { const target = pendingSlot; pendingSlot = null; select(null); connect(id, target); }
        else { select(id); if (selected && compact.matches) boards.find(b => b.dataset.habitsBoard === activeAnimal)?.scrollIntoView({block:'center', behavior:motion()?'smooth':'instant'}); }
    }));
    slots.forEach(slot => slot.addEventListener('click', () => {
        const existing = connections[slot.dataset.habitsSlot];
        if (existing) { tell('✓ ' + slot.closest('[data-habits-board]').dataset.animalName, slot.dataset.lesson); selection.textContent = slot.dataset.lesson; return; }
        if (selected) connect(selected, slot);
        else {
            pendingSlot = slot; select(null);
            form.querySelector('.ec-habits-bank').scrollIntoView({block:'center',behavior:motion()?'smooth':'instant'});
            form.querySelector('#pecas-titulo').focus({preventScroll:true});
        }
    }));
    stageButtons.forEach(button => button.addEventListener('click', () => {
        if (saving || failed || button.disabled) return;
        pendingSlot = null; category = button.dataset.habitsStage; notice.hidden = true; refresh(); select(null);
    }));
    animalTabs.forEach((tab, index) => {
        tab.addEventListener('click', () => { pendingSlot = null; select(null); activeAnimal = tab.dataset.habitsAnimal; syncBoards(); });
        tab.addEventListener('keydown', event => {
            const next = event.key === 'ArrowRight' ? (index + 1) % animalTabs.length : event.key === 'ArrowLeft' ? (index + animalTabs.length - 1) % animalTabs.length : event.key === 'Home' ? 0 : event.key === 'End' ? animalTabs.length - 1 : -1;
            if (next < 0) return;
            event.preventDefault(); animalTabs[next].click(); animalTabs[next].focus();
        });
    });
    compact.addEventListener('change', syncBoards);
    form.querySelector('[data-habits-cancel]').addEventListener('click', () => { pendingSlot = null; select(null); });
    form.querySelector('[data-habits-reload]').addEventListener('click', () => location.reload());
    form.querySelector('[href="#fontes-tabuleiro"]').addEventListener('click', () => { document.getElementById('fontes-tabuleiro').open = true; });
    document.addEventListener('keydown', event => { if (event.key === 'Escape') { endDrag(); pendingSlot = null; select(null); } });

    function hit(x, y) {
        const slot = document.elementFromPoint(x, y)?.closest('[data-habits-slot]');
        return slot && !slot.disabled && !connections[slot.dataset.habitsSlot] ? slot : null;
    }
    function hover(slot) {
        slots.forEach(s => s.classList.toggle('is-over', s === slot));
    }
    function endDrag() {
        cancelAnimationFrame(scrollFrame); scrollFrame = 0;
        if (drag) { drag.source.classList.remove('is-dragging'); drag.ghost?.remove(); }
        drag = null; hover(null);
    }
    function dragFrame() {
        if (!drag?.started) return;
        const edge = 70, velocity = drag.y < edge ? -12 * (1 - drag.y / edge) : drag.y > innerHeight - edge ? 12 * (1 - (innerHeight - drag.y) / edge) : 0;
        if (velocity) window.scrollBy(0, velocity);
        hover(hit(drag.x, drag.y)); scrollFrame = requestAnimationFrame(dragFrame);
    }
    pieces.forEach((source, id) => source.addEventListener('pointerdown', event => {
        if (event.button !== 0 || saving || failed || completed) return;
        suppressClick = 0;
        // No celular a alça inicia o arraste; tocar a fotografia preserva a rolagem.
        if (event.pointerType !== 'mouse' && !event.target.closest('[data-piece-grip]')) return;
        drag = { source, id, pointer: event.pointerId, x: event.clientX, y: event.clientY, startX: event.clientX, startY: event.clientY, started: false, ghost: null };
        source.setPointerCapture(event.pointerId);
    }));
    document.addEventListener('pointermove', event => {
        if (!drag || drag.pointer !== event.pointerId) return;
        drag.x = event.clientX; drag.y = event.clientY;
        if (!drag.started && Math.hypot(drag.x - drag.startX, drag.y - drag.startY) > 6) {
            drag.started = true; pendingSlot = null; selected = null; select(drag.id);
            const ghost = document.createElement('div'); ghost.className = 'ec-habits-ghost'; ghost.setAttribute('aria-hidden', 'true');
            ghost.append(drag.source.querySelector('.ec-habits-photos').cloneNode(true), drag.source.querySelector('.ec-habits-piece-title').cloneNode(true));
            document.body.append(ghost); drag.ghost = ghost; drag.source.classList.add('is-dragging');
            scrollFrame = requestAnimationFrame(dragFrame);
        }
        if (drag.started) { event.preventDefault(); drag.ghost.style.transform = `translate(${drag.x - 58}px,${drag.y - 48}px)`; hover(hit(drag.x, drag.y)); }
    }, { passive: false });
    document.addEventListener('pointerup', event => {
        if (!drag || drag.pointer !== event.pointerId) return;
        const { id, started, source, pointer } = drag, destination = hit(event.clientX, event.clientY);
        if (started) { event.preventDefault(); suppressClick = performance.now() + 400; }
        endDrag();
        if (source.hasPointerCapture(pointer)) source.releasePointerCapture(pointer);
        if (started && destination) connect(id, destination);
    });
    document.addEventListener('pointercancel', endDrag);
    window.addEventListener('blur', endDrag);
    document.addEventListener('visibilitychange', () => { if (document.hidden) endDrag(); });
    refresh();
})();
