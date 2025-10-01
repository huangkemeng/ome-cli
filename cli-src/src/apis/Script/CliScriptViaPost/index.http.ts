import axios, { type AxiosResponse } from "axios";

/**
 * 创建脚本
 */
export default function CliScriptViaPost(
  data: CreateScriptCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.post(`/api/cli/script`, data, { signal: signal });
}

export interface CreateScriptCommand {
  name: string | undefined;
  content: string | undefined;
  platform: string | undefined;
  label: string | undefined;
  language: ScriptLanguageEnum;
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

