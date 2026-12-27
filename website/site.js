(() => {
  const $ = (s, el = document) => el.querySelector(s);

  // Phones and Macs can't run a Windows program, so offer to send the page instead.
  const send = $('.phone button');
  if (send && !/Windows/.test(navigator.userAgent)) {
    document.documentElement.classList.add('is-phone');
    send.onclick = async () => {
      const url = $('link[rel=canonical]').href;
      try {
        if (navigator.share) await navigator.share({ title: 'PartsProof', url });
        else { await navigator.clipboard.writeText(url); send.textContent = 'Link copied'; }
      } catch (e) { if (e.name !== 'AbortError') send.textContent = url; }
    };
  }

  for (const box of document.querySelectorAll('.cmd')) {
    const b = $('button', box);
    b.onclick = async () => {
      try { await navigator.clipboard.writeText($('pre', box).innerText.trim()); b.textContent = 'Copied'; }
      catch { b.textContent = 'Select and copy'; }
      setTimeout(() => { b.textContent = 'Copy'; }, 2000);
    };
  }

  // The laptop looks at the pointer.
  const pupils = $('.pupils');
  if (pupils && !matchMedia('(prefers-reduced-motion:reduce)').matches) {
    addEventListener('pointermove', (e) => {
      const r = pupils.getBoundingClientRect();
      const x = e.clientX - r.x - r.width / 2, y = e.clientY - r.y - r.height / 2, d = Math.hypot(x, y) || 1;
      const far = Math.min(6, d / 30);
      pupils.setAttribute('transform', `translate(${x / d * far} ${y / d * far})`);
    }, { passive: true });
  }

  // Spot the swap: one serial number differs by a single, similar-looking character.
  const board = $('.board');
  if (!board) return;
  const say = $('.say'), again = $('.again');
  const PARTS = [['RAM', 'ram', '#FF9CC6'], ['Drive', 'drive', '#86C5FF'], ['Battery', 'battery', '#C8F05A'], ['Motherboard', 'board', '#6DEBAA'], ['Network card', 'wifi', '#62E3EA']];
  const TWIN = { 0: 'D', D: '0', 8: 'B', B: '8', 5: 'S', S: '5', 1: '7', 7: '1', 2: 'Z', Z: '2', C: 'G', G: 'C' };
  const CHARS = Object.keys(TWIN).join('') + '3469AEFHKX';
  const rnd = (n) => Math.floor(Math.random() * n);

  function deal() {
    const swapped = rnd(PARTS.length), started = performance.now();
    let over = false;
    say.innerHTML = '<strong>One part was swapped.</strong> Compare the serial numbers, then tap the part that changed.';
    again.hidden = true;
    board.replaceChildren(...PARTS.map(([name, icon, color], i) => {
      const before = Array.from({ length: 8 }, () => CHARS[rnd(CHARS.length)]);
      const after = [...before];
      if (i === swapped) {
        const at = 1 + rnd(6);
        before[at] = Object.keys(TWIN)[rnd(12)];
        after[at] = TWIN[before[at]];
      }
      const li = document.createElement('li'), b = document.createElement('button');
      b.type = 'button'; b.className = 'part';
      b.innerHTML = `<span class="ic" style="background:${color}"><svg aria-hidden="true"><use href="#i-${icon}"/></svg></span><b class="nm">${name}</b> <span><small>Before</small><span class="sn">${before.join('')}</span></span> <span><small>After</small><span class="sn">${after.join('')}</span></span>`;
      b.onclick = () => {
        if (over) return;
        if (i !== swapped) {
          b.classList.remove('no'); void b.offsetWidth; b.classList.add('no');
          say.innerHTML = `<strong>Not that one.</strong> Both ${name} numbers are the same. Look again.`;
          return;
        }
        over = true;
        b.classList.add('hit');
        for (const x of board.querySelectorAll('button')) x.setAttribute('aria-disabled', 'true');
        const s = Math.max(1, Math.round((performance.now() - started) / 1000));
        say.innerHTML = `<strong>You found it in ${s} second${s === 1 ? '' : 's'}!</strong> Same model, different serial number. PartsProof makes this comparison for you.`;
        again.hidden = false;
      };
      li.append(b);
      return li;
    }));
  }
  again.onclick = () => { deal(); $('button', board).focus(); };
  deal();
})();
