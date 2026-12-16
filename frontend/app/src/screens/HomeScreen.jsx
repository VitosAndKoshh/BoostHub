import React, { useState, useEffect, useMemo } from 'react';
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  ActivityIndicator,
  StyleSheet,
} from 'react-native';
import { colors, radii, commonStyles } from '../theme';
import {
  CALCULATOR_GAMES,
  SEARCH_CATALOG_ITEMS,
  STATIC_REVIEWS,
} from '../data/catalogData';
import { api, normalizePagedResponse } from '../api/client';

const TICKER_GAMES = [
  { id: 'gta5', name: 'Grand Theft Auto V' },
  { id: 'wow', name: 'World of Warcraft' },
  { id: 'apex', name: 'Apex Legends' },
  { id: 'rocket_league', name: 'Rocket League' },
  { id: 'dota2', name: 'Dota 2' },
  { id: 'cs2_faceit', name: 'Counter-Strike 2' },
  { id: 'valorant', name: 'Valorant' },
  { id: 'lol', name: 'League of Legends' },
];

export default function HomeScreen({
  t,
  session,
  selectedCalcGameId,
  onSelectCalcGame,
  onOpenAuth,
  onNavigateSearch,
  onNavigateCustomer,
  onNotify,
}) {
  const [searchQuery, setSearchQuery] = useState('');
  const [dropdownOpen, setDropdownOpen] = useState(false);

  const [backendGames, setBackendGames] = useState([]);
  const [selectedBackendGameId, setSelectedBackendGameId] = useState('');

  const activePreset = useMemo(
    () => CALCULATOR_GAMES.find((g) => g.id === selectedCalcGameId) || CALCULATOR_GAMES[0],
    [selectedCalcGameId]
  );

  const [currentRankId, setCurrentRankId] = useState(activePreset.ranks[3]?.id || activePreset.ranks[0].id);
  const [targetRankId, setTargetRankId] = useState(activePreset.ranks[4]?.id || activePreset.ranks[1].id);
  const [currentElo, setCurrentElo] = useState(activePreset.ranks[3]?.defaultElo || 2550);
  const [targetElo, setTargetElo] = useState(activePreset.ranks[4]?.defaultElo || 3300);

  const [optDuo, setOptDuo] = useState(false);
  const [optStream, setOptStream] = useState(false);
  const [optPriority, setOptPriority] = useState(false);
  const [optOffline, setOptOffline] = useState(true);
  const [customAmount, setCustomAmount] = useState('');
  const [durationHours, setDurationHours] = useState('24');
  const [description, setDescription] = useState('');
  const [submittingRequest, setSubmittingRequest] = useState(false);

  useEffect(() => {
    api
      .getGames(1, 50)
      .then((res) => {
        const items = normalizePagedResponse(res).items;
        setBackendGames(items);
        if (items.length > 0) {
          setSelectedBackendGameId((prev) => prev || items[0].id);
        }
      })
      .catch(() => {
        // Public catalog may still work offline with presets
      });
  }, []);

  useEffect(() => {
    const startIdx = Math.min(2, activePreset.ranks.length - 2);
    const endIdx = Math.min(startIdx + 1, activePreset.ranks.length - 1);
    setCurrentRankId(activePreset.ranks[startIdx].id);
    setTargetRankId(activePreset.ranks[endIdx].id);
    setCurrentElo(activePreset.ranks[startIdx].defaultElo);
    setTargetElo(activePreset.ranks[endIdx].defaultElo);

    if (backendGames.length > 0) {
      const lowerPreset = activePreset.name.toLowerCase();
      const matched = backendGames.find(
        (bg) =>
          bg.name?.toLowerCase().includes(lowerPreset.split(' ')[0]) ||
          lowerPreset.includes(bg.name?.toLowerCase() || '')
      );
      if (matched) setSelectedBackendGameId(matched.id);
    }
  }, [activePreset, backendGames]);

  const calculatedPriceUSD = useMemo(() => {
    const diff = Math.max(50, targetElo - currentElo);
    let base = Math.max(8, (diff / 100) * activePreset.ratePer100);
    if (optDuo) base *= 1.4;
    if (optPriority) base *= 1.25;
    if (optStream) base += 5;
    return Math.round(base);
  }, [currentElo, targetElo, activePreset, optDuo, optPriority, optStream]);

  const effectiveAmountUSD = useMemo(() => {
    const parsed = parseFloat(customAmount);
    return !isNaN(parsed) && parsed > 0 ? parsed : calculatedPriceUSD;
  }, [customAmount, calculatedPriceUSD]);

  const searchMatches = useMemo(() => {
    const q = searchQuery.trim().toLowerCase();
    if (!q) return SEARCH_CATALOG_ITEMS.slice(0, 6);
    return SEARCH_CATALOG_ITEMS.filter(
      (item) =>
        item.title.toLowerCase().includes(q) ||
        item.gameName.toLowerCase().includes(q) ||
        item.desc.toLowerCase().includes(q)
    ).slice(0, 6);
  }, [searchQuery]);

  const handleSelectCurrentRank = (rank) => {
    setCurrentRankId(rank.id);
    setCurrentElo(rank.defaultElo);
    if (targetElo <= rank.defaultElo) {
      const next = activePreset.ranks.find((r) => r.value > rank.value);
      if (next) {
        setTargetRankId(next.id);
        setTargetElo(next.defaultElo);
      } else {
        setTargetElo(rank.defaultElo + activePreset.eloStep);
      }
    }
  };

  const handleSelectTargetRank = (rank) => {
    if (rank.defaultElo <= currentElo) {
      onNotify?.({
        title: 'Увага',
        message: 'Кінцевий ранг повинен бути вищим за початковий!',
        type: 'warning',
      });
      return;
    }
    setTargetRankId(rank.id);
    setTargetElo(rank.defaultElo);
  };

  const handleCreateBoostRequest = async () => {
    if (!session.isAuthenticated) {
      onNotify?.({
        title: '🔒 Потрібна авторизація',
        message: 'Щоб створити заявку на буст, увійдіть або зареєструйтеся.',
        type: 'info',
      });
      onOpenAuth('register');
      return;
    }

    const gameGuid = selectedBackendGameId || backendGames[0]?.id;
    if (!gameGuid) {
      onNotify?.({
        title: 'Немає ігор у базі',
        message: 'Додайте хоча б одну гру на бекенді (в адмін-панелі), щоб створити заявку.',
        type: 'warning',
      });
      return;
    }

    if (targetElo <= currentElo) {
      onNotify?.({
        title: 'Помилка рейтингу',
        message: 'Бажаний рейтинг має бути більшим за початковий.',
        type: 'warning',
      });
      return;
    }

    const hours = Math.max(1, parseInt(durationHours, 10) || 24);
    const optionsSummary = [
      optDuo ? 'Duo Queue' : 'Solo',
      optStream ? 'Stream' : null,
      optPriority ? 'VIP Express' : null,
      optOffline ? 'Offline VPN' : null,
    ]
      .filter(Boolean)
      .join(', ');

    const finalDescription =
      description.trim() ||
      `${activePreset.name}: ${currentElo} -> ${targetElo} (${optionsSummary})`;

    setSubmittingRequest(true);
    try {
      await api.createBoostRequest({
        gameId: gameGuid,
        amount: effectiveAmountUSD,
        currentRating: currentElo,
        targetRating: targetElo,
        description: finalDescription,
        maxCompletionDurationHours: hours,
      });

      onNotify?.({
        title: 'Заявку створено! 🚀',
        message: 'Ваш Boost Request опубліковано. Переглядайте офери від бустерів у кабінеті клієнта.',
        type: 'success',
      });
      setDescription('');
      onNavigateCustomer();
    } catch (err) {
      onNotify?.({
        title: 'Помилка створення заявки',
        message: err.message,
        type: 'warning',
      });
    } finally {
      setSubmittingRequest(false);
    }
  };

  return (
    <View style={styles.page}>
      {/* Hero Section */}
      <View style={styles.hero}>
        <Text style={styles.heroYellow}>{t('hero_line_1')}</Text>
        <Text style={styles.heroWhite}>{t('hero_line_2')}</Text>

        {/* Ticker */}
        <View style={styles.tickerWrap}>
          {TICKER_GAMES.map((item) => (
            <TouchableOpacity
              key={item.id}
              style={[
                styles.tickerPill,
                selectedCalcGameId === item.id && styles.tickerPillActive,
              ]}
              onPress={() => onSelectCalcGame(item.id)}
            >
              <Text
                style={[
                  styles.tickerText,
                  selectedCalcGameId === item.id && styles.tickerTextActive,
                ]}
              >
                {item.name}
              </Text>
            </TouchableOpacity>
          ))}
        </View>

        <Text style={styles.subline}>{t('hero_subline')}</Text>

        {/* Hero Search Box */}
        <View style={styles.searchWrap}>
          <View style={styles.searchBox}>
            <Text style={styles.searchIcon}>🔍</Text>
            <TextInput
              style={styles.searchInput}
              placeholder={t('hero_search_ph')}
              placeholderTextColor={colors.textDim}
              value={searchQuery}
              onChangeText={(val) => {
                setSearchQuery(val);
                setDropdownOpen(true);
              }}
              onFocus={() => setDropdownOpen(true)}
            />
            <TouchableOpacity
              style={commonStyles.btnPrimary}
              onPress={() => {
                setDropdownOpen(false);
                onNavigateSearch(searchQuery);
              }}
            >
              <Text style={commonStyles.btnPrimaryText}>{t('hero_search_btn')} ➔</Text>
            </TouchableOpacity>
          </View>

          {dropdownOpen && (
            <View style={styles.dropdown}>
              {searchMatches.length === 0 ? (
                <Text style={styles.dropdownEmpty}>Нічого не знайдено за «{searchQuery}»</Text>
              ) : (
                searchMatches.map((item) => (
                  <TouchableOpacity
                    key={item.id}
                    style={styles.dropdownItem}
                    onPress={() => {
                      setDropdownOpen(false);
                      onSelectCalcGame(item.calcGame);
                    }}
                  >
                    <Text style={{ fontSize: 18 }}>{item.icon}</Text>
                    <View style={{ flex: 1 }}>
                      <Text style={styles.dropdownTitle}>{item.title}</Text>
                      <Text style={styles.dropdownMeta}>
                        {item.gameName} • {item.priceUSD} ({item.priceUAH})
                      </Text>
                    </View>
                  </TouchableOpacity>
                ))
              )}
              <TouchableOpacity
                style={styles.dropdownFooter}
                onPress={() => {
                  setDropdownOpen(false);
                  onNavigateSearch(searchQuery);
                }}
              >
                <Text style={styles.dropdownFooterText}>🔎 Відкрити всі результати пошуку ➔</Text>
              </TouchableOpacity>
            </View>
          )}
        </View>

        {/* Platform Stats */}
        <View style={styles.statsGrid}>
          {[
            [t('hero_stat_1_val'), t('hero_stat_1_lbl')],
            [t('hero_stat_2_val'), t('hero_stat_2_lbl')],
            [t('hero_stat_3_val'), t('hero_stat_3_lbl')],
            [t('hero_stat_4_val'), t('hero_stat_4_lbl')],
          ].map(([val, lbl]) => (
            <View key={lbl} style={styles.statCard}>
              <Text style={styles.statVal}>{val}</Text>
              <Text style={styles.statLbl}>{lbl}</Text>
            </View>
          ))}
        </View>
      </View>

      {/* Calculator & Boost Request Section */}
      <View style={styles.section}>
        <Text style={styles.sectionTitle}>{t('calc_title')}</Text>
        <Text style={styles.sectionSub}>{t('calc_subtitle')}</Text>

        {!session.isAuthenticated ? (
          <View style={[commonStyles.cardCyan, styles.lockedBox]}>
            <Text style={styles.lockedTitle}>🔒 Калькулятор і створення заявок доступні після входу</Text>
            <Text style={styles.lockedSub}>
              Увійдіть або зареєструйтеся за 10 секунд, щоб розрахувати ціну та опублікувати Boost Request.
            </Text>
            <View style={{ flexDirection: 'row', gap: 10, marginTop: 14 }}>
              <TouchableOpacity style={commonStyles.btnPrimary} onPress={() => onOpenAuth('register')}>
                <Text style={commonStyles.btnPrimaryText}>✨ Реєстрація</Text>
              </TouchableOpacity>
              <TouchableOpacity style={commonStyles.btnOutlineCyan} onPress={() => onOpenAuth('login')}>
                <Text style={commonStyles.btnOutlineCyanText}>🔑 Увійти</Text>
              </TouchableOpacity>
            </View>
          </View>
        ) : (
          <View>
            {/* Preset Game Tabs */}
            <View style={styles.tabsRow}>
              {CALCULATOR_GAMES.map((game) => {
                const active = game.id === activePreset.id;
                return (
                  <TouchableOpacity
                    key={game.id}
                    style={[styles.calcTab, active && styles.calcTabActive]}
                    onPress={() => onSelectCalcGame(game.id)}
                  >
                    <Text style={{ fontSize: 16 }}>{game.icon}</Text>
                    <Text style={[styles.calcTabName, active && { color: colors.cyan }]}>
                      {game.name}
                    </Text>
                    <View style={commonStyles.badge}>
                      <Text style={commonStyles.badgeText}>{game.tag}</Text>
                    </View>
                  </TouchableOpacity>
                );
              })}
            </View>

            {/* Backend Game Binding */}
            {backendGames.length > 0 && (
              <View style={[commonStyles.card, { marginBottom: 14 }]}>
                <Text style={commonStyles.inputLabel}>Гра з каталогу бекенду (/api/v1/games):</Text>
                <View style={styles.chipWrap}>
                  {backendGames.map((bg) => (
                    <TouchableOpacity
                      key={bg.id}
                      style={[
                        styles.rankPill,
                        selectedBackendGameId === bg.id && styles.rankPillActive,
                      ]}
                      onPress={() => setSelectedBackendGameId(bg.id)}
                    >
                      <Text
                        style={[
                          styles.rankPillText,
                          selectedBackendGameId === bg.id && styles.rankPillTextActive,
                        ]}
                      >
                        {bg.name}
                      </Text>
                    </TouchableOpacity>
                  ))}
                </View>
              </View>
            )}

            {/* Start / Target Rank Dual Cards */}
            <View style={styles.dualGrid}>
              {/* Current Rank */}
              <View style={[commonStyles.card, styles.rankCard]}>
                <Text style={styles.rankCardSub}>{t('calc_current_rank')}</Text>
                <Text style={styles.rankCardTitle}>
                  {activePreset.ranks.find((r) => r.id === currentRankId)?.name || activePreset.ranks[0].name}
                </Text>
                <View style={styles.chipWrap}>
                  {activePreset.ranks.map((r) => (
                    <TouchableOpacity
                      key={r.id}
                      style={[styles.rankPill, currentRankId === r.id && styles.rankPillActive]}
                      onPress={() => handleSelectCurrentRank(r)}
                    >
                      <Text
                        style={[
                          styles.rankPillText,
                          currentRankId === r.id && styles.rankPillTextActive,
                        ]}
                      >
                        {r.name}
                      </Text>
                    </TouchableOpacity>
                  ))}
                </View>

                <View style={styles.stepperRow}>
                  <TouchableOpacity
                    style={styles.stepBtn}
                    onPress={() => setCurrentElo((v) => Math.max(1, v - activePreset.eloStep))}
                  >
                    <Text style={styles.stepBtnText}>−</Text>
                  </TouchableOpacity>
                  <TextInput
                    style={[commonStyles.input, styles.eloInput]}
                    keyboardType="numeric"
                    value={String(currentElo)}
                    onChangeText={(v) => {
                      const n = parseInt(v, 10);
                      if (!isNaN(n)) setCurrentElo(n);
                    }}
                  />
                  <TouchableOpacity
                    style={styles.stepBtn}
                    onPress={() =>
                      setCurrentElo((v) => Math.min(targetElo - 1, v + activePreset.eloStep))
                    }
                  >
                    <Text style={styles.stepBtnText}>+</Text>
                  </TouchableOpacity>
                </View>
              </View>

              {/* Target Rank */}
              <View style={[commonStyles.card, styles.rankCard]}>
                <Text style={styles.rankCardSub}>{t('calc_target_rank')}</Text>
                <Text style={styles.rankCardTitle}>
                  {activePreset.ranks.find((r) => r.id === targetRankId)?.name ||
                    activePreset.ranks[activePreset.ranks.length - 1].name}
                </Text>
                <View style={styles.chipWrap}>
                  {activePreset.ranks.map((r) => (
                    <TouchableOpacity
                      key={r.id}
                      style={[styles.rankPill, targetRankId === r.id && styles.rankPillActive]}
                      onPress={() => handleSelectTargetRank(r)}
                    >
                      <Text
                        style={[
                          styles.rankPillText,
                          targetRankId === r.id && styles.rankPillTextActive,
                        ]}
                      >
                        {r.name}
                      </Text>
                    </TouchableOpacity>
                  ))}
                </View>

                <View style={styles.stepperRow}>
                  <TouchableOpacity
                    style={styles.stepBtn}
                    onPress={() =>
                      setTargetElo((v) => Math.max(currentElo + 1, v - activePreset.eloStep))
                    }
                  >
                    <Text style={styles.stepBtnText}>−</Text>
                  </TouchableOpacity>
                  <TextInput
                    style={[commonStyles.input, styles.eloInput]}
                    keyboardType="numeric"
                    value={String(targetElo)}
                    onChangeText={(v) => {
                      const n = parseInt(v, 10);
                      if (!isNaN(n)) setTargetElo(n);
                    }}
                  />
                  <TouchableOpacity
                    style={styles.stepBtn}
                    onPress={() => setTargetElo((v) => v + activePreset.eloStep)}
                  >
                    <Text style={styles.stepBtnText}>+</Text>
                  </TouchableOpacity>
                </View>
              </View>
            </View>

            {/* Options & Summary */}
            <View style={styles.dualGrid}>
              <View style={[commonStyles.card, styles.rankCard]}>
                <Text style={styles.blockTitle}>{t('calc_extra_options')}</Text>
                {[
                  [optDuo, () => setOptDuo(!optDuo), t('calc_opt_duo')],
                  [optStream, () => setOptStream(!optStream), t('calc_opt_stream')],
                  [optPriority, () => setOptPriority(!optPriority), t('calc_opt_priority')],
                  [optOffline, () => setOptOffline(!optOffline), t('calc_opt_offline')],
                ].map(([checked, toggle, label]) => (
                  <TouchableOpacity key={label} style={styles.checkRow} onPress={toggle}>
                    <View style={[styles.checkbox, checked && styles.checkboxChecked]}>
                      {checked && <Text style={styles.checkboxMark}>✓</Text>}
                    </View>
                    <Text style={styles.checkLabel}>{label}</Text>
                  </TouchableOpacity>
                ))}

                <View style={{ marginTop: 10 }}>
                  <Text style={commonStyles.inputLabel}>Коментар до заявки (Description):</Text>
                  <TextInput
                    style={commonStyles.input}
                    placeholder="Напр. грати ввечері, без токсичності в чаті..."
                    placeholderTextColor={colors.textDim}
                    value={description}
                    onChangeText={setDescription}
                  />
                </View>
              </View>

              <View style={[commonStyles.cardCyan, styles.rankCard]}>
                <Text style={styles.blockTitle}>{t('calc_summary_title')}</Text>
                <View style={styles.summaryRow}>
                  <Text style={styles.summaryLbl}>Рейтинг:</Text>
                  <Text style={styles.summaryVal}>
                    {currentElo} ➔ {targetElo}
                  </Text>
                </View>
                <View style={styles.summaryRow}>
                  <Text style={styles.summaryLbl}>{t('calc_summary_time')}</Text>
                  <TextInput
                    style={[commonStyles.input, { width: 90, paddingVertical: 6, textAlign: 'center' }]}
                    keyboardType="numeric"
                    value={durationHours}
                    onChangeText={setDurationHours}
                  />
                </View>
                <View style={styles.summaryRow}>
                  <Text style={styles.summaryLbl}>{t('calc_summary_price')}</Text>
                  <Text style={styles.priceBig}>${effectiveAmountUSD}</Text>
                </View>

                <View style={{ marginBottom: 14 }}>
                  <Text style={commonStyles.inputLabel}>Своя сума ($) (необовʼязково):</Text>
                  <TextInput
                    style={commonStyles.input}
                    keyboardType="numeric"
                    placeholder={`Авто: $${calculatedPriceUSD}`}
                    placeholderTextColor={colors.textDim}
                    value={customAmount}
                    onChangeText={setCustomAmount}
                  />
                </View>

                <TouchableOpacity
                  style={[commonStyles.btnPrimary, { opacity: submittingRequest ? 0.7 : 1 }]}
                  onPress={handleCreateBoostRequest}
                  disabled={submittingRequest}
                >
                  {submittingRequest ? (
                    <ActivityIndicator color="#041018" />
                  ) : (
                    <Text style={commonStyles.btnPrimaryText}>{t('calc_btn_submit')}</Text>
                  )}
                </TouchableOpacity>
              </View>
            </View>
          </View>
        )}
      </View>

      {/* Guarantees */}
      <View style={styles.section}>
        <Text style={styles.sectionTitle}>{t('features_title')}</Text>
        <View style={styles.cardsGrid}>
          {[
            ['🛡️', t('feat_1_title'), t('feat_1_desc')],
            ['👑', t('feat_2_title'), t('feat_2_desc')],
            ['⚡', t('feat_3_title'), t('feat_3_desc')],
            ['💰', t('feat_4_title'), t('feat_4_desc')],
          ].map(([icon, title, desc]) => (
            <View key={title} style={[commonStyles.card, styles.featureCard]}>
              <Text style={styles.featureIcon}>{icon}</Text>
              <Text style={styles.featureTitle}>{title}</Text>
              <Text style={styles.featureDesc}>{desc}</Text>
            </View>
          ))}
        </View>
      </View>

      {/* Reviews */}
      <View style={styles.section}>
        <Text style={styles.sectionTitle}>{t('reviews_title')}</Text>
        <Text style={styles.sectionSub}>{t('reviews_subtitle')}</Text>
        <View style={styles.cardsGrid}>
          {STATIC_REVIEWS.map((rev) => (
            <View key={rev.id} style={[commonStyles.card, styles.featureCard]}>
              <View style={styles.reviewHeader}>
                <Text style={styles.featureTitle}>{rev.author}</Text>
                <Text style={{ color: colors.gold, fontWeight: '800' }}>⭐ {rev.rating}</Text>
              </View>
              <Text style={[styles.summaryLbl, { color: colors.cyan, marginBottom: 6 }]}>
                {rev.game}
              </Text>
              <Text style={styles.featureDesc}>{rev.text}</Text>
            </View>
          ))}
        </View>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  page: {
    maxWidth: 1280,
    width: '100%',
    marginHorizontal: 'auto',
    paddingHorizontal: 16,
    paddingBottom: 60,
  },
  hero: {
    alignItems: 'center',
    paddingTop: 42,
    paddingBottom: 32,
  },
  heroYellow: {
    color: colors.gold,
    fontSize: 38,
    fontWeight: '900',
    textAlign: 'center',
  },
  heroWhite: {
    color: colors.text,
    fontSize: 34,
    fontWeight: '900',
    textAlign: 'center',
    marginBottom: 20,
  },
  tickerWrap: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'center',
    gap: 8,
    marginBottom: 16,
  },
  tickerPill: {
    paddingHorizontal: 14,
    paddingVertical: 7,
    borderRadius: radii.full,
    backgroundColor: 'rgba(255,255,255,0.05)',
    borderWidth: 1,
    borderColor: colors.border,
  },
  tickerPillActive: {
    backgroundColor: colors.cyanSoft,
    borderColor: colors.borderCyan,
  },
  tickerText: {
    color: colors.textMuted,
    fontSize: 12,
    fontWeight: '700',
  },
  tickerTextActive: {
    color: colors.cyan,
  },
  subline: {
    color: colors.textMuted,
    fontSize: 15,
    marginBottom: 18,
  },
  searchWrap: {
    width: '100%',
    maxWidth: 720,
    zIndex: 30,
  },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: colors.bgCard,
    borderWidth: 1,
    borderColor: colors.borderCyan,
    borderRadius: radii.md,
    padding: 6,
    gap: 8,
  },
  searchIcon: {
    fontSize: 16,
    marginLeft: 8,
  },
  searchInput: {
    flex: 1,
    color: colors.text,
    fontSize: 14,
    paddingVertical: 8,
    outlineStyle: 'none',
  },
  dropdown: {
    marginTop: 8,
    backgroundColor: colors.bgModal,
    borderWidth: 1,
    borderColor: colors.borderCyan,
    borderRadius: radii.md,
    padding: 10,
    gap: 6,
  },
  dropdownEmpty: {
    color: colors.textMuted,
    textAlign: 'center',
    padding: 14,
    fontSize: 13,
  },
  dropdownItem: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 10,
    padding: 10,
    borderRadius: radii.sm,
    backgroundColor: 'rgba(255,255,255,0.03)',
  },
  dropdownTitle: {
    color: colors.text,
    fontWeight: '700',
    fontSize: 13,
  },
  dropdownMeta: {
    color: colors.textMuted,
    fontSize: 12,
  },
  dropdownFooter: {
    paddingTop: 8,
    borderTopWidth: 1,
    borderTopColor: colors.border,
    alignItems: 'center',
  },
  dropdownFooterText: {
    color: colors.cyan,
    fontWeight: '700',
    fontSize: 13,
  },
  statsGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'center',
    gap: 12,
    marginTop: 26,
    width: '100%',
  },
  statCard: {
    flex: 1,
    minWidth: 170,
    maxWidth: 260,
    backgroundColor: colors.bgCard,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.md,
    padding: 16,
    alignItems: 'center',
  },
  statVal: {
    color: colors.cyan,
    fontSize: 22,
    fontWeight: '900',
  },
  statLbl: {
    color: colors.textMuted,
    fontSize: 12,
    marginTop: 4,
    textAlign: 'center',
  },
  section: {
    marginTop: 34,
  },
  sectionTitle: {
    color: colors.text,
    fontSize: 24,
    fontWeight: '900',
    textAlign: 'center',
    marginBottom: 8,
  },
  sectionSub: {
    color: colors.textMuted,
    fontSize: 14,
    textAlign: 'center',
    marginBottom: 20,
  },
  lockedBox: {
    alignItems: 'center',
    paddingVertical: 28,
  },
  lockedTitle: {
    color: colors.text,
    fontSize: 17,
    fontWeight: '800',
    textAlign: 'center',
  },
  lockedSub: {
    color: colors.textMuted,
    fontSize: 13,
    textAlign: 'center',
    marginTop: 6,
    maxWidth: 520,
  },
  tabsRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 10,
    marginBottom: 14,
  },
  calcTab: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    backgroundColor: colors.bgCard,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.md,
    paddingHorizontal: 14,
    paddingVertical: 10,
  },
  calcTabActive: {
    borderColor: colors.borderCyan,
    backgroundColor: colors.cyanSoft,
  },
  calcTabName: {
    color: colors.text,
    fontWeight: '700',
    fontSize: 14,
  },
  dualGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 14,
    marginBottom: 14,
  },
  rankCard: {
    flex: 1,
    minWidth: 290,
  },
  rankCardSub: {
    color: colors.textMuted,
    fontSize: 12,
    fontWeight: '600',
  },
  rankCardTitle: {
    color: colors.cyan,
    fontSize: 20,
    fontWeight: '900',
    marginBottom: 12,
  },
  chipWrap: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginBottom: 14,
  },
  rankPill: {
    paddingHorizontal: 10,
    paddingVertical: 6,
    borderRadius: radii.sm,
    backgroundColor: 'rgba(255,255,255,0.04)',
    borderWidth: 1,
    borderColor: colors.border,
  },
  rankPillActive: {
    backgroundColor: colors.cyanSoft,
    borderColor: colors.borderCyan,
  },
  rankPillText: {
    color: colors.textMuted,
    fontSize: 12,
    fontWeight: '600',
  },
  rankPillTextActive: {
    color: colors.cyan,
    fontWeight: '700',
  },
  stepperRow: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
  },
  stepBtn: {
    width: 40,
    height: 40,
    borderRadius: radii.sm,
    backgroundColor: colors.bgElevated,
    borderWidth: 1,
    borderColor: colors.border,
    alignItems: 'center',
    justifyContent: 'center',
  },
  stepBtnText: {
    color: colors.text,
    fontSize: 18,
    fontWeight: '800',
  },
  eloInput: {
    flex: 1,
    textAlign: 'center',
    fontWeight: '800',
  },
  blockTitle: {
    color: colors.text,
    fontSize: 16,
    fontWeight: '800',
    marginBottom: 12,
  },
  checkRow: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 10,
    marginBottom: 10,
  },
  checkbox: {
    width: 20,
    height: 20,
    borderRadius: 5,
    borderWidth: 1,
    borderColor: colors.borderCyan,
    alignItems: 'center',
    justifyContent: 'center',
  },
  checkboxChecked: {
    backgroundColor: colors.cyan,
  },
  checkboxMark: {
    color: '#041018',
    fontWeight: '900',
    fontSize: 12,
  },
  checkLabel: {
    color: colors.text,
    fontSize: 13,
    flexShrink: 1,
  },
  summaryRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 10,
  },
  summaryLbl: {
    color: colors.textMuted,
    fontSize: 13,
  },
  summaryVal: {
    color: colors.cyan,
    fontSize: 15,
    fontWeight: '800',
  },
  priceBig: {
    color: colors.green,
    fontSize: 28,
    fontWeight: '900',
  },
  cardsGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 14,
  },
  featureCard: {
    flex: 1,
    minWidth: 240,
  },
  featureIcon: {
    fontSize: 26,
    marginBottom: 8,
  },
  featureTitle: {
    color: colors.text,
    fontSize: 16,
    fontWeight: '800',
    marginBottom: 4,
  },
  featureDesc: {
    color: colors.textMuted,
    fontSize: 13,
    lineHeight: 19,
  },
  reviewHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 4,
  },
});
