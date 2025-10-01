import axios, { type AxiosResponse } from "axios";

/**
 * 修改用户密码
 */
export default function CliUserPasswordChange(
  data: ChangePasswordCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<OkResult>> {
  return axios.post(`/api/cli/user/password/change`, data, { signal: signal });
}

export interface ChangePasswordCommand {
  oldPassword: string | undefined;
  newPassword: string | undefined;
}

export interface OkResult {
  /**
   * format: int32
   */
  statusCode: number;
}

