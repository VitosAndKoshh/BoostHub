// CyberBoost Master Application Orchestrator

let currentUser = null;
let authToken = localStorage.getItem('cyberboost_token') || null;
let activeTrackingOrderId = null;

document.addEventListener('DOMContentLoaded', async () => {
  // 1. Language Init
  setLanguage(localStorage.getItem('cyberboost_lang') || 'ua');

  // 2. Auth State Check
  await initAuthState();

  // 3. Init Modules
  await initCalculator();
  await initCatalog();
  await initReviews();
  initSocketChat();

  cart.updateCartBadge();

  // Event Listeners for modals
  setupGlobalModalListeners();
});

// Helper to get role display names and icons
function getRoleDisplay(role) {
  if (role === 'booster') {
    return { label: 'Бустер', icon: '🎮', full: '🎮 Бустер', class: 'role-booster' };
  }
  if (role === 'admin') {
    return { label: 'Адміністратор', icon: '⚡', full: '⚡ Адміністратор', class: 'role-admin' };
  }
  return { label: 'Клієнт', icon: '👤', full: '👤 Клієнт', class: 'role-client' };
}

// Helper to get presence / operational status details
function getStatusDisplay(role, status) {
  if (role === 'booster') {
    switch (status) {
      case 'ready': return { text: 'Вільний', full: '🟢 Вільний • Готовий до бусту', icon: '🟢', class: 'ready' };
      case 'busy': case 'in_game': return { text: 'На бусті', full: '🎮 На замовленні • У грі', icon: '🎮', class: 'busy' };
      case 'resting': case 'afk': return { text: 'Відпочиває', full: '☕ Відпочиває • AFK', icon: '☕', class: 'resting' };
      case 'offline': return { text: 'Офлайн', full: '⚪ Не в мережі', icon: '⚪', class: 'offline' };
      default: return { text: 'Вільний', full: '🟢 Вільний', icon: '🟢', class: 'ready' };
    }
  } else if (role === 'admin') {
    switch (status) {
      case 'busy': return { text: 'Зайнятий', full: '🛡️ Staff • Зайнятий', icon: '🛡️', class: 'busy' };
      case 'offline': return { text: 'Офлайн', full: '⚪ Staff • Офлайн', icon: '⚪', class: 'offline' };
      default: return { text: 'В мережі', full: '🟢 CyberBoost Staff', icon: '🟢', class: 'online' };
    }
  } else {
    // Client
    switch (status) {
      case 'searching': return { text: 'Шукає буст', full: '🔍 Шукаю бустера', icon: '🔍', class: 'searching' };
      case 'in_boost': return { text: 'На бусті', full: '⚡ Акаунт на бусті', icon: '⚡', class: 'in_boost' };
      case 'afk': return { text: 'Відійшов', full: '☕ Відійшов • AFK', icon: '☕', class: 'afk' };
      case 'offline': return { text: 'Офлайн', full: '⚪ Не в мережі', icon: '⚪', class: 'offline' };
      default: return { text: 'В мережі', full: '🟢 В мережі • На зв\'язку', icon: '🟢', class: 'online' };
    }
  }
}

// Auth State Setup
const AUTH_TOKEN_KEY = 'cyberboost_token';
const AUTH_EMAIL_KEY = 'cyberboost_user_email';
const BOOSTER_APPLIED_KEY = 'cyberboost_booster_applied';

function buildSessionUser(emailFallback = null) {
  const email = emailFallback || localStorage.getItem(AUTH_EMAIL_KEY) || '';
  const name = email ? email.split('@')[0] : 'Користувач';

  return {
    email,
    name,
    role: 'client',
    status: 'online',
    games: []
  };
}

function clearAuthSession() {
  authToken = null;
  currentUser = null;
  localStorage.removeItem(AUTH_TOKEN_KEY);
  localStorage.removeItem(AUTH_EMAIL_KEY);
  localStorage.removeItem(BOOSTER_APPLIED_KEY);
}

function extractApiErrorMessage(data, fallbackMessage) {
  const codeMessages = {
    'user.already-exists': 'Користувач із таким email вже зареєстрований.',
    'user.invalid-email': 'Введіть коректну email адресу.',
    'user.invalid-password': 'Пароль має містити від 6 до 255 символів.',
    'user.invalid-password-validation': 'Невірний email або пароль.',
    'user.not-found': 'Користувача з таким email не знайдено.',
    'user.invalid-role': 'Не вдалося визначити роль користувача.',
    'user.role-not-found': 'Роль користувача не знайдено.',
    'booster.already-exists': 'Заявку або профіль бустера вже створено для цього акаунту.',
    'booster.invalid-discord-nickname': 'Вкажіть коректний Discord нікнейм.',
    'account.invalid-nickname': 'Вкажіть коректний нікнейм бустера.',
    'account.not-found': 'Акаунт користувача не знайдено.',
    'account.not-active': 'Акаунт неактивний.'
  };

  const errorsList = data?.errors || data?.Errors;
  if (Array.isArray(errorsList) && errorsList.length > 0) {
    const mapped = errorsList
      .map((err) => {
        const code = err?.code || err?.Code;
        const msg = err?.message || err?.Message;
        return (code && codeMessages[code]) || msg;
      })
      .filter(Boolean);
    if (mapped.length > 0) {
      return [...new Set(mapped)].join(' ');
    }
  }

  const topCode = data?.code || data?.Code;
  if (topCode && codeMessages[topCode]) {
    return codeMessages[topCode];
  }

  return data?.message || data?.Message || data?.error || fallbackMessage;
}

async function initAuthState() {
  currentUser = authToken ? buildSessionUser() : null;
  updateUserAuthUI();
}

// Ensure quick switch alias is accessible
if (typeof switchDemoRole === 'function') {
  window.quickSwitchDemoRole = switchDemoRole;
}

function updateUserAuthUI() {
  const authNav = document.getElementById('nav-user-area');
  const navLinksContainer = document.getElementById('main-nav-links');

  // Toggle calculator visibility: ONLY visible AFTER /reg or /login!
  const calcSection = document.getElementById('calculator');

  if (currentUser) {
    if (calcSection) calcSection.style.display = 'block';
  } else {
    if (calcSection) calcSection.style.display = 'none';
  }

  // Update navbar links: only show Бустинг, Гарантії, Відгуки, Мій профіль AFTER registration and login!
  if (navLinksContainer) {
    if (currentUser) {
      navLinksContainer.innerHTML = `
        <a class="nav-link" href="#calculator">🚀 Бустинг</a>
        <a class="nav-link" href="#guarantees" data-i18n="nav_guarantee">Гарантії</a>
        <a class="nav-link" href="#reviews" data-i18n="nav_reviews">Відгуки</a>
        <a class="nav-link text-gold fw-bold" href="javascript:void(0)" onclick="openUserProfileModal('settings')">👤 Мій профіль</a>
      `;
    } else {
      navLinksContainer.innerHTML = `
        <a class="nav-link" href="#guarantees" data-i18n="nav_guarantee">Гарантії</a>
        <a class="nav-link" href="#reviews" data-i18n="nav_reviews">Відгуки</a>
      `;
    }
  }

  const demoRoleBtns = document.querySelectorAll('.demo-role-btn');

  // Highlight active role button in top demo banner
  demoRoleBtns.forEach(btn => {
    btn.classList.toggle('active', currentUser && btn.getAttribute('data-role') === currentUser.role);
  });

  if (!authNav) return;

  if (currentUser) {
    const roleInfo = getRoleDisplay(currentUser.role);
    const statusInfo = getStatusDisplay(currentUser.role, currentUser.status);
    let roleSpecificNav = '';

    if (currentUser.role === 'admin') {
      roleSpecificNav = `<button class="btn btn-outline-cyan btn-sm" onclick="openAdminDashboard()">⚡ Панель адміна</button>`;
    } else if (currentUser.role === 'booster') {
      roleSpecificNav = `
        <button class="btn btn-primary btn-sm btn-claim-order-nav" onclick="openBoosterDashboard('available')" title="Буст замовлення - прийняти в роботу">
          ⚡ Прийняти замовлення <span id="nav-booster-avail-badge" class="badge badge-warning ml-1" style="display:none;">0</span>
        </button>
      `;
    } else {
      roleSpecificNav = `<button class="btn btn-outline-cyan btn-sm" onclick="openClientOrdersTab()">📦 Мої замовлення</button>`;
    }

    const profileTagLabel = currentUser.role === 'booster' ? '🎮 Акаунт бустера' : (currentUser.role === 'admin' ? '🛡️ Акаунт адміна' : '👤 Мій акаунт');
    const profileClickAction = "openUserProfileModal('settings')";

    authNav.innerHTML = `
      <div class="user-profile-badge">
        <button class="btn btn-profile-nav btn-sm" onclick="${profileClickAction}" title="Особистий профіль (${statusInfo.full})">
          <span class="status-dot status-${statusInfo.class}" title="Мій статус: ${statusInfo.full}"></span>
          <img src="${currentUser.avatar || 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100'}" class="user-avatar-sm" />
          <span class="user-name-text">${currentUser.name}</span>
          <span class="profile-nav-tag">${profileTagLabel}</span>
        </button>
        ${roleSpecificNav}
        <button class="btn-logout" onclick="logoutUser()" title="Вийти з акаунту">🚪 Вийти</button>
      </div>
    `;

    // Also update booster available orders badge if booster
    if (currentUser.role === 'booster' && typeof loadBoosterData === 'function') {
      loadBoosterData();
    }
  } else {
    authNav.innerHTML = `
      <div class="auth-guest-buttons">
        <button class="btn btn-outline btn-sm" onclick="openAuthModal('login')">🔑 Увійти</button>
        <button class="btn btn-primary btn-sm" onclick="openAuthModal('register')">✨ Реєстрація</button>
      </div>
    `;
  }
}

function logoutUser() {
  clearAuthSession();
  updateUserAuthUI();
  notify.show({
    title: 'Вихід виконано',
    message: 'Ви успішно вийшли з акаунту',
    type: 'info'
  });
}

// ---------------- ORDER TRACKER MODAL ----------------

async function openOrderTrackerModal(specificOrderId = null) {
  const modal = document.getElementById('tracker-modal');
  if (!modal) return;

  modal.classList.add('open');
  await renderOrderTracker(specificOrderId);
}

function closeOrderTrackerModal() {
  const modal = document.getElementById('tracker-modal');
  if (modal) modal.classList.remove('open');
  activeTrackingOrderId = null;
}

async function renderOrderTracker(targetOrderId = null) {
  const listContainer = document.getElementById('tracker-orders-list');
  const detailsContainer = document.getElementById('tracker-order-details');
  if (!listContainer || !detailsContainer) return;

  if (!currentUser) {
    listContainer.innerHTML = `<div class="p-4 text-center">Будь ласка, увійдіть щоб переглянути замовлення.</div>`;
    return;
  }

  try {
    const res = await fetch('/api/orders', {
      headers: { 'Authorization': `Bearer ${authToken}` }
    });
    const data = await res.json();
    const orders = data.orders || [];

    if (orders.length === 0) {
      listContainer.innerHTML = `
        <div class="empty-tracker">
          <div class="empty-icon">📦</div>
          <p>${t('tracker_no_orders')}</p>
          <button class="btn btn-primary btn-sm" onclick="closeOrderTrackerModal(); scrollToSection('calculator');">Створити замовлення</button>
        </div>
      `;
      detailsContainer.innerHTML = '';
      return;
    }

    // Determine active order
    let selectedOrder = orders.find(o => o.id === targetOrderId) || orders[0];
    activeTrackingOrderId = selectedOrder.id;

    // Render left sidebar orders list
    listContainer.innerHTML = orders.map(order => `
      <div class="tracker-order-tab-card ${order.id === selectedOrder.id ? 'active' : ''}" onclick="selectTrackingOrder('${order.id}')">
        <div class="d-flex justify-content-between align-items-center mb-1">
          <span class="order-id-badge">${order.id}</span>
          <span class="badge ${order.status === 'completed' ? 'badge-success' : (order.status === 'in_progress' ? 'badge-info' : 'badge-warning')}">
            ${order.status === 'completed' ? '100% Виконано' : (order.status === 'in_progress' ? `${order.progressPercent}%` : 'Оплачено')}
          </span>
        </div>
        <div class="order-item-title-sm">${order.title}</div>
        <div class="order-game-tag-sm">${order.gameName} | $${order.price}</div>
      </div>
    `).join('');

    // Render right details view
    renderOrderDetailsView(selectedOrder);
  } catch (err) {
    console.error('Tracker load error:', err);
  }
}

function selectTrackingOrder(orderId) {
  renderOrderTracker(orderId);
}

function refreshActiveTrackerOrder(orderId) {
  const modal = document.getElementById('tracker-modal');
  if (modal && modal.classList.contains('open')) {
    renderOrderTracker(orderId || activeTrackingOrderId);
  }
}

