import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 删除脚本
 */
export default function CliScriptViaDelete(
  request: CliScriptViaDeleteRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.delete(`/api/cli/script`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliScriptViaDeleteRequest {
  ScriptId: string | undefined;
}

