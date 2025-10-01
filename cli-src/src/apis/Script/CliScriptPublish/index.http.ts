import axios, { type AxiosResponse } from "axios";

/**
 * 发布脚本
 */
export default function CliScriptPublish(
  data: PublishScriptCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.post(`/api/cli/script/publish`, data, { signal: signal });
}

export interface PublishScriptCommand {
  /**
   * format: uuid
   */
  scriptId: string;
  allowOthersViewContent: boolean;
  isPublish: boolean;
}

