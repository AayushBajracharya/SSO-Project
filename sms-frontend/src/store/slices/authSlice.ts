import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { login } from "../../services/authService";
import { TokenService } from "../../services/tokenManagement/TokenService";
import { isTokenExpired } from "../../utils/tokenUtils";
import type { LoginDTO, Tokens } from "../../types/model";

interface AuthState {
  tokens: Tokens | null;
  userId: number | null;
  username: string | null;
  role: string | null;
  loading: boolean;
  error: string | null;
}

const initialState: AuthState = {
  tokens: TokenService.getTokens(),
  userId: sessionStorage.getItem("sms_userId")
    ? parseInt(sessionStorage.getItem("sms_userId")!, 10)
    : null,
  username: sessionStorage.getItem("sms_username"),
  role: sessionStorage.getItem("sms_role"),
  loading: false,
  error: null,
};

export const loginAsync = createAsyncThunk(
  "auth/login",
  async (credentials: LoginDTO, { rejectWithValue }) => {
    try {
      return await login(credentials);
    } catch {
      return rejectWithValue("Invalid email or password.");
    }
  },
);

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {
    logout(state) {
      state.tokens = state.userId = state.username = state.role = null;
      TokenService.clearTokens();
    },
    validateTokens(state) {
      const tokens = TokenService.getTokens();
      const invalid =
        !tokens || !tokens.refreshToken || isTokenExpired(tokens.accessToken);

      if (invalid) {
        state.tokens = state.userId = state.username = state.role = null;
        TokenService.clearTokens();
      } else {
        state.tokens = tokens;
        state.userId = sessionStorage.getItem("sms_userId")
          ? parseInt(sessionStorage.getItem("sms_userId")!, 10)
          : null;
        state.username = sessionStorage.getItem("sms_username");
        state.role = sessionStorage.getItem("sms_role");
      }
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(loginAsync.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(loginAsync.fulfilled, (state, action) => {
        const tokens = action.payload;
        state.loading = false;
        state.tokens = tokens;
        state.userId = tokens.userId;
        state.username = tokens.username;
        state.role = tokens.role;
        TokenService.setTokens(tokens);
        sessionStorage.setItem("sms_userId", tokens.userId.toString());
        sessionStorage.setItem("sms_username", tokens.username);
        sessionStorage.setItem("sms_role", tokens.role);
      })
      .addCase(loginAsync.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload as string;
      });
  },
});

export const { logout, validateTokens } = authSlice.actions;
export default authSlice.reducer;
