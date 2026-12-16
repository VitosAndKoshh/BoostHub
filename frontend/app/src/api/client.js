const AUTH_TOKEN_KEY = 'cyberboost_token';
const AUTH_EMAIL_KEY = 'cyberboost_user_email';
const BOOSTER_APPLIED_KEY = 'cyberboost_booster_applied';

const ERROR_CODE_MESSAGES = {
  'user.already-exists': 'Користувач із таким email вже зареєстрований.',
  'user.invalid-email': 'Введіть коректну email адресу.',
  'user.invalid-password': 'Пароль має містити від 6 до 255 символів.',
  'user.invalid-password-validation': 'Невірний email або пароль.',
  'user.not-found': 'Користувача з таким email не знайдено.',
  'user.invalid-role': 'Не вдалося визначити роль користувача.',
  'user.role-not-found': 'Роль користувача не знайдено.',
  'booster.already-exists': 'Заявку або профіль бустера вже створено для цього акаунту.',
  'booster.invalid-discord-nickname': 'Вкажіть коректний Discord нікнейм.',
  'booster.havent-approved-boost-application': 'Ваш профіль бустера ще не підтверджено адміністратором.',
  'booster.not-found': 'Профіль бустера не знайдено.',
  'booster.not-active': 'Профіль бустера неактивний.',
  'account.invalid-nickname': 'Вкажіть коректний нікнейм.',
  'account.not-found': 'Акаунт користувача не знайдено.',
  'account.not-active': 'Акаунт неактивний.',
};

export function extractApiErrorMessage(data, fallbackMessage) {
  const errorsList = data?.errors || data?.Errors;
  if (Array.isArray(errorsList) && errorsList.length > 0) {
    const mapped = errorsList
      .map((err) => {
        const code = err?.code || err?.Code;
        const msg = err?.message || err?.Message;
        return (code && ERROR_CODE_MESSAGES[code]) || msg;
      })
      .filter(Boolean);
    if (mapped.length > 0) {
      return [...new Set(mapped)].join(' ');
    }
  }

  const topCode = data?.code || data?.Code;
  if (topCode && ERROR_CODE_MESSAGES[topCode]) {
    return ERROR_CODE_MESSAGES[topCode];
  }

  return data?.message || data?.Message || data?.error || fallbackMessage;
}

export function getStoredSession() {
  try {
    const token = localStorage.getItem(AUTH_TOKEN_KEY) || null;
    const email = localStorage.getItem(AUTH_EMAIL_KEY) || '';
    const boosterApplied = localStorage.getItem(BOOSTER_APPLIED_KEY) === 'true';
    return { token, email, boosterApplied };
  } catch {
    return { token: null, email: '', boosterApplied: false };
  }
}

export function saveStoredSession(token, email) {
  try {
    if (token) localStorage.setItem(AUTH_TOKEN_KEY, token);
    if (email) localStorage.setItem(AUTH_EMAIL_KEY, email);
  } catch {
    // ignore storage errors
  }
}

export function setStoredBoosterApplied(applied) {
  try {
    if (applied) {
      localStorage.setItem(BOOSTER_APPLIED_KEY, 'true');
    } else {
      localStorage.removeItem(BOOSTER_APPLIED_KEY);
    }
  } catch {
    // ignore storage errors
  }
}

export function clearStoredSession() {
  try {
    localStorage.removeItem(AUTH_TOKEN_KEY);
    localStorage.removeItem(AUTH_EMAIL_KEY);
    localStorage.removeItem(BOOSTER_APPLIED_KEY);
  } catch {
    // ignore storage errors
  }
}

export function normalizePagedResponse(data) {
  if (Array.isArray(data)) {
    return { items: data, totalCount: data.length, page: 1, size: data.length, totalPages: 1 };
  }
  const items = data?.items || data?.Items || [];
  const totalCount = data?.totalCount ?? data?.TotalCount ?? items.length;
  const page = data?.page ?? data?.Page ?? 1;
  const size = data?.size ?? data?.Size ?? 20;
  const totalPages = data?.totalPages ?? data?.TotalPages ?? 1;
  return { items, totalCount, page, size, totalPages };
}

async function request(path, options = {}) {
  const { token } = getStoredSession();
  const headers = {
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
    ...(options.headers || {}),
  };

  const res = await fetch(path, { ...options, headers });

  let data = null;
  const text = await res.text().catch(() => '');
  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = null;
    }
  }

  if (!res.ok) {
    let fallback = `Помилка запиту (${res.status})`;
    if (res.status === 401) fallback = 'Необхідна авторизація або сесія завершена.';
    if (res.status === 403) fallback = 'Недостатньо прав доступу для цієї дії.';
    const error = new Error(extractApiErrorMessage(data, fallback));
    error.status = res.status;
    error.code = data?.code || data?.Code || null;
    error.data = data;
    throw error;
  }

  return data;
}

