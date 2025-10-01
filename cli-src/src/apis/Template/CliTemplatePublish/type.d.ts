declare global {
  interface HttpApi {
    /**
     * 发布模板
     */
    CliTemplatePublish: typeof import("./index.http").default;
  }
}
export { };