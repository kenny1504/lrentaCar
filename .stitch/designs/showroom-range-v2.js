/* Interactive design review only. Production keeps validation and pricing in C#. */
(() => {
  'use strict';
  const referenceBounds = {"NIO":{"hour":[53.47,114.63],"day":[1281.85,2746.82]},"USD":{"hour":[1.46,3.13],"day":[35.0,75.0]}};
  const byId = id => document.getElementById(id);
  const form = byId('filter-form');
  const grid = byId('vehicle-grid');
  const low = byId('range-min');
  const high = byId('range-max');
  if (!form || !grid || !low || !high) return;

  const cards = Array.from(grid.querySelectorAll('article.vehicle-card'));
  const currency = byId('currency-select');
  const period = byId('rate-select');
  const exactLow = byId('exact-min');
  const exactHigh = byId('exact-max');
  const search = byId('search-input');
  const sort = byId('sort-select');
  const count = byId('result-count');
  const tabs = Array.from(document.querySelectorAll('.category-tab'));
  const normalize = text => String(text || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().trim();
  const money = (value, code) => value == null || !Number.isFinite(value) ? 'Consultar tarifa' :
    `${code === 'USD' ? 'US$' : 'C$'}${new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(value)}`;
  const mode = () => period?.value === 'hour' ? 'hour' : 'day';
  const code = () => currency?.value === 'NIO' ? 'NIO' : 'USD';
  const suffix = () => mode() === 'hour' ? 'por hora' : 'por día';
  const price = (card, selectedCode = code()) => {
    const value = card.getAttribute(`data-${selectedCode.toLowerCase()}-${mode()}`);
    return value == null || value === '' ? null : Number(value);
  };
  let bounded = false;
  let selectedCategory = '';
  let limits = [35, 75];

  const help = document.createElement('p');
  help.id = 'price-range-help';
  help.className = 'sr-only';
  help.textContent = 'Ajusta cada extremo con las flechas. Inicio y Fin seleccionan los límites. Buscar aplica el rango. También puedes escribir montos exactos.';
  low.parentElement.append(help);
  [low, high].forEach(input => input.setAttribute('aria-describedby', help.id));

  const empty = document.createElement('div');
  empty.className = 'col-span-full rounded-2xl border border-dashed border-black/15 bg-white/80 p-8 text-center';
  empty.textContent = 'No hay vehículos de muestra con estos filtros. Amplía el rango o limpia la búsqueda.';
  empty.hidden = true;
  grid.append(empty);
  if (count) { count.setAttribute('role', 'status'); count.setAttribute('aria-live', 'polite'); }

  function updateRange() {
    const minimum = Number(low.value);
    const maximum = Number(high.value);
    const span = limits[1] - limits[0] || 1;
    const start = (minimum - limits[0]) / span;
    const end = (maximum - limits[0]) / span;
    const fill = byId('dual-range-fill');
    if (fill) { fill.style.left = `${start * 100}%`; fill.style.right = `${(1 - end) * 100}%`; }
    [[byId('thumb-min-visual'), start], [byId('thumb-max-visual'), end]].forEach(([thumb, fraction]) => {
      if (thumb) thumb.style.left = `calc(${fraction * 100}% + ${22 - 44 * fraction}px)`;
    });
    const readout = byId('price-range-readout');
    if (readout) readout.textContent = `${money(minimum, code())} – ${money(maximum, code())} ${suffix()}`;
    low.setAttribute('aria-valuetext', `${money(minimum, code())} ${suffix()}`);
    high.setAttribute('aria-valuetext', `${money(maximum, code())} ${suffix()}`);
    low.setAttribute('aria-valuemax', String(maximum));
    high.setAttribute('aria-valuemin', String(minimum));
    if (exactLow) exactLow.value = bounded ? minimum.toFixed(2) : '';
    if (exactHigh) exactHigh.value = bounded ? maximum.toFixed(2) : '';
  }

  function resetRange() {
    limits = referenceBounds?.[code()]?.[mode()] || [0, 100];
    [low, high, exactLow, exactHigh].filter(Boolean).forEach(input => {
      input.min = String(limits[0]); input.max = String(limits[1]); input.step = '0.01';
    });
    low.value = String(limits[0]); high.value = String(limits[1]);
    bounded = false;
    updateRange();
  }

  function updatePrices() {
    cards.forEach(card => {
      const primary = price(card);
      const secondCode = code() === 'USD' ? 'NIO' : 'USD';
      const secondary = price(card, secondCode);
      const days = Number(card.dataset.minDays) || 0;
      const units = mode() === 'hour' ? days * 24 : days;
      const set = (role, text) => { const element = card.querySelector(`[data-role="${role}"]`); if (element) element.textContent = text; };
      set('price-primary', `${money(primary, code())} ${primary == null ? '' : suffix()}`.trim());
      set('price-secondary', `${money(secondary, secondCode)} ${secondary == null ? '' : suffix()}`.trim());
      set('minimum', days ? `Mínimo ${days} ${days === 1 ? 'día' : 'días'}${mode() === 'hour' ? ` (${units} horas)` : ''}` : '');
      set('minimum-totals', days ? `Total mínimo: ${money(primary == null ? null : primary * units, code())} / ${money(secondary == null ? null : secondary * units, secondCode)}` : '');
    });
  }

  function applyFilters() {
    const query = normalize(search?.value);
    const sorted = [...cards].sort((a, b) => {
      const option = sort?.value || '';
      if (/name|nombre/.test(option)) return (a.dataset.name || '').localeCompare(b.dataset.name || '', 'es');
      const aPrice = price(a), bPrice = price(b);
      if (aPrice == null) return bPrice == null ? 0 : 1;
      if (bPrice == null) return -1;
      return /desc|high/.test(option) ? bPrice - aPrice : aPrice - bPrice;
    });
    let visible = 0;
    sorted.forEach(card => {
      const value = price(card);
      const matches = (!query || normalize(card.dataset.name).includes(query)) &&
        (!selectedCategory || normalize(card.dataset.category) === selectedCategory) &&
        (!bounded || (value != null && value >= Number(low.value) && value <= Number(high.value)));
      card.style.display = matches ? '' : 'none';
      if (matches) visible++;
      grid.insertBefore(card, empty);
    });
    empty.hidden = visible !== 0;
    empty.style.display = visible ? 'none' : 'block';
    if (count) count.textContent = `${visible} ${visible === 1 ? 'vehículo de muestra' : 'vehículos de muestra'}`;
  }

  function chooseCategory(value) {
    selectedCategory = normalize(value);
    if (selectedCategory === 'todos') selectedCategory = '';
    tabs.forEach(tab => {
      const normalized = normalize(tab.dataset.category || tab.textContent);
      const active = normalized === (selectedCategory || 'todos');
      tab.setAttribute('aria-pressed', String(active));
      tab.removeAttribute('aria-selected');
      tab.removeAttribute('role');
      tab.classList.toggle('border-primary', active);
      tab.classList.toggle('font-semibold', active);
      tab.classList.toggle('border-transparent', !active);
    });
  }

  [[low, high, 'thumb-min-visual'], [high, low, 'thumb-max-visual']].forEach(([input, other, thumbId], index) => {
    input.addEventListener('input', () => {
      input.value = String(index === 0 ? Math.min(Number(input.value), Number(other.value)) : Math.max(Number(input.value), Number(other.value)));
      bounded = true;
      updateRange();
    });
    input.addEventListener('focus', () => byId(thumbId)?.classList.add('is-focused'));
    input.addEventListener('blur', () => byId(thumbId)?.classList.remove('is-focused'));
  });
  function commitExactRange() {
    if ((!exactLow || exactLow.value === '') && (!exactHigh || exactHigh.value === '')) return;
    const minimum = exactLow?.value === '' ? limits[0] : Number(exactLow?.value);
    const maximum = exactHigh?.value === '' ? limits[1] : Number(exactHigh?.value);
    if (!Number.isFinite(minimum) || !Number.isFinite(maximum)) return;
    low.value = String(Math.max(limits[0], Math.min(limits[1], minimum, maximum)));
    high.value = String(Math.min(limits[1], Math.max(limits[0], minimum, maximum)));
    bounded = true;
    updateRange();
  }
  [exactLow, exactHigh].filter(Boolean).forEach(input => {
    input.addEventListener('change', commitExactRange);
    input.addEventListener('blur', commitExactRange);
  });
  byId('reset-price-btn')?.addEventListener('click', () => { resetRange(); applyFilters(); });
  byId('clear-filters-btn')?.addEventListener('click', event => {
    event.preventDefault();
    if (search) search.value = '';
    if (currency) currency.value = 'USD';
    if (period) period.value = 'day';
    if (sort) sort.selectedIndex = 0;
    chooseCategory('Todos'); resetRange(); updatePrices(); applyFilters();
  });
  tabs.forEach(tab => tab.addEventListener('click', () => { chooseCategory(tab.dataset.category || tab.textContent); applyFilters(); }));
  [currency, period].filter(Boolean).forEach(select => select.addEventListener('change', () => { resetRange(); updatePrices(); applyFilters(); }));
  sort?.addEventListener('change', applyFilters);
  form.addEventListener('submit', event => { event.preventDefault(); commitExactRange(); applyFilters(); });
  form.setAttribute('title', 'Prototipo de diseño con vehículos de muestra; no guarda datos ni confirma reservas.');
  const tabGroup = tabs[0]?.parentElement;
  if (tabGroup?.getAttribute('role') === 'tablist') tabGroup.removeAttribute('role');
  chooseCategory('Todos'); resetRange(); updatePrices(); applyFilters();
})();
