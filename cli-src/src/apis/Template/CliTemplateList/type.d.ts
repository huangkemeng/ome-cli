declare global {
  interface HttpApi {
    /**
     * 获取模板
     */
    CliTemplateList: typeof import("./index.http").default;
  }
}
export { };