#!/usr/bin/env node
import { program } from "commander";
import inquirer from "inquirer";
import * as fs from "fs";
import HttpApiEngine from "./engines/HttpApiEngine.js";
import InitGlobalVariableEngine from "./engines/InitGlobalVariableEngine.js";
import chalk from "chalk";
import path from "path";
import { exec, spawn } from "child_process";
import { log } from "console";
import { LocalStorage } from "node-localstorage";
import { fileURLToPath } from "url";
import { v4 as uuidv4 } from "uuid";
import shell from "shelljs";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);
const localStorage = new LocalStorage(
  path.resolve(__dirname + "/localstorage")
);
await InitGlobalVariableEngine.Run();
await HttpApiEngine.Run(__dirname);

const packageJson = fs.readFileSync(
  path.resolve(__dirname + "/../package.json"),
  { encoding: "utf-8" }
);
const version = JSON.parse(packageJson).version;
const v = program.version(version, "-v,--version");
if (!fs.existsSync(path.resolve(__dirname + "/scriptTemps"))) {
  fs.mkdirSync(path.resolve(__dirname + "/scriptTemps"));
}
const p1 = program
  .command("list")
  .description("获取模板和脚本")
  .option("-t", "获取模板")
  .option("-s", "获取脚本")
  .option("-m", "仅获取我的")
  .action(async () => {
    var options = p1.opts();
    var onlyMine = false;
    if (options["m"]) {
      onlyMine = true;
    }
    var hasT = false;
    var hasS = false;
    if (!options["t"] && !options["s"]) {
      hasT = true;
      hasS = true;
    }
    if (options["t"] || hasT) {
      await printTemplateTable(onlyMine);
    }
    if (options["s"] || hasS) {
      await printScriptTable(onlyMine);
    }
  });

async function printScriptTable(onlyMine: boolean) {
  var list = await getScripts(onlyMine);
  var templateTable = [];
  console.log(chalk.blue("脚本列表："));
  if (list && list.length) {
    for (const item of list) {
      templateTable.push({
        ID: item.id,
        名称: item.name,
        标签: item.label,
        适用平台: item.platform,
        脚本语言:
          item.language == 0
            ? "PowerShell"
            : item.language == 1
            ? "LinuxShell"
            : item.language == 2
            ? "NodeJs"
            : item.language == 3
            ? "Dockerfile"
            : "未知",
        允许查看脚本内容: item.allowOthersViewContent ? "是" : "否",
        作者: item.isMine ? "我" : "他人",
        是否公开: item.isPublic ? "公开" : "私有",
      });
    }
    console.table(templateTable);
  } else {
    log(chalk.yellow("没有任何脚本\n"));
  }
}

async function printTemplateTable(onlyMine: boolean) {
  const list = await getTemplates(onlyMine);
  var templateTable = [];
  console.log(chalk.blue("模版列表："));
  if (list && list.length) {
    for (const item of list) {
      templateTable.push({
        ID: item.id,
        名称: item.name,
        Git链接: item.gitUrl,
        替换字: item.replaced,
        标签: item.label,
        作者: item.isMine ? "我" : "他人",
        是否公开: item.isPublic ? "公开" : "私有",
      });
    }
    console.table(templateTable);
  } else {
    log(chalk.yellow("没有任何模板\n"));
  }
}

async function getTemplates(onlyMine: boolean) {
  const response = await global.$httpApi.CliTemplateList({
    OnlyMine: onlyMine,
  });
  return response.data.list;
}

async function getScripts(onlyMine: boolean) {
  const response = await global.$httpApi.CliScriptList({
    OnlyMine: onlyMine,
  });
  return response.data.list;
}

