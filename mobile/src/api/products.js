// File: mobile/src/api/products.js
// Owner: Mehreen
// One function per product endpoint. Screens call these and never build URLs themselves.

import api from './client';

// GET /api/products?search=&sort=&page=&pageSize=   ->  { items, total, page }
// sort = null means "default": name order, or best match first when searching.
export async function listProducts({ search = '', sort = null, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize };
  if (search.trim() !== '') params.search = search.trim();
  if (sort) params.sort = sort;

  const response = await api.get('/products', { params });
  return response.data;
}

// GET /api/products/{id}
export async function getProduct(id) {
  const response = await api.get(`/products/${id}`);
  return response.data;
}

// POST /api/products
export async function createProduct(product) {
  const response = await api.post('/products', product);
  return response.data;
}

// PUT /api/products/{id}
export async function updateProduct(id, product) {
  const response = await api.put(`/products/${id}`, product);
  return response.data;
}

// DELETE /api/products/{id}
export async function deleteProduct(id) {
  await api.delete(`/products/${id}`);
}
