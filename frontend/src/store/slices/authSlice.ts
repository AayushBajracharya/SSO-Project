import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import { login, signup } from "../../services/authService";
import { TokenService } from "../../services/tokenManagement/TokenService";
import { isTokenExpired } from "../../services/Utils/tokenUtils";
import { Tokens, LoginDTO, User } from "../../types/model";

interface AuthState {
  tokens: Tokens | null;
  userId: number | null;
  username: string | null;
  role: string | null; // ← new
  loading: boolean;
  error: string | null;
}

const initialState: AuthState = {
  tokens: TokenService.getTokens(),
  userId: sessionStorage.getItem("userId")
    ? parseInt(sessionStorage.getItem("userId")!, 10)
    : null,
  username: sessionStorage.getItem("username"),
  role: sessionStorage.getItem("role"), // ← new
  loading: false,
  error: null,
};

// ─── loginAsync ───────────────────────────────────────────────────────────────
export const loginAsync = createAsyncThunk(
  "auth/login",
  async (credentials: LoginDTO, { rejectWithValue }) => {
    try {
      const tokens = await login(credentials); // now returns full Tokens incl. username + role
      return tokens;
    } catch (err) {
      return rejectWithValue("Invalid email or password");
    }
  },
);

// ─── signupAsync ──────────────────────────────────────────────────────────────
export const signupAsync = createAsyncThunk(
  "auth/signup",
  async (user: User, { rejectWithValue }) => {
    try {
      await signup(user);
      return true;
    } catch (err) {
      return rejectWithValue("Signup failed. Please try again.");
    }
  },
);

const authSlice = createSlice({
  name: "auth",
  initialState,
  reducers: {
    logout(state) {
      state.tokens = null;
      state.userId = null;
      state.username = null;
      state.role = null;
      TokenService.clearTokens();
    },
    validateTokens(state) {
      const tokens = TokenService.getTokens();
      const isInvalid =
        !tokens ||
        !tokens.refreshToken ||
        !tokens.accessToken ||
        isTokenExpired(tokens.accessToken);

      if (isInvalid) {
        state.tokens = null;
        state.userId = null;
        state.username = null;
        state.role = null;
        TokenService.clearTokens();
      } else {
        state.tokens = tokens;
        state.userId = sessionStorage.getItem("userId")
          ? parseInt(sessionStorage.getItem("userId")!, 10)
          : null;
        state.username = sessionStorage.getItem("username");
        state.role = sessionStorage.getItem("role");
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
        sessionStorage.setItem("userId", tokens.userId.toString());
        sessionStorage.setItem("username", tokens.username);
        sessionStorage.setItem("role", tokens.role);
      })
      .addCase(loginAsync.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload as string;
      })
      .addCase(signupAsync.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(signupAsync.fulfilled, (state) => {
        state.loading = false;
      })
      .addCase(signupAsync.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload as string;
      });
  },
});

export const { logout, validateTokens } = authSlice.actions;
export default authSlice.reducer;