var p2 = program
  .command("create")
  .description("通过模板创建项目")
  .action(async () => {
    var templates = await getTemplates(false);
    if (templates && templates.length) {
      var choices =
        templates?.map((e, index) => {
          return {
            name: e.name,
            value: index,
          };
        }) ?? [];
      const template = await inquirer.prompt([
        {
          name: "选择模板",
          type: "list",
          message: "请选择一个模板",
          default: 0,
          choices: choices,
        },
      ]);
      const index: number = getValues(template)[0] as number;
      var temp = templates[index];
      const nameObj = await inquirer.prompt([
        {
          name: "项目名",
          type: "input",
          message: "请输入项目名称",
          default: temp.replaced,
        },
      ]);
      const name = getValues(nameObj)[0] as string;
      if (!name) {
        return log(chalk.red("项目名不能为空"));
      }
      var cwd = process.cwd();
      const pathObj = await inquirer.prompt([
        {
          name: "项目路径",
          type: "input",
          message: "请输入项目的输出路径",
          default: cwd,
        },
      ]);

      var pathInfo = getValues(pathObj)[0] as string;
      var fullPath = pathInfo;
      if (!path.isAbsolute(pathInfo)) {
        fullPath = path.join(cwd, pathInfo);
      }
      fullPath = path.join(fullPath, name);
      if (!fs.existsSync(fullPath)) {
        fs.mkdirSync(fullPath, { recursive: true });
      }
      exec("git --version", (error) => {
        if (error) {
          log(chalk.red("Git 未安装"));
          return;
        }
        const repoURL = temp.gitUrl;
        const targetDirectory = fullPath;
        log(chalk.blue(`正在获取模板中...`));
        exec(`git clone ${repoURL} ${targetDirectory}`, async (error) => {
          if (error) {
            log(chalk.red(`模板获取失败: ${error.message}`));
            return;
          }
          log(chalk.green(`模板获取成功！`));
          var gitPath = path.join(fullPath, ".git");
          if (fs.existsSync(gitPath)) {
            fs.rmSync(gitPath, { recursive: true });
          }
          if (temp.replaced) {
            if (temp.replaced != name) {
              await replaceKeyword(fullPath, temp.replaced, name);
            }
          }
          log(chalk.green("项目创建成功！"));
        });
      });
    } else {
      log(chalk.red("没有可创建的模板"));
    }
  });

enum AddingType {
  Script = 0,
  Template = 1,
}

enum ScriptLanguageType {
  PowerShell = 0,
  Shell = 1,
  NodeJs = 2,
  Dockerfile = 3,
}

var p3 = program
  .command("add")
  .description("添加模板项目或脚本到云端")
  .action(async () => {
    var addingType = await inquirer.prompt([
      {
        type: "list",
        message: "请选择添加的类型",
        name: "选择类型",
        default: 0,
        choices: [
          {
            name: "脚本",
            value: AddingType.Script,
          },
          {
            name: "模板项目",
            value: AddingType.Template,
          },
        ],
      },
    ]);

    var selectedType = getValues(addingType)[0] as AddingType;
    if (selectedType === AddingType.Script) {
      await promptAddScript();
    } else if (selectedType === AddingType.Template) {
      await promptAddTemplate();
    }
  });

