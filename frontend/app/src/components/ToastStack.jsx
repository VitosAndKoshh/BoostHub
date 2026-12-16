import React from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';
import { colors, radii } from '../theme';

export default function ToastStack({ toasts, onDismiss }) {
  if (!toasts || toasts.length === 0) return null;

  return (
    <View style={styles.container} pointerEvents="box-none">
      {toasts.map((item) => {
        const accent =
          item.type === 'success'
            ? colors.green
            : item.type === 'warning'
              ? colors.gold
              : item.type === 'error'
                ? colors.red
                : colors.cyan;

        return (
          <View key={item.id} style={[styles.toast, { borderLeftColor: accent }]}>
            <View style={{ flex: 1 }}>
              <Text style={styles.title}>{item.title}</Text>
              {!!item.message && <Text style={styles.message}>{item.message}</Text>}
            </View>
            <TouchableOpacity onPress={() => onDismiss(item.id)} style={styles.closeBtn}>
              <Text style={styles.closeText}>✕</Text>
            </TouchableOpacity>
          </View>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    position: 'fixed',
    bottom: 20,
    right: 20,
    zIndex: 9999,
    maxWidth: 360,
    width: '90%',
    gap: 10,
  },
  toast: {
    backgroundColor: '#0f162d',
    borderWidth: 1,
    borderColor: colors.border,
    borderLeftWidth: 4,
    borderRadius: radii.md,
    padding: 14,
    flexDirection: 'row',
    alignItems: 'flex-start',
    gap: 10,
    shadowColor: '#000',
    shadowOpacity: 0.45,
    shadowRadius: 12,
  },
  title: {
    color: colors.text,
    fontWeight: '700',
    fontSize: 13,
    marginBottom: 2,
  },
  message: {
    color: colors.textMuted,
    fontSize: 12,
    lineHeight: 17,
  },
  closeBtn: {
    padding: 4,
  },
  closeText: {
    color: colors.textDim,
    fontSize: 13,
    fontWeight: '700',
  },
});
