import axios, { type AxiosResponse } from "axios";

/**
 * 更新脚本
 */
export default function CliScriptViaPut(
  data: UpdateScriptCommand,
  signal?: AbortSignal
): Promise<AxiosResponse<any>> {
  return axios.put(`/api/cli/script`, data, { signal: signal });
}

export interface UpdateScriptCommand {
  /**
   * format: uuid
   */
  scriptId: string;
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