export const api = {
  // Auth (returns { accessToken } — frontend does NOT parse JWT)
  login(email, password) {
    return request('/api/v1/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });
  },
  register(email, password) {
    return request('/api/v1/auth/register', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    });
  },

  // Booster & Applications
  createBooster(nickname, discordNickname) {
    return request('/api/v1/booster', {
      method: 'POST',
      body: JSON.stringify({ nickname, discordNickname }),
    });
  },
  createBoosterApplication() {
    return request('/api/v1/booster/application', {
      method: 'POST',
    });
  },

  // Games, Rating Units, Platforms
  getGames(page = 1, size = 50) {
    return request(`/api/v1/games?Page=${page}&Size=${size}`);
  },
  createGame(name, unitId) {
    return request('/api/v1/games', {
      method: 'POST',
      body: JSON.stringify({ name, unitId }),
    });
  },
  getRatingUnits(page = 1, size = 50) {
    return request(`/api/v1/rating-unit?Page=${page}&Size=${size}`);
  },
  createRatingUnit(name) {
    return request('/api/v1/rating-unit', {
      method: 'POST',
      body: JSON.stringify({ name }),
    });
  },
  getGamePlatforms(page = 1, size = 50) {
    return request(`/api/v1/game-platforms?Page=${page}&Size=${size}`);
  },
  createGamePlatform(platform) {
    return request('/api/v1/game-platform', {
      method: 'POST',
      body: JSON.stringify({ platform }),
    });
  },

  // User Game Platform Accounts & Game Accounts
  getMyPlatformAccounts(page = 1, size = 50) {
    return request(`/api/v1/game-platform-accounts?Page=${page}&Size=${size}`);
  },
  createPlatformAccount(gamePlatformId, platformAccountId) {
    return request('/api/v1/game-platform-account', {
      method: 'POST',
      body: JSON.stringify({ gamePlatformId, platformAccountId }),
    });
  },
  getMyGameAccounts(page = 1, size = 50) {
    return request(`/api/v1/game-account/my?Page=${page}&Size=${size}`);
  },
  createGameAccount(platformAccountId, gameId, rating) {
    return request('/api/v1/game-account', {
      method: 'POST',
      body: JSON.stringify({ platformAccountId, gameId, rating }),
    });
  },

  // Boost Requests
  getBoostRequests(page = 1, size = 20) {
    return request(`/api/v1/boost-requests?Page=${page}&Size=${size}`);
  },
  getMyBoostRequests(page = 1, size = 20) {
    return request(`/api/v1/customers/boost-requests?Page=${page}&Size=${size}`);
  },
  createBoostRequest(payload) {
    return request('/api/v1/customers/boost-request', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

  // Offers
  createOffer(payload) {
    return request('/api/v1/offers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
  getOffersByBoostRequest(boostRequestId, page = 1, size = 20) {
    return request(`/api/v1/boost-requests/${boostRequestId}/offers?Page=${page}&Size=${size}`);
  },
  getMyOffers(page = 1, size = 20) {
    return request(`/api/v1/offers/my?Page=${page}&Size=${size}`);
  },
  acceptOffer(offerId) {
    return request(`/api/v1/offers/${offerId}/accept`, { method: 'PUT' });
  },
  rejectOffer(offerId) {
    return request(`/api/v1/offers/${offerId}/reject`, { method: 'PUT' });
  },
  withdrawOffer(offerId) {
    return request(`/api/v1/offers/${offerId}/withdraw`, { method: 'PUT' });
  },

  // Orders
  getCustomerOrders(page = 1, size = 20) {
    return request(`/api/v1/customer/orders?Page=${page}&Size=${size}`);
  },
  getBoosterOrders(page = 1, size = 20) {
    return request(`/api/v1/booster/orders?Page=${page}&Size=${size}`);
  },
  getOrderById(orderId) {
    return request(`/api/v1/orders/${orderId}`);
  },
  confirmOrderByCustomer(orderId) {
    return request(`/api/v1/customer/orders/${orderId}/confirm`, { method: 'POST' });
  },
  confirmOrderByBooster(orderId) {
    return request(`/api/v1/booster/orders/${orderId}/confirm`, { method: 'POST' });
  },
  disputeOrderByCustomer(orderId, reason) {
    return request(`/api/v1/customer/orders/${orderId}/dispute`, {
      method: 'POST',
      body: JSON.stringify({ reason }),
    });
  },
  disputeOrderByBooster(orderId, reason) {
    return request(`/api/v1/booster/orders/${orderId}/dispute`, {
      method: 'POST',
      body: JSON.stringify({ reason }),
    });
  },

  // Wallet
  getMyWallet() {
    return request('/api/v1/wallet/my');
  },

  // Admin
  adminGetBoosterApplications(page = 1, size = 20) {
    return request(`/api/v1/admin/boosters/applications?Page=${page}&Size=${size}`);
  },
  adminApproveBoosterApplication(applicationId) {
    return request(`/api/v1/admin/boosters/applications/${applicationId}/approve`, {
      method: 'PUT',
    });
  },
  adminRejectBoosterApplication(applicationId, rejectionReason) {
    return request(`/api/v1/admin/boosters/applications/${applicationId}/reject`, {
      method: 'PUT',
      body: JSON.stringify({ rejectionReason }),
    });
  },
  adminGetDisputes(page = 1, size = 20) {
    return request(`/api/v1/admin/order-disputes?Page=${page}&Size=${size}`);
  },
  adminGetDisputeById(orderId) {
    return request(`/api/v1/admin/order-disputes/${orderId}`);
  },
  adminResolveDispute(orderId, resolution) {
    return request(`/api/v1/admin/order-disputes/${orderId}/resolve`, {
      method: 'POST',
      body: JSON.stringify({ resolution }),
    });
  },
};