var p4 = program
  .command("run")
  .description("运行脚本")
  .action(async () => {
    var scripts = await getScripts(false);
    if (scripts && scripts.length) {
      var choices =
        scripts?.map((e, index) => {
          return {
            name: e.name,
            value: index,
          };
        }) ?? [];
      const script = await inquirer.prompt([
        {
          name: "选择脚本",
          type: "list",
          message: "请选择一个脚本",
          default: 0,
          choices: choices,
        },
      ]);
      const index: number = getValues(script)[0] as number;
      var scp = scripts[index];
      if (scp.platform) {
        var platforms = scp.platform.split(",");
        var platformName = process.platform;
        if (platformName == "win32") {
          if (platforms.indexOf("windows") == -1) {
            return log(chalk.red("该脚本不支持windows平台"));
          }
        } else if (platformName == "linux") {
          if (platforms.indexOf("linux") == -1) {
            return log(chalk.red("该脚本不支持linux平台"));
          }
        } else if (platformName == "darwin") {
          if (platforms.indexOf("macos") == -1) {
            return log(chalk.red("该脚本不支持macos平台"));
          }
        } else {
          return log(chalk.red(`该脚本不支持${platformName}平台`));
        }
      }
      if (scp.content) {
        var runArgsPropt = await inquirer.prompt([
          {
            type: "input",
            message: "请输入运行参数（可选）",
            name: "运行参数",
            default: "",
          },
        ]);
        let runArgs = getValues(runArgsPropt)[0] as string;
        if (scp.language == Number(ScriptLanguageType.PowerShell)) {
          runScript("powershell.exe", ".ps1", scp.content, runArgs);
        } else if (scp.language == Number(ScriptLanguageType.NodeJs)) {
          runScript("node.exe", ".js", scp.content, runArgs);
        } else if (scp.language == Number(ScriptLanguageType.Shell)) {
          runScript("sh", ".sh", scp.content, runArgs);
        } else if (scp.language == Number(ScriptLanguageType.Dockerfile)) {
          runScript("docker", "", scp.content, runArgs);
        }
      }
    }
  });

function runScript(
  app: string,
  fileExt: string,
  script: string,
  runArgs: string
) {
  var fileId = uuidv4();
  const fileName = fileId + fileExt;
  const filePath = path.resolve(process.cwd() + "/" + fileName);
  fs.writeFileSync(filePath, script, { encoding: "utf-8" });
  if (app == "sh") {
    shell.exec(`chmod +x ${filePath}`);
    shell.exec(`sh ${filePath} ${runArgs}`);
    shell.rm(filePath);
  } else {
    var args = [] as string[];
    if (app == "docker") {
      args.push(...["build", "-f"]);
      runArgs = ". " + runArgs;
    }
    args.push(filePath);
    args.push(...runArgs.split(" "));
    const ps = spawn(`${app}`, args);
    ps.stdout.on("data", (data) => {
      console.log(`${data}`);
    });
    ps.stderr.on("data", (data) => {
      console.error(`${data}`);
    });
    ps.on("exit", (code) => {
      fs.rmSync(filePath);
      console.log(`子进程退出，退出码 ${code}`);
    });
    process.stdin.pipe(ps.stdin);
  }
}

var p5 = program
  .command("login")
  .description("用户登录")
  .action(async () => {
    const userinfo = await inquirer.prompt([
      {
        name: "用户名",
        type: "input",
        message: "请输入用户名",
        default: "",
      },
      {
        name: "密码",
        type: "password",
        message: "请输入密码",
        default: "",
      },
    ]);
    var username = getValues(userinfo)[0] as string;
    var password = getValues(userinfo)[1] as string;
    if (username && password) {
      var response = await global.$httpApi.CliUserLogin({
        password: password,
        username: username,
      });
      if (response.status == 200) {
        localStorage.setItem("sj-cli-token", response.data.accessToken!);
        log(chalk.green(`登录成功！欢迎，${username}`));
      }
    } else {
      log(chalk.red("用户名和密码都不能为空"));
    }
  });

var p6 = program
  .command("logout")
  .description("注销登录")
  .action(async () => {
    localStorage.removeItem("sj-cli-token");
    log(chalk.green("用户已登出"));
  });

var p7 = program
  .command("pwd")
  .description("修改用户密码")
  .action(async () => {
    const userinfo = await inquirer.prompt([
      {
        name: "旧密码",
        type: "password",
        message: "请输入旧密码",
        default: "",
      },
      {
        name: "新密码",
        type: "password",
        message: "请输入新密码",
        default: "",
      },
      {
        name: "再次新密码",
        type: "password",
        message: "请再次输入新密码",
        default: "",
      },
    ]);
    var oldPassword = getValues(userinfo)[0] as string;
    var newPassword = getValues(userinfo)[1] as string;
    var newPasswordAgain = getValues(userinfo)[2] as string;
    if (oldPassword && newPassword && newPasswordAgain) {
      if (newPassword !== newPasswordAgain) {
        log(chalk.red("两次密码必须相同"));
      } else {
        const command = {
          newPassword: newPasswordAgain,
          oldPassword: oldPassword,
        } as ApiTypeDeclare.User.ChangePasswordCommand;
        var response = await global.$httpApi.CliUserPasswordChange(command);
        if (response.status == 200) {
          log(chalk.green("密码修改成功"));
        }
      }
    } else {
      log(chalk.red("旧密码和新密码均不能为空"));
    }
  });