function renderOrderDetailsView(order) {
  const container = document.getElementById('tracker-order-details');
  if (!container) return;

  const statusMap = {
    paid: { label: t('tracker_status_paid'), badgeClass: 'badge-warning' },
    in_progress: { label: t('tracker_status_in_progress'), badgeClass: 'badge-info' },
    completed: { label: t('tracker_status_completed'), badgeClass: 'badge-success' },
    cancelled: { label: 'Скасовано', badgeClass: 'badge-danger' }
  };

  const statusInfo = statusMap[order.status] || { label: order.status, badgeClass: 'badge-info' };

  let completionInfo = '';
  if (order.status === 'completed') {
    if (order.closedBy === 'client') {
      completionInfo = `<div class="p-3 mb-3 cyber-box border-success" style="background: rgba(16, 185, 129, 0.12);"><span class="text-success fw-bold">✅ Роботу прийнято та закрито замовником!</span> Буст успішно виконано на 100%.</div>`;
    } else if (order.closedBy === 'client_partial_agreement') {
      completionInfo = `<div class="p-3 mb-3 cyber-box border-info" style="background: rgba(59, 130, 246, 0.12);"><span class="text-cyan fw-bold">🤝 Буст достроково закрито за взаємною згодою сторін!</span> Виконано на ${order.progressPercent || 50}%, фінальна сума: $${order.price} (${order.priceUAH || Math.round(order.price * 41.5)} ₴).</div>`;
    } else {
      completionInfo = `<div class="p-3 mb-3 cyber-box border-success" style="background: rgba(16, 185, 129, 0.12);"><span class="text-success fw-bold">🎉 Буст виконано бустером на 100%!</span> Замовлення завершено.</div>`;
    }
  }

  let partialProposalHtml = '';
  if (order.partialClose && order.partialClose.status === 'pending') {
    const isClient = !currentUser || currentUser.role === 'client' || currentUser.id === order.clientId;
    partialProposalHtml = `
      <div class="cyber-box p-3 mb-4" style="background: rgba(234, 179, 8, 0.1); border: 2px solid var(--accent-gold); border-radius: var(--radius-md);">
        <div class="d-flex align-items-center gap-2 mb-2">
          <span style="font-size: 1.5rem;">⚠️</span>
          <div>
            <div class="fw-bold text-warning" style="font-size: 1rem;">Пропозиція дострокового завершення бусту</div>
            <div class="text-xs text-muted">Бустер <strong>${order.partialClose.requestedByName || 'бустер'}</strong> пропонує завершити виконання на <strong>${order.partialClose.progressPercent}%</strong>.</div>
          </div>
        </div>
        <div class="p-2 mb-3 bg-dark rounded d-flex justify-content-between align-items-center">
          <span class="text-xs text-muted">Нова зменшена вартість замовлення:</span>
          <span class="fw-bold text-success" style="font-size: 1.15rem;">
            $${order.partialClose.proposedPrice} (${order.partialClose.proposedPriceUAH} ₴)
            <span class="text-xs text-muted text-decoration-line-through ml-2">($${order.partialClose.originalPrice || order.price})</span>
          </span>
        </div>
        ${isClient ? `
          <div class="d-flex gap-2 flex-wrap">
            <button type="button" class="btn btn-success btn-sm flex-grow-1" onclick="clientRespondPartialClose('${order.id}', true)">
              🤝 Погодитися на $${order.partialClose.proposedPrice} та закрити буст
            </button>
            <button type="button" class="btn btn-outline-danger btn-sm" onclick="clientRespondPartialClose('${order.id}', false)">
              ❌ Не погоджуватися (продовжити буст)
            </button>
          </div>
        ` : `
          <div class="text-xs text-warning">⏳ Очікується рішення замовника щодо дострокового завершення.</div>
        `}
      </div>
    `;
  }

  let clientCompleteAction = '';
  if (order.status !== 'completed' && order.status !== 'cancelled') {
    clientCompleteAction = `
      <div class="p-3 mb-4 cyber-box" style="background: rgba(16, 185, 129, 0.05); border: 1px dashed rgba(16, 185, 129, 0.4);">
        <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
          <div>
            <div class="fw-bold text-success text-sm">✅ Закриття бусту (Можуть закрити обидві сторони)</div>
            <div class="text-xs text-muted">Коли буст закінчився, ви також можете прийняти роботу та закрити замовлення.</div>
          </div>
          <button type="button" class="btn btn-success btn-sm" onclick="clientConfirmOrderCompletion('${order.id}')">
            ✅ Підтвердити та закрити буст
          </button>
        </div>
      </div>
    `;
  }

  container.innerHTML = `
    <div class="tracker-detail-card">
      <div class="d-flex justify-content-between align-items-start mb-3">
        <div>
          <span class="badge ${statusInfo.badgeClass} mb-2">${statusInfo.label}</span>
          <h2 class="tracker-title-main">${order.title}</h2>
          <div class="text-muted">ID: <strong>${order.id}</strong> | Створено: ${new Date(order.createdAt).toLocaleString()}</div>
        </div>
        <button class="btn btn-outline-cyan btn-sm" onclick="openLiveChat('${order.id}', '${order.title}')">
          💬 ${t('tracker_btn_chat')}
        </button>
      </div>

      ${completionInfo}
      ${partialProposalHtml}

      <div class="tracker-progress-section cyber-box my-4">
        <div class="d-flex justify-content-between align-items-center mb-2">
          <div>${t('tracker_progress')} <strong class="text-cyan">${order.progressRank || order.currentRank}</strong></div>
          <div class="fw-bold text-gradient-gold">${order.progressPercent || 0}%</div>
        </div>
        <div class="progress-track-lg">
          <div class="progress-fill-animated" style="width: ${order.progressPercent || 0}%"></div>
        </div>
        <div class="d-flex justify-content-between text-xs text-muted mt-2">
          <span>Старт: <strong>${order.currentRank}</strong></span>
          <span>Ціль: <strong>${order.targetRank}</strong></span>
        </div>
      </div>

      ${clientCompleteAction}

      <div class="tracker-info-grid mb-4">
        <div class="tracker-info-item">
          <div class="info-label">${t('tracker_booster_assigned')}</div>
          <div class="info-val">
            ${order.boosterName ? `<span class="booster-assigned-tag">⚡ ${order.boosterName} (Radiant / Pro)</span>` : `<span class="text-warning">${t('tracker_booster_none')}</span>`}
          </div>
        </div>

        <div class="tracker-info-item">
          <div class="info-label">Вартість:</div>
          <div class="info-val">
            $${order.price} (${order.priceUAH} ₴)
            ${(order.isCustomPrice || order.options?.isCustomPrice) ? `
              <div class="mt-1">
                <span class="custom-price-badge-tag">
                  💰 ${order.boosterName ? '✓ Бустер погодився на вашу ціну' : '⏳ Очікує згоди бустера'}
                </span>
              </div>
            ` : ''}
          </div>
        </div>

        <div class="tracker-info-item">
          <div class="info-label">Режим черги:</div>
          <div class="info-val">${order.options?.queueType === 'duo' ? '👥 Duo Queue (Спільна гра)' : '👤 Solo Boost'}</div>
        </div>

        <div class="tracker-info-item">
          <div class="info-label">Сервер / Акаунт:</div>
          <div class="info-val">${order.accountCredentials?.server || 'EU'} (${order.accountCredentials?.login || 'Secret'})</div>
        </div>
      </div>

      ${order.streamUrl ? `
        <div class="stream-banner mb-4">
          <div class="stream-icon">🔴</div>
          <div>
            <div class="fw-bold">${t('tracker_stream_active')}</div>
            <a href="${order.streamUrl}" target="_blank" class="stream-link">${order.streamUrl}</a>
          </div>
        </div>
      ` : ''}

      <div class="tracker-timeline-box">
        <h4 class="mb-3">${t('tracker_timeline_title')}</h4>
        <div class="timeline-list">
          ${(order.timeline || []).slice().reverse().map(event => `
            <div class="timeline-item">
              <div class="timeline-dot"></div>
              <div class="timeline-content">
                <div class="timeline-time">${new Date(event.time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</div>
                <div class="timeline-text">${event.text}</div>
              </div>
            </div>
          `).join('')}
        </div>
      </div>
    </div>
  `;
}

async function clientRespondPartialClose(orderId, accept) {
  const actionText = accept ? 'погодитися на дострокове закриття та зменшену ціну' : 'відхилити пропозицію та продовжити буст у звичайному режимі';
  const confirmed = confirm(`Ви впевнені, що бажаєте ${actionText}?`);
  if (!confirmed) return;

  try {
    const res = await fetch(`/api/orders/${orderId}/partial-close-respond`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ accept })
    });

    if (res.ok) {
      const data = await res.json();
      if (accept) {
        notify.show({
          title: 'Буст успішно закрито! 🤝',
          message: `Ви погодилися на дострокове завершення за ціною $${data.order?.price} (${data.order?.priceUAH || Math.round(data.order?.price * 41.5)} ₴).`,
          type: 'success',
          sound: 'success'
        });
      } else {
        notify.show({
          title: 'Пропозицію відхилено ❌',
          message: 'Бустер продовжить виконання вашого замовлення за стандартним планом.',
          type: 'info'
        });
      }

      if (socket && socket.connected) {
        socket.emit('order_progress_sync', data.order);
      }

      if (typeof openOrderTrackerModal === 'function') {
        openOrderTrackerModal(orderId);
      }
      if (typeof renderClientOrdersInProfile === 'function') {
        renderClientOrdersInProfile();
      }
      if (typeof loadBoosterData === 'function' && currentUser?.role === 'booster') {
        loadBoosterData();
      }
    } else {
      const data = await res.json();
      notify.show({ title: 'Помилка', message: data.error || 'Не вдалося зберегти відповідь', type: 'warning' });
    }
  } catch (err) {
    console.error('Error responding to partial close:', err);
  }
}

async function clientConfirmOrderCompletion(orderId) {
  const confirmed = confirm('Підтвердити, що роботу виконано та закрити замовлення? Буст буде позначено як успішно завершений на 100%.');
  if (!confirmed) return;

  try {
    const res = await fetch(`/api/orders/${orderId}/client-complete`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      }
    });

    if (res.ok) {
      const data = await res.json();
      notify.show({
        title: 'Замовлення закрито! 🎉',
        message: 'Ви успішно прийняли роботу та підтвердили виконання бусту.',
        type: 'success',
        sound: 'rankup'
      });

      if (socket && socket.connected) {
        socket.emit('order_progress_sync', data.order);
      }

      if (typeof openOrderTrackerModal === 'function') {
        openOrderTrackerModal(orderId);
      }
      if (typeof renderClientOrdersInProfile === 'function') {
        renderClientOrdersInProfile();
      }
      if (typeof loadBoosterData === 'function' && currentUser?.role === 'booster') {
        loadBoosterData();
      }
    } else {
      const data = await res.json();
      notify.show({ title: 'Помилка', message: data.error || 'Не вдалося закрити замовлення', type: 'warning' });
    }
  } catch (err) {
    console.error('Error completing order by client:', err);
  }
}

// ---------------- REVIEWS INIT ----------------

async function initReviews() {
  const container = document.getElementById('reviews-grid');
  if (!container) return;

  try {
    const res = await fetch('/api/catalog/reviews');
    const data = await res.json();
    const reviews = data.reviews || [];

    container.innerHTML = reviews.map(rev => `
      <div class="review-card cyber-card">
        <div class="review-header">
          <div class="review-author-box">
            <div class="author-avatar">${rev.author.charAt(0)}</div>
            <div>
              <div class="author-name">${rev.author}</div>
              <div class="review-game-tag">${rev.game}</div>
            </div>
          </div>
          <div class="review-stars">${'⭐'.repeat(rev.rating)}</div>
        </div>
        <p class="review-comment">"${rev.comment}"</p>
        <div class="review-date">${rev.date}</div>
      </div>
    `).join('');
  } catch (e) {
    console.error('Failed to load reviews:', e);
  }
}

// ---------------- AUTH MODAL (LOGIN/REGISTER) ----------------

let currentAuthMode = 'login';

function openAuthModal(mode = 'login') {
  currentAuthMode = mode;
  const modal = document.getElementById('auth-modal');
  const title = document.getElementById('auth-modal-title');
  const submitBtn = document.getElementById('auth-submit-btn');
  const switchText = document.getElementById('auth-switch-text');
  const errorBox = document.getElementById('auth-error-msg');
  const confirmGroup = document.getElementById('auth-confirm-password-group');
  const confirmInput = document.getElementById('auth-password-confirm');
  const quickLoginBox = document.getElementById('auth-quick-login-box');

  if (errorBox) {
    errorBox.style.display = 'none';
    errorBox.textContent = '';
  }

  // Reset inputs
  const emailInput = document.getElementById('auth-email');
  if (emailInput) emailInput.value = '';
  const pwdInput = document.getElementById('auth-password');
  if (pwdInput) {
    pwdInput.value = '';
    pwdInput.setAttribute('autocomplete', mode === 'register' ? 'new-password' : 'current-password');
  }
  if (confirmInput) {
    confirmInput.value = '';
    confirmInput.required = mode === 'register';
  }
  if (confirmGroup) {
    confirmGroup.style.display = mode === 'register' ? 'block' : 'none';
  }
  if (quickLoginBox) {
    quickLoginBox.style.display = mode === 'login' ? 'block' : 'none';
  }

  if (modal) modal.classList.add('open');

  if (mode === 'login') {
    if (title) title.textContent = 'Вхід в акаунт CyberBoost';
    if (submitBtn) submitBtn.textContent = 'Увійти в акаунт';
    if (switchText) switchText.innerHTML = `Немає акаунту? <a href="javascript:void(0)" onclick="openAuthModal('register')">Зареєструватися</a>`;
  } else {
    if (title) title.textContent = 'Реєстрація акаунту';
    if (submitBtn) submitBtn.textContent = 'Зареєструватися';
    if (switchText) switchText.innerHTML = `Вже зареєстровані? <a href="javascript:void(0)" onclick="openAuthModal('login')">Увійти в акаунт</a>`;
  }
}

function closeAuthModal() {
  const modal = document.getElementById('auth-modal');
  if (modal) modal.classList.remove('open');
  const errorBox = document.getElementById('auth-error-msg');
  if (errorBox) errorBox.style.display = 'none';
}

function showAuthError(errorBox, message) {
  if (errorBox) {
    errorBox.textContent = message;
    errorBox.style.display = 'block';
  }
}

