// Search Page Controller for CyberBoost

const ALL_SEARCH_ITEMS = [
  // CS2 Items
  {
    id: 'cs2_faceit_lvl',
    gameId: 'cs2_faceit',
    gameName: 'Counter-Strike 2',
    icon: '💣',
    iconBg: '#d97706',
    title: 'CS2: Буст FACEIT (Level 1–10 / ELO)',
    badge: '🔥 ТОП ВИБІР',
    desc: 'Підняття рівня Faceit від 1 до 10 та ELO від 800 до 3000+. Гра в соло або у Duo лобі з Pro-гравцем.',
    priceUAH: 'від 280 ₴',
    priceUSD: '$7',
    calcGame: 'cs2_faceit'
  },
  {
    id: 'cs2_faceit_calib',
    gameId: 'cs2_faceit',
    gameName: 'Counter-Strike 2',
    icon: '💣',
    iconBg: '#d97706',
    title: 'CS2: Калібровка FACEIT (3, 5, 10 матчів)',
    badge: '🎯 85%+ ВІНРЕЙТ',
    desc: 'Калібрувальні матчі нового сезону на Faceit. Гарантія високого вінрейту від топ-бустерів.',
    priceUAH: 'від 350 ₴',
    priceUSD: '$9',
    calcGame: 'cs2_faceit'
  },
  {
    id: 'cs2_premier_boost',
    gameId: 'cs2_faceit',
    gameName: 'Counter-Strike 2',
    icon: '👑',
    iconBg: '#d97706',
    title: 'CS2: Буст Прем\'єр рейтингу (5,000 – 25,000+)',
    badge: '👑 CS-RATING',
    desc: 'Швидке підняття офіційного рейтингу в CS2 Premier Mode. Професійний підбір лобі без читів.',
    priceUAH: 'від 310 ₴',
    priceUSD: '$8',
    calcGame: 'cs2_faceit'
  },
  {
    id: 'cs2_mm_calib',
    gameId: 'cs2_faceit',
    gameName: 'Counter-Strike 2',
    icon: '⚔️',
    iconBg: '#d97706',
    title: 'CS2: Калібровка матчмейкінгу (Competitive)',
    badge: '⚔️ ПО КАРТАХ',
    desc: 'Калібрування змагального режиму на обраних картах (Mirage, Inferno, Dust 2, Nuke). 5 або 10 перемог.',
    priceUAH: 'від 320 ₴',
    priceUSD: '$8',
    calcGame: 'cs2_faceit'
  },
  {
    id: 'cs2_rating_calib',
    gameId: 'cs2_faceit',
    gameName: 'Counter-Strike 2',
    icon: '📊',
    iconBg: '#d97706',
    title: 'CS2: Калібровка рейтингу Premier (Старт 15k+)',
    badge: '📊 PREMIER START',
    desc: 'Перші 10 перемог у Premier для відкриття високого стартового CS-рейтингу від 15,000+ очок.',
    priceUAH: 'від 450 ₴',
    priceUSD: '$11',
    calcGame: 'cs2_faceit'
  },

  // Dota 2 Items
  {
    id: 'dota_mmr_boost',
    gameId: 'dota2',
    gameName: 'Dota 2',
    icon: '🛡️',
    iconBg: '#a82c20',
    title: 'Dota 2: Буст MMR (Herald – Immortal)',
    badge: '⭐ ПОПУЛЯРНЕ',
    desc: 'Швидкий підйом рейтингу Dota 2 від 100 до 7000+ MMR. Solo або Duo лобі з Discord войсом.',
    priceUAH: 'від 250 ₴',
    priceUSD: '$6',
    calcGame: 'dota2'
  },
  {
    id: 'dota_calib',
    gameId: 'dota2',
    gameName: 'Dota 2',
    icon: '🛡️',
    iconBg: '#a82c20',
    title: 'Dota 2: Калібровка нового сезону (10 ігор)',
    badge: '🎯 МАКСИМУМ MMR',
    desc: '10 калібровочних матчів з максимальним вінрейтом та високим KDA для старту на високому ранзі.',
    priceUAH: 'від 390 ₴',
    priceUSD: '$10',
    calcGame: 'dota2'
  },
  {
    id: 'dota_lp',
    gameId: 'dota2',
    gameName: 'Dota 2',
    icon: '⚡',
    iconBg: '#a82c20',
    title: 'Dota 2: Відмив Low Priority (1–5 ігор)',
    badge: '⚡ ЕКСПРЕС',
    desc: 'Швидке проходження матчів Single Draft для зняття низького пріоритету та повернення в Ranked.',
    priceUAH: 'від 180 ₴',
    priceUSD: '$5',
    calcGame: 'dota2'
  },
  {
    id: 'dota_behavior',
    gameId: 'dota2',
    gameName: 'Dota 2',
    icon: '🛡️',
    iconBg: '#a82c20',
    title: 'Dota 2: Підняття порядності (+3000 Score)',
    badge: '🛡️ ЧАТ & ВОЙС',
    desc: 'Відновлення порядності акаунту до 10,000–12,000 для доступу до рейтингу, чату та голосового спілкування.',
    priceUAH: 'від 290 ₴',
    priceUSD: '$7',
    calcGame: 'dota2'
  },

  // Valorant Items
  {
    id: 'val_rank_boost',
    gameId: 'valorant',
    gameName: 'Valorant',
    icon: '🎯',
    iconBg: '#e11d48',
    title: 'Valorant: Ранг Буст (Iron – Radiant)',
    badge: '🔥 ТОП ВИБІР',
    desc: 'Прокачування рангу в змагальному режимі від Iron до Radiant. Грають верифіковані гравці топ-500.',
    priceUAH: 'від 260 ₴',
    priceUSD: '$7',
    calcGame: 'valorant'
  },
  {
    id: 'val_calib',
    gameId: 'valorant',
    gameName: 'Valorant',
    icon: '🎯',
    iconBg: '#e11d48',
    title: 'Valorant: Калібровка акту (5 матчів)',
    badge: '🎯 5 PLACEMENTS',
    desc: 'Калібровочні матчі нового епізоду або акту з гарантованим збереженням або підвищенням рангу.',
    priceUAH: 'від 340 ₴',
    priceUSD: '$9',
    calcGame: 'valorant'
  },
  {
    id: 'val_net_wins',
    gameId: 'valorant',
    gameName: 'Valorant',
    icon: '🎯',
    iconBg: '#e11d48',
    title: 'Valorant: Пакет чистих перемог (Net Wins)',
    badge: '⭐ БЕЗ ЗЛИВУ',
    desc: 'Гарантовані перемоги без ризику втрати RR рейтингу. Кожна поразка компенсується додатковою перемогою.',
    priceUAH: 'від 220 ₴',
    priceUSD: '$6',
    calcGame: 'valorant'
  },

  // LoL Items
  {
    id: 'lol_rank_boost',
    gameId: 'lol',
    gameName: 'League of Legends',
    icon: '⚔️',
    iconBg: '#0284c7',
    title: 'LoL: Буст дивізіону (Iron – Challenger)',
    badge: '👑 CHALLENGER',
    desc: 'Підняття ліги в Solo/Duo черзі. Швидкий підйом LP від Iron до Master та Challenger.',
    priceUAH: 'від 250 ₴',
    priceUSD: '$6',
    calcGame: 'lol'
  },
  {
    id: 'lol_placements',
    gameId: 'lol',
    gameName: 'League of Legends',
    icon: '⚔️',
    iconBg: '#0284c7',
    title: 'LoL: Калібровка сплиту (5 матчів)',
    badge: '🎯 80%+ WINRATE',
    desc: 'Калібрування нового сезону з максимальним стартовим рангом та високим MMR приростом.',
    priceUAH: 'від 320 ₴',
    priceUSD: '$8',
    calcGame: 'lol'
  },

  // Apex Legends Items
  {
    id: 'apex_predator',
    gameId: 'apex',
    gameName: 'Apex Legends',
    icon: '🔥',
    iconBg: '#dc2626',
    title: 'Apex: Буст рангу (Rookie – Apex Predator)',
    badge: '👑 PREDATOR',
    desc: 'Прокачування рейтингової ліги в Apex Legends від бронзи до Master та Predator.',
    priceUAH: 'від 270 ₴',
    priceUSD: '$7',
    calcGame: 'apex'
  },
  {
    id: 'apex_badges',
    gameId: 'apex',
    gameName: 'Apex Legends',
    icon: '🏆',
    iconBg: '#dc2626',
    title: 'Apex: Бейджі (4000 DMG / 20 Kills)',
    badge: '🏆 УНІКАЛЬНО',
    desc: 'Отримання найпрестижніших бейджів «20 вбивств» та «4к шкоди» на будь-яку легенду.',
    priceUAH: 'від 450 ₴',
    priceUSD: '$12',
    calcGame: 'apex'
  },

  // GTA V & WOW Items
  {
    id: 'gta5_boost',
    gameId: 'gta5',
    gameName: 'Grand Theft Auto V',
    icon: '🚗',
    iconBg: '#16a34a',
    title: 'GTA V: Прокачка грошей та рівнів',
    badge: '🚗 GTA ONLINE',
    desc: 'Безпечне прокачування валюти GTA$, рівнів RP, розблокування транспорту та зброї.',
    priceUAH: 'від 200 ₴',
    priceUSD: '$5',
    calcGame: 'gta5'
  },
  {
    id: 'wow_boost',
    gameId: 'wow',
    gameName: 'World of Warcraft',
    icon: '🏰',
    iconBg: '#2563eb',
    title: 'WoW: Mythic+ підземелля та Рейди',
    badge: '🏰 RAID & M+',
    desc: 'Проходження підземель ключів M+, рейдів у героичному та епохальному режимах, фарм екіпірування.',
    priceUAH: 'від 300 ₴',
    priceUSD: '$8',
    calcGame: 'wow'
  }
];

