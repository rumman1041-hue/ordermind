// File: mobile/src/screens/CustomerFormScreen.js
// Owner: Mehreen
// One screen for ADD (no id) and EDIT (id from the detail screen).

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
import { createCustomer, getCustomer, updateCustomer } from '../api/customers';
import { getErrorMessage, getFieldErrors } from '../api/client';
import { formatPhone, normalizePhone } from '../utils/phone';
import FormField from '../components/FormField';
import { colors, fontSize, spacing } from '../theme';

const EMPTY_FORM = { name: '', shopName: '', phone: '', address: '', notes: '' };

export default function CustomerFormScreen({ route, navigation }) {
  const id = route.params?.id;
  const isEdit = id != null;

  const [form, setForm] = useState(EMPTY_FORM);
  const [errors, setErrors] = useState({});
  const [generalError, setGeneralError] = useState('');
  const [loading, setLoading] = useState(isEdit);
  const [saving, setSaving] = useState(false);

  useLayoutEffect(() => {
    navigation.setOptions({ title: isEdit ? 'Edit customer' : 'Add customer' });
  }, [navigation, isEdit]);

  useEffect(() => {
    if (!isEdit) return;
    let cancelled = false;

    (async () => {
      try {
        const c = await getCustomer(id);
        if (cancelled) return;
        setForm({
          name: c.name,
          shopName: c.shopName ?? '',
          phone: formatPhone(c.phone),
          address: c.address ?? '',
          notes: c.notes ?? '',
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

  const setField = (field) => (value) => {
    setForm((previous) => ({ ...previous, [field]: value }));
    setErrors((previous) => ({ ...previous, [field]: undefined }));
  };

  function validate() {
    const e = {};
    if (form.name.trim() === '') e.name = 'Name is required.';
    if (form.phone.trim() === '') e.phone = 'Phone is required.';
    else if (normalizePhone(form.phone) === null) e.phone = 'Enter a Pakistani mobile number, e.g. 0300 1234567.';
    return e;
  }

  async function save() {
    const e = validate();
    setErrors(e);
    setGeneralError('');
    if (Object.keys(e).length > 0) return;

    const body = {
      name: form.name.trim(),
      shopName: form.shopName.trim() || null,
      phone: form.phone.trim(), // the server cleans it to 03XXXXXXXXX
      address: form.address.trim() || null,
      notes: form.notes.trim() || null,
    };

    setSaving(true);
    try {
      if (isEdit) await updateCustomer(id, body);
      else await createCustomer(body);
      navigation.goBack();
    } catch (err) {
      setErrors(getFieldErrors(err)); // e.g. "Ahmed Raza already has this phone number."
      setGeneralError(getErrorMessage(err));
      setSaving(false);
    }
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
          placeholder="e.g. Ahmed Raza"
          error={errors.name}
        />
        <FormField
          label="Shop name"
          value={form.shopName}
          onChangeText={setField('shopName')}
          placeholder="e.g. Raza General Store"
          error={errors.shopName}
        />
        <FormField
          label="Mobile number *"
          value={form.phone}
          onChangeText={setField('phone')}
          placeholder="0300 1234567"
          keyboardType="phone-pad"
          hint="Any format works: 0300-1234567, +92 300 1234567"
          error={errors.phone}
        />
        <FormField
          label="Address"
          value={form.address}
          onChangeText={setField('address')}
          placeholder="Shop number, market, city"
          multiline
          error={errors.address}
        />
        <FormField
          label="Notes"
          value={form.notes}
          onChangeText={setField('notes')}
          placeholder="e.g. Pays weekly"
          multiline
          error={errors.notes}
        />

        <Pressable
          onPress={save}
          disabled={saving}
          style={({ pressed }) => [styles.saveButton, (pressed || saving) && styles.pressed]}
        >
          {saving ? (
            <ActivityIndicator color={colors.primaryText} />
          ) : (
            <Text style={styles.saveText}>{isEdit ? 'Save changes' : 'Add customer'}</Text>
          )}
        </Pressable>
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
  saveButton: {
    backgroundColor: colors.primary,
    borderRadius: 10,
    paddingVertical: 14,
    alignItems: 'center',
    marginTop: spacing.sm,
  },
  pressed: { opacity: 0.7 },
  saveText: { color: colors.primaryText, fontSize: fontSize.title, fontWeight: '600' },
});
