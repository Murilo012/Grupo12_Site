/* Um único fluxo de movimentos: cada trecho continua validado e salvo no servidor. */
(() => {
    'use strict';
    const root = document.getElementById('atividade');
    const form = root?.querySelector('[data-adventure-form]');
    if (!form) return;
    const data = JSON.parse(form.querySelector('[data-adventure-config]').textContent);
    const world = form.querySelector('[data-adventure-world]');
    const actor = form.querySelector('[data-adventure-actor]');
    const nodes = new Map(data.pontosHabitat.map(p => [p.id, p]));
    const goals = [...form.querySelectorAll('[data-adventure-goal]')];
    const arrows = [...form.querySelectorAll('[data-adventure-direction]')];
    const hint = form.querySelector('[data-adventure-hint]');
    const save = form.querySelector('[data-adventure-save]');
    const result = form.querySelector('[data-adventure-result]');
    const next = form.querySelector('[data-adventure-next]');
    let objectives = new Set(data.objetivos), current = data.posicao;
    let destination = null, direction = 0, running = false, failed = false;
    let completed = data.completa, finished = false;
    const goalKey = p => 'vida-' + data.especie + '-' + p.objetivo;
    const done = p => objectives.has(goalKey(p));
    const reduced = () => document.documentElement.dataset.gameMotion === 'off';
    const wait = ms => new Promise(resolve => setTimeout(resolve, ms));
    const compact = window.matchMedia('(max-width: 700px)');
    // A composição vertical mantém cada legenda separada nas telas estreitas.
    // Os identificadores e as conexões persistidos continuam os mesmos.
    function project(point) {
        if (!compact.matches) return data.especie === 'bugio' && point.id === 'grupo' ? { ...point, y: 65 } : point;
        const heights = data.especie === 'bugio'
            ? { inicio: 86, galho: 67, folhas: 51, ponte: 62, grupo: 80, abrigo: 20 }
            : { inicio: 92, passagem: 87, margem: 87, frutos: 82, presas: 82, grupo: 50, folhagem: 50, abrigo: 20 };
        return { ...point, x: Math.min(80, Math.max(20, point.x)), y: heights[point.id] ?? point.y };
    }
    function layout() {
        goals.forEach(button => {
            const point = project(nodes.get(button.dataset.adventureGoal));
            button.style.left = point.x + '%'; button.style.top = point.y + '%';
        });
        const branches = form.querySelector('.ec-adventure-branches');
        if (branches) {
            branches.replaceChildren();
            for (const raw of nodes.values()) for (const id of raw.vizinhos) {
                if (id <= raw.id || !nodes.has(id)) continue;
                const a = project(raw), b = project(nodes.get(id));
                const path = document.createElementNS('http://www.w3.org/2000/svg', 'path');
                const middle = (a.x + b.x) / 2;
                const d = `M ${a.x} ${a.y} C ${middle} ${a.y + 5} ${middle} ${b.y + 3} ${b.x} ${b.y}`;
                path.setAttribute('d', d);
                branches.append(path);
                const light = path.cloneNode(); light.classList.add('ec-branch-light'); branches.append(light);
                const twig = document.createElementNS(path.namespaceURI, 'path');
                twig.classList.add('ec-branch-twig');
                twig.setAttribute('d', `M ${b.x - 2} ${b.y + 1} q -3 -9 -6 -12`); branches.append(twig);
            }
        }
        if (!actor.classList.contains('is-moving')) {
            const point = project(nodes.get(current));
            actor.style.left = point.x + '%'; actor.style.top = point.y + '%';
        }
    }

    function route(from, to) {
        const queue = [[from]], visited = new Set([from]);
        while (queue.length) {
            const path = queue.shift(), last = path[path.length - 1];
            if (last === to) return path.slice(1);
            for (const id of nodes.get(last).vizinhos) {
                if (!nodes.has(id) || visited.has(id)) continue;
                visited.add(id); queue.push([...path, id]);
            }
        }
        return [];
    }
    function feedback(title, message) {
        form.querySelector('[data-adventure-feedback-title]').textContent = title;
        form.querySelector('[data-adventure-feedback]').textContent = message;
    }
    function busy(value) {
        if (value) root.setAttribute('aria-busy', 'true'); else root.removeAttribute('aria-busy');
        save.textContent = value ? 'Enviando movimentos…' : 'Progresso salvo · sem limite de tempo';
    }
    function refresh() {
        const count = data.pontosHabitat.filter(p => p.objetivo && done(p)).length;
        form.querySelector('[data-adventure-count]').firstChild.textContent = count + ' / ' + goals.length + ' ';
        goals.forEach(button => {
            const p = nodes.get(button.dataset.adventureGoal), achieved = done(p);
            button.classList.toggle('is-done', achieved);
            button.classList.toggle('is-target', destination === p.id && !achieved);
            button.setAttribute('aria-pressed', String(achieved));
            button.setAttribute('aria-label', p.acao + (achieved ? ', concluído' : ''));
            button.disabled = failed || completed || count === goals.length;
        });
        finished = count === goals.length;
        arrows.forEach(b => b.disabled = failed || finished);
        if (next) next.disabled = running || failed;
        if (finished) {
            hint.textContent = completed ? 'Três animais, novas descobertas. Jornada concluída!' : 'Você completou as três ações deste animal!';
            form.querySelector('[data-adventure-success]').hidden = false;
            if (completed) {
                form.querySelector('[data-adventure-success-title]').textContent = 'Você conheceu as três espécies!';
                form.querySelector('[data-adventure-success-text]').textContent = 'Seu chapéu e sua bússola estão esperando por você.';
                if (next) next.hidden = true;
                if (result) result.hidden = false;
            }
        }
    }
    async function send(action, target = '') {
        const body = new FormData(form);
        body.set('acao', action); body.set('alvo', target);
        const response = await fetch(form.action, {
            method: 'POST', body, credentials: 'same-origin', signal: AbortSignal.timeout(12000),
            headers: { Accept: 'application/json', 'X-Eco-Life': '2' }
        });
        if (!response.ok || !response.headers.get('content-type')?.includes('application/json')) throw new Error('save');
        const state = await response.json();
        if (state.revisao === undefined) {
            // Outra aba pode ter encerrado a mesma tentativa. Reabra a versão salva.
            if (state.url) location.assign(state.url);
            throw new Error('changed');
        }
        form.elements.revisao.value = state.revisao;
        objectives = new Set(state.objetivos); completed = state.concluida;
        if (state.vida !== data.fase) { location.assign(state.url); return state; }
        current = state.posicao;
        return state;
    }
    function stopPose() { actor.classList.remove('is-resting', 'is-eating', 'is-camouflaged', 'is-hunting'); }
    async function walk(from, to) {
        stopPose(); actor.classList.add('is-moving');
        actor.style.setProperty('--facing', to.x < from.x ? '-1' : '1');
        const duration = reduced() ? 0 : Math.min(730, 340 + Math.abs(to.x - from.x) * 9);
        if (duration) {
            const start = performance.now();
            await new Promise(resolve => {
                function frame(now) {
                    const t = Math.min(1, (now - start) / duration), eased = t * t * (3 - 2 * t);
                    const hop = data.especie === 'bugio' ? Math.sin(t * Math.PI) * 4 : Math.sin(t * Math.PI * 4) * .6;
                    const a = project(from), b = project(to);
                    actor.style.left = (a.x + (b.x - a.x) * eased) + '%';
                    actor.style.top = (a.y + (b.y - a.y) * eased - hop) + '%';
                    if (t < 1 && !reduced()) requestAnimationFrame(frame); else resolve();
                }
                requestAnimationFrame(frame);
            });
        }
        const end = project(to);
        actor.style.left = end.x + '%'; actor.style.top = end.y + '%';
        actor.classList.remove('is-moving');
    }
    function pose(point) {
        stopPose();
        if (point.objetivo === 'abrigo') actor.classList.add('is-resting');
        if (point.objetivo === 'camuflagem') actor.classList.add('is-camouflaged');
        if (point.objetivo === 'alimento' && data.especie !== 'jagua') actor.classList.add('is-eating');
        if (point.elemento === 'caca') actor.classList.add('is-hunting');
        actor.setAttribute('aria-label', 'Seu animal: ' + point.acao.toLowerCase());
    }
    async function interact(point) {
        const state = await send('interagir-animal');
        pose(point); refresh();
        feedback('✓ ' + point.acao, state.mensagem);
        if (point.elemento === 'caca' && !reduced()) {
            const facing = actor.querySelector('.ec-adventure-facing'), flip = Number(actor.style.getPropertyValue('--facing')) || 1;
            await facing.animate([
                { transform: `scaleX(${flip}) scaleY(.9)` },
                { transform: `translate(${flip * 15}px,-12px) scaleX(${flip})`, offset: .6 },
                { transform: `scaleX(${flip})` }
            ], { duration: 580, easing: 'ease-in-out' }).finished.catch(() => {});
        }
        await wait(reduced() ? 0 : 450);
    }
    function fail() {
        failed = true; direction = 0; destination = null;
        actor.classList.remove('is-moving'); refresh();
        form.querySelector('[data-adventure-error]').hidden = false;
        hint.textContent = 'Vamos retomar sua última posição salva.';
    }
    async function run() {
        if (running || failed || finished) return;
        running = true; busy(true); refresh();
        try {
            while (!failed && !finished && (destination || direction)) {
                let point = nodes.get(current), step;
                if (destination) {
                    if (destination === current) {
                        destination = null;
                        if (!done(point)) await interact(point);
                        else { pose(point); feedback('Você já realizou esta ação.', point.aprendizado); }
                        continue;
                    }
                    const path = route(current, destination);
                    if (!path.length) { destination = null; continue; }
                    step = path[0];
                } else {
                    step = point.vizinhos.filter(id => nodes.has(id) && (nodes.get(id).x - point.x) * direction > 0)
                        .sort((a, b) => Math.abs(nodes.get(a).x - point.x) - Math.abs(nodes.get(b).x - point.x))[0];
                    if (!step) { direction = 0; break; }
                }
                const from = point, intended = destination;
                hint.textContent = destination ? nodes.get(destination).acao + '…' : 'Explorando o habitat…';
                const state = await send('andar-animal', step);
                await walk(from, nodes.get(state.posicao));
                point = nodes.get(current);
                // Um controle de direção para no objetivo para mostrar a descoberta.
                if (!intended && !destination && point.objetivo && !done(point)) {
                    direction = 0; await interact(point);
                }
                refresh();
            }
        } catch { fail(); }
        finally {
            running = false; busy(false); refresh();
            if (failed) save.textContent = 'Aguardando reconexão';
            else if (!finished) hint.textContent = 'Toque em outro objetivo para continuar.';
        }
    }
    function choose(id) {
        if (failed || finished) return;
        const point = nodes.get(id);
        if (done(point)) { feedback('✓ ' + point.acao, point.aprendizado); return; }
        direction = 0; destination = id; refresh(); run();
    }
    goals.forEach(button => button.addEventListener('click', () => choose(button.dataset.adventureGoal)));
    arrows.forEach(button => {
        button.addEventListener('pointerdown', event => {
            if (event.button !== 0 || button.disabled) return;
            event.preventDefault(); button.focus({ preventScroll: true });
            button.setPointerCapture(event.pointerId);
            destination = null; direction = Number(button.dataset.adventureDirection); run();
        });
        for (const name of ['pointerup', 'pointercancel', 'lostpointercapture']) button.addEventListener(name, () => direction = 0);
        button.addEventListener('click', event => {
            // Teclado e tecnologias assistivas também acionam estes controles.
            if (event.detail === 0) { destination = null; direction = Number(button.dataset.adventureDirection); run(); direction = 0; }
        });
    });
    world.addEventListener('keydown', event => {
        const dir = ['ArrowRight', 'd', 'D'].includes(event.key) ? 1 : ['ArrowLeft', 'a', 'A'].includes(event.key) ? -1 : 0;
        if (dir) {
            event.preventDefault();
            if (!event.repeat) { direction = dir; destination = null; run(); }
        } else if ((event.key === ' ' || event.key.toLowerCase() === 'e') && event.target === world) {
            event.preventDefault(); const point = nodes.get(current);
            if (point.objetivo) choose(point.id);
        } else if (event.key === 'Escape') { direction = 0; destination = null; }
    });
    window.addEventListener('keyup', event => {
        if (['ArrowLeft', 'ArrowRight', 'a', 'A', 'd', 'D'].includes(event.key)) direction = 0;
    });
    window.addEventListener('blur', () => { direction = 0; destination = null; });
    document.addEventListener('visibilitychange', () => { if (document.hidden) { direction = 0; destination = null; } });
    form.addEventListener('submit', event => event.preventDefault());
    next?.addEventListener('click', async () => {
        if (running || failed) return;
        running = true; busy(true); refresh();
        try { await send('proxima-vida'); } catch { running = false; busy(false); fail(); }
    });
    form.querySelector('[data-adventure-reload]').addEventListener('click', () => location.reload());
    window.addEventListener('resize', layout);
    const point = nodes.get(current);
    if (point.objetivo && done(point)) pose(point);
    layout(); refresh();
})();
