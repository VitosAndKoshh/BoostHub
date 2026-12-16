import React, { useState, useEffect, useCallback } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  TextInput,
  ActivityIndicator,
  StyleSheet,
} from 'react-native';
import { colors, radii, commonStyles } from '../theme';
import { api, normalizePagedResponse } from '../api/client';

export default function CustomerDashboardScreen({ session, onOpenAuth, onNavigateHome, onNotify }) {
  const [tab, setTab] = useState('requests'); // 'requests' | 'orders'
  const [requests, setRequests] = useState([]);
  const [orders, setOrders] = useState([]);
  const [offersByRequest, setOffersByRequest] = useState({});
  const [expandedRequestId, setExpandedRequestId] = useState(null);
  const [disputeOrderId, setDisputeOrderId] = useState(null);
  const [disputeReason, setDisputeReason] = useState('');
  const [loading, setLoading] = useState(false);

  const loadData = useCallback(async () => {
    if (!session.isAuthenticated) return;
    setLoading(true);
    try {
      const [reqRes, ordRes] = await Promise.allSettled([
        api.getMyBoostRequests(1, 20),
        api.getCustomerOrders(1, 20),
      ]);
      if (reqRes.status === 'fulfilled') {
        setRequests(normalizePagedResponse(reqRes.value).items);
      }
      if (ordRes.status === 'fulfilled') {
        setOrders(normalizePagedResponse(ordRes.value).items);
      }
    } finally {
      setLoading(false);
    }
  }, [session.isAuthenticated]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleToggleOffers = async (boostRequestId) => {
    if (expandedRequestId === boostRequestId) {
      setExpandedRequestId(null);
      return;
    }
    setExpandedRequestId(boostRequestId);
    try {
      const res = await api.getOffersByBoostRequest(boostRequestId, 1, 20);
      setOffersByRequest((prev) => ({
        ...prev,
        [boostRequestId]: normalizePagedResponse(res).items,
      }));
    } catch (err) {
      onNotify?.({ title: 'Помилка оферів', message: err.message, type: 'warning' });
    }
  };

  const handleOfferAction = async (offerId, action, boostRequestId) => {
    try {
      if (action === 'accept') {
        await api.acceptOffer(offerId);
        onNotify?.({ title: 'Офер прийнято! ⚡', message: 'Створено замовлення в роботу.', type: 'success' });
      } else {
        await api.rejectOffer(offerId);
        onNotify?.({ title: 'Офер відхилено', message: 'Пропозицію відхилено.', type: 'info' });
      }
      await loadData();
      const res = await api.getOffersByBoostRequest(boostRequestId, 1, 20).catch(() => null);
      if (res) {
        setOffersByRequest((prev) => ({
          ...prev,
          [boostRequestId]: normalizePagedResponse(res).items,
        }));
      }
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleConfirmOrder = async (orderId) => {
    try {
      await api.confirmOrderByCustomer(orderId);
      onNotify?.({ title: 'Підтверджено! ✓', message: 'Ви підтвердили виконання замовлення.', type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleDisputeOrder = async (orderId) => {
    if (!disputeReason.trim()) {
      onNotify?.({ title: 'Увага', message: 'Вкажіть причину спору.', type: 'warning' });
      return;
    }
    try {
      await api.disputeOrderByCustomer(orderId, disputeReason.trim());
      setDisputeOrderId(null);
      setDisputeReason('');
      onNotify?.({ title: 'Спір відкрито', message: 'Спір передано на розгляд адміністратора.', type: 'info' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  if (!session.isAuthenticated) {
    return (
      <View style={styles.page}>
        <View style={[commonStyles.cardCyan, { alignItems: 'center', paddingVertical: 32 }]}>
          <Text style={styles.title}>🔒 Потрібен вхід</Text>
          <Text style={styles.sub}>Увійдіть в акаунт, щоб переглядати ваші заявки на буст та замовлення.</Text>
          <TouchableOpacity style={[commonStyles.btnPrimary, { marginTop: 12 }]} onPress={() => onOpenAuth('login')}>
            <Text style={commonStyles.btnPrimaryText}>🔑 Увійти</Text>
          </TouchableOpacity>
        </View>
      </View>
    );
  }

  return (
    <View style={styles.page}>
      <View style={styles.headerRow}>
        <View>
          <Text style={styles.title}>📦 Кабінет клієнта</Text>
          <Text style={styles.sub}>Ваші Boost Requests, пропозиції бустерів та активні замовлення</Text>
        </View>
        <View style={{ flexDirection: 'row', gap: 8 }}>
          <TouchableOpacity style={commonStyles.btnOutlineCyan} onPress={onNavigateHome}>
            <Text style={commonStyles.btnOutlineCyanText}>+ Нова заявка</Text>
          </TouchableOpacity>
          <TouchableOpacity style={commonStyles.btnOutline} onPress={loadData}>
            <Text style={commonStyles.btnOutlineText}>🔄 Оновити</Text>
          </TouchableOpacity>
        </View>
      </View>

      <View style={styles.tabsRow}>
        <TouchableOpacity
          style={[styles.tabBtn, tab === 'requests' && styles.tabBtnActive]}
          onPress={() => setTab('requests')}
        >
          <Text style={[styles.tabText, tab === 'requests' && styles.tabTextActive]}>
            📋 Мої заявки ({requests.length})
          </Text>
        </TouchableOpacity>
        <TouchableOpacity
          style={[styles.tabBtn, tab === 'orders' && styles.tabBtnActive]}
          onPress={() => setTab('orders')}
        >
          <Text style={[styles.tabText, tab === 'orders' && styles.tabTextActive]}>
            🛡️ Мої замовлення ({orders.length})
          </Text>
        </TouchableOpacity>
      </View>

      {loading && <ActivityIndicator color={colors.cyan} style={{ marginVertical: 14 }} />}

      {tab === 'requests' && (
        <View style={styles.list}>
          {requests.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>У вас поки немає створених Boost Requests.</Text>
            </View>
          ) : (
            requests.map((req) => {
              const offers = offersByRequest[req.id] || [];
              const expanded = expandedRequestId === req.id;
              return (
                <View key={req.id} style={commonStyles.card}>
                  <View style={styles.cardHeader}>
                    <View>
                      <Text style={styles.cardTitle}>
                        {req.gameName || 'Гра'}: {req.currentRating} ➔ {req.targetRating} {req.ratingUnit || ''}
                      </Text>
                      <Text style={styles.meta}>Бюджет: ${req.amount} • Статус: {req.status}</Text>
                    </View>
                    <TouchableOpacity
                      style={commonStyles.btnOutlineCyan}
                      onPress={() => handleToggleOffers(req.id)}
                    >
                      <Text style={commonStyles.btnOutlineCyanText}>
                        {expanded ? 'Сховати офери' : '💬 Офери бустерів'}
                      </Text>
                    </TouchableOpacity>
                  </View>
                  {!!req.description && <Text style={styles.desc}>{req.description}</Text>}

                  {expanded && (
                    <View style={styles.offersBox}>
                      <Text style={styles.offersTitle}>Пропозиції від бустерів:</Text>
                      {offers.length === 0 ? (
                        <Text style={styles.meta}>Поки немає активних оферів на цю заявку.</Text>
                      ) : (
                        offers.map((offer) => (
                          <View key={offer.id} style={styles.offerRow}>
                            <View style={{ flex: 1 }}>
                              <Text style={styles.offerPrice}>
                                ${offer.amount} • {offer.maxCompletionDuration} год.
                              </Text>
                              <Text style={styles.meta}>{offer.description}</Text>
                            </View>
                            <View style={{ flexDirection: 'row', gap: 8 }}>
                              <TouchableOpacity
                                style={commonStyles.btnPrimary}
                                onPress={() => handleOfferAction(offer.id, 'accept', req.id)}
                              >
                                <Text style={commonStyles.btnPrimaryText}>✓ Прийняти</Text>
                              </TouchableOpacity>
                              <TouchableOpacity
                                style={commonStyles.btnDanger}
                                onPress={() => handleOfferAction(offer.id, 'reject', req.id)}
                              >
                                <Text style={commonStyles.btnDangerText}>✕</Text>
                              </TouchableOpacity>
                            </View>
                          </View>
                        ))
                      )}
                    </View>
                  )}
                </View>
              );
            })
          )}
        </View>
      )}

      {tab === 'orders' && (
        <View style={styles.list}>
          {orders.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Активних замовлень поки немає.</Text>
            </View>
          ) : (
            orders.map((ord) => (
              <View key={ord.id} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View>
                    <Text style={styles.cardTitle}>Замовлення #{ord.id.slice(0, 8)}</Text>
                    <Text style={styles.meta}>
                      Сума: ${ord.agreedPrice} • Статус: {ord.status} • Термін: {ord.maxCompletionDuration} год.
                    </Text>
                    {!!ord.boosterDiscordUsername && (
                      <Text style={[styles.meta, { color: colors.cyan }]}>
                        Discord бустера: {ord.boosterDiscordUsername}
                      </Text>
                    )}
                    {!!ord.disputeReason && (
                      <Text style={[styles.meta, { color: colors.red }]}>
                        Причина спору: {ord.disputeReason}
                      </Text>
                    )}
                  </View>
                  <View style={commonStyles.badge}>
                    <Text style={commonStyles.badgeText}>{ord.status}</Text>
                  </View>
                </View>

                <View style={styles.orderActions}>
                  {!ord.customerConfirmedAt && (
                    <TouchableOpacity
                      style={commonStyles.btnPrimary}
                      onPress={() => handleConfirmOrder(ord.id)}
                    >
                      <Text style={commonStyles.btnPrimaryText}>✓ Підтвердити виконання</Text>
                    </TouchableOpacity>
                  )}
                  <TouchableOpacity
                    style={commonStyles.btnDanger}
                    onPress={() => {
                      setDisputeOrderId(disputeOrderId === ord.id ? null : ord.id);
                      setDisputeReason('');
                    }}
                  >
                    <Text style={commonStyles.btnDangerText}>⚠️ Відкрити спір</Text>
                  </TouchableOpacity>
                </View>

                {disputeOrderId === ord.id && (
                  <View style={styles.disputeBox}>
                    <TextInput
                      style={[commonStyles.input, { flex: 1 }]}
                      placeholder="Опишіть причину спору..."
                      placeholderTextColor={colors.textDim}
                      value={disputeReason}
                      onChangeText={setDisputeReason}
                    />
                    <TouchableOpacity
                      style={commonStyles.btnDanger}
                      onPress={() => handleDisputeOrder(ord.id)}
                    >
                      <Text style={commonStyles.btnDangerText}>Надіслати</Text>
                    </TouchableOpacity>
                  </View>
                )}
              </View>
            ))
          )}
        </View>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  page: {
    maxWidth: 1280,
    width: '100%',
    marginHorizontal: 'auto',
    paddingHorizontal: 16,
    paddingVertical: 24,
  },
  headerRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'space-between',
    alignItems: 'center',
    gap: 12,
    marginBottom: 16,
  },
  title: {
    color: colors.text,
    fontSize: 24,
    fontWeight: '900',
  },
  sub: {
    color: colors.textMuted,
    fontSize: 13,
    marginTop: 2,
  },
  tabsRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 10,
    marginBottom: 16,
  },
  tabBtn: {
    paddingHorizontal: 14,
    paddingVertical: 8,
    borderRadius: radii.sm,
    backgroundColor: colors.bgCard,
    borderWidth: 1,
    borderColor: colors.border,
  },
  tabBtnActive: {
    backgroundColor: colors.cyanSoft,
    borderColor: colors.borderCyan,
  },
  tabText: {
    color: colors.textMuted,
    fontWeight: '700',
    fontSize: 13,
  },
  tabTextActive: {
    color: colors.cyan,
  },
  list: {
    gap: 12,
  },
  cardHeader: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'space-between',
    alignItems: 'center',
    gap: 10,
  },
  cardTitle: {
    color: colors.text,
    fontSize: 16,
    fontWeight: '800',
  },
  meta: {
    color: colors.textMuted,
    fontSize: 12,
    marginTop: 3,
  },
  desc: {
    color: '#cbd5e1',
    fontSize: 13,
    marginTop: 8,
  },
  offersBox: {
    marginTop: 12,
    paddingTop: 12,
    borderTopWidth: 1,
    borderTopColor: colors.border,
    gap: 8,
  },
  offersTitle: {
    color: colors.cyan,
    fontSize: 13,
    fontWeight: '700',
  },
  offerRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    gap: 10,
    backgroundColor: 'rgba(255,255,255,0.03)',
    borderRadius: radii.sm,
    padding: 10,
  },
  offerPrice: {
    color: colors.green,
    fontWeight: '800',
    fontSize: 14,
  },
  orderActions: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginTop: 12,
  },
  disputeBox: {
    flexDirection: 'row',
    gap: 8,
    marginTop: 10,
  },
});
