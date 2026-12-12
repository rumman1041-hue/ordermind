// File: mobile/src/screens/CustomerDetailScreen.js
// Owner: Mehreen
// One customer: contact details, Call / WhatsApp buttons, order count, total spent,
// and past orders. "Edit" in the header; "Delete customer" at the bottom.

import React, { useCallback, useLayoutEffect, useState } from 'react';
import {
  ActivityIndicator,
  Alert,
  Linking,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import { deleteCustomer, getCustomer, getCustomerHistory } from '../api/customers';
import { getErrorMessage } from '../api/client';
import { formatPhone, toInternational } from '../utils/phone';
import { formatDate, formatMoney } from '../utils/format';
import { colors, fontSize, spacing } from '../theme';

export default function CustomerDetailScreen({ route, navigation }) {
  const { id } = route.params;

  const [customer, setCustomer] = useState(null);
  const [history, setHistory] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useLayoutEffect(() => {
    navigation.setOptions({
      headerRight: () => (
        <Pressable onPress={() => navigation.navigate('CustomerForm', { id })} hitSlop={10}>
          <Text style={styles.headerButton}>Edit</Text>
        </Pressable>
      ),
    });
  }, [navigation, id]);

  // Load customer + history together. Reloads when you come back from Edit.
  useFocusEffect(
    useCallback(() => {
      let cancelled = false;

      (async () => {
        setError('');
        try {
          const [c, h] = await Promise.all([getCustomer(id), getCustomerHistory(id)]);
          if (cancelled) return;
          setCustomer(c);
          setHistory(h);
          navigation.setOptions({ title: c.name });
        } catch (e) {
          if (!cancelled) setError(getErrorMessage(e));
        } finally {
          if (!cancelled) setLoading(false);
        }
      })();

      return () => {
        cancelled = true;
      };
    }, [id, navigation])
  );

  function call() {
    Linking.openURL(`tel:${customer.phone}`);
  }

  function whatsApp() {
    Linking.openURL(`https://wa.me/${toInternational(customer.phone)}`);
  }

  function confirmDelete() {
    Alert.alert(
      'Delete customer?',
      `"${customer.name}" will be removed from the list. Old orders will still show them.`,
      [
        { text: 'Cancel', style: 'cancel' },
        {
          text: 'Delete',
          style: 'destructive',
          onPress: async () => {
            try {
              await deleteCustomer(id);
              navigation.goBack();
            } catch (e) {
              setError(getErrorMessage(e));
            }
          },
        },
      ]
    );
  }

  if (loading) {
    return <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />;
  }

  if (!customer) {
    return (
      <View style={styles.screen}>
        <View style={styles.errorBox}>
          <Text style={styles.errorText}>{error || 'Customer not found.'}</Text>
        </View>
      </View>
    );
  }

  return (
    <ScrollView style={styles.screen} contentContainerStyle={styles.content}>
      {error !== '' && (
        <View style={styles.errorBox}>
          <Text style={styles.errorText}>{error}</Text>
        </View>
      )}

      {/* Contact card */}
      <View style={styles.card}>
        <Text style={styles.name}>{customer.name}</Text>
        {customer.shopName ? <Text style={styles.line}>{customer.shopName}</Text> : null}
        <Text style={styles.line}>{formatPhone(customer.phone)}</Text>
        {customer.address ? <Text style={styles.line}>{customer.address}</Text> : null}
        {customer.notes ? <Text style={styles.notes}>Note: {customer.notes}</Text> : null}

        <View style={styles.actions}>
          <Pressable style={styles.actionButton} onPress={call}>
            <Text style={styles.actionText}>Call</Text>
          </Pressable>
          <Pressable style={styles.actionButton} onPress={whatsApp}>
            <Text style={styles.actionText}>WhatsApp</Text>
          </Pressable>
        </View>
      </View>

      {/* Totals */}
      <View style={styles.statsRow}>
        <View style={[styles.card, styles.stat]}>
          <Text style={styles.statValue}>{history?.orderCount ?? 0}</Text>
          <Text style={styles.statLabel}>Orders</Text>
        </View>
        <View style={[styles.card, styles.stat]}>
          <Text style={styles.statValue}>{formatMoney(history?.totalSpent ?? 0)}</Text>
          <Text style={styles.statLabel}>Total spent</Text>
        </View>
      </View>

      {/* Order history */}
      <Text style={styles.sectionTitle}>Order history</Text>
      {history && history.orders.length > 0 ? (
        history.orders.map((order) => (
          <View key={order.orderId} style={[styles.card, styles.orderRow]}>
            <View>
              <Text style={styles.orderTitle}>Order #{order.orderId}</Text>
              <Text style={styles.orderMeta}>
                {formatDate(order.createdAt)} · {order.status}
              </Text>
            </View>
            <Text style={styles.orderTotal}>{formatMoney(order.total)}</Text>
          </View>
        ))
      ) : (
        <Text style={styles.empty}>No orders yet.</Text>
      )}

      <Pressable onPress={confirmDelete} style={styles.deleteButton}>
        <Text style={styles.deleteText}>Delete customer</Text>
      </Pressable>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.background },
  content: { padding: spacing.lg, paddingBottom: spacing.xl * 2 },
  spinner: { marginTop: spacing.xl },
  headerButton: { color: colors.primaryText, fontSize: fontSize.body, fontWeight: '600' },
  card: {
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 10,
    padding: spacing.md,
    marginBottom: spacing.md,
  },
  name: { fontSize: fontSize.heading, fontWeight: '700', color: colors.text, marginBottom: spacing.xs },
  line: { fontSize: fontSize.body, color: colors.text, marginTop: 2 },
  notes: { fontSize: fontSize.small, color: colors.muted, marginTop: spacing.sm, fontStyle: 'italic' },
  actions: { flexDirection: 'row', gap: spacing.sm, marginTop: spacing.md },
  actionButton: {
    flex: 1,
    borderWidth: 1,
    borderColor: colors.primary,
    borderRadius: 8,
    paddingVertical: 10,
    alignItems: 'center',
  },
  actionText: { color: colors.primary, fontWeight: '600', fontSize: fontSize.body },
  statsRow: { flexDirection: 'row', gap: spacing.md },
  stat: { flex: 1, alignItems: 'center' },
  statValue: { fontSize: fontSize.title, fontWeight: '700', color: colors.text },
  statLabel: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  sectionTitle: { fontSize: fontSize.title, fontWeight: '600', color: colors.text, marginVertical: spacing.sm },
  orderRow: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  orderTitle: { fontSize: fontSize.body, fontWeight: '600', color: colors.text },
  orderMeta: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  orderTotal: { fontSize: fontSize.body, fontWeight: '600', color: colors.primary },
  empty: { color: colors.muted, fontSize: fontSize.body, marginBottom: spacing.md },
  errorBox: { backgroundColor: colors.dangerBg, borderRadius: 8, padding: spacing.md, marginBottom: spacing.md },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  deleteButton: { alignItems: 'center', paddingVertical: 14, marginTop: spacing.md },
  deleteText: { color: colors.danger, fontSize: fontSize.body, fontWeight: '600' },
});
