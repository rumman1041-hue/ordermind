// mobile/src/api/api.js
import axios from 'axios';
import * as SecureStore from 'expo-secure-store';

const TOKEN_KEY = 'ordermind_auth_token';

const api = axios.create({
  baseURL: process.env.EXPO_PUBLIC_API_URL || 'http://localhost:5000',
  timeout: 15000,
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.request.use(
  async (config) => {
    try {
      const token = await SecureStore.getItemAsync(TOKEN_KEY);
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
    } catch {
      // Ignore secure store read errors on unauthenticated requests
    }
    return config;
  },
  (error) => Promise.reject(error)
);

api.interceptors.response.use(
  (response) => response,
  (error) => {
    const serverMessage =
      error?.response?.data?.error ||
      error?.response?.data?.message ||
      error?.message ||
      'Something went wrong while contacting the server.';
    return Promise.reject(new Error(serverMessage));
  }
);

export { TOKEN_KEY };
export default api;