var p8 = program
  .command("reg")
  .description("注册用户")
  .action(async () => {
    const userinfo = await inquirer.prompt([
      {
        name: "用户名",
        type: "input",
        message: "请输入用户名",
        default: "",
      },
      {
        name: "密码",
        type: "password",
        message: "请输入密码",
        default: "",
      },
    ]);
    var username = getValues(userinfo)[0] as string;
    var password = getValues(userinfo)[1] as string;
    if (username && password) {
      var command = {
        username: username,
        password: password,
      } as ApiTypeDeclare.User.RegisterUserCommand;
      var response = await global.$httpApi.CliUserRegister(command);
      if (response.status == 200) {
        log(chalk.green(`用户${username}注册成功`));
      }
    } else {
      log(chalk.red("用户名和密码均不能为空"));
    }
  });

var p9 = program
  .command("user-change")
  .description("修改用户状态")
  .action(async () => {
    const userinfo = await inquirer.prompt([
      {
        name: "用户名",
        type: "input",
        message: "请输入用户名",
        default: "",
      },
      {
        type: "list",
        name: "启禁用",
        message: "你要修改的状态为",
        default: false,
        choices: [
          {
            name: "启用",
            value: true,
          },
          {
            name: "禁用",
            value: false,
          },
        ],
      },
    ]);
    var username = getValues(userinfo)[0] as string;
    var status = getValues(userinfo)[1] as boolean;
    if (username) {
      var command = {
        username: username,
        enable: status,
      } as ApiTypeDeclare.User.ChangeUserStatusCommand;
      var response = await global.$httpApi.CliUserStatusChange(command);
      if (response.status == 200) {
        log(chalk.green(`用户${username}${status ? "启用" : "禁用"}成功`));
      }
    } else {
      log(chalk.red("用户名不能为空"));
    }
  });

var p10 = program
  .command("view")
  .description("查看脚本内容")
  .action(async () => {
    var args = p10.args;
    if (!args || !args.length) {
      return log(chalk.red("请输入脚本Id"));
    }
    var id = args[0];
    if (!id) {
      return log(chalk.red("请输入脚本Id"));
    }
    var response = await global.$httpApi.CliScriptContentView({ ScriptId: id });
    if (response.status == 200) {
      log(response.data.content);
    }
  });

var p11 = program
  .command("publish")
  .option("-t", "发布模板")
  .option("-s", "发布脚本")
  .option("-r", "下架脚本或模板")
  .description("发布脚本或模板")
  .action(async () => {
    var ops = p11.opts();
    var args = p11.args;
    var isPublish = !ops["r"];
    if (!ops["t"] && !ops["s"]) {
      return log(chalk.red("输入-s发布脚本或-t发布模板"));
    }
    if (ops["t"] && ops["s"]) {
      return log(chalk.red("-t和-s不能同时输入"));
    }
    if (ops["t"]) {
      if (!args || !args.length) {
        return log(chalk.red("请输入模板Id"));
      }
      var id = args[0];
      if (!id) {
        return log(chalk.red("请输入模板Id"));
      }
      var response = await global.$httpApi.CliTemplatePublish({
        templateId: id,
        isPublish: isPublish,
      });
      if (response.status == 200) {
        log(chalk.green(`模板${id}${isPublish ? "发布" : "下架"}成功`));
      }
    } else if (ops["s"]) {
      if (!args || !args.length) {
        return log(chalk.red("请输入脚本Id"));
      }
      var id = args[0];
      if (!id) {
        return log(chalk.red("请输入脚本Id"));
      }
      var allowOthersViewContent = false;
      if (isPublish) {
        const prompt = await inquirer.prompt([
          {
            type: "list",
            name: "是否允许查看",
            message: "是否允许他人查看脚本内容",
            default: false,
            choices: [
              {
                name: "允许",
                value: true,
              },
              {
                name: "不允许",
                value: false,
              },
            ],
          },
        ]);

        allowOthersViewContent = getValues(prompt)[0] as boolean;
      }
      var response = await global.$httpApi.CliScriptPublish({
        scriptId: id,
        allowOthersViewContent: allowOthersViewContent,
        isPublish: isPublish,
      });
      if (response.status == 200) {
        log(chalk.green(`脚本${id}${isPublish ? "发布" : "下架"}成功`));
      }
    }
  });

