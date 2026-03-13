\# TODO 任務監控看板系統



這是一個基於 .NET 8 開發的待辦事項 (TODO) 管理系統，專為任務追蹤與狀態監控設計。



\## 🚀 核心技術棧

\* \*\*Framework\*\*: .NET 8 / ASP.NET Core

\* \*\*UI\*\*: Blazor Web App (Interactive Server Mode)

\* \*\*Database\*\*: SQL Server (Database First)

\* \*\*Styling\*\*: Bootstrap 5 + Bootstrap Icons (深色模式卡片佈局)



\## 🛠️ 功能亮點

\* \*\*完整 CRUD\*\*: 支援任務標題與詳細描述的新增、讀取、編輯、刪除。

\* \*\*狀態監控\*\*: 實作「執行中」與「已完成」狀態切換，並具備視覺化標籤。

\* \*\*響應式 UI\*\*: 採用卡片化佈局，支援多種螢幕尺寸顯示。



\## 📦 環境建置說明



\### 1. 資料庫建置

請在 SQL Server Management Studio (SSMS) 執行根目錄下的 `schema.sql`，這將建立 `TodoDb` 資料庫與必要的資料表。



\### 2. 配置連線字串

開啟 `appsettings.json`，確認 `DefaultConnection` 符合您的環境：

\* 預設為：`Server=.\\\\sqlexpress;Database=TodoDb;Integrated Security=True;`

\* 若您使用非 Express 版本，請將 `Server` 改為 `.` 或 `localhost`。



\### 3. 執行專案

使用 Visual Studio 2026 或 .NET CLI 執行：

```bash

dotnet run

