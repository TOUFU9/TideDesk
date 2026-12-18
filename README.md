# TideDesk · 潮汐鱼缸

人家上班摸鱼，我上班喂鱼。

Windows 10 / 11 桌面互动鱼缸。把鼠标停在水里，鱼群会游过来抢食。支持透明背景、任务栏小景、红腹食人鱼、大白鲨和可单独隐藏的奶龙。运行时不需要联网。

## 用豆包电脑版部署

打开豆包电脑版，切换到「豆包工作」，发送下面这段话。使用电脑操作功能时，请先核对授权范围。

> 豆包，请按 GitHub 上 TOUFU9/TideDesk 的 README 部署 Windows 版潮汐鱼缸。下载 dist/TideDesk.exe，校验 SHA256，创建桌面快捷方式，经我确认后启动。遇到安全拦截或校验失败就停止并告诉我。

## 下载与核对

- [下载 TideDesk.exe](https://raw.githubusercontent.com/TOUFU9/TideDesk/main/dist/TideDesk.exe) · [校验清单](dist/SHA256SUMS.txt)
- 本版文件大小为 305152 字节，SHA256 如下。

```text
76b1558d3b201a46d826f2a172c9d938bf12157fca280f37b54d2814a81f8db0
```

1. 请使用 Windows 10 或 11 和 .NET Framework 4.8。下载单个 EXE 到用户自己的目录，例如 `%LOCALAPPDATA%\Programs\TideDesk\TideDesk.exe`。如果有同名文件，先核对，避免覆盖其他版本。
2. 在文件所在目录用 PowerShell 执行 `Get-FileHash -Algorithm SHA256 -LiteralPath .\TideDesk.exe`，确认结果与上面一致。校验值用于检查文件一致性，程序没有商业代码签名。来源不明、下载失败、校验不符或系统安全拦截时停止，不关闭防护。
3. 为该文件创建名为「潮汐鱼缸」的桌面快捷方式。如已有同名快捷方式，先核对目标。关闭旧版后，在用户确认下打开新版。无需管理员权限和开机启动。

## 使用

| 想做什么 | 操作 |
| --- | --- |
| 打开菜单 | 单击托盘里的小鱼，或按 Ctrl + Alt + Q |
| 投喂 | 在水里停留约 0.7 秒。移动一段距离，再停下即可再次投喂，冷却约 2 秒 |
| 在文档上方养鱼 | 选择全透明背景，保留鼠标穿透 |
| 点击喂鱼 | 开启点击投喂后左键撒食、右键打开菜单。工作时可恢复穿透 |
| 选角色 | 在「选择出镜角色」中独立开关三位特别来客 |
| 拍摄 | 「喂鱼拍摄」切到宽景并隐藏鱼缸内提示，录屏需自行开启 |
| 退出 | 托盘菜单 → 退出潮汐鱼缸 |

程序只在主显示器上展示。正常模式按电脑活跃时间解锁物种，连续空闲 5 分钟后暂停。手动开始 25 分钟专注后，阅读期间也会计时。锁屏、睡眠或手动暂停时不继续累计。活跃时间不能证明实际工作时间。

## 数据和移除

程序读取系统空闲时长和鼠标位置，不记录键入内容。时长和显示偏好保存在 `%LOCALAPPDATA%\TideDesk\reef.txt`。退出后移除程序和快捷方式即可，存档可按需保留。

## 源码构建

源码在 [src](src) 中。在装有 .NET Framework 4.8 的 64 位 Windows 上，进入 src 目录，在 PowerShell 中运行以下命令。自行编译的文件哈希可能与上面的成品不同。

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /codepage:65001 /out:TideDesk.exe /win32icon:TideDesk.ico TideDesk.cs Reef.cs MarineArt.cs Wild.cs Guest.cs /resource:guest.tex,guest.tex
```

程序由 TideDesk 项目提供，豆包可协助部署。角色素材相关权利归原权利人，使用前请自行核对具体用途所需的授权。

