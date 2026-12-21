(() => {
  const prefersReduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  if (prefersReduced) {
    return;
  }

  // 1. Scroll progress bar at top of viewport
  const progressWrap = document.createElement('div');
  progressWrap.className = 'ks-scroll-progress';
  progressWrap.setAttribute('aria-hidden', 'true');
  const progressBar = document.createElement('div');
  progressBar.className = 'ks-scroll-progress-bar';
  progressWrap.append(progressBar);
  document.body.append(progressWrap);

  // 2. Ambient hero orbs (pure CSS blur, no images or icons changed)
  const hero = document.querySelector('.homepage-redesign .hero');
  if (hero && !hero.querySelector('.ks-hero-orb')) {
    const sunOrb = document.createElement('span');
    sunOrb.className = 'ks-hero-orb ks-hero-orb--sun';
    sunOrb.setAttribute('aria-hidden', 'true');
    const leafOrb = document.createElement('span');
    leafOrb.className = 'ks-hero-orb ks-hero-orb--leaf';
    leafOrb.setAttribute('aria-hidden', 'true');
    hero.prepend(sunOrb, leafOrb);
  }

  // 3. Scroll-linked header shadow, progress bar, and subtle hero-card parallax
  const header = document.querySelector('.site-header');
  const heroVisual = document.querySelector('.homepage-redesign .hero-visual');
  let ticking = false;

  const updateScrollEffects = () => {
    const scrollTop = window.scrollY || document.documentElement.scrollTop || 0;
    const maxScroll = Math.max(1, document.documentElement.scrollHeight - window.innerHeight);
    const ratio = Math.min(1, Math.max(0, scrollTop / maxScroll));
    progressBar.style.transform = `scaleX(${ratio.toFixed(4)})`;

    if (header) {
      header.classList.toggle('is-scrolled', scrollTop > 24);
    }

    if (heroVisual && scrollTop < window.innerHeight * 1.15) {
      const shift = Math.min(28, scrollTop * 0.05);
      heroVisual.style.transform = `translate3d(0, ${shift.toFixed(1)}px, 0)`;
    }
    ticking = false;
  };

  window.addEventListener('scroll', () => {
    if (!ticking) {
      ticking = true;
      window.requestAnimationFrame(updateScrollEffects);
    }
  }, { passive: true });
  updateScrollEffects();

  // 4. Stagger sibling delays for existing [data-animate] & new .ks-reveal elements
  const revealSelector = [
    '.enhancement-card',
    '.knowledge-card',
    '.field-guide-card',
    '.hero-stat-strip > div',
    '.contact-info-panel',
    '.contact-card',
    '.feature-card',
  ].join(', ');

  const revealObserver = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-in-view');
          revealObserver.unobserve(entry.target);
        }
      });
    },
    { threshold: 0.12, rootMargin: '0px 0px -30px 0px' }
  );

  const attachSpotlight = (card) => {
    if (card.dataset.ksSpotlightBound === 'true') return;
    card.dataset.ksSpotlightBound = 'true';
    card.classList.add('ks-spotlight');
    card.addEventListener('pointermove', (event) => {
      if (event.pointerType !== 'mouse') return;
      const rect = card.getBoundingClientRect();
      card.style.setProperty('--mx', `${(event.clientX - rect.left).toFixed(0)}px`);
      card.style.setProperty('--my', `${(event.clientY - rect.top).toFixed(0)}px`);
    });
  };

  const enhanceDynamicElements = () => {
    // Stagger [data-animate] siblings inside grids
    document.querySelectorAll('.feature-grid, .service-grid, .step-grid, .stats-grid, .group-members-grid, .field-guide-grid').forEach((grid) => {
      Array.from(grid.children).forEach((child, index) => {
        if (child.hasAttribute('data-animate')) {
          child.style.setProperty('--ks-delay', `${Math.min(index * 75, 420)}ms`);
        }
      });
    });

    // Apply scroll reveal to newer sections (including JS-injected Farm Tools & Knowledge cards)
    document.querySelectorAll(revealSelector).forEach((el) => {
      if (el.hasAttribute('data-animate') || el.dataset.ksRevealBound === 'true') return;
      el.dataset.ksRevealBound = 'true';
      const parent = el.parentElement;
      const index = parent ? Array.from(parent.children).indexOf(el) : 0;
      el.style.setProperty('--ks-delay', `${Math.min(index * 70, 350)}ms`);
      el.classList.add('ks-reveal');
      revealObserver.observe(el);
    });

    // Attach desktop cursor spotlight glow to cards
    if (window.matchMedia('(pointer: fine)').matches) {
      document.querySelectorAll('.feature-card, .service-card, .step-card, .member-card, .enhancement-card, .field-guide-card, .contact-card').forEach(attachSpotlight);
    }
  };

  enhanceDynamicElements();

  // Observe dynamic injections from site-enhancements.js inside <main>
  const mainEl = document.querySelector('main');
  if (mainEl) {
    const domObserver = new MutationObserver(() => {
      window.requestAnimationFrame(enhanceDynamicElements);
    });
    domObserver.observe(mainEl, { childList: true, subtree: false });
  }
  window.addEventListener('load', enhanceDynamicElements, { once: true });

  // 5. Count-up animation on numeric hero stat strip items (e.g. "23 Languages", "7-Day Weather")
  document.querySelectorAll('.hero-stat-strip strong').forEach((node) => {
    const original = node.textContent.trim();
    if (original.includes('/')) return;
    const match = /^(\d+)(.*)$/.exec(original);
    if (!match) return;
    const target = Number(match[1]);
    const suffix = match[2];
    if (!Number.isFinite(target) || target <= 1) return;

    let started = false;
    const observer = new IntersectionObserver((entries) => {
      if (!entries[0].isIntersecting || started) return;
      started = true;
      observer.disconnect();
      const start = performance.now();
      const duration = 900;
      const step = (now) => {
        const p = Math.min(1, (now - start) / duration);
        const eased = 1 - (1 - p) ** 3;
        node.textContent = p === 1 ? original : `${Math.round(target * eased)}${suffix}`;
        if (p < 1) window.requestAnimationFrame(step);
      };
      window.requestAnimationFrame(step);
    }, { threshold: 0.4 });
    observer.observe(node);
  });

  // 6. Tactile click ripple on buttons
  document.addEventListener('pointerdown', (event) => {
    const target = event.target.closest('.btn, .agri-assistant-launcher, .agri-mobile-bar button, .agri-mobile-bar a');
    if (!target) return;
    const rect = target.getBoundingClientRect();
    const size = Math.max(rect.width, rect.height);
    const ripple = document.createElement('span');
    ripple.className = 'ks-ripple';
    ripple.style.width = `${size}px`;
    ripple.style.height = `${size}px`;
    ripple.style.left = `${event.clientX - rect.left}px`;
    ripple.style.top = `${event.clientY - rect.top}px`;
    target.append(ripple);
    ripple.addEventListener('animationend', () => ripple.remove(), { once: true });
    window.setTimeout(() => ripple.remove(), 650);
  });
})();
