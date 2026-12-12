// File: mobile/src/components/ProductCard.js
// Owner: Mehreen
// One row in the product list. Shows a "Low stock" badge when stock <= minimum.

import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, fontSize, spacing } from '../theme';

export function formatMoney(value) {
  return 'Rs ' + Number(value).toLocaleString('en-PK', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
}

export default function ProductCard({ product, onPress }) {
  return (
    <Pressable
      onPress={onPress}
      style={({ pressed }) => [styles.card, pressed && styles.pressed]}
    >
      <View style={styles.topRow}>
        <Text style={styles.name} numberOfLines={1}>{product.name}</Text>
        <Text style={styles.price}>{formatMoney(product.price)}</Text>
      </View>

      <View style={styles.bottomRow}>
        <Text style={styles.meta}>
          {product.sku ? `${product.sku} · ` : ''}Stock: {product.stockQty} {product.unit}
        </Text>
        {product.isLowStock && (
          <View style={styles.badge}>
            <Text style={styles.badgeText}>Low stock</Text>
          </View>
        )}
      </View>
    </Pressable>
  );
}

const styles = StyleSheet.create({
  card: {
    backgroundColor: colors.card,
    borderRadius: 10,
    padding: spacing.md,
    marginHorizontal: spacing.lg,
    marginBottom: spacing.sm,
    borderWidth: 1,
    borderColor: colors.border,
  },
  pressed: { opacity: 0.7 },
  topRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  name: { flex: 1, fontSize: fontSize.title, fontWeight: '600', color: colors.text, marginRight: spacing.sm },
  price: { fontSize: fontSize.body, fontWeight: '600', color: colors.primary },
  bottomRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginTop: spacing.xs },
  meta: { fontSize: fontSize.small, color: colors.muted },
  badge: { backgroundColor: colors.warningBg, borderRadius: 6, paddingHorizontal: spacing.sm, paddingVertical: 2 },
  badgeText: { color: colors.warning, fontSize: fontSize.small, fontWeight: '600' },
});
