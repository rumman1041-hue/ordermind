// File: mobile/src/api/customers.js
// Owner: Mehreen
// One function per customer endpoint.

import api from './client';

// GET /api/customers?search=&page=&pageSize=   ->  { items, total, page }
export async function listCustomers({ search = '', page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize };
  if (search.trim() !== '') params.search = search.trim();

  const response = await api.get('/customers', { params });
  return response.data;
}

// GET /api/customers/{id}
export async function getCustomer(id) {
  const response = await api.get(`/customers/${id}`);
  return response.data;
}

// GET /api/customers/{id}/orders   ->  { customerId, orderCount, totalSpent, orders }
export async function getCustomerHistory(id) {
  const response = await api.get(`/customers/${id}/orders`);
  return response.data;
}

// POST /api/customers
export async function createCustomer(customer) {
  const response = await api.post('/customers', customer);
  return response.data;
}

// PUT /api/customers/{id}
export async function updateCustomer(id, customer) {
  const response = await api.put(`/customers/${id}`, customer);
  return response.data;
}

// DELETE /api/customers/{id}
export async function deleteCustomer(id) {
  await api.delete(`/customers/${id}`);
}