var p12 = program
  .command("del")
  .option("-t", "删除模板")
  .option("-s", "删除脚本")
  .description("删除脚本或模板")
  .action(async () => {
    var ops = p12.opts();
    var args = p12.args;
    if (!ops["t"] && !ops["s"]) {
      return log(chalk.red("输入-s删除脚本或-t删除模板"));
    }
    if (ops["t"] && ops["s"]) {
      return log(chalk.red("-t和-s不能同时输入"));
    }

    if (!args || !args.length || !args[0]) {
      return log(chalk.red("请输入Id"));
    }
    var id = args[0];
    if (ops["t"]) {
      var response = await global.$httpApi.CliTemplateViaDelete({
        TemplateId: id,
      });
      if (response.status == 200) {
        log(chalk.green(`模板${id}删除成功`));
      }
    } else if (ops["s"]) {
      var response = await global.$httpApi.CliScriptViaDelete({
        ScriptId: id,
      });
      if (response.status == 200) {
        log(chalk.green(`脚本${id}删除成功`));
      }
    }
  });

var p13 = program
  .command("edit")
  .description("编辑脚本或模板")
  .option("-t", "删除模板")
  .option("-s", "删除脚本")
  .action(async () => {
    var ops = p13.opts();
    var args = p13.args;
    if (!ops["t"] && !ops["s"]) {
      return log(chalk.red("输入-s编辑脚本或-t编辑模板"));
    }
    if (ops["t"] && ops["s"]) {
      return log(chalk.red("-t和-s不能同时输入"));
    }
    if (!args || !args.length || !args[0]) {
      return log(chalk.red("请输入Id"));
    }
    var id = args[0];
    if (ops["t"]) {
      await promptEditTemplate(id);
    } else if (ops["s"]) {
      await promptEditScript(id);
    }
  });

async function promptEditScript(scriptId: string) {
  const detailResponse = await global.$httpApi.CliScriptDetail({
    ScriptId: scriptId,
  });
  if (detailResponse.status != 200) {
    return;
  }
  if (!detailResponse.data) {
    return log(chalk.red(`脚本'${scriptId}'不存在`));
  }
  var editingScript = await inquirer.prompt([
    {
      type: "input",
      name: "输入名称",
      message: "请输入脚本名称",
      default: detailResponse.data.name,
    },
    {
      type: "editor",
      name: "输入内容",
      message: "请输入脚本内容",
      default: detailResponse.data.content,
    },
    {
      type: "checkbox",
      name: "选择适用平台",
      message: "请选择脚本适用的平台",
      default: detailResponse.data.platform?.split(",") ?? [],
      choices: [
        {
          name: "windows",
          value: "windows",
        },
        {
          name: "linux",
          value: "linux",
        },
        {
          name: "macos",
          value: "macos",
        },
      ],
    },
    {
      type: "list",
      name: "脚本语言",
      message: "请选择脚本的语言",
      default: detailResponse.data.language,
      choices: [
        {
          name: "PowerShell",
          value: ScriptLanguageType.PowerShell,
        },
        {
          name: "LinuxShell",
          value: ScriptLanguageType.Shell,
        },
        {
          name: "NodeJs",
          value: ScriptLanguageType.NodeJs,
        },
        {
          name: "Dockerfile",
          value: ScriptLanguageType.Dockerfile,
        },
      ],
    },
    {
      type: "input",
      name: "添加标签",
      message: "给这个脚本添加些标签吧，多个标签用分号(;)隔开，选填",
      default: detailResponse.data.label,
    },
  ]);
  var values = getValues(editingScript);
  if (!values[0]) {
    return log(chalk.red("脚本名称不能为空"));
  }
  if (!values[1]) {
    return log(chalk.red("脚本内容不能为空"));
  }
  var command = {
    scriptId: scriptId,
    name: values[0] as string,
    content: values[1] as string,
    platform: (values[2] as string[]).join(","),
    language: values[3] as number,
    label: values[4] as string,
  } as ApiTypeDeclare.Script.UpdateScriptCommand;
  var editResponse = await global.$httpApi.CliScriptViaPut(command);
  if (editResponse.status == 200) {
    log(chalk.green(`脚本${scriptId}更新成功！`));
  }
}

