export interface LoginDTO {
  email: string;
  password: string;
}

export interface Tokens {
  accessToken: string;
  refreshToken: string;
  userId: number;
  username: string;
  role: string;
}

export interface User {
  userId: number;
  username: string;
  email: string;
  password: string;
  role: string;
}
