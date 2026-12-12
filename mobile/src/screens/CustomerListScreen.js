// File: mobile/src/screens/CustomerListScreen.js
// Owner: Mehreen
// Customer list: search by name, shop or phone; pull to refresh; loads more on scroll.

import React, { useCallback, useEffect, useLayoutEffect, useRef, useState } from 'react';
import {
  ActivityIndicator,
  FlatList,
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { useFocusEffect } from '@react-navigation/native';
import { listCustomers } from '../api/customers';
import { getErrorMessage } from '../api/client';
import CustomerCard from '../components/CustomerCard';
import { colors, fontSize, spacing } from '../theme';

const PAGE_SIZE = 20;

export default function CustomerListScreen({ navigation }) {
  const [search, setSearch] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState('');
  const requestId = useRef(0);

  useLayoutEffect(() => {
    navigation.setOptions({
      headerRight: () => (
        <Pressable onPress={() => navigation.navigate('CustomerForm')} hitSlop={10}>
          <Text style={styles.headerButton}>+ Add</Text>
        </Pressable>
      ),
    });
  }, [navigation]);

  // Search 400 ms after typing stops.
  useEffect(() => {
    const timer = setTimeout(() => setSearchTerm(search), 400);
    return () => clearTimeout(timer);
  }, [search]);

  const loadFirstPage = useCallback(
    async (isPullToRefresh = false) => {
      const id = ++requestId.current;
      if (isPullToRefresh) setRefreshing(true);
      else setLoading(true);
      setError('');

      try {
        const data = await listCustomers({ search: searchTerm, page: 1, pageSize: PAGE_SIZE });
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
    },
    [searchTerm]
  );

  // Reload on open, on return from another screen, and when the search changes.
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
      const data = await listCustomers({ search: searchTerm, page: page + 1, pageSize: PAGE_SIZE });
      if (id !== requestId.current) return;
      setItems((previous) => [...previous, ...data.items]);
      setPage(data.page);
    } catch (e) {
      setError(getErrorMessage(e));
    } finally {
      setLoadingMore(false);
    }
  }

  return (
    <View style={styles.screen}>
      <View style={styles.searchBox}>
        <TextInput
          style={styles.searchInput}
          placeholder="Search name, shop or phone"
          placeholderTextColor={colors.muted}
          value={search}
          onChangeText={setSearch}
          autoCapitalize="none"
          autoCorrect={false}
          returnKeyType="search"
        />
        {search !== '' && (
          <Pressable onPress={() => setSearch('')} hitSlop={10}>
            <Text style={styles.clear}>✕</Text>
          </Pressable>
        )}
      </View>

      {error !== '' && (
        <Pressable style={styles.errorBox} onPress={() => loadFirstPage()}>
          <Text style={styles.errorText}>{error}</Text>
          <Text style={styles.retry}>Tap to retry</Text>
        </Pressable>
      )}

      {!loading && error === '' && (
        <Text style={styles.count}>
          {total} {total === 1 ? 'customer' : 'customers'}
        </Text>
      )}

      {loading && items.length === 0 ? (
        <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />
      ) : (
        <FlatList
          data={items}
          keyExtractor={(item) => String(item.id)}
          renderItem={({ item }) => (
            <CustomerCard
              customer={item}
              onPress={() => navigation.navigate('CustomerDetail', { id: item.id })}
            />
          )}
          refreshing={refreshing}
          onRefresh={() => loadFirstPage(true)}
          onEndReached={loadMore}
          onEndReachedThreshold={0.5}
          keyboardShouldPersistTaps="handled"
          contentContainerStyle={styles.listContent}
          ListEmptyComponent={
            !loading && error === '' ? (
              <Text style={styles.empty}>
                {searchTerm ? `No customers match "${searchTerm}".` : 'No customers yet. Tap "+ Add".'}
              </Text>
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
  headerButton: { color: colors.primaryText, fontSize: fontSize.body, fontWeight: '600' },
  searchBox: {
    flexDirection: 'row',
    alignItems: 'center',
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 10,
    marginHorizontal: spacing.lg,
    marginVertical: spacing.md,
    paddingHorizontal: spacing.md,
  },
  searchInput: { flex: 1, paddingVertical: 10, fontSize: fontSize.body, color: colors.text },
  clear: { color: colors.muted, fontSize: fontSize.title, paddingLeft: spacing.sm },
  count: { color: colors.muted, fontSize: fontSize.small, marginHorizontal: spacing.lg, marginBottom: spacing.sm },
  errorBox: {
    backgroundColor: colors.dangerBg,
    borderRadius: 8,
    padding: spacing.md,
    marginHorizontal: spacing.lg,
    marginBottom: spacing.sm,
  },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  retry: { color: colors.danger, fontSize: fontSize.small, fontWeight: '600', marginTop: spacing.xs },
  spinner: { marginTop: spacing.xl },
  listContent: { paddingBottom: spacing.xl },
  empty: { textAlign: 'center', color: colors.muted, marginTop: spacing.xl, paddingHorizontal: spacing.lg },
  footer: { marginVertical: spacing.md },
});
