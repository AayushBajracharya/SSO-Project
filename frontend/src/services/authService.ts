import axios from "axios";
import { LoginDTO, User, Tokens } from "../types/model";

const AUTH_BASE_URL = "http://localhost:7066";

export const login = async (credentials: LoginDTO): Promise<Tokens> => {
  const { data: res } = await axios.post(`${AUTH_BASE_URL}/auth/login`, {
    email: credentials.email,
    password: credentials.password,
    appSource: "LMS",
  });

  const { accessToken, refreshToken, user } = res.data;

  return {
    accessToken,
    refreshToken,
    userId: user.userId,
    username: user.username,
    role: user.roles?.LMS ?? "User",
  };
};

export const signup = async (user: User): Promise<void> => {
  await axios.post(`${AUTH_BASE_URL}/auth/register`, {
    username: user.username,
    email: user.email,
    password: user.password,
    appName: "LMS",
    role: user.role ?? "User",
  });
};
