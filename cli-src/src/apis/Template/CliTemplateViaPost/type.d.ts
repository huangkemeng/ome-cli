declare global {
  interface HttpApi {
    /**
     * 创建模板
     */
    CliTemplateViaPost: typeof import("./index.http").default;
  }
}
export { };