async function promptAddScript() {
  var addingScript = await inquirer.prompt([
    {
      type: "input",
      name: "输入名称",
      message: "请输入脚本名称",
      default: "",
    },
    {
      type: "editor",
      name: "输入内容",
      message: "请输入脚本内容",
      default: "",
    },
    {
      type: "checkbox",
      name: "选择适用平台",
      message: "请选择脚本适用的平台",
      default: 0,
      choices: [
        {
          name: "windows",
          value: "windows",
        },
        {
          name: "linux",
          value: "linux",
        },
        {
          name: "macos",
          value: "macos",
        },
      ],
    },
    {
      type: "list",
      name: "脚本语言",
      message: "请选择脚本的语言",
      default: ScriptLanguageType.PowerShell,
      choices: [
        {
          name: "PowerShell",
          value: ScriptLanguageType.PowerShell,
        },
        {
          name: "LinuxShell",
          value: ScriptLanguageType.Shell,
        },
        {
          name: "NodeJs",
          value: ScriptLanguageType.NodeJs,
        },
        {
          name: "Dockerfile",
          value: ScriptLanguageType.Dockerfile,
        },
      ],
    },
    {
      type: "input",
      name: "添加标签",
      message: "给这个脚本添加些标签吧，多个标签用分号(;)隔开，选填",
      default: "",
    },
  ]);
  var values = getValues(addingScript);
  if (!values[0]) {
    return log(chalk.red("脚本名称不能为空"));
  }
  if (!values[1]) {
    return log(chalk.red("脚本内容不能为空"));
  }
  var command = {
    name: values[0] as string,
    content: values[1] as string,
    platform: (values[2] as string[]).join(","),
    language: values[3] as number,
    label: values[4] as string,
  } as ApiTypeDeclare.Script.CreateScriptCommand;
  var addingResponse = await global.$httpApi.CliScriptViaPost(command);
  if (addingResponse.status == 200) {
    log(chalk.green(`脚本${values[0]}创建成功！`));
  }
}

async function promptEditTemplate(templateId: string) {
  var detailResponse = await global.$httpApi.CliTemplateDetail({
    TemplateId: templateId,
  });
  if (detailResponse.status != 200) {
    return;
  }
  if (!detailResponse.data) {
    return log(chalk.red(`模板${templateId}不存在`));
  }
  var editingTemplate = await inquirer.prompt([
    {
      type: "input",
      name: "输入名称",
      message: "请输入模板名称",
      default: detailResponse.data.name,
    },
    {
      type: "input",
      name: "输入git地址",
      message: "请输入模板项目的git链接",
      default: detailResponse.data.gitUrl,
    },
    {
      type: "input",
      name: "输入替换词",
      message: "请输入替换词",
      default: detailResponse.data.replaced,
    },
    {
      type: "input",
      name: "添加标签",
      message: "给这个模板添加些标签吧，多个标签用分号(;)隔开，选填",
      default: detailResponse.data.label,
    },
  ]);
  var values = getValues(editingTemplate);
  if (!values[0]) {
    return log(chalk.red("模板名称不能为空"));
  }
  if (!values[1]) {
    return log(chalk.red("模板项目的git链接不能为空"));
  }
  var command = {
    templateId: templateId,
    name: values[0] as string,
    gitUrl: values[1] as string,
    replaced: values[2] as string,
    label: values[3] as string,
  } as ApiTypeDeclare.Template.UpdateTemplateCommand;
  var editingResponse = await global.$httpApi.CliTemplateViaPut(command);
  if (editingResponse.status == 200) {
    log(chalk.green(`模板${templateId}更新成功！`));
  }
}

