declare global {
  interface HttpApi {
    /**
     * 修改用户密码
     */
    CliUserPasswordChange: typeof import("./index.http").default;
  }
}
export { };