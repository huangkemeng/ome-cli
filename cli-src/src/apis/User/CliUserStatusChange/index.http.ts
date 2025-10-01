import axios, { type AxiosResponse } from "axios";

/**
 * 修改用户状态
 */
export default function CliUserStatusChange(
  data: ChangeUserStatusCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<OkResult>> {
  return axios.post(`/api/cli/user/status/change`, data, { signal: signal });
}

export interface ChangeUserStatusCommand {
  username: string | undefined;
  enable: boolean;
}

export interface OkResult {
  /**
   * format: int32
   */
  statusCode: number;
}

