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
import { api, setStoredBoosterApplied } from '../api/client';

export default function BecomeBoosterModal({
  visible,
  defaultNickname = '',
  onClose,
  onSuccess,
  onNotify,
}) {
  const [nickname, setNickname] = useState(defaultNickname);
  const [discordNickname, setDiscordNickname] = useState('');
  const [errorMsg, setErrorMsg] = useState('');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (visible) {
      setNickname(defaultNickname || '');
      setErrorMsg('');
    }
  }, [visible, defaultNickname]);

  const handleSubmit = async () => {
    setErrorMsg('');
    const nick = nickname.trim();
    const discord = discordNickname.trim();

    if (!nick) {
      setErrorMsg('Будь ласка, вкажіть нікнейм бустера.');
      return;
    }
    if (!discord) {
      setErrorMsg('Будь ласка, вкажіть Discord нікнейм.');
      return;
    }

    setLoading(true);
    try {
      const result = await api.createBooster(nick, discord);
      setStoredBoosterApplied(true);
      onSuccess?.(nick, discord, result);
      onNotify?.({
        title: 'Заявку бустера подано! ⚡',
        message: 'Профіль бустера створено та відправлено на перевірку адміністратору.',
        type: 'success',
      });
      onClose();
    } catch (err) {
      if (err?.code === 'booster.already-exists') {
        setStoredBoosterApplied(true);
        onSuccess?.(nick, discord, null);
      }
      const msg = err?.message || 'Не вдалося подати заявку бустера.';
      setErrorMsg(msg);
      onNotify?.({ title: 'Помилка', message: msg, type: 'warning' });
    } finally {
      setLoading(false);
    }
  };

  return (
    <Modal visible={visible} transparent animationType="fade" onRequestClose={onClose}>
      <View style={commonStyles.modalBackdrop}>
        <View style={[commonStyles.modalCard, { maxWidth: 460 }]}>
          <View style={commonStyles.modalHeader}>
            <Text style={commonStyles.modalTitle}>⚡ Стати бустером</Text>
            <TouchableOpacity onPress={onClose}>
              <Text style={{ color: colors.textMuted, fontSize: 18 }}>✕</Text>
            </TouchableOpacity>
          </View>

          <View style={styles.body}>
            <Text style={styles.desc}>
              Заповніть дані профілю бустера, щоб створити анкету та надіслати її на розгляд адміністратору.
            </Text>

            {!!errorMsg && (
              <View style={commonStyles.errorAlert}>
                <Text style={commonStyles.errorAlertText}>{errorMsg}</Text>
              </View>
            )}

            <View style={styles.field}>
              <Text style={commonStyles.inputLabel}>Нікнейм бустера:</Text>
              <TextInput
                style={commonStyles.input}
                placeholder="Ваш ігровий нікнейм"
                placeholderTextColor={colors.textDim}
                value={nickname}
                onChangeText={setNickname}
              />
            </View>

            <View style={styles.field}>
              <Text style={commonStyles.inputLabel}>Discord нікнейм:</Text>
              <TextInput
                style={commonStyles.input}
                placeholder="BoosterNick#1337 або @booster"
                placeholderTextColor={colors.textDim}
                value={discordNickname}
                onChangeText={setDiscordNickname}
              />
            </View>

            <View style={styles.actions}>
              <TouchableOpacity style={commonStyles.btnOutline} onPress={onClose}>
                <Text style={commonStyles.btnOutlineText}>Скасувати</Text>
              </TouchableOpacity>
              <TouchableOpacity
                style={[commonStyles.btnPrimary, { opacity: loading ? 0.7 : 1 }]}
                onPress={handleSubmit}
                disabled={loading}
              >
                {loading ? (
                  <ActivityIndicator color="#041018" />
                ) : (
                  <Text style={commonStyles.btnPrimaryText}>🚀 Подати заявку</Text>
                )}
              </TouchableOpacity>
            </View>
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
  desc: {
    color: colors.textMuted,
    fontSize: 13,
    lineHeight: 18,
    marginBottom: 14,
  },
  field: {
    marginBottom: 14,
  },
  actions: {
    flexDirection: 'row',
    justifyContent: 'flex-end',
    gap: 10,
    marginTop: 4,
  },
});
