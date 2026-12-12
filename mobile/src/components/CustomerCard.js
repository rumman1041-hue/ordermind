// File: mobile/src/components/CustomerCard.js
// Owner: Mehreen
// One row in the customer list: a round letter badge, name, shop and phone.

import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { formatPhone } from '../utils/phone';
import { colors, fontSize, spacing } from '../theme';

export default function CustomerCard({ customer, onPress }) {
  const firstLetter = customer.name.trim().charAt(0).toUpperCase();

  return (
    <Pressable
      onPress={onPress}
      style={({ pressed }) => [styles.card, pressed && styles.pressed]}
    >
      <View style={styles.avatar}>
        <Text style={styles.avatarText}>{firstLetter}</Text>
      </View>

      <View style={styles.info}>
        <Text style={styles.name} numberOfLines={1}>{customer.name}</Text>
        {customer.shopName ? (
          <Text style={styles.meta} numberOfLines={1}>{customer.shopName}</Text>
        ) : null}
        <Text style={styles.meta}>{formatPhone(customer.phone)}</Text>
      </View>

      <Text style={styles.arrow}>›</Text>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: colors.card,
    borderRadius: 10,
    padding: spacing.md,
    marginHorizontal: spacing.lg,
    marginBottom: spacing.sm,
    borderWidth: 1,
    borderColor: colors.border,
  },
  pressed: { opacity: 0.7 },
  avatar: {
    width: 40,
    height: 40,
    borderRadius: 20,
    backgroundColor: colors.primary,
    alignItems: 'center',
    justifyContent: 'center',
    marginRight: spacing.md,
  },
  avatarText: { color: colors.primaryText, fontSize: fontSize.title, fontWeight: '700' },
  info: { flex: 1 },
  name: { fontSize: fontSize.title, fontWeight: '600', color: colors.text },
  meta: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  arrow: { fontSize: 24, color: colors.muted, marginLeft: spacing.sm },
});
