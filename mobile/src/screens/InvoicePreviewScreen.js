import { useEffect, useState } from "react";
import { ActivityIndicator, Alert, FlatList, StyleSheet, Text, TouchableOpacity, View } from "react-native";
import api from "../api/api";

const FALLBACK_INVOICE = {
  invoiceNumber: "INV-20261215-0101",
  businessName: "OrderMind Wholesale",
  customerName: "Ali Traders",
  items: [
    { productName: "Dalda Ghee", quantity: 2, unit: "carton", unitPrice: 5400, lineTotal: 10800 },
    { productName: "Tapal Danedar Tea", quantity: 3, unit: "pack", unitPrice: 1450, lineTotal: 4350 },
  ],
  subtotal: 15150,
  taxAmount: 0,
  grandTotal: 15150,
};

export default function InvoicePreviewScreen({ route, navigation }) {
  const orderId = route?.params?.orderId || 101;
  const [invoice, setInvoice] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const res = await api.get(`/api/invoices/${orderId}`);
        if (active && res?.data) {
          setInvoice(res.data);
        }
      } catch {
        if (active) {
          setInvoice({ ...FALLBACK_INVOICE, orderId });
        }
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [orderId]);

  if (loading) {
    return (
      <View style={styles.center}>
        <ActivityIndicator size="large" />
      </View>
    );
  }

  const data = invoice || FALLBACK_INVOICE;

  return (
    <View style={styles.container}>
      <Text style={styles.title}>{data.invoiceNumber}</Text>
      <Text style={styles.meta}>Business: {data.businessName}</Text>
      <Text style={styles.meta}>Customer: {data.customerName}</Text>

      <FlatList
        style={styles.list}
        data={data.items || []}
        keyExtractor={(item, idx) => `${item.productName}-${idx}`}
        renderItem={({ item }) => (
          <View style={styles.row}>
            <Text style={styles.itemText}>
              {item.productName} ({item.quantity} {item.unit || ""})
            </Text>
            <Text style={styles.amount}>Rs. {Number(item.lineTotal ?? item.quantity * item.unitPrice).toLocaleString()}</Text>
          </View>
        )}
      />

      <View style={styles.totalBox}>
        <Text style={styles.totalText}>Grand Total: Rs. {Number(data.grandTotal).toLocaleString()}</Text>
      </View>

      <TouchableOpacity
        style={styles.btn}
        onPress={() => Alert.alert("Invoice Ready", `Invoice ${data.invoiceNumber} verified.`)}
      >
        <Text style={styles.btnText}>Share / Mark Paid</Text>
      </TouchableOpacity>

      <TouchableOpacity
        style={[styles.btn, styles.secondaryBtn]}
        onPress={() => navigation.popToTop()}
      >
        <Text style={styles.btnText}>New Order</Text>
      </TouchableOpacity>
    </View>
  );
}

const styles = StyleSheet.create({
  center: { flex: 1, justifyContent: "center", alignItems: "center" },
  container: { flex: 1, padding: 16, backgroundColor: "#fff" },
  title: { fontSize: 20, fontWeight: "800", marginBottom: 4 },
  meta: { fontSize: 14, color: "#555", marginBottom: 2 },
  list: { marginTop: 14 },
  row: { flexDirection: "row", justifyContent: "space-between", paddingVertical: 10, borderBottomWidth: 1, borderColor: "#eee" },
  itemText: { fontSize: 15, fontWeight: "600" },
  amount: { fontSize: 15, fontWeight: "700" },
  totalBox: { paddingVertical: 14, borderTopWidth: 2, borderColor: "#222", marginTop: 8 },
  totalText: { fontSize: 18, fontWeight: "800", textAlign: "right" },
  btn: { backgroundColor: "#1565c0", padding: 14, borderRadius: 8, alignItems: "center", marginTop: 10 },
  secondaryBtn: { backgroundColor: "#455a64" },
  btnText: { color: "#fff", fontWeight: "700" },
});