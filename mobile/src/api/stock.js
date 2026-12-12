// File: mobile/src/api/stock.js
// Owner: Mehreen

import api from './client';

// POST /api/products/{id}/stock
// type: "in" | "out" | "adjust"
export async function changeStock(productId, { type, quantity, note }) {
  const response = await api.post(`/products/${productId}/stock`, { type, quantity, note });
  return response.data; // { productId, stockQty, isLowStock, movement }
}
