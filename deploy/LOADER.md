# Scutum HMI Loader 部署说明

## 首次安装（推荐）

Release 打包成功且本机已安装 [Inno Setup 6](https://jrsoftware.org/isdl.php) 时，会额外生成：

```
publish\installer\Scutum.Hmi-Setup-{版本}.exe
```

在工控机上运行该安装程序即可（默认目录 `C:\ScutumHmi`，快捷方式指向 Loader）。

静默安装示例：

```powershell
.\Scutum.Hmi-Setup-1.0.0.1.exe /VERYSILENT /NORESTART
```

跳过安装包：`.\Scutum.Hmi\PublishPackage.ps1 -SkipInstaller`

未安装 Inno Setup 时，打包脚本会警告并跳过安装包，其余产物（client / server）不受影响。

## 客户端目录结构

安装包会写入如下结构；也可将 `publish\client` 整个文件夹手工复制到工控机（例如 `C:\ScutumHmi\`）：

```
C:\ScutumHmi\
├── Scutum.Hmi.Loader.exe          ← 快捷方式只指向此文件
├── Scutum.Hmi.Loader.exe.config
├── app\
│   ├── Scutum.Hmi.exe
│   └── （所有 dll、config）
├── backup\                        （自动，上一版本备份）
└── update\                        （自动，下载与日志 loader.log）
```

用户数据（标签模板等）仍在 `%LocalAppData%\Scutum.Hmi\`，更新不会覆盖。

> 安装目录需对运行用户可写，否则 Loader 无法热更新。安装脚本已为 `{app}` 授予 Users 修改权限。

## 更新服务器（192.168.76.113:10086）

IIS / Nginx 静态站点，目录示例：

```
/hmi/latest.json
/hmi/Scutum.Hmi-1.0.0.1.zip
/hmi/Scutum.Hmi-1.0.0.2.zip   （历史版本可保留，latest.json 指向最新）
```

## 发布新版本

**方式一（推荐）**：在 Visual Studio 中将 `Scutum.Hmi` 设为 **Release** 后编译，或命令行：

```powershell
msbuild Scutum.Hmi\Scutum.Hmi.csproj /p:Configuration=Release
```

Release 编译完成后会自动：

1. 编译 `Scutum.Hmi.Loader`
2. 生成 `publish\client\`（给客户部署 / 安装包源）
3. 生成 `publish\server\hmi\latest.json` 与 `Scutum.Hmi-{版本}.zip`
4. 若已安装 Inno Setup 6：生成 `publish\installer\Scutum.Hmi-Setup-{版本}.exe`

版本号来自 `Scutum.Hmi\Properties\AssemblyInfo.cs` 中的 `AssemblyFileVersion`。

跳过打包：`msbuild ... /p:PublishLoaderPackage=false`

**方式二**：仍可使用脚本（内部也是编译 HMI Release）：

```powershell
.\scripts\publish-update.ps1
```

将 `publish\server\hmi\` 下文件上传到内网服务器 `/hmi/` 目录。

## 配置

修改 `Scutum.Hmi.Loader.exe.config` 中的 `UpdateServerBaseUrl` 可更换服务器地址，默认已改为 `http://192.168.76.113:10086/`。
