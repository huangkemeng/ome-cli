import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 获取单个脚本详情
 */
export default function CliScriptDetail(
  request: CliScriptDetailRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<GetSingleScriptDetailResponse>> {
  return axios.get(`/api/cli/script/detail`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliScriptDetailRequest {
  ScriptId: string | undefined;
}

export interface GetSingleScriptDetailResponse {
  /**
   * format: uuid
   */
  id: string;
  name: string | undefined;
  content: string | undefined;
  platform: string | undefined;
  label: string | undefined;
  language: ScriptLanguageEnum;
  isPublic: boolean;
}

  /**
   * 0.--  1.--  2.--  3.--
   */
export enum ScriptLanguageEnum {
  ScriptLanguageEnum_0 = 0,
  ScriptLanguageEnum_1 = 1,
  ScriptLanguageEnum_2 = 2,
  ScriptLanguageEnum_3 = 3
}