async function handleAuthFormSubmit(event) {
  if (event) event.preventDefault();
  const errorBox = document.getElementById('auth-error-msg');
  if (errorBox) errorBox.style.display = 'none';

  const email = document.getElementById('auth-email')?.value?.trim();
  const password = document.getElementById('auth-password')?.value;
  const confirmPassword = document.getElementById('auth-password-confirm')?.value;

  if (!email || !password) {
    showAuthError(errorBox, 'Будь ласка, введіть email та пароль');
    return;
  }

  if (password.length < 6 || password.length > 255) {
    showAuthError(errorBox, 'Пароль має містити від 6 до 255 символів');
    return;
  }

  if (currentAuthMode === 'register' && password !== confirmPassword) {
    showAuthError(errorBox, 'Паролі не співпадають');
    return;
  }

  const endpoint = currentAuthMode === 'login' ? '/api/v1/auth/login' : '/api/v1/auth/register';
  const payload = { email, password };

  const submitBtn = document.getElementById('auth-submit-btn');
  const originalBtnText = submitBtn ? submitBtn.textContent : '';
  if (submitBtn) {
    submitBtn.disabled = true;
    submitBtn.textContent = 'Зачекайте...';
  }

  try {
    const res = await fetch(endpoint, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    let data = null;
    try {
      data = await res.json();
    } catch {
      data = null;
    }

    const token = data?.accessToken || data?.AccessToken || data?.token;

    if (res.ok && token) {
      authToken = token;
      currentUser = buildSessionUser(email);
      localStorage.setItem(AUTH_TOKEN_KEY, authToken);
      localStorage.setItem(AUTH_EMAIL_KEY, email);
      updateUserAuthUI();
      closeAuthModal();

      const isReg = currentAuthMode === 'register';

      if (isReg) {
        notify.show({
          title: 'Акаунт успішно створено! 🚀',
          message: 'Калькулятор рангів та каталог послуг розблоковано!',
          type: 'success',
          sound: 'success'
        });
      } else {
        const roleDisplay = getRoleDisplay(currentUser.role);
        notify.show({
          title: 'Успішний вхід! 🚀',
          message: `Калькулятор та каталог послуг розблоковано! Ви увійшли як: ${currentUser.name} (${roleDisplay.full})`,
          type: 'success',
          sound: 'success'
        });
      }

      const calc = document.getElementById('calculator');
      if (calc) {
        calc.scrollIntoView({ behavior: 'smooth' });
      }
    } else {
      const errMsg = extractApiErrorMessage(
        data,
        currentAuthMode === 'register'
          ? 'Помилка реєстрації. Перевірте введені дані.'
          : 'Помилка авторизації. Перевірте введені дані.'
      );
      showAuthError(errorBox, errMsg);
      notify.show({ title: 'Помилка', message: errMsg, type: 'warning' });
    }
  } catch (err) {
    console.error('Auth submit error:', err);
    showAuthError(errorBox, 'Сервер недоступний або сталася помилка з’єднання');
  } finally {
    if (submitBtn) {
      submitBtn.disabled = false;
      submitBtn.textContent = originalBtnText;
    }
  }
}

// ---------------- CLIENT VIP PROFILE & ORDER HUB ----------------

function switchClientTab(tabName) {
  document.querySelectorAll('.client-tab-btn').forEach(btn => {
    btn.classList.toggle('active', btn.getAttribute('data-tab') === tabName);
  });
  document.querySelectorAll('.client-tab-content').forEach(c => {
    c.style.display = c.id === `client-tab-${tabName}` ? 'block' : 'none';
  });
  if (tabName === 'orders') {
    renderClientOrdersInProfile();
  } else if (tabName === 'booster-avail') {
    if (typeof loadBoosterData === 'function') loadBoosterData();
  } else if (tabName === 'booster-my') {
    if (typeof loadBoosterData === 'function') loadBoosterData();
  } else if (tabName === 'booster-wallet') {
    if (typeof renderBoosterWalletUI === 'function') renderBoosterWalletUI();
  }
}

function openClientOrdersTab() {
  if (!currentUser) {
    openAuthModal('login');
    return;
  }
  if (currentUser.role === 'booster') {
    if (typeof openBoosterDashboard === 'function') {
      openBoosterDashboard('my');
    }
    return;
  }
  openUserProfileModal();
  switchClientTab('orders');
}

async function renderClientOrdersInProfile() {
  const container = document.getElementById('client-orders-list-container');
  const badgeEl = document.getElementById('client-orders-badge');
  if (!container || !currentUser) return;

  container.innerHTML = `<div class="p-4 text-center text-muted" style="grid-column: 1 / -1;">Завантаження ваших замовлень...</div>`;

  try {
    const res = await fetch('/api/orders', {
      headers: { 'Authorization': `Bearer ${authToken}` }
    });
    const data = await res.json();
    const orders = (data.orders || []).filter(o => o.clientId === currentUser.id);

    if (badgeEl) {
      badgeEl.textContent = orders.length;
      badgeEl.style.display = orders.length > 0 ? 'inline-block' : 'none';
    }

    if (orders.length === 0) {
      container.innerHTML = `
        <div class="empty-state p-4 text-center" style="grid-column: 1 / -1;">
          <div style="font-size: 2.2rem; margin-bottom: 8px;">📦</div>
          <h4>У вас наразі немає створених замовлень</h4>
          <p class="text-muted text-xs mb-3">Оберіть послугу бусту зі знижкою VIP 5% та почніть прокачку прямо зараз!</p>
          <button class="btn btn-primary btn-sm" onclick="switchClientTab('newboost')">🚀 Замовити перший буст</button>
        </div>
      `;
      return;
    }

    container.innerHTML = orders.map(order => {
      const statusMap = {
        paid: { label: '⏳ Очікує бустера', badgeClass: 'badge-warning' },
        in_progress: { label: '⚡ В процесі', badgeClass: 'badge-info' },
        completed: { label: '✅ Виконано', badgeClass: 'badge-success' },
        cancelled: { label: 'Скасовано', badgeClass: 'badge-danger' }
      };
      const st = statusMap[order.status] || { label: order.status, badgeClass: 'badge-info' };
      const percent = order.status === 'completed' ? (order.progressPercent || 100) : (order.progressPercent || 0);

      let closedByBadge = '';
      if (order.status === 'completed') {
        if (order.closedBy === 'client') {
          closedByBadge = `<div class="badge badge-success text-xs w-100 p-1 mb-2">✅ Роботу прийнято та закрито вами</div>`;
        } else if (order.closedBy === 'client_partial_agreement') {
          closedByBadge = `<div class="badge badge-info text-xs w-100 p-1 mb-2">🤝 Закрито за згодою на ${order.progressPercent}% ($${order.price})</div>`;
        } else {
          closedByBadge = `<div class="badge badge-success text-xs w-100 p-1 mb-2">🎉 Закрито бустером на 100%</div>`;
        }
      }

      let partialAlertClient = '';
      if (order.partialClose && order.partialClose.status === 'pending') {
        partialAlertClient = `
          <div class="p-2 mb-2 cyber-box border-warning" style="background: rgba(234, 179, 8, 0.12); border-left: 3px solid var(--accent-gold);">
            <div class="fw-bold text-warning text-xs mb-1">⚠️ Бустер пропонує завершити буст на ${order.partialClose.progressPercent}% за зменшеною ціною $${order.partialClose.proposedPrice} (${order.partialClose.proposedPriceUAH} ₴)!</div>
            <div class="d-flex gap-2 mt-2">
              <button type="button" class="btn btn-success btn-xs flex-grow-1" onclick="clientRespondPartialClose('${order.id}', true)">🤝 Прийняти ($${order.partialClose.proposedPrice})</button>
              <button type="button" class="btn btn-outline-danger btn-xs" onclick="clientRespondPartialClose('${order.id}', false)">❌ Відхилити</button>
            </div>
          </div>
        `;
      }

      let closeButtonClient = '';
      if (order.status !== 'completed' && order.status !== 'cancelled') {
        closeButtonClient = `
          <button type="button" class="btn btn-outline-success btn-xs w-100 mt-2" onclick="clientConfirmOrderCompletion('${order.id}')" title="Підтвердити виконання та закрити замовлення">
            ✅ Підтвердити та закрити буст (Прийняти роботу)
          </button>
        `;
      }

      return `
        <div class="booster-order-card cyber-card ${order.status === 'completed' ? 'border-success' : 'border-cyan'}">
          <div class="d-flex justify-content-between align-items-center mb-2">
            <span class="badge ${st.badgeClass}">${st.label}</span>
            <span class="text-xs text-muted">ID: ${order.id}</span>
          </div>
          <h4 style="margin-bottom: 4px;">${order.title}</h4>
          <div class="text-xs text-muted mb-2">
            Гра: <strong>${order.gameName}</strong> | Вартість: <strong class="text-success">$${order.price} (${order.priceUAH || Math.round(order.price * 41.5)} ₴)</strong>
            ${(order.isCustomPrice || order.options?.isCustomPrice) ? `
              <span class="custom-price-badge-tag ml-1">💰 Ваша ціна: ${order.boosterName ? '✓ Бустер погодився' : '⏳ Очікує згоди'}</span>
            ` : ''}
          </div>

          ${closedByBadge}
          ${partialAlertClient}

          <div class="p-2 cyber-box mb-2 text-xs">
            ${order.boosterName ? `
              <div class="d-flex align-items-center gap-1 text-cyan">
                <span>⚡ Ваш бустер:</span>
                <strong>${order.boosterName}</strong>
              </div>
            ` : `
              <div class="text-warning">⏳ Пошук вільного PRO-бустера... Замовлення вже оплачено!</div>
            `}
          </div>

          <div class="progress-bar-container my-3">
            <div class="d-flex justify-content-between text-xs mb-1">
              <span>Ранг: <strong>${order.progressRank || order.currentRank}</strong></span>
              <span class="fw-bold text-gradient-gold">${percent}%</span>
            </div>
            <div class="progress-track">
              <div class="progress-fill" style="width: ${percent}%"></div>
            </div>
            <div class="d-flex justify-content-between text-xs text-muted mt-1">
              <span>Старт: ${order.currentRank}</span>
              <span>Ціль: ${order.targetRank}</span>
            </div>
          </div>

          ${order.streamUrl ? `
            <div class="mb-2 text-xs">
              <a href="${order.streamUrl}" target="_blank" class="btn btn-xs btn-outline-cyan w-100">🎥 Дивитися стрім гри</a>
            </div>
          ` : ''}

          ${closeButtonClient}

          <div class="d-flex gap-2 mt-3">
            <button class="btn btn-outline-cyan btn-sm flex-grow-1" onclick="closeUserProfileModal(); openLiveChat('${order.id}', '${order.title}')">
              💬 Чат
            </button>
            <button class="btn btn-outline btn-sm flex-grow-1" onclick="closeUserProfileModal(); openOrderTrackerModal('${order.id}')">
              📊 Трекер
            </button>
          </div>
        </div>
      `;
    }).join('');
  } catch (err) {
    console.error('Error fetching client orders:', err);
    container.innerHTML = `<div class="p-3 text-center text-danger" style="grid-column: 1 / -1;">Не вдалося завантажити замовлення</div>`;
  }
}

// ---------------- USER ACCOUNT / PROFILE MODAL ----------------

// Safe getGameIcon definition
if (typeof getGameIcon !== 'function') {
  window.getGameIcon = function(gameName, gameId) {
    const g = (gameName || gameId || '').toLowerCase();
    if (g.includes('val')) return '🎯';
    if (g.includes('cs') || g.includes('counter') || g.includes('faceit') || g.includes('premier')) return '💣';
    if (g.includes('lol') || g.includes('league')) return '⚔️';
    if (g.includes('dota')) return '🛡️';
    if (g.includes('apex')) return '🔥';
    if (g.includes('rocket')) return '🏎️';
    if (g.includes('mine') || g.includes('craft')) return '⛏️';
    if (g.includes('brawl')) return '⭐';
    if (g.includes('wow') || g.includes('warcraft')) return '🐉';
    return '🎮';
  };
}

let selectedProfileStatus = 'online';

function selectProfileStatus(status) {
  selectedProfileStatus = status;
  renderProfileStatusOptions();
}

function renderProfileStatusOptions() {
  const container = document.getElementById('profile-status-options-container');
  const preview = document.getElementById('profile-current-status-preview');
  if (!container || !currentUser) return;

  const role = currentUser.role || 'client';
  let options = [];

  if (role === 'booster') {
    options = [
      { id: 'ready', label: '🟢 Вільний', desc: 'Готовий приймати замовлення' },
      { id: 'busy', label: '🎮 На бусті', desc: 'Зараз у грі / виконую замовлення' },
      { id: 'resting', label: '☕ Відпочиваю', desc: 'Тимчасово не беру замовлення' },
      { id: 'offline', label: '⚪ Офлайн', desc: 'Не на зв\'язку' }
    ];
  } else {
    // Client options
    options = [
      { id: 'online', label: '🟢 В мережі', desc: 'Готовий грати / на зв\'язку' },
      { id: 'searching', label: '🔍 Шукаю бустера', desc: 'Обираю послугу або чекаю на виконавця' },
      { id: 'in_boost', label: '⚡ На бусті', desc: 'Мій акаунт зараз прокачується' },
      { id: 'afk', label: '☕ Відійшов', desc: 'Відпочиваю' },
      { id: 'offline', label: '⚪ Офлайн', desc: 'Не в мережі' }
    ];
  }

  const currentDisplay = getStatusDisplay(role, selectedProfileStatus);
  if (preview) {
    preview.innerHTML = `<span class="badge badge-info">${currentDisplay.full}</span>`;
  }

  container.innerHTML = options.map(opt => `
    <button type="button" class="btn btn-outline-cyan btn-xs status-opt-btn ${selectedProfileStatus === opt.id ? 'active' : ''}" onclick="selectProfileStatus('${opt.id}')" title="${opt.desc}">
      ${opt.label}
    </button>
  `).join('');
}


async function openUserProfileModal(defaultTab = 'settings') {
  if (!currentUser) {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: 'Увійдіть у профіль',
        message: 'Для перегляду та взаємодії з власним профілем, будь ласка, увійдіть або зареєструйтесь!',
        type: 'info'
      });
    }
    openAuthModal('login');
    return;
  }

  const modal = document.getElementById('user-profile-modal');
  if (!modal) return;

  // Open modal immediately so UI is responsive
  modal.classList.add('open');

  try {
    const roleInfo = getRoleDisplay(currentUser.role);

  // Fill in display header
  const avatarEl = document.getElementById('profile-display-avatar');
  if (avatarEl) avatarEl.src = currentUser.avatar || 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=150';

  const roleBadgeEl = document.getElementById('profile-display-role-badge');
  if (roleBadgeEl) {
    roleBadgeEl.className = `profile-role-pill ${roleInfo.class}`;
    roleBadgeEl.textContent = roleInfo.full;
  }

  const nameEl = document.getElementById('profile-display-name');
  if (nameEl) nameEl.textContent = currentUser.name;

  const emailEl = document.getElementById('profile-display-email');
  if (emailEl) emailEl.textContent = `📧 ${currentUser.email}`;

  const joinedEl = document.getElementById('profile-display-joined');
  if (joinedEl) {
    const joinedDate = currentUser.createdAt ? new Date(currentUser.createdAt).toLocaleDateString('uk-UA', { year: 'numeric', month: 'long', day: 'numeric' }) : 'Нещодавно';
    joinedEl.textContent = `🗓️ Зареєстрований: ${joinedDate}`;
  }

  // 1. Common Account inputs
  const emailInput = document.getElementById('profile-email-input');
  if (emailInput) emailInput.value = currentUser.email || '';

  const nameInput = document.getElementById('profile-name-input');
  if (nameInput) nameInput.value = currentUser.name || '';

  const avatarInput = document.getElementById('profile-avatar-input');
  if (avatarInput) avatarInput.value = currentUser.avatar || '';

  // Password inputs
  const pwdInput = document.getElementById('profile-password-input');
  if (pwdInput) pwdInput.value = '';
  const pwdConfirm = document.getElementById('profile-password-confirm');
  if (pwdConfirm) pwdConfirm.value = '';

  // Setup user status selector
  selectedProfileStatus = currentUser.status || (currentUser.role === 'booster' ? 'ready' : 'online');
  renderProfileStatusOptions();
  const statusMsgInput = document.getElementById('profile-status-message-input');
  if (statusMsgInput) {
    statusMsgInput.value = currentUser.statusMessage || '';
  }

  // 2. Render My Games block
  renderUserGamesList();

  // 3. Render Booster Information block
  const steamInput = document.getElementById('profile-booster-steamid');
  if (steamInput) steamInput.value = currentUser.steamId || '';

  const discordInput = document.getElementById('profile-booster-discord');
  if (discordInput) discordInput.value = currentUser.discord || '';

  renderBoosterVerificationUI();

  // Role-specific tabs & UI in User Profile Modal
  const isBooster = currentUser.role === 'booster';
  const tabBoosterAvail = document.getElementById('profile-tab-booster-avail');
  const tabBoosterMy = document.getElementById('profile-tab-booster-my');
  const tabBoosterWallet = document.getElementById('profile-tab-booster-wallet');
  const tabClientOrders = document.getElementById('profile-tab-client-orders');
  const tabNewBoost = document.getElementById('profile-tab-newboost');
  const boosterSection = document.getElementById('profile-booster-section');
  const boosterWalletBanner = document.getElementById('profile-booster-wallet-banner');

  if (tabBoosterAvail) tabBoosterAvail.style.display = isBooster ? 'inline-block' : 'none';
  if (tabBoosterMy) tabBoosterMy.style.display = isBooster ? 'inline-block' : 'none';
  if (tabBoosterWallet) tabBoosterWallet.style.display = isBooster ? 'inline-block' : 'none';
  if (tabClientOrders) tabClientOrders.style.display = !isBooster ? 'inline-block' : 'none';
  if (tabNewBoost) tabNewBoost.style.display = !isBooster ? 'inline-block' : 'none';
  if (boosterSection) boosterSection.style.display = isBooster ? 'block' : 'none';
  if (boosterWalletBanner) boosterWalletBanner.style.display = isBooster ? 'block' : 'none';

  const heroRightBadge = document.getElementById('profile-hero-right-badge');
  if (heroRightBadge) heroRightBadge.style.display = 'none';

  if (isBooster && typeof loadBoosterData === 'function') {
    loadBoosterData();
  }

  updateBecomeBoosterButtonUI();

  // Switch to requested tab (default is 'settings')
  switchClientTab(defaultTab);
  } catch (err) {
    console.error('Error populating profile modal:', err);
  }
}

