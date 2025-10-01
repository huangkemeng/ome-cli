declare global {
  interface HttpApi {
    /**
     * 注册用户
     */
    CliUserRegister: typeof import("./index.http").default;
  }
}
export { };