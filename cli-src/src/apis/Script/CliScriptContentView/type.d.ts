declare global {
  interface HttpApi {
    /**
     * 查看脚本内容
     */
    CliScriptContentView: typeof import("./index.http").default;
  }
}
export { };