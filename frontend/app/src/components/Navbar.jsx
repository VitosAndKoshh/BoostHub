import React, { useState } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  TextInput,
  Modal,
  ScrollView,
  StyleSheet,
} from 'react-native';
import { colors, radii, commonStyles } from '../theme';
import { ALL_GAMES_DROPDOWN } from '../data/catalogData';

export default function Navbar({
  activeScreen,
  onNavigate,
  lang,
  onChangeLang,
  t,
  session,
  onOpenAuth,
  onOpenProfile,
  onLogout,
  onSelectGame,
}) {
  const [gamesOpen, setGamesOpen] = useState(false);
  const [gamesFilter, setGamesFilter] = useState('');

  const filteredGames = ALL_GAMES_DROPDOWN.filter((g) =>
    g.name.toLowerCase().includes(gamesFilter.trim().toLowerCase())
  );

  const navItems = [
    { id: 'home', label: t('nav_home') },
    { id: 'search', label: `🔍 ${t('nav_search')}` },
    ...(session.isAuthenticated
      ? [
          { id: 'customer', label: `📦 ${t('nav_customer')}` },
          { id: 'booster', label: `⚡ ${t('nav_booster')}` },
          { id: 'admin', label: `🛡️ ${t('nav_admin')}` },
        ]
      : []),
  ];

  return (
    <View style={styles.navbar}>
      <View style={styles.inner}>
        <View style={styles.leftGroup}>
          <TouchableOpacity onPress={() => onNavigate('home')} style={styles.brand}>
            <Text style={styles.brandIcon}>⚡</Text>
            <Text style={styles.brandText}>
              CYBER<Text style={styles.brandHighlight}>BOOST</Text>
            </Text>
          </TouchableOpacity>

          <TouchableOpacity
            style={styles.gamesBtn}
            onPress={() => {
              setGamesFilter('');
              setGamesOpen(true);
            }}
          >
            <Text style={styles.gamesBtnText}>🎮 Всі ігри ▾</Text>
          </TouchableOpacity>
        </View>

        <View style={styles.navLinks}>
          {navItems.map((item) => {
            const active = activeScreen === item.id;
            return (
              <TouchableOpacity
                key={item.id}
                onPress={() => onNavigate(item.id)}
                style={[styles.navLink, active && styles.navLinkActive]}
              >
                <Text style={[styles.navLinkText, active && styles.navLinkTextActive]}>
                  {item.label}
                </Text>
              </TouchableOpacity>
            );
          })}
        </View>

        <View style={styles.actions}>
          <View style={styles.onlinePill}>
            <View style={styles.onlineDot} />
            <Text style={styles.onlineText}>1 566 ONLINE</Text>
          </View>

          <View style={styles.langToggle}>
            {['ua', 'ru'].map((code) => (
              <TouchableOpacity
                key={code}
                onPress={() => onChangeLang(code)}
                style={[styles.langBtn, lang === code && styles.langBtnActive]}
              >
                <Text style={[styles.langText, lang === code && styles.langTextActive]}>
                  {code.toUpperCase()}
                </Text>
              </TouchableOpacity>
            ))}
          </View>

          {session.isAuthenticated ? (
            <View style={styles.userGroup}>
              <TouchableOpacity style={styles.profilePill} onPress={onOpenProfile}>
                <Text style={styles.profilePillText}>
                  👤 {session.displayName || t('nav_profile')}
                </Text>
              </TouchableOpacity>
              <TouchableOpacity style={commonStyles.btnDanger} onPress={onLogout}>
                <Text style={commonStyles.btnDangerText}>🚪 {t('nav_logout')}</Text>
              </TouchableOpacity>
            </View>
          ) : (
            <View style={styles.userGroup}>
              <TouchableOpacity
                style={commonStyles.btnOutline}
                onPress={() => onOpenAuth('login')}
              >
                <Text style={commonStyles.btnOutlineText}>🔑 {t('nav_login')}</Text>
              </TouchableOpacity>
              <TouchableOpacity
                style={commonStyles.btnPrimary}
                onPress={() => onOpenAuth('register')}
              >
                <Text style={commonStyles.btnPrimaryText}>✨ {t('nav_register')}</Text>
              </TouchableOpacity>
            </View>
          )}
        </View>
      </View>

      <Modal visible={gamesOpen} transparent animationType="fade" onRequestClose={() => setGamesOpen(false)}>
        <View style={commonStyles.modalBackdrop}>
          <View style={[commonStyles.modalCard, { maxWidth: 520 }]}>
            <View style={commonStyles.modalHeader}>
              <Text style={commonStyles.modalTitle}>🎮 Всі ігри</Text>
              <TouchableOpacity onPress={() => setGamesOpen(false)}>
                <Text style={{ color: colors.textMuted, fontSize: 18 }}>✕</Text>
              </TouchableOpacity>
            </View>
            <View style={{ padding: 16 }}>
              <TextInput
                style={[commonStyles.input, { marginBottom: 12 }]}
                placeholder="🔍 Пошук гри..."
                placeholderTextColor={colors.textDim}
                value={gamesFilter}
                onChangeText={setGamesFilter}
              />
              <ScrollView style={{ maxHeight: 340 }}>
                <View style={styles.gamesGrid}>
                  {filteredGames.map((g) => (
                    <TouchableOpacity
                      key={g.id}
                      style={styles.gameOption}
                      onPress={() => {
                        setGamesOpen(false);
                        onSelectGame(g.id);
                      }}
                    >
                      <Text style={{ fontSize: 18 }}>{g.icon}</Text>
                      <Text style={styles.gameOptionName}>{g.name}</Text>
                    </TouchableOpacity>
                  ))}
                </View>
              </ScrollView>
            </View>
          </View>
        </View>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  navbar: {
    backgroundColor: 'rgba(6, 9, 19, 0.94)',
    borderBottomWidth: 1,
    borderBottomColor: colors.border,
    paddingHorizontal: 16,
    paddingVertical: 12,
    position: 'sticky',
    top: 0,
    zIndex: 100,
  },
  inner: {
    maxWidth: 1280,
    width: '100%',
    marginHorizontal: 'auto',
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    justifyContent: 'space-between',
    gap: 12,
  },
  leftGroup: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
  },
  brand: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
  },
  brandIcon: {
    fontSize: 20,
  },
  brandText: {
    color: colors.text,
    fontWeight: '900',
    fontSize: 19,
    letterSpacing: 0.6,
  },
  brandHighlight: {
    color: colors.cyan,
  },
  gamesBtn: {
    backgroundColor: 'rgba(255,255,255,0.06)',
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.full,
    paddingHorizontal: 12,
    paddingVertical: 6,
  },
  gamesBtnText: {
    color: colors.text,
    fontWeight: '700',
    fontSize: 12,
  },
  navLinks: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    gap: 6,
  },
  navLink: {
    paddingHorizontal: 10,
    paddingVertical: 6,
    borderRadius: radii.sm,
  },
  navLinkActive: {
    backgroundColor: colors.cyanSoft,
    borderWidth: 1,
    borderColor: colors.borderCyan,
  },
  navLinkText: {
    color: colors.textMuted,
    fontWeight: '600',
    fontSize: 13,
  },
  navLinkTextActive: {
    color: colors.cyan,
    fontWeight: '700',
  },
  actions: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignItems: 'center',
    gap: 8,
  },
  onlinePill: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
    backgroundColor: colors.greenSoft,
    borderWidth: 1,
    borderColor: 'rgba(16, 185, 129, 0.35)',
    borderRadius: radii.full,
    paddingHorizontal: 10,
    paddingVertical: 5,
  },
  onlineDot: {
    width: 8,
    height: 8,
    borderRadius: 4,
    backgroundColor: colors.green,
  },
  onlineText: {
    color: colors.green,
    fontSize: 11,
    fontWeight: '800',
  },
  langToggle: {
    flexDirection: 'row',
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: radii.sm,
    overflow: 'hidden',
  },
  langBtn: {
    paddingHorizontal: 8,
    paddingVertical: 5,
    backgroundColor: 'transparent',
  },
  langBtnActive: {
    backgroundColor: colors.cyanSoft,
  },
  langText: {
    color: colors.textMuted,
    fontSize: 11,
    fontWeight: '700',
  },
  langTextActive: {
    color: colors.cyan,
  },
  userGroup: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
  },
  profilePill: {
    backgroundColor: colors.goldSoft,
    borderWidth: 1,
    borderColor: 'rgba(251, 191, 36, 0.45)',
    borderRadius: radii.full,
    paddingHorizontal: 12,
    paddingVertical: 7,
  },
  profilePillText: {
    color: colors.gold,
    fontWeight: '700',
    fontSize: 13,
  },
  gamesGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  gameOption: {
    width: '48%',
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
    padding: 10,
    borderRadius: radii.sm,
    backgroundColor: 'rgba(255,255,255,0.04)',
    borderWidth: 1,
    borderColor: colors.border,
  },
  gameOptionName: {
    color: colors.text,
    fontWeight: '600',
    fontSize: 13,
    flexShrink: 1,
  },
});
