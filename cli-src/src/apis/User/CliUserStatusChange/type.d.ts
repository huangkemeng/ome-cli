declare global {
  interface HttpApi {
    /**
     * 修改用户状态
     */
    CliUserStatusChange: typeof import("./index.http").default;
  }
}
export { };