const ITEMS_PER_PAGE = 6;
let currentPage = 1;
let currentSearchQuery = '';
let currentSelectedGame = 'all';

function initSearchPage() {
  const urlParams = new URLSearchParams(window.location.search);
  const qParam = urlParams.get('q') || '';
  const gameParam = urlParams.get('game') || 'all';
  const pageParam = parseInt(urlParams.get('page'), 10) || 1;

  currentSearchQuery = qParam;
  currentSelectedGame = gameParam;
  currentPage = pageParam;

  const input = document.getElementById('search-page-query-input');
  if (input) {
    input.value = currentSearchQuery;
    input.addEventListener('input', (e) => {
      currentSearchQuery = e.target.value.trim();
      currentPage = 1;
      renderSearchPage();
    });
    input.addEventListener('keydown', (e) => {
      if (e.key === 'Enter') {
        currentSearchQuery = e.target.value.trim();
        currentPage = 1;
        updateUrlParams();
        renderSearchPage();
      }
    });
  }

  const btnSearch = document.getElementById('btn-do-search');
  if (btnSearch) {
    btnSearch.addEventListener('click', () => {
      if (input) currentSearchQuery = input.value.trim();
      currentPage = 1;
      updateUrlParams();
      renderSearchPage();
    });
  }

  // Bind game filters
  const filterBtns = document.querySelectorAll('#search-game-filters .search-filter-chip');
  filterBtns.forEach(btn => {
    btn.addEventListener('click', () => {
      filterBtns.forEach(b => b.classList.remove('active'));
      btn.classList.add('active');
      currentSelectedGame = btn.getAttribute('data-game') || 'all';
      currentPage = 1;
      updateUrlParams();
      renderSearchPage();
    });
  });

  // Highlight initial filter chip if set
  if (gameParam !== 'all') {
    filterBtns.forEach(btn => {
      btn.classList.toggle('active', btn.getAttribute('data-game') === gameParam);
    });
  }

  renderSearchPage();
}

