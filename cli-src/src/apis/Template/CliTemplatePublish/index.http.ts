import axios, { type AxiosResponse } from "axios";

/**
 * 发布模板
 */
export default function CliTemplatePublish(
  data: PublishTemplateCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.post(`/api/cli/template/publish`, data, { signal: signal });
}

export interface PublishTemplateCommand {
  /**
   * format: uuid
   */
  templateId: string;
  isPublish: boolean;
}

