declare global {
  interface HttpApi {
    /**
     * 获取单个模板详情
     */
    CliTemplateDetail: typeof import("./index.http").default;
  }
}
export { };