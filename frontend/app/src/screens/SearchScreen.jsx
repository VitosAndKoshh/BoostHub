import React, { useState, useMemo } from 'react';
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
} from 'react-native';
import { colors, radii, commonStyles } from '../theme';
import { SEARCH_CATALOG_ITEMS } from '../data/catalogData';

const FILTER_CHIPS = [
  { id: 'all', label: 'Усі дисципліни' },
  { id: 'cs2_faceit', label: '💣 CS2 Faceit & Premier' },
  { id: 'dota2', label: '🛡️ Dota 2' },
  { id: 'valorant', label: '🎯 Valorant' },
  { id: 'lol', label: '⚔️ League of Legends' },
  { id: 'apex', label: '🔥 Apex Legends' },
  { id: 'gta5', label: '🚗 GTA V' },
  { id: 'wow', label: '🏰 World of Warcraft' },
];

const ITEMS_PER_PAGE = 6;

export default function SearchScreen({
  t,
  initialQuery = '',
  onBackHome,
  onSelectService,
}) {
  const [query, setQuery] = useState(initialQuery);
  const [selectedGame, setSelectedGame] = useState('all');
  const [page, setPage] = useState(1);

  const filteredItems = useMemo(() => {
    const q = query.trim().toLowerCase();
    return SEARCH_CATALOG_ITEMS.filter((item) => {
      if (selectedGame !== 'all' && item.gameId !== selectedGame) return false;
      if (!q) return true;
      return (
        item.title.toLowerCase().includes(q) ||
        item.gameName.toLowerCase().includes(q) ||
        item.desc.toLowerCase().includes(q) ||
        item.badge.toLowerCase().includes(q)
      );
    });
  }, [query, selectedGame]);

  const totalPages = Math.max(1, Math.ceil(filteredItems.length / ITEMS_PER_PAGE));
  const safePage = Math.min(page, totalPages);
  const visibleItems = filteredItems.slice(
    (safePage - 1) * ITEMS_PER_PAGE,
    safePage * ITEMS_PER_PAGE
  );

  return (
    <View style={styles.page}>
      <View style={styles.headerRow}>
        <Text style={styles.title}>🔍 {t('search_title')}</Text>
        <TouchableOpacity style={commonStyles.btnOutlineCyan} onPress={onBackHome}>
          <Text style={commonStyles.btnOutlineCyanText}>{t('search_back')}</Text>
        </TouchableOpacity>
      </View>

      <View style={[commonStyles.card, { marginBottom: 16 }]}>
        <View style={styles.searchBar}>
          <Text style={{ fontSize: 16 }}>🔍</Text>
          <TextInput
            style={[commonStyles.input, { flex: 1 }]}
            placeholder={t('search_ph')}
            placeholderTextColor={colors.textDim}
            value={query}
            onChangeText={(val) => {
              setQuery(val);
              setPage(1);
            }}
          />
        </View>

        <View style={styles.chipsRow}>
          {FILTER_CHIPS.map((chip) => {
            const active = selectedGame === chip.id;
            return (
              <TouchableOpacity
                key={chip.id}
                style={[styles.chip, active && styles.chipActive]}
                onPress={() => {
                  setSelectedGame(chip.id);
                  setPage(1);
                }}
              >
                <Text style={[styles.chipText, active && styles.chipTextActive]}>
                  {chip.label}
                </Text>
              </TouchableOpacity>
            );
          })}
        </View>

        <View style={styles.statsLine}>
          <Text style={styles.statsText}>Знайдено послуг: {filteredItems.length}</Text>
          <Text style={styles.statsText}>
            Сторінка {safePage} з {totalPages}
          </Text>
        </View>
      </View>

      {visibleItems.length === 0 ? (
        <View style={[commonStyles.card, { alignItems: 'center', paddingVertical: 32 }]}>
          <Text style={{ color: colors.textMuted, fontSize: 15 }}>
            За вашим запитом послуг не знайдено.
          </Text>
        </View>
      ) : (
        <View style={styles.grid}>
          {visibleItems.map((item) => (
            <View key={item.id} style={[commonStyles.card, styles.itemCard]}>
              <View style={styles.cardTop}>
                <Text style={{ fontSize: 22 }}>{item.icon}</Text>
                <View style={commonStyles.badge}>
                  <Text style={commonStyles.badgeText}>{item.badge}</Text>
                </View>
              </View>
              <Text style={styles.gameLabel}>{item.gameName}</Text>
              <Text style={styles.itemTitle}>{item.title}</Text>
              <Text style={styles.itemDesc}>{item.desc}</Text>
              <View style={styles.cardFooter}>
                <View>
                  <Text style={styles.priceUsd}>{item.priceUSD}</Text>
                  <Text style={styles.priceUah}>{item.priceUAH}</Text>
                </View>
                <TouchableOpacity
                  style={commonStyles.btnPrimary}
                  onPress={() => onSelectService(item.calcGame)}
                >
                  <Text style={commonStyles.btnPrimaryText}>Обрати ➔</Text>
                </TouchableOpacity>
              </View>
            </View>
          ))}
        </View>
      )}

      {totalPages > 1 && (
        <View style={styles.pagination}>
          {Array.from({ length: totalPages }, (_, idx) => idx + 1).map((p) => (
            <TouchableOpacity
              key={p}
              style={[styles.pageBtn, p === safePage && styles.pageBtnActive]}
              onPress={() => setPage(p)}
            >
              <Text style={[styles.pageText, p === safePage && styles.pageTextActive]}>{p}</Text>
            </TouchableOpacity>
          ))}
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
  searchBar: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 10,
    marginBottom: 14,
  },
  chipsRow: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
    marginBottom: 12,
  },
  chip: {
    paddingHorizontal: 12,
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
  statsLine: {
    flexDirection: 'row',
    justifyContent: 'space-between',
  },
  statsText: {
    color: colors.textMuted,
    fontSize: 12,
  },
  grid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 14,
  },
  itemCard: {
    flex: 1,
    minWidth: 300,
    maxWidth: 410,
  },
  cardTop: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 8,
  },
  gameLabel: {
    color: colors.cyan,
    fontSize: 12,
    fontWeight: '700',
  },
  itemTitle: {
    color: colors.text,
    fontSize: 16,
    fontWeight: '800',
    marginVertical: 4,
  },
  itemDesc: {
    color: colors.textMuted,
    fontSize: 13,
    lineHeight: 18,
    marginBottom: 14,
    flex: 1,
  },
  cardFooter: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  priceUsd: {
    color: colors.green,
    fontSize: 18,
    fontWeight: '900',
  },
  priceUah: {
    color: colors.textMuted,
    fontSize: 12,
  },
  pagination: {
    flexDirection: 'row',
    justifyContent: 'center',
    gap: 8,
    marginTop: 22,
  },
  pageBtn: {
    width: 36,
    height: 36,
    borderRadius: radii.sm,
    backgroundColor: colors.bgCard,
    borderWidth: 1,
    borderColor: colors.border,
    alignItems: 'center',
    justifyContent: 'center',
  },
  pageBtnActive: {
    backgroundColor: colors.cyanSoft,
    borderColor: colors.borderCyan,
  },
  pageText: {
    color: colors.textMuted,
    fontWeight: '700',
  },
  pageTextActive: {
    color: colors.cyan,
  },
});
