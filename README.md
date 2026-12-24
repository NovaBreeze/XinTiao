<p align="center">
  <img src="docs/images/cover.png" width="100%" alt="XinTiao · 陪你上班，也陪你发呆。红格裙追蝴蝶，白蕾丝裙抱着小兔，JK 校园装挥手打招呼。">
</p>

<p align="center">
  <strong>XinTiao</strong> 是一款 Windows 桌宠。她会陪你打字，提醒你喝水，偶尔还会捎回一瓶晚霞。
</p>

<p align="center">
  <a href="#快速开始">快速开始</a> · <a href="#两本手帐">两本手帐</a> · <a href="#数据与隐私">隐私</a> · <a href="#从源码构建">构建</a>
</p>

## 摸摸头，打个招呼

轻点她，看看这次是什么动作。用鼠标在发顶来回摸一摸，等左侧爱心条蓄满，就能看到她的特别回应。

<p align="center">
  <img src="docs/images/moments.gif" width="100%" alt="实机动图。红格裙被摸头后害羞地笑，白蕾丝裙陪你敲打字机，JK 校园装倒了一杯温水。">
</p>

换一套衣服，连发呆时的小动作都不一样。她会在早晚问好，提醒你喝水、起身、看看远处，也会在你回来时迎接你。右键打开 **日常陪伴** 或 **互动**，就能试播动作、调整提醒或关掉不想要的互动。

## 把上班时间攒成小礼物

在 **衣橱** 选好今天的装扮，点 **开始上班**。红格裙会捧起花束，白蕾丝裙翻开书，JK 校园装则坐下来记笔记。

<p align="center">
  <img src="docs/images/wardrobe.png" width="32%" alt="衣橱里的红格裙、白蕾丝裙和 JK 校园装">
  <img src="docs/images/working.png" width="32%" alt="白蕾丝裙读书，桌宠上方显示今日收入，下方可换装、下班和打开手帐">
  <img src="docs/images/pay.png" width="32%" alt="计薪面板中的今日收入、累计收入、每秒收入和下一份日常奖励">
</p>

点头顶的 **今日收入**，可以查看计薪进度，或修改月薪、月工作日和每天工时。上班期间，日常礼物按工作时长陆续送到，惊喜礼物随机出现，累计收入达到里程碑还能解锁纪念品。

> 只想养桌宠？不填工资也能换装、互动、接收提醒。演示中的收入和收藏均为模拟数据。

## 两本手帐

### 收获手帐 · 把晚霞装进瓶子里

**79 件收藏**，每件都有自己的插画和台词。点剪影看获取提示，点已收获的物品看大图和收获次数。想再看一次她收到礼物时的表情，就点 **回放动画**。

<p align="center">
  <img src="docs/images/journal.gif" width="90%" alt="双页收藏图鉴实机演示。左页显示收藏与未获得的剪影，右页从晚霞瓶大图切换至红格裙收获回放。">
</p>

### 心意手帐 · 两张票，一起回家吧

三套装扮共享亲密度，五个等级各有专属互动。解锁后可以在手帐里播放，她也会在待机时偶尔演给你看。试试点对话框里的爱心，看看她怎么回应你。

<p align="center">
  <img src="docs/images/bond.png" width="43%" alt="JK 校园装的心意手帐，从初见到挚友共五个等级">
  <img src="docs/images/train.gif" width="39%" alt="星光列车实机动图。她举起两张车票，收到爱心后列车载着小礼物驶过。">
</p>

## 快速开始

1. 在 Windows 10 / 11 x64 上双击 `XinTiao.exe` 即可运行，无需安装。还没有 EXE 时，可以[从源码构建](#从源码构建)。
2. 按住人物拖到喜欢的位置，鼠标移到她身上就会出现操作栏。右键人物或托盘头像打开菜单。
3. 隐藏后，双击托盘头像或再次运行程序即可唤回。要完全退出，请使用托盘菜单。

运行需要 .NET Framework 4.8 或 4.8.1。标准 Windows 11 和 Windows 10 1903 及以上版本已自带兼容运行库，详见[微软系统版本对照表](https://learn.microsoft.com/zh-cn/dotnet/framework/install/on-windows-and-server)。

## 数据与隐私

桌宠可离线使用，没有内置数据上报。工资和手帐以明文保存在本机，分享程序时只需发送 EXE。默认开启的 **陪你打字** 只感知键盘活动的节奏，不读取按键值或输入文字。离开与回来通过最近输入时间判断空闲。程序不会录屏或读取剪贴板。

<details>
<summary>查看本地存档、备份和自启动说明</summary>

程序固定使用当前用户的 `%USERPROFILE%\.XinTiao\`（即 `~/.XinTiao/`）。第一次运行自动创建文件夹。移动或更换 EXE 时，同一用户仍使用这个目录。旧版存放在其他位置的数据不会自动读取、迁移或删除。

| 文件 | 内容 |
| --- | --- |
| `XinTiao.ini` | 装扮、位置、置顶、互动开关和陪伴偏好 |
| `XinTiao.Salary.ini` | 月薪、工时、收入、工作状态和奖励进度 |
| `XinTiao.Journal.log` | 获得的物品记录，有收获时生成 |
| `XinTiao.Bond.ini` | 亲密度、互动计数和陪伴进度 |

公开反馈时请勿上传存档，并注意遮挡截图中的工资、收入和用户名。要清除全部本地数据，请先退出程序并确认不需要保留存档，再移除该目录。

退出程序后，复制整个 `.XinTiao` 文件夹即可备份。开机自启动默认关闭，开启后会在当前用户的启动文件夹创建 `XinTiao.lnk`。移动 EXE 前请先关闭此选项，移好后重新开启。

</details>

## 从源码构建

工程使用 C#、WPF 和 .NET Framework 4.8。在 Windows x64 安装 [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/zh-cn/download/dotnet-framework/net48) 后，在工程根目录运行 PowerShell。

```powershell
$fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
& "$fx\MSBuild.exe" XinTiao.csproj /tv:4.0 /p:Configuration=Release /p:PlatformTarget=x64 /t:Build
.\Tests\Run.ps1
```

开发版输出到 `bin\Release\XinTiao.exe`。测试在 `obj` 中使用独立存档。可单独运行 `Tests\Run.ps1 -MenuOnly`、`-AlbumOnly`、`-CampusOnly`、`-InteractionOnly` 或 `-BondOnly`。退出正在使用的桌宠后，运行 `Tests\LaunchChecks.ps1` 验证新用户目录、重启、移动程序和重复启动。

<details>
<summary>打包单 EXE 发行版</summary>

仅打包机需要 Python 3.10 x64 和 pyoxipng。首次准备依赖和打包可执行以下命令。

```powershell
python -m pip install --target obj/PrivatePngBuildTool pyoxipng==9.1.1
.\Tools\Publish.ps1
```

打包脚本根据 `Properties/AssemblyInfo.cs` 中的版本生成 `output\XinTiao-<版本>-win-x64\XinTiao.exe`。压缩使用 `obj` 中的副本，原始 PNG 保持不变。发布前会用 WPF 比对所有内嵌图片的像素、透明度、尺寸、格式和 DPI，并验证界面和图标资源。发布目录不包含个人存档。

</details>
