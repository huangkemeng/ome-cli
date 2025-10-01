/**
 * 本文件配置全局变量的一些ts声明
 */
import Config from "../config.js";

declare global {
  var $config: typeof Config;
}
export {};
