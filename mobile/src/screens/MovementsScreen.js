// File: mobile/src/screens/MovementsScreen.js
// Owner: Mehreen
// Stock history of one product, newest first, like a bank statement:
// what happened, how much, and the balance after.

import React, { useCallback, useLayoutEffect, useRef, useState } from 'react';
import { ActivityIndicator, FlatList, Pressable, StyleSheet, Text, View } from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import { getMovements } from '../api/stockReports';
import { getErrorMessage } from '../api/client';
import { colors, fontSize, spacing } from '../theme';

const PAGE_SIZE = 30;

// How each movement type is shown. sign: +1 adds stock, -1 removes it, 0 = count/adjust.
const TYPES = {
  StockIn: { label: 'Stock in', sign: 1 },
  StockOut: { label: 'Stock out', sign: -1 },
  OrderDeduct: { label: 'Order confirmed', sign: -1 },
  OrderReturn: { label: 'Order cancelled', sign: 1 },
  Adjustment: { label: 'Count', sign: 0 },
};

// "2026-12-13T13:05:00Z" -> "13 Dec 2026, 6:05 PM" (in the phone's own time zone)
function formatDateTime(isoText) {
  const d = new Date(isoText);
  const months = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
  let hours = d.getHours();
  const ampm = hours >= 12 ? 'PM' : 'AM';
  hours = hours % 12 || 12;
  const minutes = String(d.getMinutes()).padStart(2, '0');
  return `${d.getDate()} ${months[d.getMonth()]} ${d.getFullYear()}, ${hours}:${minutes} ${ampm}`;
}

export default function MovementsScreen({ route, navigation }) {
  const { id, name } = route.params;

  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState('');
  const requestId = useRef(0);

  useLayoutEffect(() => {
    navigation.setOptions({ title: name ? `History · ${name}` : 'Stock history' });
  }, [navigation, name]);

  const loadFirstPage = useCallback(
    async (isPullToRefresh = false) => {
      const reqId = ++requestId.current;
      if (isPullToRefresh) setRefreshing(true);
      else setLoading(true);
      setError('');

      try {
        const data = await getMovements(id, { page: 1, pageSize: PAGE_SIZE });
        if (reqId !== requestId.current) return;
        setItems(data.items);
        setTotal(data.total);
        setPage(1);
      } catch (e) {
        if (reqId === requestId.current) setError(getErrorMessage(e));
      } finally {
        if (reqId === requestId.current) {
          setLoading(false);
          setRefreshing(false);
        }
      }
    },
    [id]
  );

  useFocusEffect(
    useCallback(() => {
      loadFirstPage();
    }, [loadFirstPage])
  );

  async function loadMore() {
    if (loading || loadingMore || refreshing || items.length >= total) return;
    const reqId = requestId.current;
    setLoadingMore(true);
    try {
      const data = await getMovements(id, { page: page + 1, pageSize: PAGE_SIZE });
      if (reqId !== requestId.current) return;
      setItems((previous) => [...previous, ...data.items]);
      setPage(data.page);
    } catch (e) {
      setError(getErrorMessage(e));
    } finally {
      setLoadingMore(false);
    }
  }

  function renderItem({ item }) {
    const info = TYPES[item.type] ?? { label: item.type, sign: 0 };
    const amount =
      info.sign > 0 ? `+${item.quantity}` : info.sign < 0 ? `−${item.quantity}` : `→ ${item.balanceAfter}`;
    const amountStyle =
      info.sign > 0 ? styles.plus : info.sign < 0 ? styles.minus : styles.neutral;

    return (
      <View style={styles.row}>
        <View style={styles.left}>
          <Text style={styles.type}>
            {info.label}
            {item.orderId ? ` #${item.orderId}` : ''}
          </Text>
          <Text style={styles.date}>{formatDateTime(item.createdAt)}</Text>
          {item.note ? <Text style={styles.note} numberOfLines={2}>{item.note}</Text> : null}
        </View>
        <View style={styles.right}>
          <Text style={[styles.amount, amountStyle]}>{amount}</Text>
          <Text style={styles.balance}>Balance {item.balanceAfter}</Text>
        </View>
      </View>
    );
  }

  return (
    <View style={styles.screen}>
      {error !== '' && (
        <Pressable style={styles.errorBox} onPress={() => loadFirstPage()}>
          <Text style={styles.errorText}>{error}</Text>
          <Text style={styles.retry}>Tap to retry</Text>
        </Pressable>
      )}

      {loading && items.length === 0 ? (
        <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />
      ) : (
        <FlatList
          data={items}
          keyExtractor={(item) => String(item.id)}
          renderItem={renderItem}
          refreshing={refreshing}
          onRefresh={() => loadFirstPage(true)}
          onEndReached={loadMore}
          onEndReachedThreshold={0.5}
          contentContainerStyle={styles.listContent}
          ListHeaderComponent={
            total > 0 ? <Text style={styles.count}>{total} changes · newest first</Text> : null
          }
          ListEmptyComponent={
            !loading && error === '' ? <Text style={styles.empty}>No stock changes yet.</Text> : null
          }
          ListFooterComponent={
            loadingMore ? <ActivityIndicator style={styles.footer} color={colors.primary} /> : null
          }
        />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.background },
  listContent: { padding: spacing.lg, paddingBottom: spacing.xl },
  count: { color: colors.muted, fontSize: fontSize.small, marginBottom: spacing.sm },
  row: {
    flexDirection: 'row',
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 10,
    padding: spacing.md,
    marginBottom: spacing.sm,
  },
  left: { flex: 1, marginRight: spacing.sm },
  type: { fontSize: fontSize.body, fontWeight: '600', color: colors.text },
  date: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  note: { fontSize: fontSize.small, color: colors.text, marginTop: spacing.xs, fontStyle: 'italic' },
  right: { alignItems: 'flex-end', justifyContent: 'center' },
  amount: { fontSize: fontSize.title, fontWeight: '700' },
  plus: { color: colors.primary },
  minus: { color: colors.danger },
  neutral: { color: colors.warning },
  balance: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  errorBox: { backgroundColor: colors.dangerBg, borderRadius: 8, padding: spacing.md, margin: spacing.lg, marginBottom: 0 },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  retry: { color: colors.danger, fontSize: fontSize.small, fontWeight: '600', marginTop: spacing.xs },
  spinner: { marginTop: spacing.xl },
  empty: { textAlign: 'center', color: colors.muted, marginTop: spacing.xl },
  footer: { marginVertical: spacing.md },
});
