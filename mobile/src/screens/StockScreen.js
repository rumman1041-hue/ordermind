// File: mobile/src/screens/StockScreen.js
// Owner: Mehreen
// Stock in / Stock out / Count for one product.
// Shows the stock AFTER the change before you save, so mistakes are easy to spot.
// UPDATED in Sprint 4: can open on a chosen tab with a suggested quantity
// (Restock from the Low-stock screen), and has a "History" button in the header.

import React, { useEffect, useLayoutEffect, useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { getProduct } from '../api/products';
import { changeStock } from '../api/stock';
import { getErrorMessage, getFieldErrors } from '../api/client';
import FormField from '../components/FormField';
import { colors, fontSize, spacing } from '../theme';

const MODES = [
  { key: 'in', label: 'Stock in', help: 'Goods arrived from a supplier.', quantityLabel: 'Quantity received *' },
  { key: 'out', label: 'Stock out', help: 'Damaged, expired or used. Not for orders.', quantityLabel: 'Quantity removed *' },
  { key: 'adjust', label: 'Count', help: 'You counted the shelf. Enter the real number.', quantityLabel: 'Counted quantity *' },
];

export default function StockScreen({ route, navigation }) {
  // mode and suggested are optional: Restock sends { mode: 'in', suggested: 8 }.
  const { id, mode: startMode, suggested } = route.params;

  const [product, setProduct] = useState(null);
  const [mode, setMode] = useState(startMode ?? 'in');
  const [quantity, setQuantity] = useState(suggested ? String(suggested) : '');
  const [note, setNote] = useState('');
  const [errors, setErrors] = useState({});
  const [generalError, setGeneralError] = useState('');
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  // "History" in the header: this product's stock movements.
  useLayoutEffect(() => {
    navigation.setOptions({
      headerRight: () => (
        <Pressable
          onPress={() => navigation.navigate('Movements', { id, name: product?.name })}
          hitSlop={10}
        >
          <Text style={styles.headerButton}>History</Text>
        </Pressable>
      ),
    });
  }, [navigation, id, product]);

  useEffect(() => {
    let cancelled = false;
    (async () => {
      try {
        const p = await getProduct(id);
        if (cancelled) return;
        setProduct(p);
        navigation.setOptions({ title: p.name });
      } catch (e) {
        if (!cancelled) setGeneralError(getErrorMessage(e));
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [id, navigation]);

  const current = MODES.find((m) => m.key === mode);
  const qty = Number(quantity);
  const qtyIsWhole = quantity.trim() !== '' && Number.isInteger(qty);

  // Preview of the stock after saving (null if the input is not a whole number yet).
  let after = null;
  if (product && qtyIsWhole) {
    if (mode === 'in') after = product.stockQty + qty;
    if (mode === 'out') after = product.stockQty - qty;
    if (mode === 'adjust') after = qty;
  }

  function chooseMode(key) {
    setMode(key);
    setErrors({});
    setGeneralError('');
  }

  function validate() {
    const e = {};
    if (!qtyIsWhole) e.quantity = 'Enter a whole number.';
    else if (mode !== 'adjust' && qty <= 0) e.quantity = 'Quantity must be greater than 0.';
    else if (mode === 'adjust' && qty < 0) e.quantity = 'Counted quantity cannot be negative.';
    else if (mode === 'out' && qty > product.stockQty) e.quantity = `Only ${product.stockQty} in stock.`;
    else if (mode === 'adjust' && qty === product.stockQty) e.quantity = 'Same as current stock. Nothing to change.';
    return e;
  }

  async function save() {
    const e = validate();
    setErrors(e);
    setGeneralError('');
    if (Object.keys(e).length > 0) return;

    setSaving(true);
    try {
      await changeStock(id, { type: mode, quantity: qty, note: note.trim() || null });
      navigation.goBack(); // the product form refreshes its stock when it comes back into focus
    } catch (err) {
      // 409 example: "Not enough stock." + "Atta 20kg: requested 5, only 3 in stock."
      const fieldErrors = getFieldErrors(err);
      const shortage = Object.values(fieldErrors)[0];
      setErrors(err?.response?.status === 400 ? fieldErrors : {});
      setGeneralError(
        err?.response?.status === 409 && shortage
          ? `${getErrorMessage(err)} ${shortage}`
          : getErrorMessage(err)
      );
      setSaving(false);
    }
  }

  if (loading) {
    return <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />;
  }

  if (!product) {
    return (
      <View style={styles.screen}>
        <View style={[styles.errorBox, styles.margin]}>
          <Text style={styles.errorText}>{generalError || 'Product not found.'}</Text>
        </View>
      </View>
    );
  }

  return (
    <KeyboardAvoidingView
      style={styles.screen}
      behavior={Platform.OS === 'ios' ? 'padding' : undefined}
    >
      <ScrollView contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
        {/* Current stock */}
        <View style={styles.card}>
          <Text style={styles.label}>Current stock</Text>
          <Text style={styles.bigNumber}>
            {product.stockQty} <Text style={styles.unit}>{product.unit}</Text>
          </Text>
          <Text style={styles.muted}>Minimum: {product.minStock}</Text>
        </View>

        {/* In / Out / Count */}
        <View style={styles.segment}>
          {MODES.map((m) => (
            <Pressable
              key={m.key}
              onPress={() => chooseMode(m.key)}
              style={[styles.segmentButton, mode === m.key && styles.segmentSelected]}
            >
              <Text style={[styles.segmentText, mode === m.key && styles.segmentTextSelected]}>
                {m.label}
              </Text>
            </Pressable>
          ))}
        </View>
        <Text style={styles.help}>{current.help}</Text>

        {generalError !== '' && (
          <View style={styles.errorBox}>
            <Text style={styles.errorText}>{generalError}</Text>
          </View>
        )}

        <FormField
          label={current.quantityLabel}
          value={quantity}
          onChangeText={(text) => {
            setQuantity(text);
            setErrors({});
          }}
          keyboardType="number-pad"
          placeholder="e.g. 10"
          error={errors.quantity}
        />
        <FormField
          label="Note"
          value={note}
          onChangeText={setNote}
          placeholder={mode === 'in' ? 'e.g. From Al-Noor Traders' : 'e.g. 2 bags torn'}
          error={errors.note}
        />

        {/* Preview */}
        {after !== null && (
          <View style={[styles.preview, after < 0 && styles.previewBad]}>
            <Text style={styles.previewText}>
              Stock after saving: {product.stockQty} → {after} {product.unit}
            </Text>
          </View>
        )}

        <Pressable
          onPress={save}
          disabled={saving}
          style={({ pressed }) => [styles.saveButton, (pressed || saving) && styles.pressed]}
        >
          {saving ? (
            <ActivityIndicator color={colors.primaryText} />
          ) : (
            <Text style={styles.saveText}>Save {current.label.toLowerCase()}</Text>
          )}
        </Pressable>
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.background },
  content: { padding: spacing.lg, paddingBottom: spacing.xl * 2 },
  margin: { margin: spacing.lg },
  headerButton: { color: colors.primaryText, fontSize: fontSize.body, fontWeight: '600' },
  spinner: { marginTop: spacing.xl },
  card: {
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 10,
    padding: spacing.md,
    marginBottom: spacing.md,
  },
  label: { fontSize: fontSize.small, fontWeight: '600', color: colors.text },
  bigNumber: { fontSize: 32, fontWeight: '700', color: colors.text, marginVertical: spacing.xs },
  unit: { fontSize: fontSize.title, fontWeight: '400', color: colors.muted },
  muted: { fontSize: fontSize.small, color: colors.muted },
  segment: {
    flexDirection: 'row',
    borderWidth: 1,
    borderColor: colors.primary,
    borderRadius: 10,
    overflow: 'hidden',
  },
  segmentButton: { flex: 1, paddingVertical: 10, alignItems: 'center', backgroundColor: colors.card },
  segmentSelected: { backgroundColor: colors.primary },
  segmentText: { color: colors.primary, fontWeight: '600', fontSize: fontSize.body },
  segmentTextSelected: { color: colors.primaryText },
  help: { color: colors.muted, fontSize: fontSize.small, marginTop: spacing.sm, marginBottom: spacing.md },
  errorBox: { backgroundColor: colors.dangerBg, borderRadius: 8, padding: spacing.md, marginBottom: spacing.md },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  preview: { backgroundColor: colors.card, borderRadius: 8, padding: spacing.md, borderWidth: 1, borderColor: colors.primary },
  previewBad: { borderColor: colors.danger },
  previewText: { color: colors.text, fontSize: fontSize.body, fontWeight: '600' },
  saveButton: {
    backgroundColor: colors.primary,
    borderRadius: 10,
    paddingVertical: 14,
    alignItems: 'center',
    marginTop: spacing.md,
  },
  pressed: { opacity: 0.7 },
  saveText: { color: colors.primaryText, fontSize: fontSize.title, fontWeight: '600' },
});
