declare namespace ApiTypeDeclare {
  namespace Script {
    type CreateScriptCommand = import("./Script/CliScriptViaPost/index.http.ts").CreateScriptCommand;
    type CliScriptViaDeleteRequest = import("./Script/CliScriptViaDelete/index.http.ts").CliScriptViaDeleteRequest;
    type UpdateScriptCommand = import("./Script/CliScriptViaPut/index.http.ts").UpdateScriptCommand;
    type CliScriptListRequest = import("./Script/CliScriptList/index.http.ts").CliScriptListRequest;
    type GetScriptListResponse = import("./Script/CliScriptList/index.http.ts").GetScriptListResponse;
    type PublishScriptCommand = import("./Script/CliScriptPublish/index.http.ts").PublishScriptCommand;
    type CliScriptContentViewRequest = import("./Script/CliScriptContentView/index.http.ts").CliScriptContentViewRequest;
    type ViewScriptContentResponse = import("./Script/CliScriptContentView/index.http.ts").ViewScriptContentResponse;
    type CliScriptDetailRequest = import("./Script/CliScriptDetail/index.http.ts").CliScriptDetailRequest;
    type GetSingleScriptDetailResponse = import("./Script/CliScriptDetail/index.http.ts").GetSingleScriptDetailResponse;
  }
  namespace Template {
    type CreateTemplateCommand = import("./Template/CliTemplateViaPost/index.http.ts").CreateTemplateCommand;
    type CliTemplateViaDeleteRequest = import("./Template/CliTemplateViaDelete/index.http.ts").CliTemplateViaDeleteRequest;
    type UpdateTemplateCommand = import("./Template/CliTemplateViaPut/index.http.ts").UpdateTemplateCommand;
    type CliTemplateListRequest = import("./Template/CliTemplateList/index.http.ts").CliTemplateListRequest;
    type GetTemplateListResponse = import("./Template/CliTemplateList/index.http.ts").GetTemplateListResponse;
    type PublishTemplateCommand = import("./Template/CliTemplatePublish/index.http.ts").PublishTemplateCommand;
    type CliTemplateDetailRequest = import("./Template/CliTemplateDetail/index.http.ts").CliTemplateDetailRequest;
    type GetSingleTemplateDetailResponse = import("./Template/CliTemplateDetail/index.http.ts").GetSingleTemplateDetailResponse;
  }
  namespace User {
    type LoginCommand = import("./User/CliUserLogin/index.http.ts").LoginCommand;
    type LoginResponse = import("./User/CliUserLogin/index.http.ts").LoginResponse;
    type ChangeUserStatusCommand = import("./User/CliUserStatusChange/index.http.ts").ChangeUserStatusCommand;
    type OkResult = import("./User/CliUserStatusChange/index.http.ts").OkResult;
    type RegisterUserCommand = import("./User/CliUserRegister/index.http.ts").RegisterUserCommand;
    type CliUserRegister_OkResult = import("./User/CliUserRegister/index.http.ts").OkResult;
    type ChangePasswordCommand = import("./User/CliUserPasswordChange/index.http.ts").ChangePasswordCommand;
    type CliUserPasswordChange_OkResult = import("./User/CliUserPasswordChange/index.http.ts").OkResult;
  }
}