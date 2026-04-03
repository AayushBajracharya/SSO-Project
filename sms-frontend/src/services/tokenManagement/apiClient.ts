import axios, { AxiosError, type AxiosRequestConfig } from "axios";
import { TokenService } from "./TokenService";
import { isTokenExpired } from "../../utils/tokenUtils";

const API_BASE_URL = "http://localhost:5010/api"; // SMS API
const AUTH_BASE_URL = "http://localhost:7066"; // AuthServer — same as LMS

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: { "Content-Type": "application/json" },
});

let isRefreshing = false;
let failedQueue: {
  resolve: (value?: unknown) => void;
  reject: (error: any) => void;
}[] = [];

const processQueue = (error: any, token: string | null = null) => {
  failedQueue.forEach(({ resolve, reject }) =>
    error ? reject(error) : resolve(token),
  );
  failedQueue = [];
};

// ─── Attach access token ──────────────────────────────────────────────────────
apiClient.interceptors.request.use(
  (config) => {
    const token = TokenService.getAccessToken();
    if (token) config.headers.Authorization = `Bearer ${token}`;
    return config;
  },
  (error) => Promise.reject(error),
);

// ─── Handle 401 with silent refresh ──────────────────────────────────────────
apiClient.interceptors.response.use(
  (response) => response,
  async (
    error: AxiosError & { config?: AxiosRequestConfig & { _retry?: boolean } },
  ) => {
    const originalRequest = error.config!;

    if (
      (error.response?.status === 401 || error.response?.status === 403) &&
      !originalRequest._retry
    ) {
      originalRequest._retry = true;
      const refreshToken = TokenService.getRefreshToken();

      if (!refreshToken || isTokenExpired(refreshToken)) {
        TokenService.clearTokens();
        window.location.href = "/login";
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
        const { data: res } = await axios.post(
          `${AUTH_BASE_URL}/auth/refresh`,
          { refreshToken, appSource: "SMS" }, // ← SMS not LMS
        );

        const { accessToken, refreshToken: newRefresh } = res.data;
        const current = TokenService.getTokens()!;
        TokenService.setTokens({
          ...current,
          accessToken,
          refreshToken: newRefresh,
        });

        apiClient.defaults.headers.Authorization = `Bearer ${accessToken}`;
        processQueue(null, accessToken);
        originalRequest.headers!.Authorization = `Bearer ${accessToken}`;
        return apiClient(originalRequest);
      } catch (err: any) {
        TokenService.clearTokens();
        window.location.href = "/login";
        processQueue(err, null);
        return Promise.reject(err);
      } finally {
        isRefreshing = false;
      }
    }

    return Promise.reject(error);
  },
);

export default apiClient;
