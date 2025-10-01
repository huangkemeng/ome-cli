declare global {
  interface HttpApi {
    /**
     * 删除模板
     */
    CliTemplateViaDelete: typeof import("./index.http").default;
  }
}
export { };