export interface User {
  userId: number;
  username: string;
  password: string;
  email: string;
  role: string;
}

export interface LoginDTO {
  email: string;       // ← was: username
  password: string;
}

export interface Tokens {
  accessToken: string;
  refreshToken: string;
  userId: number;
  username: string;    // ← new: stored from AuthServer response
  role: string;        // ← new: LMS role
}