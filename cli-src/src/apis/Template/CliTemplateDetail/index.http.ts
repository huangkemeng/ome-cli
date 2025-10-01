import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 获取单个模板详情
 */
export default function CliTemplateDetail(
  request: CliTemplateDetailRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<GetSingleTemplateDetailResponse>> {
  return axios.get(`/api/cli/template/detail`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliTemplateDetailRequest {
  TemplateId: string | undefined;
}

export interface GetSingleTemplateDetailResponse {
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
}

