import React, { useState, useEffect } from 'react';
import {
  View,
  Text,
  Modal,
  TextInput,
  TouchableOpacity,
  ActivityIndicator,
  StyleSheet,
} from 'react-native';
import { colors, commonStyles } from '../theme';
import { api } from '../api/client';

export default function AuthModal({ visible, initialMode = 'login', onClose, onAuthSuccess, onNotify }) {
  const [mode, setMode] = useState(initialMode);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [errorMsg, setErrorMsg] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (visible) {
      setMode(initialMode);
      setErrorMsg('');
      setPassword('');
      setConfirmPassword('');
    }
  }, [visible, initialMode]);

  const handleSubmit = async () => {
    setErrorMsg('');
    const trimmedEmail = email.trim();

    if (!trimmedEmail || !password) {
      setErrorMsg('Будь ласка, введіть email та пароль.');
      return;
    }

    if (password.length < 6 || password.length > 255) {
      setErrorMsg('Пароль має містити від 6 до 255 символів.');
      return;
    }

    if (mode === 'register' && password !== confirmPassword) {
      setErrorMsg('Паролі не співпадають.');
      return;
    }

    setLoading(true);
    try {
      const data =
        mode === 'login'
          ? await api.login(trimmedEmail, password)
          : await api.register(trimmedEmail, password);

      const token = data?.accessToken || data?.AccessToken || data?.token;
      if (!token) {
        setErrorMsg('Сервер не повернув токен доступу.');
        return;
      }

      onAuthSuccess(token, trimmedEmail, mode === 'register');
      onClose();
    } catch (err) {
      const msg = err?.message || 'Помилка авторизації. Перевірте введені дані.';
      setErrorMsg(msg);
      onNotify?.({ title: 'Помилка', message: msg, type: 'warning' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal visible={visible} transparent animationType="fade" onRequestClose={onClose}>
      <View style={commonStyles.modalBackdrop}>
        <View style={[commonStyles.modalCard, { maxWidth: 440 }]}>
          <View style={commonStyles.modalHeader}>
            <Text style={commonStyles.modalTitle}>
              {mode === 'login' ? '🔑 Вхід в акаунт CyberBoost' : '✨ Реєстрація акаунту'}
            </Text>
            <TouchableOpacity onPress={onClose}>
              <Text style={{ color: colors.textMuted, fontSize: 18 }}>✕</Text>
            </TouchableOpacity>
          </View>

          <View style={styles.body}>
            {!!errorMsg && (
              <View style={commonStyles.errorAlert}>
                <Text style={commonStyles.errorAlertText}>{errorMsg}</Text>
              </View>
            )}

            <View style={styles.field}>
              <Text style={commonStyles.inputLabel}>Email адреса:</Text>
              <TextInput
                style={commonStyles.input}
                placeholder="name@example.com"
                placeholderTextColor={colors.textDim}
                autoCapitalize="none"
                keyboardType="email-address"
                value={email}
                onChangeText={setEmail}
              />
            </View>

            <View style={styles.field}>
              <Text style={commonStyles.inputLabel}>Пароль:</Text>
              <TextInput
                style={commonStyles.input}
                placeholder="Мінімум 6 символів"
                placeholderTextColor={colors.textDim}
                secureTextEntry
                value={password}
                onChangeText={setPassword}
              />
            </View>

            {mode === 'register' && (
              <View style={styles.field}>
                <Text style={commonStyles.inputLabel}>Підтвердіть пароль:</Text>
                <TextInput
                  style={commonStyles.input}
                  placeholder="Повторіть пароль"
                  placeholderTextColor={colors.textDim}
                  secureTextEntry
                  value={confirmPassword}
                  onChangeText={setConfirmPassword}
                />
              </View>
            )}

            <TouchableOpacity
              style={[commonStyles.btnPrimary, { marginTop: 6, opacity: loading ? 0.7 : 1 }]}
              onPress={handleSubmit}
              disabled={loading}
            >
              {loading ? (
                <ActivityIndicator color="#041018" />
              ) : (
                <Text style={commonStyles.btnPrimaryText}>
                  {mode === 'login' ? 'Увійти в акаунт' : 'Зареєструватися'}
                </Text>
              )}
            </TouchableOpacity>

            <TouchableOpacity
              style={styles.switchRow}
              onPress={() => {
                setErrorMsg('');
                setMode(mode === 'login' ? 'register' : 'login');
              }}
            >
              <Text style={styles.switchText}>
                {mode === 'login' ? 'Немає акаунту? ' : 'Вже зареєстровані? '}
                <Text style={styles.switchLink}>
                  {mode === 'login' ? 'Зареєструватися' : 'Увійти в акаунт'}
                </Text>
              </Text>
            </TouchableOpacity>
          </View>
        </View>
      </View>
    </Modal>
  );
}

const styles = StyleSheet.create({
  body: {
    padding: 20,
  },
  field: {
    marginBottom: 14,
  },
  switchRow: {
    marginTop: 14,
    alignItems: 'center',
  },
  switchText: {
    color: colors.textMuted,
    fontSize: 13,
  },
  switchLink: {
    color: colors.cyan,
    fontWeight: '700',
  },
});
