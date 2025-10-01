import axios, { type AxiosResponse } from "axios";

/**
 * 创建模板
 */
export default function CliTemplateViaPost(
  data: CreateTemplateCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.post(`/api/cli/template`, data, { signal: signal });
}

export interface CreateTemplateCommand {
  name: string | undefined;
  gitUrl: string | undefined;
  replaced: string | undefined;
  setupScriptFileName: string | undefined;
  label: string | undefined;
}

