declare global {
  interface HttpApi {
    /**
     * 用户登录
     */
    CliUserLogin: typeof import("./index.http").default;
  }
}
export { };