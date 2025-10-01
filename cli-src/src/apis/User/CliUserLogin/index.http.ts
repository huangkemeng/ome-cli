import axios, { type AxiosResponse } from "axios";

/**
 * 用户登录
 */
export default function CliUserLogin(
  data: LoginCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<LoginResponse>> {
  return axios.post(`/api/cli/user/login`, data, { signal: signal });
}

export interface LoginCommand {
  username: string | undefined;
  password: string | undefined;
}

export interface LoginResponse {
  /**
   * 访问凭证
   */
  accessToken: string | undefined;
}