function updateBecomeBoosterButtonUI() {
  const btn = document.getElementById('btn-become-booster');
  if (!btn) return;

  if (!currentUser || currentUser.role === 'booster' || currentUser.role === 'admin') {
    btn.style.display = 'none';
    return;
  }

  btn.style.display = 'inline-flex';
  const alreadyApplied =
    localStorage.getItem(BOOSTER_APPLIED_KEY) === 'true' ||
    currentUser.boosterVerification === 'Pending';

  if (alreadyApplied) {
    btn.disabled = true;
    btn.textContent = '⏳ Заявку подано';
  } else {
    btn.disabled = false;
    btn.textContent = '⚡ Стати бустером';
  }
}

function openBecomeBoosterModal() {
  if (!authToken || !currentUser) {
    closeUserProfileModal();
    openAuthModal('login');
    return;
  }

  const modal = document.getElementById('become-booster-modal');
  const errorBox = document.getElementById('become-booster-error');
  const nicknameInput = document.getElementById('become-booster-nickname');
  const discordInput = document.getElementById('become-booster-discord');

  if (errorBox) {
    errorBox.style.display = 'none';
    errorBox.textContent = '';
  }

  if (nicknameInput) {
    const profileName = document.getElementById('profile-name-input')?.value?.trim();
    nicknameInput.value = profileName || currentUser.name || '';
  }

  if (discordInput) {
    discordInput.value = currentUser.discord || '';
  }

  if (modal) {
    modal.classList.add('open');
    const targetInput = (nicknameInput && !nicknameInput.value.trim()) ? nicknameInput : discordInput;
    if (targetInput) setTimeout(() => targetInput.focus(), 50);
  }
}

function closeBecomeBoosterModal() {
  const modal = document.getElementById('become-booster-modal');
  if (modal) modal.classList.remove('open');
  const errorBox = document.getElementById('become-booster-error');
  if (errorBox) errorBox.style.display = 'none';
}

async function submitBecomeBoosterForm(event) {
  if (event) event.preventDefault();
  if (!authToken) {
    openAuthModal('login');
    return;
  }

  const errorBox = document.getElementById('become-booster-error');
  if (errorBox) errorBox.style.display = 'none';

  const nickname = document.getElementById('become-booster-nickname')?.value?.trim();
  const discordNickname = document.getElementById('become-booster-discord')?.value?.trim();

  if (!nickname) {
    showAuthError(errorBox, 'Будь ласка, вкажіть нікнейм бустера');
    return;
  }

  if (!discordNickname) {
    showAuthError(errorBox, 'Будь ласка, вкажіть Discord нікнейм');
    return;
  }

  const submitBtn = document.getElementById('become-booster-submit-btn');
  const originalText = submitBtn ? submitBtn.textContent : '';
  if (submitBtn) {
    submitBtn.disabled = true;
    submitBtn.textContent = 'Надсилання...';
  }

  try {
    const res = await fetch('/api/v1/booster', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ nickname, discordNickname })
    });

    let data = null;
    try {
      data = await res.json();
    } catch {
      data = null;
    }

    if (res.ok) {
      if (currentUser) {
        currentUser.name = nickname;
        currentUser.discord = discordNickname;
        currentUser.boosterVerification = 'Pending';
      }
      localStorage.setItem(BOOSTER_APPLIED_KEY, 'true');

      const displayNameEl = document.getElementById('profile-display-name');
      if (displayNameEl) displayNameEl.textContent = nickname;
      const profileNameInput = document.getElementById('profile-name-input');
      if (profileNameInput) profileNameInput.value = nickname;

      updateBecomeBoosterButtonUI();
      updateUserAuthUI();
      closeBecomeBoosterModal();

      if (typeof notify !== 'undefined' && notify.show) {
        notify.show({
          title: 'Заявку бустера подано! ⚡',
          message: 'Профіль бустера створено та відправлено на перевірку адміністратору.',
          type: 'success',
          sound: 'success'
        });
      }
    } else {
      const topCode = data?.code || data?.Code;
      const errorsList = data?.errors || data?.Errors;
      const alreadyExists =
        topCode === 'booster.already-exists' ||
        (Array.isArray(errorsList) && errorsList.some((e) => (e?.code || e?.Code) === 'booster.already-exists'));

      if (alreadyExists) {
        localStorage.setItem(BOOSTER_APPLIED_KEY, 'true');
        updateBecomeBoosterButtonUI();
      }

      const errMsg =
        res.status === 401
          ? 'Сесія авторизації недійсна або завершена. Увійдіть повторно.'
          : extractApiErrorMessage(data, 'Не вдалося подати заявку бустера.');

      showAuthError(errorBox, errMsg);
      if (typeof notify !== 'undefined' && notify.show) {
        notify.show({ title: 'Помилка', message: errMsg, type: 'warning' });
      }
    }
  } catch (err) {
    console.error('Become booster error:', err);
    showAuthError(errorBox, 'Сервер недоступний або сталася помилка з’єднання');
  } finally {
    if (submitBtn) {
      submitBtn.disabled = false;
      submitBtn.textContent = originalText;
    }
  }
}

function closeUserProfileModal() {
  const modal = document.getElementById('user-profile-modal');
  if (modal) modal.classList.remove('open');
}

function selectPresetAvatar(url) {
  const avatarInput = document.getElementById('profile-avatar-input');
  if (avatarInput) avatarInput.value = url;
  updateProfileAvatarPreview(url);
}

function updateProfileAvatarPreview(url) {
  const avatarEl = document.getElementById('profile-display-avatar');
  if (avatarEl && url) {
    avatarEl.src = url;
  }
}

// ---------------- 1. COMMON ACCOUNT INFORMATION ----------------

async function submitUserProfileUpdate(event) {
  if (event) event.preventDefault();
  if (!currentUser) return;

  const name = document.getElementById('profile-name-input')?.value?.trim();
  const email = document.getElementById('profile-email-input')?.value?.trim();
  const avatar = document.getElementById('profile-avatar-input')?.value?.trim();
  const statusMessage = document.getElementById('profile-status-message-input')?.value?.trim();
  const password = document.getElementById('profile-password-input')?.value;
  const passwordConfirm = document.getElementById('profile-password-confirm')?.value;

  if (password && password !== passwordConfirm) {
    notify.show({ title: 'Помилка', message: 'Нові паролі не співпадають!', type: 'warning' });
    return;
  }

  const payload = {
    name,
    email,
    avatar,
    status: selectedProfileStatus,
    statusMessage
  };

  if (password) {
    payload.password = password;
  }

  const saveBtn = document.getElementById('profile-save-btn');
  if (saveBtn) {
    saveBtn.disabled = true;
    saveBtn.textContent = 'Збереження...';
  }

  try {
    const res = await fetch('/api/auth/profile', {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify(payload)
    });

    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      updateUserAuthUI();

      const nameEl = document.getElementById('profile-display-name');
      if (nameEl) nameEl.textContent = currentUser.name;
      const emailEl = document.getElementById('profile-display-email');
      if (emailEl) emailEl.textContent = `📧 ${currentUser.email}`;
      const avatarEl = document.getElementById('profile-display-avatar');
      if (avatarEl) avatarEl.src = currentUser.avatar || '';

      notify.show({
        title: 'Дані акаунту збережено! ✨',
        message: 'Базову інформацію успішно оновлено',
        type: 'success',
        sound: 'success'
      });
    } else {
      notify.show({
        title: 'Помилка оновлення',
        message: data.error || 'Не вдалося зберегти дані',
        type: 'warning'
      });
    }
  } catch (err) {
    console.error('Profile update error:', err);
    notify.show({ title: 'Помилка', message: 'Помилка з’єднання із сервером', type: 'warning' });
  } finally {
    if (saveBtn) {
      saveBtn.disabled = false;
      saveBtn.textContent = '💾 Зберегти базові дані';
    }
  }
}

// ---------------- 2. GAME INFORMATION (MY GAMES) ----------------

const GAME_LEVEL_PRESETS = {
  'Dota 2': [
    { label: '🛡️ Рекрут (Herald 1-5, 0 - 760 MMR)', value: 'Рекрут (Herald 100-750 MMR)' },
    { label: '🛡️ Вартовий (Guardian 1-5, 770 - 1530 MMR)', value: 'Вартовий (Guardian 1200 MMR)' },
    { label: '🛡️ Лицар (Crusader 1-5, 1540 - 2300 MMR)', value: 'Лицар (Crusader 1900 MMR)' },
    { label: '🛡️ Архонт (Archon 1-5, 2310 - 3070 MMR)', value: 'Архонт (Archon 2700 MMR)' },
    { label: '🛡️ Легенда (Legend 1-5, 3080 - 3840 MMR)', value: 'Легенда (Legend 3500 MMR)' },
    { label: '🛡️ Володар (Ancient 1-5, 3850 - 4610 MMR)', value: 'Володар (Ancient 4200 MMR)' },
    { label: '🛡️ Божество (Divine 1-5, 4620 - 5420 MMR)', value: 'Божество (Divine 5000 MMR)' },
    { label: '👑 Титан (Immortal / Топ MMR, 5600+ MMR)', value: 'Титан (Immortal 6500 MMR)' }
  ],
  'CS2': [
    { label: '⚡ Faceit Level 1-3 (500 - 950 ELO)', value: 'Faceit Level 3 (850 ELO)' },
    { label: '⚡ Faceit Level 4-6 (951 - 1500 ELO)', value: 'Faceit Level 5 (1250 ELO)' },
    { label: '⚡ Faceit Level 7-9 (1501 - 2000 ELO)', value: 'Faceit Level 8 (1750 ELO)' },
    { label: '⚡ Faceit Level 10 (2001 - 2999 ELO)', value: 'Faceit Level 10 (2400 ELO)' },
    { label: '👑 Faceit Level 10 Pro (3000+ ELO)', value: 'Faceit Level 10 (3100+ ELO)' },
    { label: '💣 Premier Rating (1,000 - 4,999 ELO)', value: 'Premier 4,500 ELO' },
    { label: '💣 Premier Rating (5,000 - 9,999 ELO)', value: 'Premier 8,200 ELO' },
    { label: '💣 Premier Rating (10,000 - 14,999 ELO)', value: 'Premier 12,500 ELO' },
    { label: '💣 Premier Rating (15,000 - 19,999 ELO)', value: 'Premier 17,800 ELO' },
    { label: '👑 Premier Rating (20,000+ ELO / Топ)', value: 'Premier 22,000+ ELO' }
  ],
  'Valorant': [
    { label: '🎯 Iron (Залізо I - III)', value: 'Iron 3 (75 RR)' },
    { label: '🎯 Bronze (Бронза I - III)', value: 'Bronze 2 (50 RR)' },
    { label: '🎯 Silver (Срібло I - III)', value: 'Silver 2 (60 RR)' },
    { label: '🎯 Gold (Золото I - III)', value: 'Gold 3 (80 RR)' },
    { label: '🎯 Platinum (Платина I - III)', value: 'Platinum 2 (50 RR)' },
    { label: '🎯 Diamond (Діамант I - III)', value: 'Diamond 3 (70 RR)' },
    { label: '🎯 Ascendant (Розквіт I - III)', value: 'Ascendant 2 (40 RR)' },
    { label: '🎯 Immortal (Безсмертний I - III)', value: 'Immortal 2 (150 RR)' },
    { label: '👑 Radiant (Радіант / Топ 500)', value: 'Radiant (450 RR)' }
  ],
  'Apex': [
    { label: '🔥 Rookie / Bronze', value: 'Bronze 2 (1200 RP)' },
    { label: '🔥 Silver / Gold', value: 'Gold 3 (4500 RP)' },
    { label: '🔥 Platinum', value: 'Platinum 2 (8200 RP)' },
    { label: '🔥 Diamond', value: 'Diamond 4 (11400 RP)' },
    { label: '👑 Master / Apex Predator', value: 'Master (15000+ RP)' }
  ],
  'League of Legends': [
    { label: '⚔️ Iron / Bronze', value: 'Bronze 1 (50 LP)' },
    { label: '⚔️ Silver / Gold', value: 'Gold 2 (60 LP)' },
    { label: '⚔️ Platinum / Emerald', value: 'Emerald 3 (45 LP)' },
    { label: '⚔️ Diamond', value: 'Diamond 2 (70 LP)' },
    { label: '👑 Master / Grandmaster / Challenger', value: 'Master (200 LP)' }
  ],
  'Fortnite': [
    { label: '🏹 Bronze / Silver', value: 'Silver III' },
    { label: '🏹 Gold / Platinum', value: 'Platinum II' },
    { label: '🏹 Diamond', value: 'Diamond III' },
    { label: '🏹 Elite / Champion', value: 'Champion (78%)' },
    { label: '👑 Unreal (Топ рейтинг)', value: 'Unreal (#1420)' }
  ],
  'Rocket League': [
    { label: '🏎️ Bronze / Silver', value: 'Silver III' },
    { label: '🏎️ Gold / Platinum', value: 'Platinum II' },
    { label: '🏎️ Diamond', value: 'Diamond III (Div 3)' },
    { label: '🏎️ Champion I - III', value: 'Champion II (Div 2)' },
    { label: '👑 Grand Champion / Supersonic Legend', value: 'Grand Champion I' }
  ],
  'Overwatch 2': [
    { label: '🔫 Bronze / Silver', value: 'Silver 2' },
    { label: '🔫 Gold / Platinum', value: 'Platinum 3' },
    { label: '🔫 Diamond', value: 'Diamond 1' },
    { label: '🔫 Master', value: 'Master 3' },
    { label: '👑 Grandmaster / Top 500', value: 'Grandmaster 1' }
  ],
  'World of Warcraft': [
    { label: '🐉 1-70 Level (Leveling)', value: 'Рівень 70 (Heroic)' },
    { label: '🐉 Mythic+ Score 1500-2500+', value: 'Mythic+ 2500 Score' },
    { label: '🐉 Arena 2v2/3v3 (1800-2400+ Rating)', value: 'Arena 2100 Rating' },
    { label: '👑 Gladiator / Mythic Raid Cleared', value: 'Gladiator (2400+)' }
  ],
  'PUBG': [
    { label: '📱 Bronze / Silver / Gold', value: 'Gold II' },
    { label: '📱 Platinum / Diamond', value: 'Diamond I' },
    { label: '👑 Master / Grandmaster', value: 'Master (3800 pts)' }
  ],
  'Brawl Stars': [
    { label: '⭐ 0 - 10,000 Трофеїв', value: '7,500 Трофеїв' },
    { label: '⭐ 10,000 - 30,000 Трофеїв', value: '22,000 Трофеїв' },
    { label: '⭐ 30,000+ Трофеїв / Master Rank', value: '38,000 Трофеїв (Master)' }
  ]
};

