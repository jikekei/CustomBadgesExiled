# CustomBadges

给 SCP: Secret Laboratory 玩家按 `UserId` 设置自定义称号（昵称上方的称号文本 + 颜色）的插件，**同时提供 EXILED 与 LabAPI 两个版本**。

Assigns custom badges (rank text + color shown above the nickname) to players by `UserId`,
shipped in **both an EXILED and a LabAPI build**.

## 两个版本 / Two flavours

两个版本功能完全一致，共用同一套称号文件格式与同一条 `cb` 指令，只是所依赖的插件框架不同：

| | EXILED 版 | LabAPI 版 |
|---|---|---|
| 工程 | `src/CustomBadges-Exiled/` | `src/CustomBadges-LabAPI/` |
| 目标框架 | `net48` | `net481` |
| 依赖 | `Exiled.API` / `Exiled.Events` / `Exiled.Permissions` | 服务端自带 `LabApi.dll` |
| 产物 | `CustomBadges-Exiled.dll` | `CustomBadges-LabAPI.dll` |
| 插件 DLL 安装位置 | `%APPDATA%\SCP Secret Laboratory\EXILED\Plugins\` | `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\<端口>\` |
| 配置文件 | `EXILED\Configs\custombadges.yml` | `LabAPI\configs\<端口>\CustomBadges-LabAPI\config.yml` |
| 称号数据文件 | 与配置文件同目录（`badges.txt`） | 与配置文件同目录（`badges.txt`） |
| 插件基类 | `Exiled.API.Features.Plugin<TConfig>` | `LabApi.Loader.Features.Plugins.Plugin<TConfig>` |

**按你的服务端装的是哪个框架选对应的 DLL 即可**；证书（称号数据）格式一致，`badges.txt` 可以直接互相复制。

## 功能 / Features

- RemoteAdmin 指令 `cb`：新增 / 修改 / 删除称号。
- 持久化到纯文本文件，一行一个称号。
- 彩虹称号模式，颜色列表与刷新间隔可配置。
- 基于权限的访问控制，兼容旧的 `owner` 组名判断。

## 指令用法 / Command Usage

```txt
cb <UserId> <Title> <Color>
cb <UserId>
```

```txt
cb 76561198000000000 VIP gold
cb 76561198000000000 Galaxy rainbow
cb 76561198000000000          # 删除称号
```

## 称号文件格式 / Badge File Format

```txt
UserId;Title;Color
```

```txt
76561198000000000;VIP;gold
76561198000000001;Galaxy;rainbow
```

## 项目结构 / Repository Structure

```txt
CustomBadges/
  CustomBadges.sln
  src/
    CustomBadges-Exiled/
      Commands/BadgeCommand.cs
      BadgeRepository.cs
      BadgeService.cs
      Plugin.cs
      PluginConfig.cs
      TitleInfo.cs
      CustomBadges-Exiled.csproj
      references/                 # 放 EXILED 的 3 个 DLL（已被 .gitignore 忽略）
    CustomBadges-LabAPI/
      Commands/BadgeCommand.cs
      BadgeRepository.cs
      BadgeService.cs
      Plugin.cs
      PluginConfig.cs
      TitleInfo.cs
      CustomBadges-LabAPI.csproj
  README.md
  CHANGELOG.md
  LICENSE
```

## 构建 / Building

需要一个 SCP:SL 服务端安装目录来提供游戏程序集。路径在各自 csproj 的 `ScpslManagedDir` 属性里，
默认指向本机 Steam 安装位置，换机器只改这一处。

```bash
# 一次编译两个版本
dotnet build CustomBadges.sln -c Release

# 只编某一个
dotnet build src/CustomBadges-Exiled/CustomBadges-Exiled.csproj -c Release
dotnet build src/CustomBadges-LabAPI/CustomBadges-LabAPI.csproj -c Release

# 自定义服务端路径
dotnet build CustomBadges.sln -c Release -p:ScpslManagedDir="D:\SCPSL\SCPSL_Data\Managed"
```

产物：

```txt
src/CustomBadges-Exiled/bin/Release/net48/CustomBadges-Exiled.dll
src/CustomBadges-LabAPI/bin/Release/net481/CustomBadges-LabAPI.dll
```

EXILED 版额外需要把 `Exiled.API.dll` / `Exiled.Events.dll` / `Exiled.Permissions.dll`
放进 `src/CustomBadges-Exiled/references/`（见该目录的 `README.txt`；
LabAPI 版不需要，它直接用服务端自带的 `LabApi.dll`）。

## 配置

### EXILED 版

`EXILED\Configs\custombadges.yml`（文件名取自插件 `Prefix`）。称号文件默认放在同目录。

### LabAPI 版

`LabAPI\configs\<端口>\CustomBadges-LabAPI\config.yml`（目录名取自插件 `Name`）。
**注意**：LabAPI 里改 `Plugin.Name` 就会改配置目录。

两个版本的配置项同名（LabAPI 侧 YAML 键为 snake_case）：

| EXILED | LabAPI (YAML) | 说明 |
|---|---|---|
| `ManagePermission` | `manage_permission` | 使用 `cb` 所需权限节点 |
| `LegacyOwnerGroupName` | `legacy_owner_group_name` | 旧配置兜底组名 |
| `BadgeFilePath` | `badge_file_path` | 称号文件路径，相对路径相对插件配置目录解析 |
| `RainbowInterval` | `rainbow_interval` | 彩虹变色间隔（秒） |
| `RainbowColors` | `rainbow_colors` | 彩虹颜色列表 |

两个版本都会在插件启用时自动创建称号文件所在目录与文件，并在日志里打印实际使用的完整路径；
文件缺失不会报错，会在下次读取时重新创建。

## 命名空间说明 / Why the namespaces are not `*.Exiled`

程序集名是 `CustomBadges-Exiled` / `CustomBadges-LabAPI`，但 **C# 命名空间保持
`CustomBadgesExiled` / `CustomBadgesLabAPI`**，这不是笔误。

如果命名空间写成 `CustomBadges.Exiled`，那么在该命名空间内部，限定名 `Exiled.API.Features.X`
会被解析成 `CustomBadges.Exiled.API.Features.X` 而不是 EXILED 根命名空间，直接编译失败：

```txt
error CS0234: 命名空间“CustomBadges.Exiled”中不存在类型或命名空间名“API”
```

（C# 的名字查找是**从最内层命名空间向外**进行的，先在 `CustomBadges` 里找到了成员 `Exiled` 就停下了，
不会继续走到全局命名空间；`using Exiled.API.Features;` 和 `using Exiled = ...;` 别名都救不了。）
唯一规避办法是给每处限定名加 `global::` 前缀——本项目里有十几处，容易漏，所以不采用。
`CustomBadges.Exiled` 这样的命名空间只适合**不写** `Exiled.X` 限定名的插件。

LabAPI 侧没有这个冲突（`LabAPI` 与 `LabApi` 大小写不同），保持对称所以两者都不带点。

## 说明 / Notes

- 1 个参数删除称号，3 个参数设置称号；`rainbow` 是特殊颜色关键字。
- 称号显示依赖 `ServerRoles` 的 text/color 同步，**编译通过 ≠ 实机跑通**，请上线前实测。
- 两个版本都把读取/写入失败降级为日志（不再抛异常），缺失的存储文件会自动重建。
