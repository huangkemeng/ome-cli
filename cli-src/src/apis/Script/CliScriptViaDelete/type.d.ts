declare global {
  interface HttpApi {
    /**
     * 删除脚本
     */
    CliScriptViaDelete: typeof import("./index.http").default;
  }
}
export { };