async function promptAddTemplate() {
  var addingTemplate = await inquirer.prompt([
    {
      type: "input",
      name: "输入名称",
      message: "请输入模板名称",
      default: "",
    },
    {
      type: "input",
      name: "输入git地址",
      message: "请输入模板项目的git链接",
      default: "",
    },
    {
      type: "input",
      name: "输入替换词",
      message: "请输入替换词",
      default: "",
    },
    {
      type: "input",
      name: "添加标签",
      message: "给这个模板添加些标签吧，多个标签用分号(;)隔开，选填",
      default: "",
    },
  ]);
  var values = getValues(addingTemplate);
  if (!values[0]) {
    return log(chalk.red("模板名称不能为空"));
  }
  if (!values[1]) {
    return log(chalk.red("模板项目的git链接不能为空"));
  }
  var command = {
    name: values[0] as string,
    gitUrl: values[1] as string,
    replaced: values[2] as string,
    label: values[3] as string,
    setupScriptFileName: "setup.js",
  } as ApiTypeDeclare.Template.CreateTemplateCommand;
  var addingResponse = await global.$httpApi.CliTemplateViaPost(command);
  if (addingResponse.status == 200) {
    log(chalk.green(`模板${values[0]}创建成功！`));
  }
}

function getValues(obj: Object) {
  var values = Object.values(obj);
  if (!values) return [];
  return values;
}

function getFiles(dir: string, oldWord: string, newWord: string) {
  var allFiles: string[] = [];
  var files = fs.readdirSync(dir, {
    recursive: false,
    encoding: "utf-8",
  });
  for (var file of files) {
    try {
      const filePath = path.join(dir, file);
      var stats = fs.statSync(filePath);
      if (stats.isDirectory()) {
        var nextPath = filePath;
        if (file.includes(oldWord)) {
          var newDirname = file.replace(oldWord, newWord);
          var newDir = path.join(dir, newDirname);
          fs.renameSync(filePath, newDir);
          nextPath = newDir;
        }
        var nextFiles = getFiles(nextPath, oldWord, newWord);
        nextFiles.forEach((e: string) => allFiles.push(e));
      } else if (stats.isFile()) {
        if (file.includes(oldWord)) {
          var newfileName = file.replace(oldWord, newWord);
          var newfilePath = path.join(dir, newfileName);
          fs.renameSync(filePath, newfilePath);
          allFiles.push(newfilePath);
        } else {
          allFiles.push(filePath);
        }
      }
    } catch {
      throw "模版创建出现了错误，请谨慎使用";
    }
  }
  return allFiles;
}

async function replaceKeyword(dir: string, oldWord: string, newWord: string) {
  var files = getFiles(dir, oldWord, newWord);
  if (files && files.length) {
    for (var file of files) {
      replaceText(file, oldWord, newWord);
    }
  }
}

async function replaceText(filePath: string, oldWord: string, newWord: string) {
  fs.readFile(filePath, "utf8", (err, text) => {
    if (err) {
      console.error(err);
      return;
    }
    text = text.replaceAll(oldWord, newWord);
    fs.writeFile(filePath, text, "utf8", (err) => {
      if (err) {
        return;
      }
    });
  });
}

program.parse(process.argv);
