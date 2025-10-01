declare global {
  interface HttpApi {
    /**
     * 创建脚本
     */
    CliScriptViaPost: typeof import("./index.http").default;
  }
}
export { };