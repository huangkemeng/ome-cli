import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 获取模板
 */
export default function CliTemplateList(
  request: CliTemplateListRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<GetTemplateListResponse>> {
  return axios.get(`/api/cli/template/list`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliTemplateListRequest {
  OnlyMine: boolean | undefined;
}

export interface GetTemplateListResponse {
  list: GetTemplateListInnerTemplateDto[] | undefined;
}

export interface GetTemplateListInnerTemplateDto {
  /**
   * format: uuid
   */
  id: string;
  name: string | undefined;
  gitUrl: string | undefined;
  replaced: string | undefined;
  setupScriptFileName: string | undefined;
  label: string | undefined;
  isPublic: boolean;
  isMine: boolean;
}

