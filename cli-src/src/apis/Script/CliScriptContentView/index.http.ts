import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 查看脚本内容
 */
export default function CliScriptContentView(
  request: CliScriptContentViewRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<ViewScriptContentResponse>> {
  return axios.get(`/api/cli/script/content/view`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliScriptContentViewRequest {
  ScriptId: string | undefined;
}

export interface ViewScriptContentResponse {
  content: string | undefined;
}

