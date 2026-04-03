import { Tokens } from '../../types/model';

export class TokenService {
  static getTokens(): Tokens | null {
    const tokens = localStorage.getItem('tokens');
    return tokens ? JSON.parse(tokens) : null;
  }

  static getAccessToken(): string | null {
    return this.getTokens()?.accessToken ?? null;
  }

  static getRefreshToken(): string | null {
    return this.getTokens()?.refreshToken ?? null;
  }

  static setTokens(tokens: Tokens) {
    localStorage.setItem('tokens', JSON.stringify(tokens));
  }

  static clearTokens() {
    localStorage.removeItem('tokens');
    sessionStorage.removeItem('userId');
    sessionStorage.removeItem('username');
    sessionStorage.removeItem('role');   // ← new
  }
}