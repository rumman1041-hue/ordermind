import { useState } from "react";
import { FlatList, StyleSheet, Text, TextInput, TouchableOpacity, View } from "react-native";
import api from "../api/api";

const LOCAL_PRODUCTS = [
  "Dalda Ghee",
  "Dalda Cooking Oil",
  "Tapal Danedar Tea",
  "Surf Excel",
  "National Salt",
  "Shan Masala",
  "Nestle Everyday",
];

export default function ProductAutocompleteInput({ value, onChangeText, onSelectProduct }) {
  const [suggestions, setSuggestions] = useState([]);

  const handleChange = async (text) => {
    onChangeText(text);
    const trimmed = text.trim().toLowerCase();
    if (!trimmed) {
      setSuggestions([]);
      return;
    }

    try {
      const res = await api.get("/api/products/suggest", { params: { q: trimmed, limit: 6 } });
      if (Array.isArray(res?.data?.suggestions)) {
        setSuggestions(res.data.suggestions);
        return;
      }
    } catch {
      // Fallback to local list when offline or endpoint not merged yet
    }

    setSuggestions(LOCAL_PRODUCTS.filter((p) => p.toLowerCase().includes(trimmed)).slice(0, 6));
  };

  return (
    <View style={styles.wrapper}>
      <TextInput
        style={styles.input}
        value={value}
        onChangeText={handleChange}
        placeholder="Search or type product (e.g. dalda)"
      />
      {suggestions.length > 0 ? (
        <FlatList
          style={styles.dropdown}
          data={suggestions}
          keyExtractor={(item) => item}
          renderItem={({ item }) => (
            <TouchableOpacity
              style={styles.option}
              onPress={() => {
                onChangeText(item);
                onSelectProduct?.(item);
                setSuggestions([]);
              }}
            >
              <Text style={styles.optionText}>{item}</Text>
            </TouchableOpacity>
          )}
        />
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  wrapper: { marginBottom: 10 },
  input: { borderWidth: 1, borderColor: "#bbb", borderRadius: 8, padding: 10, backgroundColor: "#fff" },
  dropdown: { maxHeight: 150, borderWidth: 1, borderColor: "#ddd", borderRadius: 8, marginTop: 4, backgroundColor: "#fafafa" },
  option: { padding: 10, borderBottomWidth: 1, borderColor: "#eee" },
  optionText: { fontSize: 14, fontWeight: "500" },
});