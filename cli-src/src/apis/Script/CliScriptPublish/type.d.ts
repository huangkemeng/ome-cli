declare global {
  interface HttpApi {
    /**
     * 发布脚本
     */
    CliScriptPublish: typeof import("./index.http").default;
  }
}
export { };