function updateUrlParams() {
  const url = new URL(window.location);
  if (currentSearchQuery) {
    url.searchParams.set('q', currentSearchQuery);
  } else {
    url.searchParams.delete('q');
  }

  if (currentSelectedGame !== 'all') {
    url.searchParams.set('game', currentSelectedGame);
  } else {
    url.searchParams.delete('game');
  }

  if (currentPage > 1) {
    url.searchParams.set('page', currentPage);
  } else {
    url.searchParams.delete('page');
  }

  window.history.replaceState({}, '', url);
}

function getFilteredItems() {
  const q = currentSearchQuery.toLowerCase().trim();

  return ALL_SEARCH_ITEMS.filter(item => {
    // 1. Filter by Game
    if (currentSelectedGame !== 'all' && item.gameId !== currentSelectedGame) {
      return false;
    }

    // 2. Filter by Query
    if (q) {
      const inTitle = item.title.toLowerCase().includes(q);
      const inGame = item.gameName.toLowerCase().includes(q);
      const inDesc = item.desc.toLowerCase().includes(q);
      const inBadge = item.badge.toLowerCase().includes(q);
      return inTitle || inGame || inDesc || inBadge;
    }

    return true;
  });
}

function goToPage(page) {
  currentPage = page;
  updateUrlParams();
  renderSearchPage();

  const container = document.querySelector('.search-page-container');
  if (container) {
    container.scrollIntoView({ behavior: 'smooth' });
  }
}

