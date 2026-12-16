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

export default function BoosterDashboardScreen({
  session,
  onOpenAuth,
  onOpenBecomeBooster,
  onNotify,
}) {
  const [tab, setTab] = useState('available'); // 'available' | 'offers' | 'orders'
  const [openRequests, setOpenRequests] = useState([]);
  const [myOffers, setMyOffers] = useState([]);
  const [boosterOrders, setBoosterOrders] = useState([]);
  const [walletBalance, setWalletBalance] = useState(null);
  const [loading, setLoading] = useState(false);

  const [offerTargetId, setOfferTargetId] = useState(null);
  const [offerPrice, setOfferPrice] = useState('');
  const [offerDuration, setOfferDuration] = useState('24');
  const [offerDesc, setOfferDesc] = useState('');

  const [disputeOrderId, setDisputeOrderId] = useState(null);
  const [disputeReason, setDisputeReason] = useState('');

  const loadData = useCallback(async () => {
    if (!session.isAuthenticated) return;
    setLoading(true);
    try {
      const [reqRes, offRes, ordRes, walRes] = await Promise.allSettled([
        api.getBoostRequests(1, 20),
        api.getMyOffers(1, 20),
        api.getBoosterOrders(1, 20),
        api.getMyWallet(),
      ]);

      if (reqRes.status === 'fulfilled') setOpenRequests(normalizePagedResponse(reqRes.value).items);
      if (offRes.status === 'fulfilled') setMyOffers(normalizePagedResponse(offRes.value).items);
      if (ordRes.status === 'fulfilled') setBoosterOrders(normalizePagedResponse(ordRes.value).items);
      if (walRes.status === 'fulfilled' && walRes.value) {
        setWalletBalance(walRes.value.balance ?? walRes.value.Balance ?? 0);
      }
    } finally {
      setLoading(false);
    }
  }, [session.isAuthenticated]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSubmitOffer = async (boostRequestId) => {
    const price = parseFloat(offerPrice);
    const duration = parseInt(offerDuration, 10);
    if (isNaN(price) || price <= 0 || isNaN(duration) || duration <= 0) {
      onNotify?.({ title: 'Увага', message: 'Вкажіть коректну ціну та термін у годинах.', type: 'warning' });
      return;
    }

    try {
      await api.createOffer({
        boostRequestId,
        priceAmount: price,
        description: offerDesc.trim() || 'Швидке та безпечне виконання з VPN.',
        maxCompletionDuration: duration,
      });
      setOfferTargetId(null);
      setOfferPrice('');
      setOfferDesc('');
      onNotify?.({ title: 'Офер надіслано! ⚡', message: 'Очікуйте підтвердження від клієнта.', type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка оферу', message: err.message, type: 'warning' });
    }
  };

  const handleWithdrawOffer = async (offerId) => {
    try {
      await api.withdrawOffer(offerId);
      onNotify?.({ title: 'Офер відкликано', message: 'Пропозицію скасовано.', type: 'info' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleConfirmOrder = async (orderId) => {
    try {
      await api.confirmOrderByBooster(orderId);
      onNotify?.({ title: 'Підтверджено! ✓', message: 'Замовлення позначено як виконане з вашого боку.', type: 'success' });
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
      await api.disputeOrderByBooster(orderId, disputeReason.trim());
      setDisputeOrderId(null);
      setDisputeReason('');
      onNotify?.({ title: 'Спір відкрито', message: 'Спір передано адміністратору.', type: 'info' });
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
          <Text style={styles.sub}>Увійдіть в акаунт для доступу до панелі бустера.</Text>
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
          <Text style={styles.title}>⚡ Кабінет бустера</Text>
          <Text style={styles.sub}>
            Біржа заявок, ваші офери, активні замовлення та баланс: {walletBalance !== null ? `$${Number(walletBalance).toFixed(2)}` : '—'}
          </Text>
        </View>
        <View style={{ flexDirection: 'row', gap: 8, flexWrap: 'wrap' }}>
          <TouchableOpacity style={commonStyles.btnOutlineCyan} onPress={onOpenBecomeBooster}>
            <Text style={commonStyles.btnOutlineCyanText}>⚡ Стати бустером</Text>
          </TouchableOpacity>
          <TouchableOpacity style={commonStyles.btnOutline} onPress={loadData}>
            <Text style={commonStyles.btnOutlineText}>🔄 Оновити</Text>
          </TouchableOpacity>
        </View>
      </View>

      <View style={styles.tabsRow}>
        {[
          ['available', `🔥 Доступні заявки (${openRequests.length})`],
          ['offers', `💬 Мої офери (${myOffers.length})`],
          ['orders', `🎮 Замовлення в роботі (${boosterOrders.length})`],
        ].map(([id, label]) => (
          <TouchableOpacity
            key={id}
            style={[styles.tabBtn, tab === id && styles.tabBtnActive]}
            onPress={() => setTab(id)}
          >
            <Text style={[styles.tabText, tab === id && styles.tabTextActive]}>{label}</Text>
          </TouchableOpacity>
        ))}
      </View>

      {loading && <ActivityIndicator color={colors.cyan} style={{ marginVertical: 14 }} />}

      {tab === 'available' && (
        <View style={styles.list}>
          {openRequests.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Відкритих заявок на буст поки немає.</Text>
            </View>
          ) : (
            openRequests.map((req) => (
              <View key={req.id} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View>
                    <Text style={styles.cardTitle}>
                      Рейтинг: {req.currentRating} ➔ {req.targetRating}
                    </Text>
                    <Text style={styles.meta}>
                      Бюджет клієнта: ${req.amount} • Статус: {req.status}
                    </Text>
                  </View>
                  <TouchableOpacity
                    style={commonStyles.btnPrimary}
                    onPress={() => {
                      setOfferTargetId(offerTargetId === req.id ? null : req.id);
                      setOfferPrice(String(req.amount || ''));
                    }}
                  >
                    <Text style={commonStyles.btnPrimaryText}>⚡ Запропонувати офер</Text>
                  </TouchableOpacity>
                </View>
                {!!req.description && <Text style={styles.desc}>{req.description}</Text>}

                {offerTargetId === req.id && (
                  <View style={styles.offerForm}>
                    <View style={{ flexDirection: 'row', gap: 8, flexWrap: 'wrap' }}>
                      <TextInput
                        style={[commonStyles.input, { flex: 1, minWidth: 120 }]}
                        placeholder="Ціна ($)"
                        placeholderTextColor={colors.textDim}
                        keyboardType="numeric"
                        value={offerPrice}
                        onChangeText={setOfferPrice}
                      />
                      <TextInput
                        style={[commonStyles.input, { flex: 1, minWidth: 120 }]}
                        placeholder="Термін (год)"
                        placeholderTextColor={colors.textDim}
                        keyboardType="numeric"
                        value={offerDuration}
                        onChangeText={setOfferDuration}
                      />
                    </View>
                    <TextInput
                      style={commonStyles.input}
                      placeholder="Коментар (досвід, умови старту...)"
                      placeholderTextColor={colors.textDim}
                      value={offerDesc}
                      onChangeText={setOfferDesc}
                    />
                    <TouchableOpacity
                      style={commonStyles.btnPrimary}
                      onPress={() => handleSubmitOffer(req.id)}
                    >
                      <Text style={commonStyles.btnPrimaryText}>🚀 Надіслати офер</Text>
                    </TouchableOpacity>
                  </View>
                )}
              </View>
            ))
          )}
        </View>
      )}

      {tab === 'offers' && (
        <View style={styles.list}>
          {myOffers.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Ви ще не надсилали оферів або роль Booster ще не підтверджена.</Text>
            </View>
          ) : (
            myOffers.map((off) => (
              <View key={off.id} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View>
                    <Text style={styles.cardTitle}>
                      Офер ${off.priceAmount} • {off.maxCompletionDuration} год.
                    </Text>
                    <Text style={styles.meta}>Статус: {off.status}</Text>
                    {!!off.description && <Text style={styles.desc}>{off.description}</Text>}
                  </View>
                  {String(off.status).toLowerCase() === 'pending' && (
                    <TouchableOpacity
                      style={commonStyles.btnDanger}
                      onPress={() => handleWithdrawOffer(off.id)}
                    >
                      <Text style={commonStyles.btnDangerText}>Відкликати</Text>
                    </TouchableOpacity>
                  )}
                </View>
              </View>
            ))
          )}
        </View>
      )}

      {tab === 'orders' && (
        <View style={styles.list}>
          {boosterOrders.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Активних замовлень у бустера поки немає.</Text>
            </View>
          ) : (
            boosterOrders.map((ord) => (
              <View key={ord.id} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View>
                    <Text style={styles.cardTitle}>Замовлення #{ord.id.slice(0, 8)}</Text>
                    <Text style={styles.meta}>
                      Сума: ${ord.agreedPrice} • Статус: {ord.status} • Термін: {ord.maxCompletionDuration} год.
                    </Text>
                    {!!ord.disputeReason && (
                      <Text style={[styles.meta, { color: colors.red }]}>
                        Спір: {ord.disputeReason}
                      </Text>
                    )}
                  </View>
                  <View style={commonStyles.badge}>
                    <Text style={commonStyles.badgeText}>{ord.status}</Text>
                  </View>
                </View>

                <View style={{ flexDirection: 'row', gap: 8, marginTop: 12, flexWrap: 'wrap' }}>
                  {!ord.boosterConfirmedAt && (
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
                    <Text style={commonStyles.btnDangerText}>⚠️ Спір</Text>
                  </TouchableOpacity>
                </View>

                {disputeOrderId === ord.id && (
                  <View style={{ flexDirection: 'row', gap: 8, marginTop: 10 }}>
                    <TextInput
                      style={[commonStyles.input, { flex: 1 }]}
                      placeholder="Причина спору..."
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
  offerForm: {
    marginTop: 12,
    paddingTop: 12,
    borderTopWidth: 1,
    borderTopColor: colors.border,
    gap: 8,
  },
});
