(() => {
  const $ = (s, el = document) => el.querySelector(s), $$ = (s, el = document) => [...el.querySelectorAll(s)];
  const REPO = 'bhittu21/PartsProof';
  const FILE = { setup: 'PartsProof-Setup.exe', usb: 'PartsProof.exe' };
  const isWindows = /Windows/.test(navigator.userAgent);
  const calm = matchMedia('(prefers-reduced-motion:reduce)').matches;

  // Show the newest release. The links need no update: GitHub points releases/latest at it.
  const labels = $$('[data-version]');
  if (labels.length) fetch(`https://api.github.com/repos/${REPO}/releases/latest`)
    .then((r) => (r.ok ? r.json() : Promise.reject(r.status)))
    .then((rel) => {
      const version = rel.tag_name.replace(/^v/, '');
      for (const el of labels) {
        const file = rel.assets.find((a) => a.name === FILE[el.dataset.version]);
        const size = !file ? '' : file.size > 1e6 ? `${(file.size / 1e6).toFixed(1)} MB` : `${Math.ceil(file.size / 1e3)} KB`;
        el.textContent = `version ${version}${size && `, ${size}`}`;
      }
    })
    .catch(() => {});       // the page already says "latest version"

  // A big play button in front of the video's own small controls.
  const film = $('.film');
  if (film) {
    const video = $('video', film), play = $('button', film);
    play.hidden = false; video.controls = false;
    play.onclick = () => { video.play(); video.focus(); };
    video.onplay = () => { play.hidden = true; video.controls = true; };
  }

  // Phones and Macs can't run it, so offer to send the page to a PC instead.
  if (!isWindows) for (const box of $$('.get')) {
    const b = $('.send', box);
    if (!b) continue;
    b.hidden = false;
    $('.dl-btn', box).hidden = true;
    b.onclick = async () => {
      const url = $('link[rel=canonical]').href;
      try {
        if (navigator.share) await navigator.share({ title: 'PartsProof', url });
        else { await navigator.clipboard.writeText(url); $('span', b).textContent = 'Link copied'; }
      } catch (e) { if (e.name !== 'AbortError') $('span', b).textContent = url; }
    };
  }

  // Download page: the setup and USB links lead here with #setup or #usb, and the file starts by itself.
  const page = $('.dl'), want = location.hash.slice(1);
  if (page && FILE[want]) {
    history.replaceState(null, '', location.pathname);      // so a refresh doesn't download it again
    if (isWindows) {
      const link = $(`[data-get=${want}]`, page);
      page.classList.add('started');
      $('h1').textContent = 'Your download is starting!';
      $('.dl .lead').textContent = 'While it lands, here’s what to do next.';
      link.textContent = `download ${FILE[want]} again`;
      $('[data-file]').textContent = FILE[want];
      $('[data-file] + small').textContent = 'In your Downloads folder';
      link.click();
    }
  }

  for (const box of $$('.cmd')) {
    const b = $('button', box);
    b.onclick = async () => {
      try { await navigator.clipboard.writeText($('pre', box).innerText.trim()); b.textContent = 'Copied'; }
      catch { b.textContent = 'Select and copy'; }
      setTimeout(() => { b.textContent = 'Copy'; }, 2000);
    };
  }

  // The parts watch the pointer.
  const looks = $$('.look');
  if (looks.length && !calm) {
    let next;
    addEventListener('pointermove', (e) => {
      cancelAnimationFrame(next);
      next = requestAnimationFrame(() => {
        const at = looks.map((el) => el.parentNode.getBoundingClientRect());
        looks.forEach((el, i) => {
          const x = e.clientX - at[i].x - at[i].width / 2, y = e.clientY - at[i].y - at[i].height / 2, d = Math.hypot(x, y) || 1;
          el.setAttribute('transform', `translate(${x / d * 4.5} ${y / d * 5.5})`);
        });
      });
    }, { passive: true });
  }

  // Tap the impostor.
  const say = $('#say');
  if (!say) return;
  for (const li of $$('.hero .gang li')) $('button', li).onclick = () => {
    if ($('.hero .caught')) return;
    const fake = li.hasAttribute('data-fake');
    li.classList.remove('no'); void li.offsetWidth;
    li.classList.add(fake ? 'caught' : 'no');
    say.textContent = fake
      ? 'Caught! It looks the same, but its serial number is different. PartsProof checks that for you.'
      : `Nope, the ${li.dataset.name} is yours. Try the one that looks a bit shifty.`;
    if (!fake || calm) return;
    const r = li.getBoundingClientRect();
    for (let i = 0; i < 28; i++) {
      const s = document.createElement('i'), a = Math.random() * Math.PI * 2, d = 90 + Math.random() * 170;
      s.className = 'bit';
      s.style.cssText = `left:${r.x + r.width / 2}px;top:${r.y + r.height / 2}px;background:${['#3D3BF3', '#FF5C8A', '#7CF0B4', '#fff', '#F26A1B'][i % 5]}`;
      document.body.append(s);
      s.animate([{ transform: 'none' }, { transform: `translate(${Math.cos(a) * d}px,${Math.sin(a) * d - 60}px) rotate(300deg)`, opacity: 1, offset: 0.6 }, { transform: `translate(${Math.cos(a) * d * 1.2}px,${Math.sin(a) * d + 140}px) rotate(600deg)`, opacity: 0 }], { duration: 1100 + Math.random() * 500, easing: 'cubic-bezier(.2,.7,.4,1)' }).onfinish = () => s.remove();
    }
  };
})();
