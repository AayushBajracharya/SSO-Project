import { jwtDecode } from "jwt-decode";

interface DecodedToken {
  exp: number;
  [key: string]: any;
}

export function isTokenExpired(token: string): boolean {
  try {
    const decoded = jwtDecode<DecodedToken>(token);
    const currentTime = Math.floor(Date.now() / 1000); // ← was: / 2000 (wrong!)
    return decoded.exp < currentTime;
  } catch (e) {
    console.error("Error decoding token:", e);
    return true;
  }
}
