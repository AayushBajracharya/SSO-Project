import type { Tokens } from "../../types/model";

export class TokenService {
  static getTokens(): Tokens | null {
    const tokens = localStorage.getItem("sms_tokens");
    return tokens ? JSON.parse(tokens) : null;
  }

  static getAccessToken(): string | null {
    return this.getTokens()?.accessToken ?? null;
  }

  static getRefreshToken(): string | null {
    return this.getTokens()?.refreshToken ?? null;
  }

  static setTokens(tokens: Tokens): void {
    localStorage.setItem("sms_tokens", JSON.stringify(tokens));
  }

  static clearTokens(): void {
    localStorage.removeItem("sms_tokens");
    sessionStorage.removeItem("sms_userId");
    sessionStorage.removeItem("sms_username");
    sessionStorage.removeItem("sms_role");
  }
}
