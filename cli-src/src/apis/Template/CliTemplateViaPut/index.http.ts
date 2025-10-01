import axios, { type AxiosResponse } from "axios";

/**
 * 编辑模板
 */
export default function CliTemplateViaPut(
  data: UpdateTemplateCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.put(`/api/cli/template`, data, { signal: signal });
}

export interface UpdateTemplateCommand {
  /**
   * format: uuid
   */
  templateId: string;
  name: string | undefined;
  gitUrl: string | undefined;
  replaced: string | undefined;
  label: string | undefined;
}

