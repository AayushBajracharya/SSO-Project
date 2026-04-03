import axios from "axios";
import type { LoginDTO, Tokens } from "../types/model";

const AUTH_BASE_URL = "http://localhost:7066";

export const login = async (credentials: LoginDTO): Promise<Tokens> => {
  const { data: res } = await axios.post(`${AUTH_BASE_URL}/auth/login`, {
    email: credentials.email,
    password: credentials.password,
    appSource: "SMS",
  });

  const { accessToken, refreshToken, user } = res.data;

  return {
    accessToken,
    refreshToken,
    userId: user.userId,
    username: user.username,
    role: user.roles?.SMS ?? "User",
  };
};
