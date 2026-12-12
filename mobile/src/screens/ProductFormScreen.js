// File: mobile/src/screens/ProductFormScreen.js
// Owner: Mehreen
// One screen for both ADD (no id) and EDIT (id passed from the list).
// Checks the input on the phone first (name required, price > 0, stock >= 0),
// then shows any errors the server sends back next to the right field.
// UPDATED in Sprint 3: "Stock in / out" button, and stock refreshes when you come back.

import React, { useCallback, useEffect, useLayoutEffect, useState } from 'react';
import { useFocusEffect } from '@react-navigation/native';
import {
  ActivityIndicator,
  Alert,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  ScrollView,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import { createProduct, deleteProduct, getProduct, updateProduct } from '../api/products';
import { getErrorMessage, getFieldErrors } from '../api/client';
import FormField from '../components/FormField';
import { colors, fontSize, spacing } from '../theme';

const EMPTY_FORM = {
  name: '',
  sku: '',
  aliases: '',
  unit: '',
  price: '',
  stockQty: '0',
  minStock: '0',
};

// "12" -> true, "-1" / "1.5" / "" / "abc" -> false
function isWholeNumberZeroOrMore(text) {
  if (text.trim() === '') return false;
  const n = Number(text);
  return Number.isInteger(n) && n >= 0;
}

export default function ProductFormScreen({ route, navigation }) {
  const id = route.params?.id;
  const isEdit = id != null;

  const [form, setForm] = useState(EMPTY_FORM);
  const [errors, setErrors] = useState({});
  const [generalError, setGeneralError] = useState('');
  const [loading, setLoading] = useState(isEdit);
  const [saving, setSaving] = useState(false);

  useLayoutEffect(() => {
    navigation.setOptions({ title: isEdit ? 'Edit product' : 'Add product' });
  }, [navigation, isEdit]);

  // EDIT: load the product and fill the boxes.
  useEffect(() => {
    if (!isEdit) return;
    let cancelled = false;

    (async () => {
      try {
        const p = await getProduct(id);
        if (cancelled) return;
        setForm({
          name: p.name,
          sku: p.sku ?? '',
          aliases: p.aliases.join(', '),
          unit: p.unit,
          price: String(p.price),
          stockQty: String(p.stockQty),
          minStock: String(p.minStock),
        });
      } catch (e) {
        if (!cancelled) setGeneralError(getErrorMessage(e));
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();

    return () => {
      cancelled = true;
    };
  }, [id, isEdit]);

  // EDIT: when you come back from the Stock screen, refresh ONLY the stock number,
  // so any unsaved changes in the other boxes are kept.
  useFocusEffect(
    useCallback(() => {
      if (!isEdit || loading) return;
      let cancelled = false;
      getProduct(id)
        .then((p) => {
          if (!cancelled) setForm((previous) => ({ ...previous, stockQty: String(p.stockQty) }));
        })
        .catch(() => {});
      return () => {
        cancelled = true;
      };
    }, [id, isEdit, loading])
  );

  // Returns a function that updates one field, e.g. setField('name')("Atta")
  const setField = (field) => (value) => {
    setForm((previous) => ({ ...previous, [field]: value }));
    setErrors((previous) => ({ ...previous, [field]: undefined })); // clear that field's error
  };

  function validate() {
    const e = {};
    if (form.name.trim() === '') e.name = 'Name is required.';
    if (form.unit.trim() === '') e.unit = 'Unit is required (bag, carton, kg, piece).';

    const price = Number(form.price);
    if (form.price.trim() === '' || Number.isNaN(price) || price <= 0) {
      e.price = 'Price must be greater than 0.';
    }
    if (!isEdit && !isWholeNumberZeroOrMore(form.stockQty)) {
      e.stockQty = 'Stock must be a whole number, 0 or more.';
    }
    if (!isWholeNumberZeroOrMore(form.minStock)) {
      e.minStock = 'Minimum stock must be a whole number, 0 or more.';
    }
    return e;
  }

  async function save() {
    const e = validate();
    setErrors(e);
    setGeneralError('');
    if (Object.keys(e).length > 0) return; // fix the red fields first

    const body = {
      name: form.name.trim(),
      sku: form.sku.trim() === '' ? null : form.sku.trim(),
      aliases: form.aliases
        .split(',')
        .map((a) => a.trim())
        .filter((a) => a !== ''),
      unit: form.unit.trim(),
      price: Number(form.price),
      minStock: Number(form.minStock),
    };

    setSaving(true);
    try {
      if (isEdit) {
        await updateProduct(id, body);
      } else {
        await createProduct({ ...body, stockQty: Number(form.stockQty) });
      }
      navigation.goBack(); // the list reloads itself when it comes back into focus
    } catch (err) {
      setErrors(getFieldErrors(err));    // e.g. "Another product already uses this SKU."
      setGeneralError(getErrorMessage(err));
      setSaving(false);
    }
  }

  function confirmDelete() {
    Alert.alert(
      'Delete product?',
      `"${form.name}" will be removed from the list. Old orders will still show it.`,
      [
        { text: 'Cancel', style: 'cancel' },
        {
          text: 'Delete',
          style: 'destructive',
          onPress: async () => {
            try {
              await deleteProduct(id);
              navigation.goBack();
            } catch (err) {
              setGeneralError(getErrorMessage(err));
            }
          },
        },
      ]
    );
  }

  if (loading) {
    return <ActivityIndicator style={styles.spinner} size="large" color={colors.primary} />;
  }

  return (
    <KeyboardAvoidingView
      style={styles.screen}
      behavior={Platform.OS === 'ios' ? 'padding' : undefined}
    >
      <ScrollView contentContainerStyle={styles.content} keyboardShouldPersistTaps="handled">
        {generalError !== '' && (
          <View style={styles.errorBox}>
            <Text style={styles.errorText}>{generalError}</Text>
          </View>
        )}

        <FormField
          label="Name *"
          value={form.name}
          onChangeText={setField('name')}
          placeholder="e.g. Cheeni 50kg"
          error={errors.name}
        />
        <FormField
          label="SKU"
          value={form.sku}
          onChangeText={setField('sku')}
          placeholder="e.g. CH-50 (optional)"
          autoCapitalize="characters"
          error={errors.sku}
        />
        <FormField
          label="Other names (aliases)"
          value={form.aliases}
          onChangeText={setField('aliases')}
          placeholder="e.g. cheeni, sugar, shakar"
          autoCapitalize="none"
          hint="Separate with commas. Customers' words for this product."
          error={errors.aliases}
        />
        <FormField
          label="Unit *"
          value={form.unit}
          onChangeText={setField('unit')}
          placeholder="bag, carton, kg, piece"
          autoCapitalize="none"
          error={errors.unit}
        />
        <FormField
          label="Price (Rs) *"
          value={form.price}
          onChangeText={setField('price')}
          placeholder="e.g. 7500"
          keyboardType="decimal-pad"
          error={errors.price}
        />

        {isEdit ? (
          <View style={styles.stockInfo}>
            <Text style={styles.stockLabel}>Current stock</Text>
            <Text style={styles.stockValue}>
              {form.stockQty} {form.unit}
            </Text>
            <Pressable
              onPress={() => navigation.navigate('Stock', { id })}
              style={({ pressed }) => [styles.stockButton, pressed && styles.pressed]}
            >
              <Text style={styles.stockButtonText}>Stock in / out</Text>
            </Pressable>
          </View>
        ) : (
          <FormField
            label="Opening stock *"
            value={form.stockQty}
            onChangeText={setField('stockQty')}
            keyboardType="number-pad"
            error={errors.stockQty}
          />
        )}

        <FormField
          label="Minimum stock *"
          value={form.minStock}
          onChangeText={setField('minStock')}
          keyboardType="number-pad"
          hint="Below or at this number, the product shows as Low stock."
          error={errors.minStock}
        />

        <Pressable
          onPress={save}
          disabled={saving}
          style={({ pressed }) => [styles.saveButton, (pressed || saving) && styles.pressed]}
        >
          {saving ? (
            <ActivityIndicator color={colors.primaryText} />
          ) : (
            <Text style={styles.saveText}>{isEdit ? 'Save changes' : 'Add product'}</Text>
          )}
        </Pressable>

        {isEdit && (
          <Pressable onPress={confirmDelete} style={styles.deleteButton}>
            <Text style={styles.deleteText}>Delete product</Text>
          </Pressable>
        )}
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.background },
  content: { padding: spacing.lg, paddingBottom: spacing.xl * 2 },
  spinner: { marginTop: spacing.xl },
  errorBox: { backgroundColor: colors.dangerBg, borderRadius: 8, padding: spacing.md, marginBottom: spacing.md },
  errorText: { color: colors.danger, fontSize: fontSize.small },
  stockInfo: {
    backgroundColor: colors.card,
    borderWidth: 1,
    borderColor: colors.border,
    borderRadius: 8,
    padding: spacing.md,
    marginBottom: spacing.md,
  },
  stockLabel: { fontSize: fontSize.small, fontWeight: '600', color: colors.text },
  stockValue: { fontSize: fontSize.heading, fontWeight: '700', color: colors.text, marginVertical: spacing.xs },
  stockButton: {
    borderWidth: 1,
    borderColor: colors.primary,
    borderRadius: 8,
    paddingVertical: 10,
    alignItems: 'center',
    marginTop: spacing.sm,
  },
  stockButtonText: { color: colors.primary, fontWeight: '600', fontSize: fontSize.body },
  saveButton: {
    backgroundColor: colors.primary,
    borderRadius: 10,
    paddingVertical: 14,
    alignItems: 'center',
    marginTop: spacing.sm,
  },
  pressed: { opacity: 0.7 },
  saveText: { color: colors.primaryText, fontSize: fontSize.title, fontWeight: '600' },
  deleteButton: { alignItems: 'center', paddingVertical: 14, marginTop: spacing.sm },
  deleteText: { color: colors.danger, fontSize: fontSize.body, fontWeight: '600' },
});
