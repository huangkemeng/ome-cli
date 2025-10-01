declare global {
  interface HttpApi {
    /**
     * 获取脚本
     */
    CliScriptList: typeof import("./index.http").default;
  }
}
export { };