function renderSearchPage() {
  const grid = document.getElementById('search-results-grid');
  const countEl = document.getElementById('search-results-count');
  const pageIndicator = document.getElementById('search-page-indicator');
  const paginationBar = document.getElementById('search-pagination-bar');

  if (!grid) return;

  const filtered = getFilteredItems();
  const totalItems = filtered.length;
  const totalPages = Math.max(1, Math.ceil(totalItems / ITEMS_PER_PAGE));

  if (currentPage > totalPages) currentPage = totalPages;
  if (currentPage < 1) currentPage = 1;

  // Update counts
  if (countEl) {
    if (currentSearchQuery) {
      countEl.innerHTML = `Знайдено <strong>${totalItems}</strong> послуг за запитом <strong>«${escapeHtml(currentSearchQuery)}»</strong>`;
    } else {
      countEl.innerHTML = `Всього доступно <strong>${totalItems}</strong> послуг бустингу`;
    }
  }

  if (pageIndicator) {
    pageIndicator.textContent = `Сторінка ${currentPage} з ${totalPages}`;
  }

  // Handle empty state
  if (totalItems === 0) {
    grid.innerHTML = `
      <div style="grid-column: 1 / -1; text-align: center; padding: 48px 20px; background: #111524; border-radius: 16px; border: 1px dashed rgba(255,255,255,0.15);">
        <div style="font-size: 2.5rem; margin-bottom: 12px;">🔍</div>
        <h3 style="font-size: 1.3rem; margin-bottom: 8px;">Нічого не знайдено за вашим запитом</h3>
        <p style="color: var(--text-muted); font-size: 0.92rem; max-width: 500px; margin: 0 auto 20px;">
          Спробуйте інше формулювання або перегляньте наш інтерактивний калькулятор рангів на головній сторінці.
        </p>
        <a href="/" class="btn btn-primary">⚡ Перейти до калькулятора</a>
      </div>
    `;
    if (paginationBar) paginationBar.innerHTML = '';
    return;
  }

  // Paginated Slice
  const startIndex = (currentPage - 1) * ITEMS_PER_PAGE;
  const pageItems = filtered.slice(startIndex, startIndex + ITEMS_PER_PAGE);

  // Render Result Cards
  grid.innerHTML = pageItems.map(item => `
    <div class="search-result-card">
      <div>
        <div class="search-card-top">
          <div class="search-card-game-icon" style="background: ${item.iconBg};">
            ${item.icon}
          </div>
          <span class="search-card-badge">${item.badge}</span>
        </div>

        <div style="font-size: 0.8rem; font-weight: 700; color: var(--accent-cyan); text-transform: uppercase; margin-bottom: 4px; letter-spacing: 0.5px;">
          ${item.gameName}
        </div>
        <h2 class="search-card-title">${item.title}</h2>
        <p class="search-card-desc">${item.desc}</p>
      </div>

      <div class="search-card-footer">
        <div class="search-card-price-row">
          <span class="search-card-price-uah">${item.priceUAH}</span>
          <span class="search-card-price-usd">${item.priceUSD}</span>
        </div>

        <a href="/?game=${item.calcGame || item.gameId}#calculator" class="search-card-btn" title="Налаштувати та замовити в калькуляторі">
          <span>⚡ Замовити</span>
          <span>➔</span>
        </a>
      </div>
    </div>
  `).join('');

  // Render Pagination Buttons (На іншу сторінку: 1, 2, 3...)
  if (paginationBar) {
    if (totalPages <= 1) {
      paginationBar.innerHTML = '';
    } else {
      let pagesHtml = '';

      // Previous Button
      pagesHtml += `
        <button
          type="button"
          class="pagination-btn"
          onclick="goToPage(${currentPage - 1})"
          ${currentPage === 1 ? 'disabled' : ''}
          title="Попередня сторінка"
        >
          ◀ Назад
        </button>
      `;

      // Page Number Buttons
      for (let p = 1; p <= totalPages; p++) {
        pagesHtml += `
          <button
            type="button"
            class="pagination-btn ${p === currentPage ? 'active' : ''}"
            onclick="goToPage(${p})"
            title="Перейти на сторінку ${p}"
          >
            ${p}
          </button>
        `;
      }

      // Next Button
      pagesHtml += `
        <button
          type="button"
          class="pagination-btn"
          onclick="goToPage(${currentPage + 1})"
          ${currentPage === totalPages ? 'disabled' : ''}
          title="Наступна сторінка"
        >
          Вперед ▶
        </button>
      `;

      paginationBar.innerHTML = pagesHtml;
    }
  }
}

function escapeHtml(str) {
  if (!str) return '';
  return str.replace(/[&<>'"]/g, tag => ({
    '&': '&amp;',
    '<': '&lt;',
    '>': '&gt;',
    "'": '&#39;',
    '"': '&quot;'
  }[tag] || tag));
}

// Start
document.addEventListener('DOMContentLoaded', initSearchPage);
