// File: mobile/src/components/SortChips.js
// Owner: Mehreen
// The sort menu: a row of buttons you can scroll sideways. The chosen one is green.

import React from 'react';
import { Pressable, ScrollView, StyleSheet, Text } from 'react-native';
import { colors, fontSize, spacing } from '../theme';

// key = the value sent to the API (?sort=...). null = default order.
export const SORT_OPTIONS = [
  { key: null, label: 'Default' },
  { key: 'name', label: 'Name A–Z' },
  { key: 'name_desc', label: 'Name Z–A' },
  { key: 'price', label: 'Price ↑' },
  { key: 'price_desc', label: 'Price ↓' },
  { key: 'stock', label: 'Stock ↑' },
  { key: 'stock_desc', label: 'Stock ↓' },
];

export default function SortChips({ value, onChange }) {
  return (
    <ScrollView
      horizontal
      showsHorizontalScrollIndicator={false}
      contentContainerStyle={styles.row}
    >
      {SORT_OPTIONS.map((option) => {
        const selected = option.key === value;
        return (
          <Pressable
            key={option.label}
            onPress={() => onChange(option.key)}
            style={[styles.chip, selected && styles.chipSelected]}
          >
            <Text style={[styles.chipText, selected && styles.chipTextSelected]}>
              {option.label}
            </Text>
          </Pressable>
        );
      })}
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  row: { paddingHorizontal: spacing.lg, paddingVertical: spacing.sm, gap: spacing.sm },
  chip: {
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 16,
    paddingHorizontal: spacing.md,
    paddingVertical: 6,
    backgroundColor: colors.card,
  },
  chipSelected: { backgroundColor: colors.primary, borderColor: colors.primary },
  chipText: { fontSize: fontSize.small, color: colors.text },
  chipTextSelected: { color: colors.primaryText, fontWeight: '600' },
});
