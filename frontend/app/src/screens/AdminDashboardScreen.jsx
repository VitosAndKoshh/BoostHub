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

export default function AdminDashboardScreen({ session, onOpenAuth, onNotify }) {
  const [tab, setTab] = useState('applications'); // 'applications' | 'disputes' | 'catalog'
  const [applications, setApplications] = useState([]);
  const [disputes, setDisputes] = useState([]);
  const [units, setUnits] = useState([]);
  const [games, setGames] = useState([]);
  const [platforms, setPlatforms] = useState([]);
  const [loading, setLoading] = useState(false);

  const [rejectTargetId, setRejectTargetId] = useState(null);
  const [rejectReason, setRejectReason] = useState('');

  const [newUnitName, setNewUnitName] = useState('');
  const [newGameName, setNewGameName] = useState('');
  const [selectedUnitId, setSelectedUnitId] = useState('');
  const [newPlatformName, setNewPlatformName] = useState('');

  const loadData = useCallback(async () => {
    if (!session.isAuthenticated) return;
    setLoading(true);
    try {
      const [appRes, dispRes, unitRes, gameRes, platRes] = await Promise.allSettled([
        api.adminGetBoosterApplications(1, 20),
        api.adminGetDisputes(1, 20),
        api.getRatingUnits(1, 50),
        api.getGames(1, 50),
        api.getGamePlatforms(1, 50),
      ]);

      if (appRes.status === 'fulfilled') setApplications(normalizePagedResponse(appRes.value).items);
      if (dispRes.status === 'fulfilled') setDisputes(normalizePagedResponse(dispRes.value).items);
      if (unitRes.status === 'fulfilled') {
        const list = normalizePagedResponse(unitRes.value).items;
        setUnits(list);
        if (list.length > 0) setSelectedUnitId((prev) => prev || list[0].id);
      }
      if (gameRes.status === 'fulfilled') setGames(normalizePagedResponse(gameRes.value).items);
      if (platRes.status === 'fulfilled') setPlatforms(normalizePagedResponse(platRes.value).items);
    } finally {
      setLoading(false);
    }
  }, [session.isAuthenticated]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleApproveApp = async (applicationId) => {
    try {
      await api.adminApproveBoosterApplication(applicationId);
      onNotify?.({ title: 'Заявку схвалено ✓', message: 'Користувача підтверджено як бустера.', type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleRejectApp = async (applicationId) => {
    if (!rejectReason.trim()) {
      onNotify?.({ title: 'Увага', message: 'Вкажіть причину відхилення.', type: 'warning' });
      return;
    }
    try {
      await api.adminRejectBoosterApplication(applicationId, rejectReason.trim());
      setRejectTargetId(null);
      setRejectReason('');
      onNotify?.({ title: 'Заявку відхилено', message: 'Заявку бустера відхилено.', type: 'info' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleResolveDispute = async (orderId, resolution) => {
    try {
      await api.adminResolveDispute(orderId, resolution);
      onNotify?.({ title: 'Спір вирішено', message: `Рішення: ${resolution}`, type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleCreateUnit = async () => {
    if (!newUnitName.trim()) return;
    try {
      await api.createRatingUnit(newUnitName.trim());
      setNewUnitName('');
      onNotify?.({ title: 'Успішно', message: 'Одиницю рейтингу додано.', type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleCreateGame = async () => {
    if (!newGameName.trim() || !selectedUnitId) {
      onNotify?.({ title: 'Увага', message: 'Вкажіть назву гри та одиницю рейтингу.', type: 'warning' });
      return;
    }
    try {
      await api.createGame(newGameName.trim(), selectedUnitId);
      setNewGameName('');
      onNotify?.({ title: 'Успішно', message: 'Гру додано в каталог.', type: 'success' });
      await loadData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    }
  };

  const handleCreatePlatform = async () => {
    if (!newPlatformName.trim()) return;
    try {
      await api.createGamePlatform(newPlatformName.trim());
      setNewPlatformName('');
      onNotify?.({ title: 'Успішно', message: 'Платформу додано.', type: 'success' });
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
          <Text style={styles.sub}>Увійдіть з акаунтом адміністратора для доступу до адмін-панелі.</Text>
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
          <Text style={styles.title}>🛡️ Адмін-панель CyberBoost</Text>
          <Text style={styles.sub}>Верифікація бустерів, вирішення спорів та довідники ігор</Text>
        </View>
        <TouchableOpacity style={commonStyles.btnOutline} onPress={loadData}>
          <Text style={commonStyles.btnOutlineText}>🔄 Оновити</Text>
        </TouchableOpacity>
      </View>

      <View style={styles.tabsRow}>
        {[
          ['applications', `⚡ Заявки бустерів (${applications.length})`],
          ['disputes', `⚠️ Спори (${disputes.length})`],
          ['catalog', '🎮 Ігри та платформи'],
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

      {tab === 'applications' && (
        <View style={styles.list}>
          {applications.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Немає заявок бустерів (або потрібна роль Admin).</Text>
            </View>
          ) : (
            applications.map((app) => (
              <View key={app.id} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View>
                    <Text style={styles.cardTitle}>{app.displayName}</Text>
                    <Text style={styles.meta}>
                      Discord: {app.discordNickname} • Статус: {app.status}
                    </Text>
                  </View>
                  <View style={{ flexDirection: 'row', gap: 8 }}>
                    <TouchableOpacity
                      style={commonStyles.btnPrimary}
                      onPress={() => handleApproveApp(app.id)}
                    >
                      <Text style={commonStyles.btnPrimaryText}>✓ Схвалити</Text>
                    </TouchableOpacity>
                    <TouchableOpacity
                      style={commonStyles.btnDanger}
                      onPress={() => {
                        setRejectTargetId(rejectTargetId === app.id ? null : app.id);
                        setRejectReason('');
                      }}
                    >
                      <Text style={commonStyles.btnDangerText}>✕ Відхилити</Text>
                    </TouchableOpacity>
                  </View>
                </View>

                {rejectTargetId === app.id && (
                  <View style={{ flexDirection: 'row', gap: 8, marginTop: 10 }}>
                    <TextInput
                      style={[commonStyles.input, { flex: 1 }]}
                      placeholder="Причина відхилення..."
                      placeholderTextColor={colors.textDim}
                      value={rejectReason}
                      onChangeText={setRejectReason}
                    />
                    <TouchableOpacity
                      style={commonStyles.btnDanger}
                      onPress={() => handleRejectApp(app.id)}
                    >
                      <Text style={commonStyles.btnDangerText}>Підтвердити</Text>
                    </TouchableOpacity>
                  </View>
                )}
              </View>
            ))
          )}
        </View>
      )}

      {tab === 'disputes' && (
        <View style={styles.list}>
          {disputes.length === 0 ? (
            <View style={commonStyles.card}>
              <Text style={styles.sub}>Активних спорів поки немає.</Text>
            </View>
          ) : (
            disputes.map((d) => (
              <View key={d.disputeId} style={commonStyles.card}>
                <View style={styles.cardHeader}>
                  <View style={{ flex: 1 }}>
                    <Text style={styles.cardTitle}>
                      Спір по замовленню #{String(d.orderId).slice(0, 8)}
                    </Text>
                    <Text style={styles.meta}>
                      Клієнт: {d.customerDisplayName} • Бустер: {d.boosterDisplayName} • Статус: {d.disputeStatus}
                    </Text>
                    <Text style={styles.desc}>Причина: {d.reason}</Text>
                  </View>
                  <View style={{ flexDirection: 'row', gap: 8 }}>
                    <TouchableOpacity
                      style={commonStyles.btnPrimary}
                      onPress={() => handleResolveDispute(d.orderId, 'CompleteOrder')}
                    >
                      <Text style={commonStyles.btnPrimaryText}>Завершити (Complete)</Text>
                    </TouchableOpacity>
                    <TouchableOpacity
                      style={commonStyles.btnDanger}
                      onPress={() => handleResolveDispute(d.orderId, 'CancelOrder')}
                    >
                      <Text style={commonStyles.btnDangerText}>Скасувати (Cancel)</Text>
                    </TouchableOpacity>
                  </View>
                </View>
              </View>
            ))
          )}
        </View>
      )}

      {tab === 'catalog' && (
        <View style={styles.list}>
          <View style={commonStyles.card}>
            <Text style={styles.cardTitle}>📏 Одиниці рейтингу ({units.length})</Text>
            <View style={styles.chipsRow}>
              {units.map((u) => (
                <View key={u.id} style={commonStyles.badge}>
                  <Text style={commonStyles.badgeText}>{u.unit}</Text>
                </View>
              ))}
            </View>
            <View style={styles.inlineForm}>
              <TextInput
                style={[commonStyles.input, { flex: 1 }]}
                placeholder="Нова одиниця (MMR, ELO, LP...)"
                placeholderTextColor={colors.textDim}
                value={newUnitName}
                onChangeText={setNewUnitName}
              />
              <TouchableOpacity style={commonStyles.btnPrimary} onPress={handleCreateUnit}>
                <Text style={commonStyles.btnPrimaryText}>+ Додати</Text>
              </TouchableOpacity>
            </View>
          </View>

          <View style={commonStyles.card}>
            <Text style={styles.cardTitle}>🎮 Ігри ({games.length})</Text>
            <View style={styles.chipsRow}>
              {games.map((g) => (
                <View key={g.id} style={commonStyles.badge}>
                  <Text style={commonStyles.badgeText}>{g.name}</Text>
                </View>
              ))}
            </View>
            <View style={styles.chipsRow}>
              {units.map((u) => (
                <TouchableOpacity
                  key={u.id}
                  style={[styles.chip, selectedUnitId === u.id && styles.chipActive]}
                  onPress={() => setSelectedUnitId(u.id)}
                >
                  <Text style={[styles.chipText, selectedUnitId === u.id && styles.chipTextActive]}>
                    {u.unit}
                  </Text>
                </TouchableOpacity>
              ))}
            </View>
            <View style={styles.inlineForm}>
              <TextInput
                style={[commonStyles.input, { flex: 1 }]}
                placeholder="Назва нової гри..."
                placeholderTextColor={colors.textDim}
                value={newGameName}
                onChangeText={setNewGameName}
              />
              <TouchableOpacity style={commonStyles.btnPrimary} onPress={handleCreateGame}>
                <Text style={commonStyles.btnPrimaryText}>+ Додати гру</Text>
              </TouchableOpacity>
            </View>
          </View>

          <View style={commonStyles.card}>
            <Text style={styles.cardTitle}>🖥️ Ігрові платформи ({platforms.length})</Text>
            <View style={styles.chipsRow}>
              {platforms.map((p) => (
                <View key={p.id} style={commonStyles.badge}>
                  <Text style={commonStyles.badgeText}>
                    {p.name} ({p.code})
                  </Text>
                </View>
              ))}
            </View>
            <View style={styles.inlineForm}>
              <TextInput
                style={[commonStyles.input, { flex: 1 }]}
                placeholder="Платформа (Steam, Riot, Faceit...)"
                placeholderTextColor={colors.textDim}
                value={newPlatformName}
                onChangeText={setNewPlatformName}
              />
              <TouchableOpacity style={commonStyles.btnPrimary} onPress={handleCreatePlatform}>
                <Text style={commonStyles.btnPrimaryText}>+ Додати платформу</Text>
              </TouchableOpacity>
            </View>
          </View>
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
    marginTop: 6,
  },
  chipsRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginVertical: 10,
  },
  chip: {
    paddingHorizontal: 10,
    paddingVertical: 5,
    borderRadius: radii.full,
    backgroundColor: 'rgba(255,255,255,0.04)',
    borderWidth: 1,
    borderColor: colors.border,
  },
  chipActive: {
    backgroundColor: colors.cyanSoft,
    borderColor: colors.borderCyan,
  },
  chipText: {
    color: colors.textMuted,
    fontSize: 12,
    fontWeight: '600',
  },
  chipTextActive: {
    color: colors.cyan,
  },
  inlineForm: {
    flexDirection: 'row',
    gap: 8,
    alignItems: 'center',
  },
});
