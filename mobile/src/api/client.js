// File: mobile/src/api/client.js
// Stand-in for the shared api.js until Momina's exists.
// One axios instance for the whole app + helpers that read the backend's error format:
//   {"error": "message", "details": {"price": ["Price must be greater than 0."]}}

import axios from 'axios';
import { API_URL } from '../config';

const api = axios.create({
  baseURL: API_URL,
  timeout: 10000, // give up after 10 seconds
});

// (Later, when login exists, the JWT token will be added to every request here.)

export default api;

// One sentence to show the user.
export function getErrorMessage(error) {
  if (error?.response?.data?.error) {
    return error.response.data.error;
  }
  if (error?.request && !error?.response) {
    return 'Cannot reach the server. Check that the API is running and the phone is on the same Wi-Fi.';
  }
  return 'Something went wrong. Please try again.';
}

// Field errors from the server, e.g. { price: "Price must be greater than 0." }
export function getFieldErrors(error) {
  const details = error?.response?.data?.details ?? {};
  const result = {};
  for (const key of Object.keys(details)) {
    const messages = details[key];
    if (Array.isArray(messages) && messages.length > 0) {
      result[key] = messages[0];
    }
  }
  return result;
}