const GAME_ROLE_PRESETS = {
  'Dota 2': ['Будь-яка позиція (Any)', 'Позиція 1 • Carry', 'Позиція 2 • Mid', 'Позиція 3 • Offlane', 'Позиція 4 • Soft Support', 'Позиція 5 • Hard Support'],
  'CS2': ['Універсал (All-Rounder)', 'Снайпер (AWP Main)', 'Рифлер / Ентрі (Rifler / Entry)', 'Капітан / Координатор (IGL)', 'Люркер / Опора (Lurker / Anchor)'],
  'Valorant': ['Будь-який агент (Flex)', 'Дуелянт (Duelist: Jett, Reyna...)', 'Ініціатор (Initiator: Sova, Fade...)', 'Спеціаліст (Controller: Omen, Viper...)', 'Вартовий (Sentinel: Killjoy, Cypher...)'],
  'League of Legends': ['Будь-яка лінія (Fill)', 'Top Lane', 'Jungle', 'Mid Lane', 'Bot (ADC)', 'Support'],
  'Apex': ['Універсал (Flex)', 'Fragger / Assault', 'Recon / Scout', 'Support / Anchor'],
  'Overwatch 2': ['Всі ролі (Flex)', 'Танк (Tank)', 'Шкода (DPS)', 'Підтримка (Support)'],
  'World of Warcraft': ['DPS (Ближній / Дальній бій)', 'Tank', 'Healer (Цілитель)'],
  'default': ['Універсал (Any / Flex)', 'Атака / DPS', 'Захист / Саппорт', 'Капітан / Лідер']
};

function populateGamePresets(gameName, currentRankVal = '', currentRoleVal = '') {
  const presetSelect = document.getElementById('add-game-rank-preset');
  const roleSelect = document.getElementById('add-game-role-select');
  const presetRow = document.getElementById('add-game-preset-row');

  // 1. Populate Ranks
  if (presetSelect) {
    const list = GAME_LEVEL_PRESETS[gameName] || [
      { label: '⭐ Початківець (Рівень 1-20)', value: 'Рівень 1-20' },
      { label: '⭐ Середній рівень (Рівень 21-50)', value: 'Рівень 35' },
      { label: '⭐ Досвідчений (Рівень 51-80)', value: 'Рівень 65' },
      { label: '👑 Професіонал / Максимальний рівень (80+)', value: 'Рівень 80+' }
    ];

    presetSelect.innerHTML = list.map(item => `
      <option value="${item.value}">${item.label}</option>
    `).join('') + `<option value="custom">✏️ Власний рівень (вказати вручну)...</option>`;

    if (currentRankVal) {
      const match = list.find(it => it.value === currentRankVal);
      if (match) {
        presetSelect.value = currentRankVal;
      } else {
        presetSelect.value = 'custom';
      }
    } else {
      presetSelect.selectedIndex = 0;
    }
  }

  // 2. Populate Roles
  if (roleSelect) {
    const roles = GAME_ROLE_PRESETS[gameName] || GAME_ROLE_PRESETS['default'];
    roleSelect.innerHTML = roles.map(r => `
      <option value="${r}">${r}</option>
    `).join('');

    if (currentRoleVal) {
      roleSelect.value = currentRoleVal;
    }
  }
}

function handleRankPresetChange(val) {
  const mmrInput = document.getElementById('add-game-mmr-input');
  if (!mmrInput) return;
  if (val && val !== 'custom') {
    mmrInput.value = val;
  }
}

function renderUserGamesList() {
  const container = document.getElementById('profile-my-games-list');
  if (!container) return;

  const games = (currentUser && Array.isArray(currentUser.games)) ? currentUser.games : [];
  if (games.length === 0) {
    container.innerHTML = `
      <div class="text-xs text-muted p-3 text-center border rounded" style="border-color: rgba(255,255,255,0.08) !important;">
        🎮 Ігор поки не додано. Натисніть <strong>[+ Add Game]</strong>, щоб обрати гру та вказати ваш рівень!
      </div>
    `;
    return;
  }

  container.innerHTML = games.map(g => {
    const gameTitle = g.game || 'Game';
    const levelDisplay = g.level || g.rank || g.mmr || '100';
    const roleBadge = g.role && !g.role.includes('Any') && !g.role.includes('Будь-яка')
      ? `<span class="badge badge-outline-cyan text-xs" style="font-size: 0.72rem; padding: 2px 7px; border: 1px solid rgba(0,240,255,0.4); border-radius: 4px; color: #00f0ff;">${g.role}</span>`
      : '';
    const isValorant = (gameTitle || '').toLowerCase() === 'valorant';
    let steamBadge = '';
    if (g.steamUrl) {
      if (isValorant) {
        const riotHref = g.steamUrl.startsWith('http')
          ? g.steamUrl
          : (g.steamUrl.includes('#')
            ? `https://tracker.gg/valorant/profile/riot/${encodeURIComponent(g.steamUrl)}/overview`
            : `javascript:void(0)`);
        steamBadge = `
          <a href="${riotHref}" target="_blank" rel="noopener noreferrer" class="badge" style="display:inline-flex; align-items:center; gap:5px; text-decoration:none; padding: 3px 8px; border: 1px solid rgba(255, 70, 85, 0.5); background: rgba(255, 70, 85, 0.12); color: #ff4655; border-radius: 4px; font-size: 0.75rem; font-weight: 600;" title="Riot ID / Профіль Valorant" onclick="event.stopPropagation();">
            <span>🎯 Riot ID: ${escapeSearchHtml(g.steamUrl)} ↗</span>
          </a>
        `;
      } else {
        const steamHref = g.steamUrl.startsWith('http') ? g.steamUrl : `https://${g.steamUrl}`;
        steamBadge = `
          <a href="${steamHref}" target="_blank" rel="noopener noreferrer" class="badge" style="display:inline-flex; align-items:center; gap:5px; text-decoration:none; padding: 3px 8px; border: 1px solid rgba(0, 240, 255, 0.45); background: rgba(0, 240, 255, 0.1); color: #00f0ff; border-radius: 4px; font-size: 0.75rem; font-weight: 600;" title="Відкрити Steam профіль" onclick="event.stopPropagation();">
            <svg width="13" height="13" viewBox="0 0 24 24" fill="currentColor" style="flex-shrink:0;"><path d="M12 2C6.48 2 2 6.48 2 12c0 4.42 2.87 8.17 6.84 9.5l2.77-3.96a3.5 3.5 0 0 1-.22-.38l-3.33 1.37a.64.64 0 0 1-.61-.08.64.64 0 0 1-.23-.58l.78-4.67a3.5 3.5 0 0 1 1.76-2.58l2.46-4.92a.64.64 0 0 1 .57-.35c.24 0 .47.14.58.35l2.45 4.92a3.5 3.5 0 0 1 1.77 2.58l.78 4.67a.64.64 0 0 1-.23.58.64.64 0 0 1-.61.08l-3.33-1.37c-.07.13-.15.26-.22.38l2.77 3.96C19.13 20.17 22 16.42 22 12c0-5.52-4.48-10-10-10z"/></svg>
            <span>Steam профіль ↗</span>
          </a>
        `;
      }
    }

    return `
      <div class="my-game-card">
        <div class="my-game-info">
          <div class="my-game-title d-flex align-items-center flex-wrap gap-2">
            <span style="font-size: 1.25rem;">${getGameIcon(gameTitle, g.id)}</span>
            <span class="fw-bold text-white">${gameTitle}</span>
            ${roleBadge}
            ${steamBadge}
          </div>
          <div class="my-game-mmr d-flex align-items-center flex-wrap gap-2 mt-1">
            <span class="text-xs text-muted">⭐ Ваш точний рівень, ранг або MMR:</span>
            <span class="badge badge-info" style="font-size: 0.82rem; font-weight: 700; background: rgba(0, 240, 255, 0.12); border: 1px solid rgba(0, 240, 255, 0.45); color: #00f0ff;">
              ${levelDisplay}
            </span>
          </div>
        </div>
        <div class="my-game-actions">
          <button type="button" class="btn-game-edit" onclick="openAddGameModal('${g.id}')">✏️ Edit</button>
          <button type="button" class="btn-game-remove" onclick="removeUserGame('${g.id}')">🗑️ Remove</button>
        </div>
      </div>
    `;
  }).join('');
}

function updateGameLinkInputUI(gameTitle) {
  const label = document.getElementById('add-game-link-label');
  const input = document.getElementById('add-game-steam-input');
  const help = document.getElementById('add-game-link-help');
  if (!label || !input) return;

  const isValorant = (gameTitle || '').toLowerCase() === 'valorant';
  if (isValorant) {
    label.innerHTML = '🎯 Riot ID / Профіль Riot (Valorant):';
    input.placeholder = 'напр: Nickname#EUW або посилання на tracker.gg';
    if (help) help.textContent = 'Вкажіть ваш Riot ID (Нікнейм#ТЕГ) або посилання на відкритий профіль Riot / Valorant Tracker.';
  } else {
    label.innerHTML = '🔗 Посилання на Steam (Steam профіль для гри):';
    input.placeholder = 'https://steamcommunity.com/id/your_profile';
    if (help) help.textContent = 'Вкажіть посилання на відкритий профіль Steam для перевірки рангу, годин та відсутності VAC-банів.';
  }
}

function openAddGameModal(editId = null) {
  const modal = document.getElementById('add-game-modal');
  const title = document.getElementById('add-game-modal-title');
  const idInput = document.getElementById('add-game-edit-id');
  const select = document.getElementById('add-game-select');
  const customRow = document.getElementById('add-game-custom-row');
  const customInput = document.getElementById('add-game-custom-input');
  const mmrInput = document.getElementById('add-game-mmr-input');
  const steamInput = document.getElementById('add-game-steam-input');

  if (!modal) return;

  if (editId) {
    const existing = (currentUser.games || []).find(g => g.id === editId);
    if (existing) {
      if (title) title.textContent = '✏️ Редагувати рівень гри (Edit Game Level)';
      if (idInput) idInput.value = editId;

      const knownOptions = ['CS2', 'Dota 2', 'Valorant'];
      const matchedGame = knownOptions.find(opt => opt.toLowerCase() === (existing.game || '').toLowerCase()) || (knownOptions.includes(existing.game) ? existing.game : 'CS2');

      if (select) select.value = matchedGame;
      if (customRow) customRow.style.display = 'none';
      if (customInput) customInput.value = '';
      populateGamePresets(matchedGame, existing.rank || existing.level || existing.mmr, existing.role);
      updateGameLinkInputUI(matchedGame);

      if (mmrInput) mmrInput.value = existing.level || existing.rank || existing.mmr || '100';
      if (steamInput) steamInput.value = existing.steamUrl || existing.steam || '';
    }
  } else {
    if (title) title.textContent = '🎮 Додати гру та рівень (+ Add Game Level)';
    if (idInput) idInput.value = '';
    if (select) select.value = 'CS2';
    if (customRow) customRow.style.display = 'none';
    if (customInput) customInput.value = '';
    populateGamePresets('CS2');
    updateGameLinkInputUI('CS2');
    const firstVal = GAME_LEVEL_PRESETS['CS2'] ? GAME_LEVEL_PRESETS['CS2'][0]?.value : 'Faceit 1-3 (Level 1-3)';
    if (mmrInput) mmrInput.value = firstVal;
    if (steamInput) {
      steamInput.value = (currentUser && currentUser.steamId && currentUser.steamId.startsWith('http')) ? currentUser.steamId : '';
    }
  }

  modal.classList.add('open');
}

