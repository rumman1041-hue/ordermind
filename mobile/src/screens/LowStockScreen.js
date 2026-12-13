// File: mobile/src/screens/LowStockScreen.js
// Owner: Mehreen
// Products at or below their minimum, MOST SHORT FIRST (the server's min-heap decides the order).
// "Restock" opens Stock in with the shortfall already filled in. Tap a row for its history.

import React, { useCallback, useRef, useState } from 'react';
import { ActivityIndicator, FlatList, Pressable, StyleSheet, Text, View } from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import { getLowStock } from '../api/stockReports';
import { getErrorMessage } from '../api/client';
import { colors, fontSize, spacing } from '../theme';

const PAGE_SIZE = 20;

export default function LowStockScreen({ navigation }) {
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState('');
  const requestId = useRef(0);

  const loadFirstPage = useCallback(async (isPullToRefresh = false) => {
    const id = ++requestId.current;
    if (isPullToRefresh) setRefreshing(true);
    else setLoading(true);
    setError('');

    try {
      const data = await getLowStock({ page: 1, pageSize: PAGE_SIZE });
      if (id !== requestId.current) return;
      setItems(data.items);
      setTotal(data.total);
      setPage(1);
    } catch (e) {
      if (id === requestId.current) setError(getErrorMessage(e));
    } finally {
      if (id === requestId.current) {
        setLoading(false);
        setRefreshing(false);
      }
    }
  }, []);

  // Reload every time the screen is shown, e.g. after restocking a product.
  useFocusEffect(
    useCallback(() => {
      loadFirstPage();
    }, [loadFirstPage])
  );

  async function loadMore() {
    if (loading || loadingMore || refreshing || items.length >= total) return;
    const id = requestId.current;
    setLoadingMore(true);
    try {
      const data = await getLowStock({ page: page + 1, pageSize: PAGE_SIZE });
      if (id !== requestId.current) return;
      setItems((previous) => [...previous, ...data.items]);
      setPage(data.page);
    } catch (e) {
      setError(getErrorMessage(e));
    } finally {
      setLoadingMore(false);
    }
  }

  function restock(item) {
    navigation.navigate('Stock', {
      id: item.productId,
      mode: 'in',
      suggested: item.shortfall > 0 ? item.shortfall : null,
    });
  }

  function renderItem({ item }) {
    const outOfStock = item.stockQty === 0;
    return (
      <Pressable
        onPress={() => navigation.navigate('Movements', { id: item.productId, name: item.name })}
        style={({ pressed }) => [styles.card, outOfStock && styles.cardEmpty, pressed && styles.pressed]}
      >
        <View style={styles.info}>
          <Text style={styles.name} numberOfLines={1}>{item.name}</Text>
          <Text style={styles.meta}>
            Stock {item.stockQty} / min {item.minStock} {item.unit}
          </Text>
          <View style={[styles.badge, outOfStock ? styles.badgeEmpty : styles.badgeLow]}>
            <Text style={[styles.badgeText, outOfStock ? styles.badgeTextEmpty : styles.badgeTextLow]}>
              {outOfStock ? 'Out of stock' : item.shortfall > 0 ? `Short by ${item.shortfall}` : 'At minimum'}
            </Text>
          </View>
        </View>

        <Pressable onPress={() => restock(item)} style={styles.restockButton} hitSlop={6}>
          <Text style={styles.restockText}>Restock</Text>
        </Pressable>
      </Pressable>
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

      {!loading && error === '' && total > 0 && (
        <Text style={styles.count}>
          {total} {total === 1 ? 'product needs' : 'products need'} restocking · most urgent first
        </Text>
      )}

      {loading && items.length === 0 ? (
        <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />
      ) : (
        <FlatList
          data={items}
          keyExtractor={(item) => String(item.productId)}
          renderItem={renderItem}
          refreshing={refreshing}
          onRefresh={() => loadFirstPage(true)}
          onEndReached={loadMore}
          onEndReachedThreshold={0.5}
          contentContainerStyle={styles.listContent}
          ListEmptyComponent={
            !loading && error === '' ? (
              <View style={styles.emptyBox}>
                <Text style={styles.emptyTitle}>All stocked up ✓</Text>
                <Text style={styles.empty}>No product is at or below its minimum.</Text>
              </View>
            ) : null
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
  count: { color: colors.muted, fontSize: fontSize.small, marginHorizontal: spacing.lg, marginTop: spacing.md },
  listContent: { paddingTop: spacing.md, paddingBottom: spacing.xl },
  card: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderLeftWidth: 5,
    borderLeftColor: colors.warning,
    borderRadius: 10,
    padding: spacing.md,
    marginHorizontal: spacing.lg,
    marginBottom: spacing.sm,
  },
  cardEmpty: { borderLeftColor: colors.danger },
  pressed: { opacity: 0.7 },
  info: { flex: 1, marginRight: spacing.sm },
  name: { fontSize: fontSize.title, fontWeight: '600', color: colors.text },
  meta: { fontSize: fontSize.small, color: colors.muted, marginTop: 2 },
  badge: { alignSelf: 'flex-start', borderRadius: 6, paddingHorizontal: spacing.sm, paddingVertical: 2, marginTop: spacing.xs },
  badgeLow: { backgroundColor: colors.warningBg },
  badgeEmpty: { backgroundColor: colors.dangerBg },
  badgeText: { fontSize: fontSize.small, fontWeight: '600' },
  badgeTextLow: { color: colors.warning },
  badgeTextEmpty: { color: colors.danger },
  restockButton: {
    backgroundColor: colors.primary,
    borderRadius: 8,
    paddingHorizontal: spacing.md,
    paddingVertical: 8,
  },
  restockText: { color: colors.primaryText, fontWeight: '600', fontSize: fontSize.small },
  errorBox: { backgroundColor: colors.dangerBg, borderRadius: 8, padding: spacing.md, margin: spacing.lg, marginBottom: 0 },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  retry: { color: colors.danger, fontSize: fontSize.small, fontWeight: '600', marginTop: spacing.xs },
  spinner: { marginTop: spacing.xl },
  emptyBox: { alignItems: 'center', marginTop: spacing.xl * 2, paddingHorizontal: spacing.lg },
  emptyTitle: { fontSize: fontSize.heading, fontWeight: '700', color: colors.primary },
  empty: { color: colors.muted, marginTop: spacing.sm, textAlign: 'center' },
  footer: { marginVertical: spacing.md },
});
