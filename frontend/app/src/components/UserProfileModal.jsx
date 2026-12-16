import React, { useState, useEffect, useCallback } from 'react';
import {
  View,
  Text,
  Modal,
  ScrollView,
  TextInput,
  TouchableOpacity,
  ActivityIndicator,
  StyleSheet,
} from 'react-native';
import { colors, radii, commonStyles } from '../theme';
import { api, normalizePagedResponse } from '../api/client';

export default function UserProfileModal({
  visible,
  session,
  onClose,
  onOpenBecomeBooster,
  onLogout,
  onNavigate,
  onNotify,
}) {
  const [walletBalance, setWalletBalance] = useState(null);
  const [platforms, setPlatforms] = useState([]);
  const [platformAccounts, setPlatformAccounts] = useState([]);
  const [games, setGames] = useState([]);
  const [gameAccounts, setGameAccounts] = useState([]);
  const [loading, setLoading] = useState(false);

  const [selectedPlatformId, setSelectedPlatformId] = useState('');
  const [platformAccountIdInput, setPlatformAccountIdInput] = useState('');

  const [selectedPlatformAccGuid, setSelectedPlatformAccGuid] = useState('');
  const [selectedGameId, setSelectedGameId] = useState('');
  const [gameRatingInput, setGameRatingInput] = useState('2500');

  const [savingPlatformAcc, setSavingPlatformAcc] = useState(false);
  const [savingGameAcc, setSavingGameAcc] = useState(false);
  const [reapplyingBooster, setReapplyingBooster] = useState(false);

  const loadProfileData = useCallback(async () => {
    if (!session?.isAuthenticated) return;
    setLoading(true);
    try {
      const [walletRes, platformsRes, platAccRes, gamesRes, gameAccRes] = await Promise.allSettled([
        api.getMyWallet(),
        api.getGamePlatforms(),
        api.getMyPlatformAccounts(),
        api.getGames(),
        api.getMyGameAccounts(),
      ]);

      if (walletRes.status === 'fulfilled' && walletRes.value) {
        setWalletBalance(walletRes.value.balance ?? walletRes.value.Balance ?? 0);
      }
      if (platformsRes.status === 'fulfilled') {
        const list = normalizePagedResponse(platformsRes.value).items;
        setPlatforms(list);
        if (list.length > 0) setSelectedPlatformId((prev) => prev || list[0].id);
      }
      if (platAccRes.status === 'fulfilled') {
        const list = normalizePagedResponse(platAccRes.value).items;
        setPlatformAccounts(list);
        if (list.length > 0) setSelectedPlatformAccGuid((prev) => prev || list[0].id);
      }
      if (gamesRes.status === 'fulfilled') {
        const list = normalizePagedResponse(gamesRes.value).items;
        setGames(list);
        if (list.length > 0) setSelectedGameId((prev) => prev || list[0].id);
      }
      if (gameAccRes.status === 'fulfilled') {
        setGameAccounts(normalizePagedResponse(gameAccRes.value).items);
      }
    } finally {
      setLoading(false);
    }
  }, [session?.isAuthenticated]);

  useEffect(() => {
    if (visible && session?.isAuthenticated) {
      loadProfileData();
    }
  }, [visible, session?.isAuthenticated, loadProfileData]);

  const handleAddPlatformAccount = async () => {
    if (!selectedPlatformId || !platformAccountIdInput.trim()) {
      onNotify?.({ title: 'Увага', message: 'Оберіть платформу та вкажіть ID акаунту.', type: 'warning' });
      return;
    }
    setSavingPlatformAcc(true);
    try {
      await api.createPlatformAccount(selectedPlatformId, platformAccountIdInput.trim());
      setPlatformAccountIdInput('');
      onNotify?.({ title: 'Успішно', message: 'Акаунт платформи додано.', type: 'success' });
      await loadProfileData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    } finally {
      setSavingPlatformAcc(false);
    }
  };

  const handleAddGameAccount = async () => {
    const ratingNum = parseInt(gameRatingInput, 10);
    if (!selectedPlatformAccGuid || !selectedGameId || isNaN(ratingNum)) {
      onNotify?.({ title: 'Увага', message: 'Оберіть платформовий акаунт, гру та рейтинг.', type: 'warning' });
      return;
    }
    setSavingGameAcc(true);
    try {
      await api.createGameAccount(selectedPlatformAccGuid, selectedGameId, ratingNum);
      onNotify?.({ title: 'Успішно', message: 'Ігровий акаунт привʼязано.', type: 'success' });
      await loadProfileData();
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    } finally {
      setSavingGameAcc(false);
    }
  };

  const handleReapplyBooster = async () => {
    setReapplyingBooster(true);
    try {
      await api.createBoosterApplication();
      onNotify?.({
        title: 'Заявку надіслано',
        message: 'Повторну заявку бустера створено та відправлено адміністратору.',
        type: 'success',
      });
    } catch (err) {
      onNotify?.({ title: 'Помилка', message: err.message, type: 'warning' });
    } finally {
      setReapplyingBooster(false);
    }
  };

  return (
    <Modal visible={visible} transparent animationType="fade" onRequestClose={onClose}>
      <View style={commonStyles.modalBackdrop}>
        <View style={[commonStyles.modalCard, { maxWidth: 860 }]}>
          <View style={commonStyles.modalHeader}>
            <Text style={commonStyles.modalTitle}>👤 Особистий кабінет (Account / Profile)</Text>
            <TouchableOpacity onPress={onClose}>
              <Text style={{ color: colors.textMuted, fontSize: 18 }}>✕</Text>
            </TouchableOpacity>
          </View>

          <ScrollView contentContainerStyle={styles.scrollBody}>
            {/* Profile Hero Card */}
            <View style={styles.heroCard}>
              <View style={styles.avatarBox}>
                <Text style={styles.avatarText}>
                  {(session.displayName || 'U').slice(0, 1).toUpperCase()}
                </Text>
              </View>
              <View style={{ flex: 1, minWidth: 160 }}>
                <Text style={styles.heroName}>{session.displayName || 'Користувач'}</Text>
                {!!session.email && <Text style={styles.heroEmail}>📧 {session.email}</Text>}
                <Text style={styles.heroMeta}>🔐 Авторизовано через Bearer Token</Text>
              </View>

              <View style={styles.heroActions}>
                <TouchableOpacity
                  style={[
                    commonStyles.btnOutlineCyan,
                    { borderRadius: radii.full },
                    session.boosterApplied && { opacity: 0.65 },
                  ]}
                  onPress={onOpenBecomeBooster}
                  disabled={session.boosterApplied}
                >
                  <Text style={commonStyles.btnOutlineCyanText}>
                    {session.boosterApplied ? '⏳ Заявку подано' : '⚡ Стати бустером'}
                  </Text>
                </TouchableOpacity>

                <TouchableOpacity
                  style={[commonStyles.btnDanger, { borderRadius: radii.full }]}
                  onPress={() => {
                    onClose();
                    onLogout();
                  }}
                >
                  <Text style={commonStyles.btnDangerText}>🚪 Вийти з акаунту</Text>
                </TouchableOpacity>
              </View>
            </View>

            {/* Quick Navigation & Wallet */}
            <View style={styles.rowGrid}>
              <View style={[commonStyles.cardCyan, { flex: 1, minWidth: 240 }]}>
                <Text style={styles.cardHeading}>💳 Мій гаманець (/api/v1/wallet/my)</Text>
                <Text style={styles.balanceVal}>
                  {walletBalance !== null ? `$${Number(walletBalance).toFixed(2)}` : '—'}
                </Text>
                <View style={{ flexDirection: 'row', gap: 8, marginTop: 10 }}>
                  <TouchableOpacity style={commonStyles.btnOutlineCyan} onPress={loadProfileData}>
                    <Text style={commonStyles.btnOutlineCyanText}>🔄 Оновити</Text>
                  </TouchableOpacity>
                  <TouchableOpacity
                    style={commonStyles.btnOutline}
                    onPress={handleReapplyBooster}
                    disabled={reapplyingBooster}
                  >
                    <Text style={commonStyles.btnOutlineText}>
                      {reapplyingBooster ? '...' : '📤 Повторна заявка бустера'}
                    </Text>
                  </TouchableOpacity>
                </View>
              </View>

              <View style={[commonStyles.card, { flex: 1, minWidth: 240 }]}>
                <Text style={styles.cardHeading}>🧭 Швидкі переходи</Text>
                <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8, marginTop: 8 }}>
                  <TouchableOpacity
                    style={commonStyles.btnOutlineCyan}
                    onPress={() => {
                      onClose();
                      onNavigate('customer');
                    }}
                  >
                    <Text style={commonStyles.btnOutlineCyanText}>📦 Замовлення клієнта</Text>
                  </TouchableOpacity>
                  <TouchableOpacity
                    style={commonStyles.btnOutlineCyan}
                    onPress={() => {
                      onClose();
                      onNavigate('booster');
                    }}
                  >
                    <Text style={commonStyles.btnOutlineCyanText}>⚡ Біржа бустера</Text>
                  </TouchableOpacity>
                  <TouchableOpacity
                    style={commonStyles.btnOutline}
                    onPress={() => {
                      onClose();
                      onNavigate('admin');
                    }}
                  >
                    <Text style={commonStyles.btnOutlineText}>🛡️ Адмін-панель</Text>
                  </TouchableOpacity>
                </View>
              </View>
            </View>

            {loading && <ActivityIndicator color={colors.cyan} style={{ marginVertical: 12 }} />}

            {/* Platform Accounts */}
            <View style={[commonStyles.card, { marginTop: 16 }]}>
              <Text style={styles.cardHeading}>🖥️ Акаунти ігрових платформ</Text>
              {platformAccounts.length === 0 ? (
                <Text style={styles.emptyText}>Поки що немає привʼязаних платформ (Steam, Riot тощо).</Text>
              ) : (
                <View style={styles.listWrap}>
                  {platformAccounts.map((acc) => (
                    <View key={acc.id} style={styles.listItem}>
                      <Text style={styles.listItemTitle}>{acc.platformName}</Text>
                      <Text style={styles.listItemSub}>ID: {acc.platformAccountId}</Text>
                    </View>
                  ))}
                </View>
              )}

              <Text style={[commonStyles.inputLabel, { marginTop: 12 }]}>Додати акаунт платформи:</Text>
              <View style={styles.chipRow}>
                {platforms.map((p) => (
                  <TouchableOpacity
                    key={p.id}
                    onPress={() => setSelectedPlatformId(p.id)}
                    style={[styles.chip, selectedPlatformId === p.id && styles.chipActive]}
                  >
                    <Text style={[styles.chipText, selectedPlatformId === p.id && styles.chipTextActive]}>
                      {p.name} ({p.code})
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
              <View style={styles.inlineForm}>
                <TextInput
                  style={[commonStyles.input, { flex: 1 }]}
                  placeholder="Напр. SteamID або Riot#TAG"
                  placeholderTextColor={colors.textDim}
                  value={platformAccountIdInput}
                  onChangeText={setPlatformAccountIdInput}
                />
                <TouchableOpacity
                  style={commonStyles.btnPrimary}
                  onPress={handleAddPlatformAccount}
                  disabled={savingPlatformAcc}
                >
                  <Text style={commonStyles.btnPrimaryText}>
                    {savingPlatformAcc ? '...' : '+ Додати'}
                  </Text>
                </TouchableOpacity>
              </View>
            </View>

            {/* Game Accounts */}
            <View style={[commonStyles.card, { marginTop: 16 }]}>
              <Text style={styles.cardHeading}>🎮 Мої ігрові акаунти</Text>
              {gameAccounts.length === 0 ? (
                <Text style={styles.emptyText}>Поки що немає доданих ігрових акаунтів.</Text>
              ) : (
                <View style={styles.listWrap}>
                  {gameAccounts.map((ga) => (
                    <View key={ga.id} style={styles.listItem}>
                      <Text style={styles.listItemTitle}>{ga.gameName}</Text>
                      <Text style={styles.listItemSub}>
                        Рейтинг: {ga.ratingValue} {ga.ratingUnit}
                      </Text>
                    </View>
                  ))}
                </View>
              )}

              <Text style={[commonStyles.inputLabel, { marginTop: 12 }]}>Привʼязати гру до платформи:</Text>
              <View style={styles.chipRow}>
                {platformAccounts.map((pa) => (
                  <TouchableOpacity
                    key={pa.id}
                    onPress={() => setSelectedPlatformAccGuid(pa.id)}
                    style={[styles.chip, selectedPlatformAccGuid === pa.id && styles.chipActive]}
                  >
                    <Text style={[styles.chipText, selectedPlatformAccGuid === pa.id && styles.chipTextActive]}>
                      {pa.platformName}: {pa.platformAccountId}
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
              <View style={styles.chipRow}>
                {games.map((g) => (
                  <TouchableOpacity
                    key={g.id}
                    onPress={() => setSelectedGameId(g.id)}
                    style={[styles.chip, selectedGameId === g.id && styles.chipActive]}
                  >
                    <Text style={[styles.chipText, selectedGameId === g.id && styles.chipTextActive]}>
                      {g.name}
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
              <View style={styles.inlineForm}>
                <TextInput
                  style={[commonStyles.input, { flex: 1 }]}
                  placeholder="Поточний рейтинг (MMR / ELO)"
                  placeholderTextColor={colors.textDim}
                  keyboardType="numeric"
                  value={gameRatingInput}
                  onChangeText={setGameRatingInput}
                />
                <TouchableOpacity
                  style={commonStyles.btnPrimary}
                  onPress={handleAddGameAccount}
                  disabled={savingGameAcc}
                >
                  <Text style={commonStyles.btnPrimaryText}>
                    {savingGameAcc ? '...' : '+ Привʼязати гру'}
                  </Text>
                </TouchableOpacity>
              </View>
            </View>
          </ScrollView>
        </View>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  scrollBody: {
    padding: 20,
  },
  heroCard: {
    backgroundColor: 'rgba(0, 240, 255, 0.05)',
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.md,
    padding: 16,
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    gap: 14,
    marginBottom: 16,
  },
  avatarBox: {
    width: 60,
    height: 60,
    borderRadius: 30,
    backgroundColor: colors.cyanSoft,
    borderWidth: 2,
    borderColor: colors.cyan,
    alignItems: 'center',
    justifyContent: 'center',
  },
  avatarText: {
    color: colors.cyan,
    fontSize: 24,
    fontWeight: '900',
  },
  heroName: {
    color: colors.text,
    fontSize: 19,
    fontWeight: '800',
  },
  heroEmail: {
    color: colors.textMuted,
    fontSize: 13,
    marginTop: 2,
  },
  heroMeta: {
    color: colors.textDim,
    fontSize: 11,
    marginTop: 4,
  },
  heroActions: {
    marginLeft: 'auto',
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    justifyContent: 'flex-end',
  },
  rowGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 14,
  },
  cardHeading: {
    color: colors.cyan,
    fontSize: 15,
    fontWeight: '800',
    marginBottom: 6,
  },
  balanceVal: {
    color: colors.green,
    fontSize: 28,
    fontWeight: '900',
  },
  emptyText: {
    color: colors.textMuted,
    fontSize: 13,
  },
  listWrap: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginTop: 6,
  },
  listItem: {
    backgroundColor: 'rgba(255,255,255,0.04)',
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.sm,
    paddingHorizontal: 12,
    paddingVertical: 8,
  },
  listItemTitle: {
    color: colors.text,
    fontWeight: '700',
    fontSize: 13,
  },
  listItemSub: {
    color: colors.textMuted,
    fontSize: 12,
  },
  chipRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginBottom: 10,
  },
  chip: {
    paddingHorizontal: 10,
    paddingVertical: 6,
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
    fontWeight: '700',
  },
  inlineForm: {
    flexDirection: 'row',
    gap: 8,
    alignItems: 'center',
  },
});
