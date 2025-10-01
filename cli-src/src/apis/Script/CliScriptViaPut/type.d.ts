declare global {
  interface HttpApi {
    /**
     * 更新脚本
     */
    CliScriptViaPut: typeof import("./index.http").default;
  }
}
export { };