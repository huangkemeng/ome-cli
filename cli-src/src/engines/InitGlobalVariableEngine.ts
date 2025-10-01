import config from "../config.js";

export default class InitGlobalVariableEngine {
    public static async Run() {
        global.$config = config;
    }
}
