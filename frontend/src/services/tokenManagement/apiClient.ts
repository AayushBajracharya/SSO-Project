import axios, { AxiosError, AxiosRequestConfig } from 'axios';
import { TokenService } from './TokenService';
import { isTokenExpired } from '../Utils/tokenUtils';

const API_BASE_URL  = 'http://localhost:8000/api'; 
const AUTH_BASE_URL = 'http://localhost:7066';      

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
});

let isRefreshing = false;
let failedQueue: { resolve: (value?: unknown) => void; reject: (error: any) => void }[] = [];

const processQueue = (error: any, token: string | null = null) => {
  failedQueue.forEach(({ resolve, reject }) => (error ? reject(error) : resolve(token)));
  failedQueue = [];
};

// ─── Request: attach access token ─────────────────────────────────────────────
apiClient.interceptors.request.use(
  (config) => {
    const accessToken = TokenService.getAccessToken();
    if (accessToken) config.headers.Authorization = `Bearer ${accessToken}`;
    return config;
  },
  (error) => Promise.reject(error)
);

// ─── Response: handle 401 with silent token refresh ───────────────────────────
apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError & { config?: AxiosRequestConfig & { _retry?: boolean } }) => {
    const originalRequest = error.config!;

    if (
      (error.response?.status === 401 || error.response?.status === 403) &&
      !originalRequest._retry
    ) {
      originalRequest._retry = true;
      const refreshToken = TokenService.getRefreshToken();

      if (!refreshToken || isTokenExpired(refreshToken)) {
        TokenService.clearTokens();
        window.location.href = '/login';
        return Promise.reject(error);
      }

      if (isRefreshing) {
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            originalRequest.headers!.Authorization = `Bearer ${token}`;
            return apiClient(originalRequest);
          })
          .catch((err) => Promise.reject(err));
      }

      isRefreshing = true;

      try {
        // ← AuthServer refresh endpoint + body shape
        const { data: res } = await axios.post(
          `${AUTH_BASE_URL}/auth/refresh`,
          { refreshToken, appSource: 'LMS' }
        );

        const { accessToken, refreshToken: newRefreshToken } = res.data;

        // Preserve userId, username, role — only rotate the two tokens
        const currentTokens = TokenService.getTokens()!;
        TokenService.setTokens({
          ...currentTokens,
          accessToken,
          refreshToken: newRefreshToken,
        });

        apiClient.defaults.headers.Authorization = `Bearer ${accessToken}`;
        processQueue(null, accessToken);
        originalRequest.headers!.Authorization = `Bearer ${accessToken}`;
        return apiClient(originalRequest);

      } catch (refreshErr: any) {
        if (refreshErr.response?.status === 401 || refreshErr.response?.status === 403) {
          TokenService.clearTokens();
          window.location.href = '/login';
        }
        processQueue(refreshErr, null);
        return Promise.reject(refreshErr);
      } finally {
        isRefreshing = false;
      }
    }

    return Promise.reject(error);
  }
);

export default apiClient;