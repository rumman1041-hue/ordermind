// File: mobile/src/screens/ProductListScreen.js
// Owner: Mehreen
// Product list: search box, sort menu, pull to refresh, loads more when you scroll down.
// Tap a product to edit it; "+ Add" in the header to create one.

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
import { listProducts } from '../api/products';
import { getErrorMessage } from '../api/client';
import ProductCard from '../components/ProductCard';
import SortChips from '../components/SortChips';
import { colors, fontSize, spacing } from '../theme';

const PAGE_SIZE = 20;

export default function ProductListScreen({ navigation }) {
  const [search, setSearch] = useState('');          // what is in the box right now
  const [searchTerm, setSearchTerm] = useState('');  // what we actually search for (after a pause)
  const [sort, setSort] = useState(null);
  const [items, setItems] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  const [refreshing, setRefreshing] = useState(false);
  const [loadingMore, setLoadingMore] = useState(false);
  const [error, setError] = useState('');

  // Every new search gets a number. If an OLD request finishes late, we ignore it,
  // so typing fast never shows results for an old word.
  const requestId = useRef(0);

  // "+ Add" button in the green header.
  useLayoutEffect(() => {
    navigation.setOptions({
      headerRight: () => (
        <Pressable onPress={() => navigation.navigate('ProductForm')} hitSlop={10}>
          <Text style={styles.headerButton}>+ Add</Text>
        </Pressable>
      ),
    });
  }, [navigation]);

  // Wait until the user stops typing for 400 ms before searching (fewer server calls).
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
        const data = await listProducts({ search: searchTerm, sort, page: 1, pageSize: PAGE_SIZE });
        if (id !== requestId.current) return; // a newer request started: ignore this one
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
    [searchTerm, sort]
  );

  // Runs when the screen opens, when you come BACK to it (e.g. after saving a product),
  // and whenever the search or sort changes. This stops the list from showing old data.
  useFocusEffect(
    useCallback(() => {
      loadFirstPage();
    }, [loadFirstPage])
  );

  // Scrolled near the bottom: fetch the next page and add it to the list.
  async function loadMore() {
    if (loading || loadingMore || refreshing || items.length >= total) return;
    const id = requestId.current;
    setLoadingMore(true);
    try {
      const data = await listProducts({ search: searchTerm, sort, page: page + 1, pageSize: PAGE_SIZE });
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
      {/* Search box */}
      <View style={styles.searchBox}>
        <TextInput
          style={styles.searchInput}
          placeholder="Search name, SKU or alias (e.g. cheeni)"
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

      {/* Sort menu */}
      <SortChips value={sort} onChange={setSort} />

      {/* Error banner with retry */}
      {error !== '' && (
        <Pressable style={styles.errorBox} onPress={() => loadFirstPage()}>
          <Text style={styles.errorText}>{error}</Text>
          <Text style={styles.retry}>Tap to retry</Text>
        </Pressable>
      )}

      {!loading && error === '' && (
        <Text style={styles.count}>
          {total} {total === 1 ? 'product' : 'products'}
        </Text>
      )}

      {loading && items.length === 0 ? (
        <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />
      ) : (
        <FlatList
          data={items}
          keyExtractor={(item) => String(item.id)}
          renderItem={({ item }) => (
            <ProductCard
              product={item}
              onPress={() => navigation.navigate('ProductForm', { id: item.id })}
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
                {searchTerm ? `No products match "${searchTerm}".` : 'No products yet. Tap "+ Add".'}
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
    marginTop: spacing.md,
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
