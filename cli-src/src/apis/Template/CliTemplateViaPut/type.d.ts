declare global {
  interface HttpApi {
    /**
     * 编辑模板
     */
    CliTemplateViaPut: typeof import("./index.http").default;
  }
}
export { };