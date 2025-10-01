import axios, { type AxiosResponse } from "axios";

/**
 * 注册用户
 */
export default function CliUserRegister(
  data: RegisterUserCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<OkResult>> {
  return axios.post(`/api/cli/user/register`, data, { signal: signal });
}

export interface RegisterUserCommand {
  /**
   * 用户名
   */
  username: string | undefined;
  /**
   * 密码
   */
  password: string | undefined;
}

export interface OkResult {
  /**
   * format: int32
   */
  statusCode: number;
}

