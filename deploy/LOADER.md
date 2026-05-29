# Scutum HMI Loader 部署说明

## 客户端目录结构

将 `publish\client` 整个文件夹复制到工控机（例如 `D:\ScutumHmi\`）：

```
D:\ScutumHmi\
├── Scutum.Hmi.Loader.exe          ← 快捷方式只指向此文件
├── Scutum.Hmi.Loader.exe.config
├── app\
│   ├── Scutum.Hmi.exe
│   └── （所有 dll、config）
├── backup\                        （自动，上一版本备份）
└── update\                        （自动，下载与日志 loader.log）
```

用户数据（标签模板等）仍在 `%LocalAppData%\Scutum.Hmi\`，更新不会覆盖。

## 更新服务器（192.168.76.121:10086）

IIS / Nginx 静态站点，目录示例：

```
/hmi/latest.json
/hmi/Scutum.Hmi-1.0.0.1.zip
/hmi/Scutum.Hmi-1.0.0.2.zip   （历史版本可保留，latest.json 指向最新）
```

## 发布新版本

```powershell
.\scripts\publish-update.ps1 -Version "1.0.0.2"
```

将 `publish\server\hmi\` 下文件上传到内网服务器对应路径。

## 配置

修改 `Scutum.Hmi.Loader.exe.config` 中的 `UpdateServerBaseUrl` 可更换服务器地址。