function closeAddGameModal() {
  const modal = document.getElementById('add-game-modal');
  if (modal) modal.classList.remove('open');
}

function handleGameSelectChange(val) {
  const customRow = document.getElementById('add-game-custom-row');
  if (customRow) {
    customRow.style.display = val === 'custom' ? 'block' : 'none';
  }

  populateGamePresets(val);

  const presetSelect = document.getElementById('add-game-rank-preset');
  const mmrInput = document.getElementById('add-game-mmr-input');
  if (presetSelect && mmrInput && presetSelect.value && presetSelect.value !== 'custom') {
    mmrInput.value = presetSelect.value;
  }

  updateGameLinkInputUI(val);

  const steamInput = document.getElementById('add-game-steam-input');
  if (steamInput) {
    if (val === 'Valorant' && steamInput.value.includes('steamcommunity.com')) {
      steamInput.value = '';
    } else if (val !== 'Valorant' && !steamInput.value && currentUser && currentUser.steamId && currentUser.steamId.startsWith('http')) {
      steamInput.value = currentUser.steamId;
    }
  }
}

async function handleSaveGameSubmit(event) {
  if (event) event.preventDefault();
  if (!currentUser) return;

  const editId = document.getElementById('add-game-edit-id')?.value;
  const selectVal = document.getElementById('add-game-select')?.value;
  const customVal = document.getElementById('add-game-custom-input')?.value?.trim();
  const rankPreset = document.getElementById('add-game-rank-preset')?.value || '';
  const mmrVal = document.getElementById('add-game-mmr-input')?.value?.trim() || '100';
  const roleVal = document.getElementById('add-game-role-select')?.value || '';
  const steamUrlVal = document.getElementById('add-game-steam-input')?.value?.trim() || '';

  const gameTitle = selectVal === 'custom' ? (customVal || 'Game') : selectVal;

  let updatedGames = Array.isArray(currentUser.games) ? [...currentUser.games] : [];

  const gameObj = {
    id: editId || ('gm_' + Date.now()),
    game: gameTitle,
    rank: rankPreset !== 'custom' ? rankPreset : mmrVal,
    level: mmrVal,
    mmr: mmrVal,
    role: roleVal,
    steamUrl: steamUrlVal
  };

  if (editId) {
    const idx = updatedGames.findIndex(g => g.id === editId);
    if (idx !== -1) {
      updatedGames[idx] = gameObj;
    }
  } else {
    updatedGames.push(gameObj);
  }

  try {
    const res = await fetch('/api/auth/profile', {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ games: updatedGames })
    });

    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      renderUserGamesList();
      closeAddGameModal();
      notify.show({
        title: editId ? 'Рівень гри оновлено!' : 'Гру та рівень додано! 🎮',
        message: `${gameTitle} — Рівень: ${mmrVal}`,
        type: 'success',
        sound: 'success'
      });
    } else {
      notify.show({ title: 'Помилка', message: data.error || 'Не вдалося зберегти гру', type: 'warning' });
    }
  } catch (err) {
    console.error('Save game error:', err);
  }
}

async function removeUserGame(gameId) {
  if (!currentUser) return;
  const existing = (currentUser.games || []).find(g => g.id === gameId);
  const gameName = existing ? existing.game : 'Гру';

  const updatedGames = (currentUser.games || []).filter(g => g.id !== gameId);

  try {
    const res = await fetch('/api/auth/profile', {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ games: updatedGames })
    });

    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      renderUserGamesList();
      notify.show({
        title: 'Гру видалено',
        message: `${gameName} видалено зі списку My Games`,
        type: 'info'
      });
    }
  } catch (err) {
    console.error('Remove game error:', err);
  }
}

// ---------------- 3. BOOSTER INFO & VERIFICATION HANDLERS ----------------

function renderBoosterVerificationUI() {
  const badge = document.getElementById('booster-verification-status-badge');
  const hint = document.getElementById('booster-verification-hint');
  const verifyBtn = document.getElementById('btn-send-admin-verification');
  if (!badge || !currentUser) return;

  const status = currentUser.boosterVerification || 'None';
  badge.textContent = status;
  badge.className = `verification-status-pill pill-${status.toLowerCase()}`;

  if (status === 'Pending') {
    if (hint) hint.innerHTML = '⏳ <strong>Verification status: Pending</strong>. Профіль відправлено на перевірку адміністратора. До підтвердження доступ до виконання замовлень обмежено.';
    if (verifyBtn) {
      verifyBtn.disabled = true;
      verifyBtn.textContent = '⏳ На розгляді у Admin';
    }
  } else if (status === 'Verified') {
    if (hint) hint.innerHTML = '✅ <strong>Verification status: Verified</strong>. Вітаємо! Ваш акаунт верифіковано. Ви маєте повний доступ до взяття буст замовлень.';
    if (verifyBtn) {
      verifyBtn.disabled = true;
      verifyBtn.textContent = '✅ Верифіковано';
    }
  } else if (status === 'Rejected') {
    if (hint) hint.innerHTML = '❌ <strong>Verification status: Rejected</strong>. Вашу заявку відхилено адміністратором. Будь ласка, перевірте Steam ID та Discord і надішліть повторно.';
    if (verifyBtn) {
      verifyBtn.disabled = false;
      verifyBtn.textContent = '🔄 Надіслати повторно на перевірку';
    }
  } else {
    // None
    if (hint) hint.innerHTML = 'Вкажіть Steam ID та Discord nickname, після чого надішліть профіль на перевірку Admin.';
    if (verifyBtn) {
      verifyBtn.disabled = false;
      verifyBtn.textContent = '📤 Відправити профіль на перевірку Admin';
    }
  }
}

async function handleBoosterInfoSave(event) {
  if (event) event.preventDefault();
  if (!currentUser) return;

  const steamId = document.getElementById('profile-booster-steamid')?.value?.trim();
  const discord = document.getElementById('profile-booster-discord')?.value?.trim();

  try {
    const res = await fetch('/api/auth/profile', {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ steamId, discord })
    });

    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      notify.show({
        title: 'Збережено! ⚡',
        message: 'Steam ID та Discord nickname успішно збережено',
        type: 'success',
        sound: 'success'
      });
    } else {
      notify.show({ title: 'Помилка', message: data.error || 'Не вдалося зберегти дані', type: 'warning' });
    }
  } catch (err) {
    console.error('Save booster info error:', err);
  }
}

async function submitBoosterVerification() {
  if (!currentUser) return;

  const steamId = document.getElementById('profile-booster-steamid')?.value?.trim();
  const discord = document.getElementById('profile-booster-discord')?.value?.trim();

  if (!steamId && !discord) {
    notify.show({
      title: 'Вкажіть дані',
      message: 'Для верифікації вкажіть ваш Steam ID або Discord nickname',
      type: 'warning'
    });
    return;
  }

  const btn = document.getElementById('btn-send-admin-verification');
  if (btn) {
    btn.disabled = true;
    btn.textContent = 'Відправка...';
  }

  try {
    const res = await fetch('/api/auth/booster-verification', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ steamId, discord })
    });

    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      renderBoosterVerificationUI();
      updateUserAuthUI();
      notify.show({
        title: 'Заявку надіслано! ⏳',
        message: 'Verification status: Pending. Адміністратор перевірить ваші дані.',
        type: 'info',
        sound: 'success'
      });
    } else {
      notify.show({ title: 'Помилка', message: data.error || 'Не вдалося відправити профіль', type: 'warning' });
      if (btn) btn.disabled = false;
    }
  } catch (err) {
    console.error('Verification submit error:', err);
    if (btn) btn.disabled = false;
  }
}

// ---------------- GLOBAL MODAL HELPERS ----------------

function closeAllModals() {
  document.querySelectorAll('.modal, .drawer, .overlay').forEach(el => {
    el.classList.remove('open');
  });
}

function setupGlobalModalListeners() {
  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeAllModals();
  });
}

function scrollToSection(id) {
  const el = document.getElementById(id);
  if (el) el.scrollIntoView({ behavior: 'smooth' });
}

// ---------------- ALL USERS DIRECTORY ----------------

let directoryUsersList = [];
let currentDirectoryFilter = 'all';
let currentDirectorySearch = '';

async function openAllUsersModal(filterRole = 'all') {
  currentDirectoryFilter = filterRole;
  currentDirectorySearch = '';
  const searchInput = document.getElementById('all-users-search');
  if (searchInput) searchInput.value = '';

  const modal = document.getElementById('all-users-modal');
  if (!modal) return;

  // Update tabs
  document.querySelectorAll('.all-users-tab').forEach(btn => {
    btn.classList.toggle('active', btn.getAttribute('data-filter') === currentDirectoryFilter);
  });

  modal.classList.add('open');

  try {
    const res = await fetch('/api/auth/all-profiles');
    const data = await res.json();
    directoryUsersList = data.users || [];
    renderAllUsersGrid();
  } catch (err) {
    console.error('Failed to load all user profiles:', err);
    notify.show({ title: 'Помилка', message: 'Не вдалося завантажити профілі користувачів', type: 'warning' });
  }
}

function closeAllUsersModal() {
  const modal = document.getElementById('all-users-modal');
  if (modal) modal.classList.remove('open');
}

function filterAllUsers(role) {
  currentDirectoryFilter = role;
  document.querySelectorAll('.all-users-tab').forEach(btn => {
    btn.classList.toggle('active', btn.getAttribute('data-filter') === role);
  });
  renderAllUsersGrid();
}

function handleAllUsersSearch(query) {
  currentDirectorySearch = (query || '').toLowerCase().trim();
  renderAllUsersGrid();
}

