// File: mobile/src/screens/HomeScreen.js
// Owner: Mehreen (stand-in until Momina's main navigation exists)
// First screen: one big button per section. More sections are added here later
// (Stock in/out, Low stock).

import React from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, fontSize, spacing } from '../theme';

const SECTIONS = [
  { route: 'ProductList', title: 'Products', subtitle: 'Add, edit, search and sort products' },
  { route: 'CustomerList', title: 'Customers', subtitle: 'Shopkeepers, phones and order history' },
];

export default function HomeScreen({ navigation }) {
  return (
    <View style={styles.screen}>
      {SECTIONS.map((section) => (
        <Pressable
          key={section.route}
          onPress={() => navigation.navigate(section.route)}
          style={({ pressed }) => [styles.tile, pressed && styles.pressed]}
        >
          <Text style={styles.title}>{section.title}</Text>
          <Text style={styles.subtitle}>{section.subtitle}</Text>
        </Pressable>
      ))}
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
  pressed: { opacity: 0.7 },
  title: { fontSize: fontSize.heading, fontWeight: '700', color: colors.text },
  subtitle: { fontSize: fontSize.small, color: colors.muted, marginTop: spacing.xs },
});
