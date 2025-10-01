import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 获取脚本
 */
export default function CliScriptList(
  request: CliScriptListRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<GetScriptListResponse>> {
  return axios.get(`/api/cli/script/list`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliScriptListRequest {
  OnlyMine: boolean | undefined;
}

export interface GetScriptListResponse {
  list: GetScriptListInnerScriptDto[] | undefined;
}

export interface GetScriptListInnerScriptDto {
  /**
   * format: uuid
   */
  id: string;
  name: string | undefined;
  content: string | undefined;
  platform: string | undefined;
  label: string | undefined;
  isPublic: boolean;
  allowOthersViewContent: boolean;
  language: ScriptLanguageEnum;
  isMine: boolean;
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