function renderAllUsersGrid() {
  const grid = document.getElementById('all-users-grid');
  if (!grid) return;

  let filtered = directoryUsersList;

  if (currentDirectoryFilter !== 'all') {
    filtered = filtered.filter(u => u.role === currentDirectoryFilter);
  }

  if (currentDirectorySearch) {
    filtered = filtered.filter(u => {
      const name = (u.name || '').toLowerCase();
      const email = (u.email || '').toLowerCase();
      const discord = (u.discord || '').toLowerCase();
      const rank = (u.rankTitle || '').toLowerCase();
      return name.includes(currentDirectorySearch) ||
             email.includes(currentDirectorySearch) ||
             discord.includes(currentDirectorySearch) ||
             rank.includes(currentDirectorySearch);
    });
  }

  if (filtered.length === 0) {
    grid.innerHTML = `
      <div style="grid-column: 1 / -1; text-align: center; padding: 40px 20px; color: var(--text-muted);">
        <div style="font-size: 2.5rem; margin-bottom: 12px;">🔍</div>
        <div style="font-size: 1.1rem; font-weight: 600; color: var(--text-main); margin-bottom: 4px;">Користувачів не знайдено</div>
        <div class="text-xs">Спробуйте змінити фільтр або пошуковий запит</div>
      </div>
    `;
    return;
  }

  grid.innerHTML = filtered.map(user => {
    const isMe = currentUser && currentUser.id === user.id;
    const roleInfo = getRoleDisplay(user.role);
    const joined = user.createdAt ? new Date(user.createdAt).toLocaleDateString('uk-UA', { month: 'short', year: 'numeric' }) : '2026';

    let roleStatsHtml = '';
    if (user.role === 'booster') {
      const gamesHtml = Array.isArray(user.games) && user.games.length > 0
        ? `<div class="user-game-tags">${user.games.map(g => `<span class="user-game-tag">${g}</span>`).join('')}</div>`
        : '';

      roleStatsHtml = `
        <div class="user-directory-stats">
          <div>
            <div class="user-dir-stat-label">Виконано</div>
            <div class="user-dir-stat-val text-success">${user.completedOrders || 0}</div>
          </div>
          <div>
            <div class="user-dir-stat-label">Рейтинг</div>
            <div class="user-dir-stat-val text-gold">⭐ ${user.rating || 5.0}</div>
          </div>
        </div>
        ${user.rankTitle ? `<div class="text-xs text-cyan" style="font-weight: 600; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;" title="${user.rankTitle}">🏆 ${user.rankTitle}</div>` : ''}
        ${gamesHtml}
      `;
    } else if (user.role === 'admin') {
      roleStatsHtml = `
        <div class="user-directory-stats">
          <div>
            <div class="user-dir-stat-label">Статус</div>
            <div class="user-dir-stat-val text-danger">🛡️ Staff / Admin</div>
          </div>
          <div>
            <div class="user-dir-stat-label">Платформа</div>
            <div class="user-dir-stat-val text-cyan">CyberBoost</div>
          </div>
        </div>
        <div class="text-xs text-muted">⚡ Повний доступ до управління системою та гарантій безпеки</div>
      `;
    } else {
      // Client
      const clientGamesHtml = Array.isArray(user.games) && user.games.length > 0
        ? `<div class="user-game-tags">${user.games.map(g => {
            const name = typeof g === 'object' ? g.game : g;
            const lvl = typeof g === 'object' ? (g.level || g.rank || g.mmr || '') : '';
            const isVal = typeof g === 'object' && (g.game || '').toLowerCase() === 'valorant';
            const st = typeof g === 'object' && g.steamUrl ? (isVal ? ' 🎯 Riot ID' : ' 🔗 Steam') : '';
            return `<span class="user-game-tag">🎮 ${name}${lvl ? ' (' + lvl + ')' : ''}${st}</span>`;
          }).join('')}</div>`
        : '<div class="text-xs text-muted">Ігри клієнта: Dota 2, CS2</div>';

      const statusClass = user.status === 'in_boost' ? 'text-info' : (user.status === 'searching' ? 'text-warning' : 'text-success');
      const statusText = user.status === 'in_boost' ? '⚡ На бусті' : (user.status === 'searching' ? '🔍 Шукає бустера' : '🟢 В мережі');

      roleStatsHtml = `
        <div class="user-directory-stats">
          <div>
            <div class="user-dir-stat-label">Роль</div>
            <div class="user-dir-stat-val text-cyan">👤 Клієнт</div>
          </div>
          <div>
            <div class="user-dir-stat-label">Статус</div>
            <div class="user-dir-stat-val ${statusClass}">${statusText}</div>
          </div>
        </div>
        ${user.statusMessage ? `<div class="text-xs text-dim mb-1" style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">💬 "${user.statusMessage}"</div>` : ''}
        <div class="text-xs text-muted mb-1">🎮 Мої ігри та MMR:</div>
        ${clientGamesHtml}
      `;
    }

    const actionBtn = isMe
      ? `<button class="btn btn-primary btn-sm w-100" onclick="closeAllUsersModal(); openUserProfileModal();">✏️ Мій профіль (Редагувати)</button>`
      : `<button class="btn btn-outline-cyan btn-sm w-100" onclick="viewPublicUserProfile('${user.id}')">👁️ Переглянути профіль</button>`;

    return `
      <div class="user-directory-card ${isMe ? 'current-user-card' : ''}">
        <div class="user-directory-header">
          <img src="${user.avatar || 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=120'}" class="user-directory-avatar role-${user.role}" />
          <div class="user-directory-info">
            <div class="user-directory-name">
              ${user.name}
              ${isMe ? '<span class="badge badge-info text-xs" style="font-size: 0.6rem; padding: 2px 6px;">ВИ</span>' : ''}
            </div>
            <span class="user-directory-role role-${user.role}">${roleInfo.full}</span>
            <div class="text-xs text-muted mt-1">🗓️ В системі з ${joined}</div>
          </div>
        </div>

        ${roleStatsHtml}

        <div class="mt-auto pt-2">
          ${actionBtn}
        </div>
      </div>
    `;
  }).join('');
}

// ---------------- PUBLIC PROFILE VIEWER MODAL ----------------

async function viewPublicUserProfile(userId) {
  if (currentUser && currentUser.id === userId) {
    closeAllUsersModal();
    openUserProfileModal();
    return;
  }

  let user = directoryUsersList.find(u => u.id === userId);
  if (!user) {
    try {
      const res = await fetch(`/api/auth/profile/${userId}`);
      const data = await res.json();
      user = data.user;
    } catch (e) {
      console.error(e);
    }
  }

  if (!user) {
    notify.show({ title: 'Помилка', message: 'Користувача не знайдено', type: 'warning' });
    return;
  }

  const modal = document.getElementById('public-user-modal');
  const body = document.getElementById('public-user-modal-body');
  const title = document.getElementById('public-user-modal-title');
  if (!modal || !body) return;

  const roleInfo = getRoleDisplay(user.role);
  const joinedDate = user.createdAt ? new Date(user.createdAt).toLocaleDateString('uk-UA', { year: 'numeric', month: 'long', day: 'numeric' }) : 'Нещодавно';

  if (title) title.textContent = `Профіль: ${user.name}`;

  let extraSections = '';
  if (user.role === 'booster') {
    const gamesBadges = Array.isArray(user.games)
      ? user.games.map(g => `<span class="badge badge-primary">${g.toUpperCase()}</span>`).join(' ')
      : '';

    extraSections = `
      <div class="cyber-box p-3 mb-3">
        <h5 class="text-cyan mb-2">🎮 Ігрове резюме бустера</h5>
        <div class="mb-2"><strong>Звання / Ранг:</strong> <span class="text-gold">${user.rankTitle || 'Верифікований бустер'}</span></div>
        <div class="mb-2"><strong>Спеціалізація в іграх:</strong> ${gamesBadges || '<span class="text-muted">CS2, Valorant, Dota 2</span>'}</div>
        <div class="row-2-col">
          <div class="profile-stat-box">
            <div class="stat-box-val text-success">${user.completedOrders || 0}</div>
            <div class="stat-box-lbl">Виконано замовлень</div>
          </div>
          <div class="profile-stat-box">
            <div class="stat-box-val text-warning">⭐ ${user.rating || 5.0}</div>
            <div class="stat-box-lbl">Середня оцінка</div>
          </div>
        </div>
      </div>
    `;
  } else if (user.role === 'admin') {
    extraSections = `
      <div class="cyber-box p-3 mb-3">
        <h5 class="text-danger mb-2">🛡️ CyberBoost Staff</h5>
        <div class="text-xs text-muted mb-2">Офіційний представник адміністрації та арбітражу платформи CyberBoost.</div>
        <div class="badge badge-danger">Офіційно верифікований</div>
      </div>
    `;
  } else {
    // Client
    const clientGamesList = Array.isArray(user.games) && user.games.length > 0
      ? user.games.map(g => {
          const gameTitle = typeof g === 'object' ? g.game : g;
          const levelVal = typeof g === 'object' ? (g.level || g.rank || g.mmr || '100') : '100';
          const isVal = typeof g === 'object' && (g.game || '').toLowerCase() === 'valorant';
          let steamLink = '';
          if (typeof g === 'object' && g.steamUrl) {
            if (isVal) {
              const rUrl = g.steamUrl.startsWith('http') ? g.steamUrl : (g.steamUrl.includes('#') ? `https://tracker.gg/valorant/profile/riot/${encodeURIComponent(g.steamUrl)}/overview` : 'javascript:void(0)');
              steamLink = `<a href="${rUrl}" target="_blank" rel="noopener noreferrer" class="badge" style="border:1px solid rgba(255,70,85,0.45); color:#ff4655; background:rgba(255,70,85,0.12); text-decoration:none; padding:2px 7px; margin-left:6px; font-size:0.75rem;">🎯 Riot ID ↗</a>`;
            } else {
              const sUrl = g.steamUrl.startsWith('http') ? g.steamUrl : `https://${g.steamUrl}`;
              steamLink = `<a href="${sUrl}" target="_blank" rel="noopener noreferrer" class="badge" style="border:1px solid rgba(0,240,255,0.4); color:#00f0ff; text-decoration:none; padding:2px 7px; margin-left:6px; font-size:0.75rem;">🔗 Steam профіль ↗</a>`;
            }
          }
          return `
            <div class="p-2 cyber-box d-flex justify-content-between align-items-center mb-1">
              <span class="d-flex align-items-center gap-1">🎮 <strong>${gameTitle}</strong> ${steamLink}</span>
              <span class="badge badge-info" style="color:#00f0ff; background:rgba(0,240,255,0.12); border:1px solid rgba(0,240,255,0.4);">⭐ ${levelVal}</span>
            </div>
          `;
        }).join('')
      : '<div class="text-xs text-muted">Ігри ще не додані в профіль</div>';

    extraSections = `
      <div class="cyber-box p-3 mb-3">
        <h5 class="text-cyan mb-2">👤 Інформація клієнта</h5>
        <div class="text-xs text-muted mb-2">Замовник послуг бусту платформи CyberBoost.</div>
        <div class="row-2-col mb-3">
          <div class="profile-stat-box">
            <div class="stat-box-val text-cyan">VIP</div>
            <div class="stat-box-lbl">Рівень акаунту</div>
          </div>
          <div class="profile-stat-box">
            <div class="stat-box-val text-success">Захищено</div>
            <div class="stat-box-lbl">Гарантія безпеки</div>
          </div>
        </div>
        <h6 class="text-cyan mb-2">🎮 Ігри клієнта (My Games & MMR):</h6>
        ${clientGamesList}
      </div>
    `;
  }

  body.innerHTML = `
    <div class="public-profile-hero mb-4">
      <img src="${user.avatar || 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=150'}" class="public-profile-avatar" />
      <div>
        <h3 style="margin: 0 0 4px 0;">${user.name}</h3>
        <span class="logged-role-badge ${roleInfo.class}">${roleInfo.full}</span>
        <div class="text-xs text-muted mt-2">🗓️ Зареєстрований: ${joinedDate}</div>
      </div>
    </div>

    ${extraSections}

    <div class="cyber-box p-3 mb-4">
      <h5 class="mb-2">📞 Зв'язок з користувачем</h5>
      <div class="text-xs mb-1"><strong>Email:</strong> ${user.email}</div>
      ${user.discord ? `<div class="text-xs mb-1"><strong>Discord:</strong> <span class="text-cyan">${user.discord}</span></div>` : ''}
      ${user.telegram ? `<div class="text-xs mb-1"><strong>Telegram:</strong> <span class="text-cyan">${user.telegram}</span></div>` : ''}
      ${!user.discord && !user.telegram ? `<div class="text-xs text-muted">Контакти приховані користувачем</div>` : ''}
    </div>

    <div class="d-flex gap-2">
      <button class="btn btn-outline w-100" onclick="closePublicUserModal()">Закрити</button>
      ${user.role === 'booster' ? `<button class="btn btn-primary w-100" onclick="closePublicUserModal(); closeAllUsersModal(); openOrderTrackerModal();">📦 Замовити буст</button>` : ''}
    </div>
  `;

  modal.classList.add('open');
}

function closePublicUserModal() {
  const modal = document.getElementById('public-user-modal');
  if (modal) modal.classList.remove('open');
}

/* ---------------- HERO & GAMES DROPDOWN HANDLERS (Images 1 & 2) ---------------- */

// 1. Toggle "Всі ігри" Dropdown
function toggleAllGamesDropdown(event) {
  if (event) event.stopPropagation();
  const menu = document.getElementById('all-games-dropdown-menu');
  const btn = document.getElementById('btn-all-games-toggle');
  if (!menu) return;

  const isOpen = menu.classList.contains('show');
  if (isOpen) {
    menu.classList.remove('show');
    if (btn) btn.classList.remove('active');
  } else {
    menu.classList.add('show');
    if (btn) btn.classList.add('active');
    const searchInput = document.getElementById('games-dropdown-search');
    if (searchInput) {
      setTimeout(() => searchInput.focus(), 60);
    }
  }
}

// Global click outside to close dropdown
document.addEventListener('click', (e) => {
  const wrap = document.getElementById('games-dropdown-wrap');
  const menu = document.getElementById('all-games-dropdown-menu');
  const btn = document.getElementById('btn-all-games-toggle');
  if (wrap && menu && !wrap.contains(e.target)) {
    menu.classList.remove('show');
    if (btn) btn.classList.remove('active');
  }
});

// 2. Filter games inside the dropdown
function filterGamesDropdownList(query) {
  const q = (query || '').toLowerCase().trim();
  const items = document.querySelectorAll('#games-dropdown-list .game-drop-item');
  items.forEach(item => {
    const text = item.innerText.toLowerCase();
    if (!q || text.includes(q)) {
      item.style.display = 'flex';
    } else {
      item.style.display = 'none';
    }
  });
}

// ---------------- HERO SEARCH WITH RICH GAME DESCRIPTIONS & SERVICES ----------------

const HERO_SEARCH_GAMES = [
  {
    id: 'dota2',
    name: 'Dota 2',
    iconBg: '#a82c20',
    iconSymbol: '🛡️',
    calcKey: 'dota2',
    services: [
      { label: 'Буст MMR в Dota 2', type: 'calc', target: 'dota2' },
      { label: 'Буст Калибровки в Dota 2', type: 'calc', target: 'dota2' },
      { label: 'Отыгрыш Низкого приоритета в Dota 2', type: 'calc', target: 'dota2' },
      { label: 'Буст Порядочности в Dota 2', type: 'calc', target: 'dota2' },
      { label: 'Тренировки в Dota 2', type: 'calc', target: 'dota2' },
      { label: 'Фарм жетонів рольового пошуку Dota 2', type: 'calc', target: 'dota2' }
    ]
  },
  {
    id: 'cs2_faceit',
    name: 'Counter-Strike 2',
    iconBg: '#d97706',
    iconSymbol: '💣',
    calcKey: 'cs2_faceit',
    services: [
      { label: 'Буст FACEIT в CS2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Калибровка Faceit в Counter-Strike 2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Буст Premier в Counter-Strike 2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Буст Competitive в Counter-Strike 2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Буст Калибровки Premier в Counter-Strike 2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Буст Калибровки Competitive в Counter-Strike 2', type: 'calc', target: 'cs2_faceit' },
      { label: 'Тренировки в CS2', type: 'calc', target: 'cs2_faceit' }
    ]
  },
  {
    id: 'lol',
    name: 'League of Legends',
    iconBg: '#0284c7',
    iconSymbol: '⚔️',
    calcKey: 'lol',
    services: [
      { label: 'Буст Solo/Duo в League of Legends', type: 'calc', target: 'lol' },
      { label: 'Калибровка в League of Legends', type: 'calc', target: 'lol' },
      { label: 'Буст побед в League of Legends', type: 'calc', target: 'lol' },
      { label: 'Тренировки (Коучинг) в LoL', type: 'calc', target: 'lol' },
      { label: 'Прокачка уровня в LoL', type: 'calc', target: 'lol' }
    ]
  },
  {
    id: 'valorant',
    name: 'Valorant',
    iconBg: '#e11d48',
    iconSymbol: '🎯',
    calcKey: 'valorant',
    services: [
      { label: 'Буст ранга в Valorant (Iron - Radiant)', type: 'calc', target: 'valorant' },
      { label: 'Калибровка нового акта в Valorant', type: 'calc', target: 'valorant' },
      { label: 'Duo буст без передачи аккаунта', type: 'calc', target: 'valorant' },
      { label: 'Тренировки от Radiant', type: 'calc', target: 'valorant' },
      { label: 'Пакет побед в Valorant', type: 'calc', target: 'valorant' }
    ]
  },
  {
    id: 'wow',
    name: 'World of Warcraft (WOW Classic)',
    iconBg: '#2563eb',
    iconSymbol: '🏰',
    calcKey: 'wow',
    services: [
      { label: 'Буст Mythic+ подземелий', type: 'calc', target: 'wow' },
      { label: 'Рейды и золото WoW', type: 'calc', target: 'wow' },
      { label: 'Прокачка уровня персонажа 1-80', type: 'calc', target: 'wow' },
      { label: 'PvP Арена рейтинг', type: 'calc', target: 'wow' }
    ]
  },
  {
    id: 'apex',
    name: 'Apex Legends',
    iconBg: '#dc2626',
    iconSymbol: '🔥',
    calcKey: 'apex',
    services: [
      { label: 'Буст ранга Predator / Master', type: 'calc', target: 'apex' },
      { label: 'Бейджи 20 Kills / 4000 DMG', type: 'calc', target: 'apex' },
      { label: 'Калибровка и победы в Apex', type: 'calc', target: 'apex' }
    ]
  },
  {
    id: 'gta5',
    name: 'Grand Theft Auto V',
    iconBg: '#16a34a',
    iconSymbol: '🚗',
    calcKey: 'gta5',
    services: [
      { label: 'Прокачка денег и уровней', type: 'calc', target: 'gta5' },
      { label: 'Разблокировка предметов и авто', type: 'calc', target: 'gta5' }
    ]
  },
  {
    id: 'mafia',
    name: 'Mafia The Old Country',
    iconBg: '#7f1d1d',
    iconSymbol: '🎩',
    calcKey: 'mafia',
    services: [
      { label: 'Прохождение сюжета и миссий', type: 'calc', target: 'mafia' },
      { label: 'Трофеи и достижения 100%', type: 'calc', target: 'mafia' }
    ]
  }
];

