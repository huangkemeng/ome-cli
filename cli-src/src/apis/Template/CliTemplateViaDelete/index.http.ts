import axios, { type AxiosResponse } from "axios";
import qs from "qs";

/**
 * 删除模板
 */
export default function CliTemplateViaDelete(
  request: CliTemplateViaDeleteRequest,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.delete(`/api/cli/template`, { 
    params: request,
    paramsSerializer: function (params) {
      return qs.stringify(params, { indices: false });
    },
    signal: signal
  });
}

export interface CliTemplateViaDeleteRequest {
  TemplateId: string | undefined;
}

