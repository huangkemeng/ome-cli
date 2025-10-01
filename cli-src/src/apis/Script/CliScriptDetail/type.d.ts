declare global {
  interface HttpApi {
    /**
     * 获取单个脚本详情
     */
    CliScriptDetail: typeof import("./index.http").default;
  }
}
export { };