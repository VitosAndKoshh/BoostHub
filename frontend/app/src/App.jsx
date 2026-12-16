import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { View, ScrollView, StyleSheet } from 'react-native';
import { colors } from './theme';
import { translations } from './i18n/translations';
import {
  getStoredSession,
  saveStoredSession,
  clearStoredSession,
  setStoredBoosterApplied,
} from './api/client';

import Navbar from './components/Navbar';
import ToastStack from './components/ToastStack';
import AuthModal from './components/AuthModal';
import BecomeBoosterModal from './components/BecomeBoosterModal';
import UserProfileModal from './components/UserProfileModal';

import HomeScreen from './screens/HomeScreen';
import SearchScreen from './screens/SearchScreen';
import CustomerDashboardScreen from './screens/CustomerDashboardScreen';
import BoosterDashboardScreen from './screens/BoosterDashboardScreen';
import AdminDashboardScreen from './screens/AdminDashboardScreen';

function buildSessionState() {
  const { token, email, boosterApplied } = getStoredSession();
  const displayName = email ? email.split('@')[0] : 'Користувач';
  return {
    isAuthenticated: Boolean(token),
    token,
    email,
    displayName,
    boosterApplied,
  };
}

export default function App() {
  const [lang, setLang] = useState(() => {
    try {
      return localStorage.getItem('cyberboost_lang') || 'ua';
    } catch {
      return 'ua';
    }
  });
  const [session, setSession] = useState(buildSessionState);
  const [activeScreen, setActiveScreen] = useState('home');
  const [selectedCalcGameId, setSelectedCalcGameId] = useState('dota2');
  const [searchQuery, setSearchQuery] = useState('');

  const [authModalVisible, setAuthModalVisible] = useState(false);
  const [authModalMode, setAuthModalMode] = useState('login');
  const [profileModalVisible, setProfileModalVisible] = useState(false);
  const [becomeBoosterVisible, setBecomeBoosterVisible] = useState(false);
  const [toasts, setToasts] = useState([]);

  const t = useCallback(
    (key) => translations[lang]?.[key] || translations.ua[key] || key,
    [lang]
  );

  const handleChangeLang = useCallback((nextLang) => {
    const safeLang = translations[nextLang] ? nextLang : 'ua';
    setLang(safeLang);
    try {
      localStorage.setItem('cyberboost_lang', safeLang);
      document.documentElement.lang = safeLang;
    } catch {
      // ignore
    }
  }, []);

  const showToast = useCallback(({ title, message = '', type = 'info' }) => {
    const id = `${Date.now()}_${Math.random().toString(36).slice(2, 7)}`;
    setToasts((prev) => [...prev, { id, title, message, type }]);
    setTimeout(() => {
      setToasts((prev) => prev.filter((item) => item.id !== id));
    }, 4500);
  }, []);

  const dismissToast = useCallback((id) => {
    setToasts((prev) => prev.filter((item) => item.id !== id));
  }, []);

  const openAuth = useCallback((mode = 'login') => {
    setProfileModalVisible(false);
    setAuthModalMode(mode);
    setAuthModalVisible(true);
  }, []);

  const handleAuthSuccess = useCallback(
    (token, email, isRegister) => {
      saveStoredSession(token, email);
      setSession(buildSessionState());
      showToast({
        title: isRegister ? 'Акаунт успішно створено! 🚀' : 'Успішний вхід! 🚀',
        message: 'Калькулятор рангів та кабінет користувача розблоковано!',
        type: 'success',
      });
    },
    [showToast]
  );

  const handleLogout = useCallback(() => {
    clearStoredSession();
    setSession(buildSessionState());
    setActiveScreen('home');
    showToast({
      title: 'Вихід виконано',
      message: 'Ви успішно вийшли з акаунту.',
      type: 'info',
    });
  }, [showToast]);

  const handleBecomeBoosterSuccess = useCallback((nickname) => {
    setStoredBoosterApplied(true);
    setSession((prev) => ({
      ...prev,
      displayName: nickname || prev.displayName,
      boosterApplied: true,
    }));
  }, []);

  useEffect(() => {
    const checkUrlTriggers = () => {
      const path = (window.location.pathname || '').toLowerCase();
      const hash = (window.location.hash || '').toLowerCase();

      if (path === '/reg' || path === '/register' || hash === '#reg' || hash === '#register') {
        openAuth('register');
      } else if (path === '/login' || hash === '#login') {
        openAuth('login');
      } else if (hash === '#profile') {
        setProfileModalVisible(true);
      } else if (path === '/search') {
        const params = new URLSearchParams(window.location.search);
        setSearchQuery(params.get('q') || '');
        setActiveScreen('search');
      }
    };

    checkUrlTriggers();
    window.addEventListener('popstate', checkUrlTriggers);
    window.addEventListener('hashchange', checkUrlTriggers);
    return () => {
      window.removeEventListener('popstate', checkUrlTriggers);
      window.removeEventListener('hashchange', checkUrlTriggers);
    };
  }, [openAuth]);

  const appContent = useMemo(() => {
    if (activeScreen === 'search') {
      return (
        <SearchScreen
          t={t}
          initialQuery={searchQuery}
          onBackHome={() => setActiveScreen('home')}
          onSelectService={(calcGameId) => {
            if (calcGameId) setSelectedCalcGameId(calcGameId);
            setActiveScreen('home');
          }}
        />
      );
    }

    if (activeScreen === 'customer') {
      return (
        <CustomerDashboardScreen
          session={session}
          onOpenAuth={openAuth}
          onNavigateHome={() => setActiveScreen('home')}
          onNotify={showToast}
        />
      );
    }

    if (activeScreen === 'booster') {
      return (
        <BoosterDashboardScreen
          session={session}
          onOpenAuth={openAuth}
          onOpenBecomeBooster={() => setBecomeBoosterVisible(true)}
          onNotify={showToast}
        />
      );
    }

    if (activeScreen === 'admin') {
      return (
        <AdminDashboardScreen
          session={session}
          onOpenAuth={openAuth}
          onNotify={showToast}
        />
      );
    }

    return (
      <HomeScreen
        t={t}
        session={session}
        selectedCalcGameId={selectedCalcGameId}
        onSelectCalcGame={setSelectedCalcGameId}
        onOpenAuth={openAuth}
        onNavigateSearch={(q) => {
          setSearchQuery(q || '');
          setActiveScreen('search');
        }}
        onNavigateCustomer={() => setActiveScreen('customer')}
        onNotify={showToast}
      />
    );
  }, [activeScreen, t, searchQuery, session, selectedCalcGameId, openAuth, showToast]);

  return (
    <View style={styles.root}>
      <Navbar
        activeScreen={activeScreen}
        onNavigate={setActiveScreen}
        lang={lang}
        onChangeLang={handleChangeLang}
        t={t}
        session={session}
        onOpenAuth={openAuth}
        onOpenProfile={() => setProfileModalVisible(true)}
        onLogout={handleLogout}
        onSelectGame={(gameId) => {
          setSelectedCalcGameId(gameId);
          setActiveScreen('home');
        }}
      />

      <ScrollView style={styles.mainScroll} contentContainerStyle={styles.mainContent}>
        {appContent}
      </ScrollView>

      <AuthModal
        visible={authModalVisible}
        initialMode={authModalMode}
        onClose={() => setAuthModalVisible(false)}
        onAuthSuccess={handleAuthSuccess}
        onNotify={showToast}
      />

      <UserProfileModal
        visible={profileModalVisible}
        session={session}
        onClose={() => setProfileModalVisible(false)}
        onOpenBecomeBooster={() => setBecomeBoosterVisible(true)}
        onLogout={handleLogout}
        onNavigate={setActiveScreen}
        onNotify={showToast}
      />

      <BecomeBoosterModal
        visible={becomeBoosterVisible}
        defaultNickname={session.displayName}
        onClose={() => setBecomeBoosterVisible(false)}
        onSuccess={handleBecomeBoosterSuccess}
        onNotify={showToast}
      />

      <ToastStack toasts={toasts} onDismiss={dismissToast} />
    </View>
  );
}

const styles = StyleSheet.create({
  root: {
    flex: 1,
    minHeight: '100vh',
    backgroundColor: colors.bg,
  },
  mainScroll: {
    flex: 1,
  },
  mainContent: {
    flexGrow: 1,
  },
});
