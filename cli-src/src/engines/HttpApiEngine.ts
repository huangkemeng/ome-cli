import axios from "axios";
import chalk from "chalk";
import {log} from "console";
import {globby} from "globby";
import {LocalStorage} from "node-localstorage";
import path from "path";

export default class HttpApiEngine {
    public static async Run(__dirname: string) {
        const localStorage = new LocalStorage(path.resolve(__dirname + "/localstorage"));
        axios.defaults.baseURL = global.$config.apiHost;
        axios.interceptors.request.use((config) => {
            var token = localStorage.getItem("sj-cli-token");
            if (token) {
                if (!config.headers.Authorization) {
                    config.headers.Authorization = `Bearer ${token}`;
                }
            }
            return config;
        });
        axios.interceptors.response.use(
            (response) => response,
            (error: {
                response: {
                    status: number;
                    data: { error: string; message: string } & {
                        errors: { [key: string]: string[] };
                    };
                };
            }) => {
                var msg = "未知错误，请稍后重试";
                if (error.response) {
                    if (error.response.status == 401) {
                        msg = "请先登录";
                    } else if (error.response.status !== 200) {
                        if (error.response.data && error.response.data.message) {
                            msg = error.response.data.message;
                        } else if (
                            error.response.data.errors &&
                            Object.keys(error.response.data.errors).length
                        ) {
                            msg = Object.keys(error.response.data.errors)
                                .map((e) => {
                                    return e + ":" + error.response.data.errors[e].join(",");
                                })
                                .join(";");
                        }
                    }
                }
                log(chalk.red(msg));
                return error.response;
            }
        );
        axios.defaults.timeout = 20 * 1000;
        const httpApi: any = {};
        const modules = await globby(["../**/*.http.js"], {
            expandDirectories: false,
            objectMode: true,
            cwd: path.resolve(__dirname + "/engines"),
        });
        for (const module of modules) {
            const names = /\/(?<name>[^/]+)\/(?=[^/]+\.http.js)/g.exec(
                module.path
            )?.groups;
            if (!names) {
                continue;
            }
            const name = names.name;
            const delegate = (await import(module.path)).default;
            if (delegate) {
                httpApi[`${name}`] = delegate;
            }
        }
        global.$httpApi = httpApi;
    }
}
