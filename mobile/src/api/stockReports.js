// File: mobile/src/api/stockReports.js
// Owner: Mehreen

import api from './client';

// GET /api/products/low-stock   ->  { items, total, page }   (most short first)
export async function getLowStock({ page = 1, pageSize = 20 } = {}) {
  const response = await api.get('/products/low-stock', { params: { page, pageSize } });
  return response.data;
}

// GET /api/products/{id}/movements   ->  { items, total, page }   (newest first)
export async function getMovements(productId, { page = 1, pageSize = 20 } = {}) {
  const response = await api.get(`/products/${productId}/movements`, { params: { page, pageSize } });
  return response.data;
}