function openHeroSearchDropdown(query = '') {
  const dropdown = document.getElementById('hero-search-dropdown');
  const input = document.getElementById('hero-game-search-input');
  if (!dropdown) return;

  const currentVal = (query !== undefined && query !== null && query !== '') ? query : (input ? input.value : '');
  renderHeroSearchDropdown(currentVal);
  dropdown.style.display = 'block';
}

function closeHeroSearchDropdown() {
  const dropdown = document.getElementById('hero-search-dropdown');
  if (dropdown) dropdown.style.display = 'none';
}

function renderHeroSearchDropdown(query = '') {
  const container = document.getElementById('hero-search-dropdown-content');
  if (!container) return;

  const q = (query || '').toLowerCase().trim();

  // Filter games based on search query
  let filteredGames = HERO_SEARCH_GAMES;
  if (q) {
    filteredGames = HERO_SEARCH_GAMES.filter(game => {
      const matchName = game.name.toLowerCase().includes(q) || game.id.toLowerCase().includes(q);
      const matchService = game.services.some(s => s.label.toLowerCase().includes(q));
      return matchName || matchService;
    });
  }

  if (filteredGames.length === 0) {
    container.innerHTML = `
      <div class="search-empty-results">
        <div style="font-size: 1.8rem; margin-bottom: 6px;">🔍</div>
        <div>За запитом <strong>«${escapeSearchHtml(query)}»</strong> нічого не знайдено</div>
        <div class="text-xs text-muted mt-2">Спробуйте ввести назву гри (напр: Dota 2, CS2, Valorant) або послугу (MMR, Faceit, Premier, Калібровка)</div>
      </div>
    `;
    return;
  }

  const listHtml = filteredGames.map(game => {
    return `
      <div class="search-game-block">
        <div class="search-game-header" onclick="selectSearchGame('${game.id}', '${game.name}')" title="Перейти до послуг ${game.name}">
          <div class="search-game-title-group">
            <div class="search-game-logo-badge" style="background: ${game.iconBg};">
              ${game.iconSymbol}
            </div>
            <span class="search-game-title">${game.name}</span>
          </div>
          <span class="search-game-arrow" title="Відкрити гру">↘</span>
        </div>

        <div class="search-services-pills">
          ${game.services.map(srv => {
            const isMatch = q && srv.label.toLowerCase().includes(q);
            const accountClass = srv.isAccount ? 'pill-account' : '';
            const matchClass = isMatch ? 'highlighted' : '';
            return `
              <span class="search-service-pill ${accountClass} ${matchClass}" onclick="event.stopPropagation(); selectSearchPill('${game.id}', '${srv.type}', '${srv.param || srv.target || ''}', '${escapeSearchHtml(srv.label)}')">
                ${srv.label}
              </span>
            `;
          }).join('')}
        </div>
      </div>
    `;
  }).join('');

  const footerHtml = `
    <div class="search-dropdown-footer" onclick="submitHeroSearch()" title="Відкрити окрему сторінку пошуку">
      <span>🔎 Відкрити всі результати на окремій сторінці</span>
      <span class="search-dropdown-footer-arrow">➔</span>
    </div>
  `;

  container.innerHTML = listHtml + footerHtml;
}

function submitHeroSearch() {
  const input = document.getElementById('hero-game-search-input');
  const query = (input ? input.value : '').trim();
  window.location.href = `/search.html?q=${encodeURIComponent(query)}`;
}
window.submitHeroSearch = submitHeroSearch;

function escapeSearchHtml(str) {
  if (!str) return '';
  return str.replace(/[&<>'"]/g, tag => ({
    '&': '&amp;',
    '<': '&lt;',
    '>': '&gt;',
    "'": '&#39;',
    '"': '&quot;'
  }[tag] || tag));
}

function selectSearchGame(gameId, gameName) {
  closeHeroSearchDropdown();
  selectSiteGame(gameId);
}

function selectSearchPill(gameId, serviceType, param, label) {
  closeHeroSearchDropdown();

  if (!currentUser) {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: '🔒 Потрібна авторизація',
        message: 'Послуги бустингу та каталог доступні після швидкої реєстрації (/reg) або входу (/login)!',
        type: 'info'
      });
    }
    openAuthModal('register');
    return;
  }

  const calcKey = (gameId === 'cs2') ? 'cs2_faceit' : (target || param || gameId);
  if (typeof switchCalcGame === 'function') {
    switchCalcGame(calcKey);
  }
  const calcEl = document.getElementById('calculator');
  if (calcEl) calcEl.scrollIntoView({ behavior: 'smooth' });
  if (typeof notify !== 'undefined' && notify.show) {
    notify.show({
      title: label || '🚀 Бустинг',
      message: 'Калькулятор налаштовано! Оберіть бажаний ранг.',
      type: 'info'
    });
  }

  selectSiteGame(gameId);
}

// 3. Search / filter games in the Hero showcase
function handleHeroGameSearch(query) {
  openHeroSearchDropdown(query);

  const q = (query || '').toLowerCase().trim();
  const cards = document.querySelectorAll('#hero-games-cards-grid .hero-game-card');
  const tickers = document.querySelectorAll('#hero-ticker-scroll .ticker-item');

  cards.forEach(card => {
    const title = card.innerText.toLowerCase();
    if (!q || title.includes(q)) {
      card.style.display = 'block';
    } else {
      card.style.display = 'none';
    }
  });

  tickers.forEach(btn => {
    const text = btn.innerText.toLowerCase();
    if (!q || text.includes(q)) {
      btn.style.display = 'inline-block';
    } else {
      btn.style.display = 'none';
    }
  });
}

// 4. Select a Game across the platform
const GAME_DISPLAY_NAMES = {
  'dota2': 'Dota 2',
  'cs2_faceit': 'Counter-Strike 2',
  'cs2': 'Counter-Strike 2',
  'valorant': 'Valorant',
  'lol': 'League of Legends',
  'pubg': 'PUBG',
  'pubg_mobile': 'PUBG Mobile',
  'fortnite': 'Fortnite',
  'minecraft': 'Minecraft',
  'brawl_stars': 'Brawl Stars',
  'apex': 'Apex Legends',
  'wow': 'World of Warcraft',
  'wow_classic': 'WOW Classic',
  'rocket_league': 'Rocket League',
  'gta5': 'Grand Theft Auto V',
  'gta4': 'Grand Theft Auto IV',
  'roblox': 'Roblox',
  'clash': 'Clash of Clans',
  'mobile_legends': 'Mobile Legends',
  'mafia': 'Mafia The Old Country'
};

function selectSiteGame(gameKey) {
  // Close the dropdown if open
  const menu = document.getElementById('all-games-dropdown-menu');
  const btn = document.getElementById('btn-all-games-toggle');
  if (menu) menu.classList.remove('show');
  if (btn) btn.classList.remove('active');

  const gameName = GAME_DISPLAY_NAMES[gameKey] || gameKey;

  // Highlight active ticker item
  const tickers = document.querySelectorAll('#hero-ticker-scroll .ticker-item');
  tickers.forEach(item => {
    const onclickStr = item.getAttribute('onclick') || '';
    item.classList.toggle('active', onclickStr.includes(`'${gameKey}'`));
  });

  // Highlight active dropdown item
  const dropItems = document.querySelectorAll('#games-dropdown-list .game-drop-item');
  dropItems.forEach(item => {
    const onclickStr = item.getAttribute('onclick') || '';
    item.classList.toggle('active', onclickStr.includes(`'${gameKey}'`));
  });

  if (!currentUser) {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: '🔒 Потрібна авторизація',
        message: `Калькулятор бусту ${gameName} доступний після швидкої реєстрації (/reg) або входу (/login)!`,
        type: 'info'
      });
    }
    openAuthModal('register');
    return;
  }

  // Check if this game is supported by the boost calculator
  const calculatorGames = ['dota2', 'valorant', 'cs2_faceit', 'cs2'];
  if (calculatorGames.includes(gameKey)) {
    const targetCalcKey = (gameKey === 'cs2') ? 'cs2_faceit' : gameKey;
    if (typeof switchCalcGame === 'function') {
      switchCalcGame(targetCalcKey);
    }
    const calcSection = document.getElementById('calculator');
    if (calcSection) {
      calcSection.scrollIntoView({ behavior: 'smooth' });
    }
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: `🎮 ${gameName}`,
        message: 'Калькулятор бустингу переключено! Оберіть бажаний ранг.',
        type: 'info'
      });
    }
    return;
  }

  // Other games - switch or scroll to calculator
  const calcSection = document.getElementById('calculator');
  if (calcSection) {
    calcSection.scrollIntoView({ behavior: 'smooth' });
  }

  if (typeof notify !== 'undefined' && notify.show) {
    notify.show({
      title: `🎮 ${gameName}`,
      message: 'Оберіть гру та налаштуйте параметри бустингу в калькуляторі!',
      type: 'info'
    });
  }
}

// 5. Hero Category Quick Action Buttons
function filterHeroCatalog(category) {
  if (!currentUser) {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: '🔒 Потрібна авторизація',
        message: 'Калькулятор рангів відкривається після реєстрації (/reg) або входу (/login)!',
        type: 'info'
      });
    }
    openAuthModal('register');
    return;
  }

  const calc = document.getElementById('calculator');
  if (calc) calc.scrollIntoView({ behavior: 'smooth' });

  if (category === 'packages') {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: '📦 Пакети бустингу',
        message: 'Калькулятор розраховує повні пакети бусту та калібрування!',
        type: 'info'
      });
    }
  } else {
    if (typeof notify !== 'undefined' && notify.show) {
      notify.show({
        title: '🚀 Буст рейтингу',
        message: 'Оберіть гру та поточний ранг у калькуляторі нижче!',
        type: 'info'
      });
    }
  }
}

// Global bindings for client profile and navigation
window.switchClientTab = switchClientTab;
window.openClientOrdersTab = openClientOrdersTab;
window.renderClientOrdersInProfile = renderClientOrdersInProfile;
window.openUserProfileModal = openUserProfileModal;
window.closeUserProfileModal = closeUserProfileModal;
window.selectPresetAvatar = selectPresetAvatar;
window.updateProfileAvatarPreview = updateProfileAvatarPreview;
window.submitUserProfileUpdate = submitUserProfileUpdate;
window.filterHeroCatalog = filterHeroCatalog;

// Global bindings for My Games & Booster Information
window.openAddGameModal = openAddGameModal;
window.closeAddGameModal = closeAddGameModal;
window.handleGameSelectChange = handleGameSelectChange;
window.handleRankPresetChange = handleRankPresetChange;
window.handleSaveGameSubmit = handleSaveGameSubmit;
window.removeUserGame = removeUserGame;
window.renderUserGamesList = renderUserGamesList;
window.renderBoosterVerificationUI = renderBoosterVerificationUI;
window.handleBoosterInfoSave = handleBoosterInfoSave;
window.submitBoosterVerification = submitBoosterVerification;

// Global bindings for Hero rich search dropdown
window.openHeroSearchDropdown = openHeroSearchDropdown;
window.closeHeroSearchDropdown = closeHeroSearchDropdown;
window.renderHeroSearchDropdown = renderHeroSearchDropdown;
window.handleHeroGameSearch = handleHeroGameSearch;
window.selectSearchGame = selectSearchGame;
window.selectSearchPill = selectSearchPill;

// Close search dropdown on click outside
document.addEventListener('click', (e) => {
  const searchWrap = document.getElementById('hero-main-search-wrap');
  if (searchWrap && !searchWrap.contains(e.target)) {
    closeHeroSearchDropdown();
  }
});




function quickFillAuth(email, password) {
  const emailInput = document.getElementById('auth-email');
  const pwdInput = document.getElementById('auth-password');
  if (emailInput) emailInput.value = email;
  if (pwdInput) pwdInput.value = password;
  const submitBtn = document.getElementById('auth-submit-btn');
  if (submitBtn) submitBtn.click();
}

async function quickVerifyBoosterSelf() {
  if (!currentUser) return;
  try {
    const res = await fetch('/api/auth/profile', {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${authToken}`
      },
      body: JSON.stringify({ boosterVerification: 'Verified' })
    });
    const data = await res.json();
    if (res.ok && data.user) {
      currentUser = data.user;
      renderBoosterVerificationUI();
      if (typeof loadBoosterData === 'function') loadBoosterData();
      notify.show({
        title: 'Верифікацію активовано! ⚡',
        message: 'Ваш акаунт підтверджено. Тепер ви можете вільно приймати буст замовлення!',
        type: 'success',
        sound: 'rankup'
      });
    }
  } catch (e) {
    console.error('Quick verify error:', e);
  }
}

window.quickFillAuth = quickFillAuth;
window.quickVerifyBoosterSelf = quickVerifyBoosterSelf;
window.openBecomeBoosterModal = openBecomeBoosterModal;
window.closeBecomeBoosterModal = closeBecomeBoosterModal;
window.submitBecomeBoosterForm = submitBecomeBoosterForm;

// /* hashchange-profile-handler */
window.addEventListener('hashchange', () => {
  if (window.location.hash === '#profile') {
    openUserProfileModal('settings');
  }
});
if (window.location.hash === '#profile') {
  setTimeout(() => openUserProfileModal('settings'), 350);
}


window.renderProfileStatusOptions = renderProfileStatusOptions;
window.selectProfileStatus = selectProfileStatus;
window.getGameIcon = window.getGameIcon || getGameIcon;
window.clientRespondPartialClose = clientRespondPartialClose;
window.clientConfirmOrderCompletion = clientConfirmOrderCompletion;


function checkUrlAuthTriggers() {
  const path = (window.location.pathname || '').toLowerCase();
  const hash = (window.location.hash || '').toLowerCase();

  if (path === '/reg' || path === '/register' || hash === '#reg' || hash === '#register') {
    setTimeout(() => openAuthModal('register'), 180);
  } else if (path === '/login' || hash === '#login') {
    setTimeout(() => openAuthModal('login'), 180);
  }
}

window.addEventListener('popstate', checkUrlAuthTriggers);
window.addEventListener('hashchange', checkUrlAuthTriggers);
checkUrlAuthTriggers();
