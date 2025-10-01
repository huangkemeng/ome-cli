# OME CLI - 項目模板和腳本管理工具

[![Version](https://img.shields.io/npm/v/ome-cli.svg)](https://www.npmjs.com/package/ome-cli)
[![License](https://img.shields.io/npm/l/ome-cli.svg)](https://github.com/your-org/ome-cli/blob/main/LICENSE)

OME(Open、Module、Exchange) CLI 是一個功能強大的命令行工具，用於管理和分享項目模板和腳本。它提供了一個集中的平台，讓開發者可以輕鬆創建、分享和運行跨平台的腳本和項目模板。

## ✨ 主要功能

### 🔧 腳本管理
- **多語言支持**: PowerShell, Linux Shell, Node.js, Dockerfile
- **跨平台運行**: Windows, Linux, macOS
- **腳本分享**: 公開或私有分享腳本
- **內容保護**: 可選是否允許他人查看腳本內容

### 📁 模板管理
- **Git模板**: 基於Git倉庫的項目模板
- **自動替換**: 自動替換模板中的關鍵字
- **快速創建**: 一鍵創建新項目

### 👥 用戶管理
- **用戶註冊/登錄**: 完整的用戶認證系統
- **權限管理**: 管理用戶狀態和權限
- **密碼修改**: 安全的密碼修改功能

## 🚀 快速開始

### 安裝

```bash
npm install -g ome-cli
```

### 基本使用

```bash
# 查看幫助
ome-cli -h

# 查看版本
ome-cli -v
```

## 📖 詳細使用指南

### 用戶管理

```bash
# 用戶註冊
ome-cli reg

# 用戶登錄
ome-cli login

# 用戶登出
ome-cli logout

# 修改密碼
ome-cli pwd

# 修改用戶狀態（管理員功能）
ome-cli user-change
```

### 模板操作

```bash
# 查看模板列表
ome-cli list -t

# 僅查看我的模板
ome-cli list -t -m

# 通過模板創建項目
ome-cli create

# 添加新模板
ome-cli add

# 發布/下架模板
ome-cli publish -t <template-id>
ome-cli publish -t <template-id> -r  # 下架

# 編輯模板
ome-cli edit -t <template-id>

# 刪除模板
ome-cli del -t <template-id>
```

### 腳本操作

```bash
# 查看腳本列表
ome-cli list -s

# 僅查看我的腳本
ome-cli list -s -m

# 運行腳本
ome-cli run

# 添加新腳本
ome-cli add

# 查看腳本內容
ome-cli view <script-id>

# 發布/下架腳本
ome-cli publish -s <script-id>
ome-cli publish -s <script-id> -r  # 下架

# 編輯腳本
ome-cli edit -s <script-id>

# 刪除腳本
ome-cli del -s <script-id>
```

## 🏗️ 項目結構

```
ome-cli/
├── cli-src/                 # CLI 客戶端 (TypeScript)
│   ├── src/
│   │   ├── engines/         # 引擎模塊
│   │   ├── apis/           # API 接口定義
│   │   └── index.ts        # 主入口文件
│   └── package.json
├── src/                    # .NET Web API 服務端
│   ├── SJ.Node.Cli.Api/    # 主API項目
│   ├── SJ.Node.Cli.Api.Engines/    # 引擎模塊
│   ├── SJ.Node.Cli.Api.Infrastructure/ # 基礎設施
│   ├── SJ.Node.Cli.Api.Primary/    # 核心業務邏輯
│   └── SJ.Node.Cli.Api.Realization/ # 實現層
├── src.tests/              # 測試項目
├── src.analyzers/          # 代碼分析器
└── Dockerfile              # Docker 配置
```

## 🔧 技術棧

### 客戶端 (CLI)
- **語言**: TypeScript
- **框架**: Commander.js
- **交互**: Inquirer.js
- **HTTP客戶端**: Axios
- **UI**: Chalk, cli-table

### 服務端 (API)
- **語言**: C#
- **框架**: ASP.NET Core 7.0
- **數據庫**: Entity Framework Core
- **認證**: JWT
- **文檔**: Swagger/OpenAPI
- **依賴注入**: Autofac

### 數據庫支持
- **SQL Server**: 主要數據存儲
- **MongoDB**: 可選的NoSQL存儲
- **數據遷移**: EF Core Migrations

## 🐳 Docker 部署

### 構建鏡像
```bash
docker build -t ome-cli-api .
```

### 運行容器
```bash
docker run -d -p 80:80 -p 443:443 ome-cli-api
```

### 使用 Docker Compose
```yaml
version: '3.8'
services:
  ome-cli-api:
    build: .
    ports:
      - "80:80"
      - "443:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
```

## 🔧 開發指南

### 環境要求
- Node.js 16+
- .NET 7.0 SDK
- Git
- 數據庫 (SQL Server / MongoDB)

### 本地開發

1. **克隆項目**
```bash
git clone https://github.com/your-org/ome-cli.git
cd ome-cli
```

2. **設置API服務端**
```bash
cd src
dotnet restore
dotnet run --project SJ.Node.Cli.Api
```

3. **設置CLI客戶端**
```bash
cd cli-src
npm install
npm run build
npm link  # 本地安裝CLI工具
```

4. **配置數據庫**
- 更新 `src/SJ.Node.Cli.Api.Infrastructure/EfCore/db-setting.json`
- 運行數據庫遷移

### 測試
```bash
# 運行單元測試
dotnet test src.tests/

# 運行集成測試
dotnet test src.tests/SJ.Node.Cli.Api.IntegrationTests/
```

## 📋 API 文檔

API服務啟動後，可以訪問 Swagger 文檔：
```
https://localhost:7000/swagger
```

或者使用在線API文檔：
```
https://ome-cli-api.wiltechs.com/swagger/NodeCli/swagger.json
```

## 🔒 安全特性

- JWT 認證和授權
- 密碼加密存儲 (MD5)
- CORS 配置
- 輸入驗證和清理
- 安全的文件操作

## 🌐 支持的平台

- **Windows**: PowerShell, Node.js, Docker
- **Linux**: Shell, Node.js, Docker  
- **macOS**: Shell, Node.js, Docker

## 🤝 貢獻指南

我們歡迎社區貢獻！請參閱 [CONTRIBUTING.md](CONTRIBUTING.md) 了解詳細信息。

1. Fork 本項目
2. 創建功能分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 開啟 Pull Request

## 📄 許可證

本項目使用 ISC 許可證 - 詳見 [LICENSE](LICENSE) 文件。

## 📞 支持

如果您遇到問題或有疑問：

- 查看 [問題頁面](https://github.com/your-org/ome-cli/issues)
- 創建新的 issue
- 聯繫開發團隊

## 🗺️ 路線圖

- [ ] 支持更多腳本語言 (Python, Ruby, etc.)
- [ ] 腳本版本管理
- [ ] 模板市場功能
- [ ] 團隊協作功能
- [ ] Web 管理界面
- [ ] 插件系統

---

**OME CLI** - 讓項目創建和腳本管理變得簡單高效！ 🚀
