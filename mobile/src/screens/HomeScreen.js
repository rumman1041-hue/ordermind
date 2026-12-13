// File: mobile/src/screens/HomeScreen.js
// Owner: Mehreen (stand-in until Momina's main navigation exists)
// First screen: one big button per section.
// UPDATED in Sprint 4: "Low stock" tile shows how many products need restocking.

import React, { useCallback, useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import { getLowStock } from '../api/stockReports';
import { colors, fontSize, spacing } from '../theme';

const SECTIONS = [
  { route: 'ProductList', title: 'Products', subtitle: 'Add, edit, search and sort products' },
  { route: 'CustomerList', title: 'Customers', subtitle: 'Shopkeepers, phones and order history' },
  { route: 'LowStock', title: 'Low stock', subtitle: 'Products to restock, most urgent first' },
];

export default function HomeScreen({ navigation }) {
  const [lowCount, setLowCount] = useState(null); // null = not known yet

  // Refresh the count every time Home is shown. pageSize 1: we only need "total".
  useFocusEffect(
    useCallback(() => {
      let cancelled = false;
      getLowStock({ page: 1, pageSize: 1 })
        .then((data) => {
          if (!cancelled) setLowCount(data.total);
        })
        .catch(() => {
          if (!cancelled) setLowCount(null); // no badge if the server is unreachable
        });
      return () => {
        cancelled = true;
      };
    }, [])
  );

  return (
    <View style={styles.screen}>
      {SECTIONS.map((section) => {
        const isLow = section.route === 'LowStock';
        const showBadge = isLow && lowCount !== null && lowCount > 0;

        return (
          <Pressable
            key={section.route}
            onPress={() => navigation.navigate(section.route)}
            style={({ pressed }) => [
              styles.tile,
              showBadge && styles.tileWarning,
              pressed && styles.pressed,
            ]}
          >
            <View style={styles.titleRow}>
              <Text style={styles.title}>{section.title}</Text>
              {showBadge && (
                <View style={styles.badge}>
                  <Text style={styles.badgeText}>{lowCount}</Text>
                </View>
              )}
            </View>
            <Text style={styles.subtitle}>
              {isLow && lowCount === 0 ? 'All stocked up ✓' : section.subtitle}
            </Text>
          </Pressable>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.background, padding: spacing.lg },
  tile: {
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderLeftWidth: 5,
    borderLeftColor: colors.primary,
    borderRadius: 10,
    padding: spacing.lg,
    marginBottom: spacing.md,
  },
  tileWarning: { borderLeftColor: colors.warning },
  pressed: { opacity: 0.7 },
  titleRow: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' },
  title: { fontSize: fontSize.heading, fontWeight: '700', color: colors.text },
  badge: {
    minWidth: 28,
    height: 28,
    borderRadius: 14,
    backgroundColor: colors.warning,
    alignItems: 'center',
    justifyContent: 'center',
    paddingHorizontal: spacing.sm,
  },
  badgeText: { color: colors.primaryText, fontWeight: '700', fontSize: fontSize.body },
  subtitle: { fontSize: fontSize.small, color: colors.muted, marginTop: spacing.xs },
});
