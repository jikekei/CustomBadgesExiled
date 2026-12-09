<div align="center">

# CustomBadges

**适用于 SCP: Secret Laboratory 的自定义玩家称号插件**

[![SCP:SL](https://img.shields.io/badge/Game-SCP%3A%20Secret%20Laboratory-red?style=flat-square)](https://store.steampowered.com/app/700330/SCP_Secret_Laboratory/)
[![EXILED](https://img.shields.io/badge/Framework-EXILED-blue?style=flat-square)](#安装)
[![LabAPI](https://img.shields.io/badge/Framework-LabAPI-blueviolet?style=flat-square)](#安装)
[![Release](https://img.shields.io/github/v/release/你的用户名/CustomBadges?style=flat-square&label=Release)](https://github.com/你的用户名/CustomBadges/releases)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

[核心特性](#核心特性) · [安装](#安装) · [指令用法](#指令用法) · [权限配置](#权限配置) · [数据与迁移](#数据与迁移) · [注意事项](#注意事项)

</div>

---

CustomBadges 支持基于玩家 `UserId` 绑定自定义称号文字与颜色，并在游戏内昵称上方实时显示。项目同时提供 **EXILED** 与 **LabAPI** 双版本，功能与数据格式完全一致。

## 核心特性

- **持久化绑定**：按 `UserId` 自动应用并保存称号，玩家重连或重启服务器后依然生效。
- **自定义外观**：支持任意称号文本、静态颜色及 `rainbow` 动态彩虹效果。
- **RemoteAdmin 管理**：通过 `cb` 指令在线新增、修改或删除称号，无需手动改文件。
- **权限管控**：独立的管理权限节点，防止低权限管理员误改称号。
- **双框架兼容**：EXILED 与 LabAPI 共用相同的数据格式，支持直接迁移。

## 安装

> [!NOTE]
> SCP:SL 15.0 Public Beta（构建 27216658）请下载为 LabAPI 1.2.0 编译的测试版，仅替换 LabAPI 插件 DLL，保留现有配置和 badges.txt。EXILED 与旧版游戏请继续使用原发行版。源码构建时，可用 -p:ScpslManagedDir=… 指向相应版本的 SCPSL_Data/Managed 目录。

根据服务器使用的框架，从 [Releases](https://github.com/jikekei/CustomBadges/releases) 下载**对应单一版本**放入插件目录并重启服务器，插件将自动生成配置与数据文件。

| 项目 | EXILED | LabAPI |
| :--- | :--- | :--- |
| **插件文件** | `CustomBadges-Exiled.dll` | `CustomBadges-LabAPI.dll` |
| **安装路径** | `%APPDATA%\SCP Secret Laboratory\EXILED\Plugins\` | `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\<端口>\` |
| **配置文件** | `EXILED\Configs\custombadges.yml` | `LabAPI\configs\<端口>\CustomBadges-LabAPI\config.yml` |
| **数据文件** | `EXILED\Configs\badges.txt` | `LabAPI\configs\<端口>\CustomBadges-LabAPI\badges.txt` |

> [!CAUTION]
> 请勿同时安装 EXILED 与 LabAPI 两个版本。

## 指令用法

在 RemoteAdmin 中使用 `cb` 指令管理称号：

| 操作 | 语法 | 示例 |
| :--- | :--- | :--- |
| **设置 / 修改称号** | `cb <UserId> <称号> <颜色>` | `cb 76561198000000000 VIP gold` |
| **设置彩虹称号** | `cb <UserId> <称号> rainbow` | `cb 76561198000000000 Galaxy rainbow` |
| **删除称号** | `cb <UserId>` | `cb 76561198000000000` |

> `rainbow` 为动态彩虹特效专用颜色关键字。

## 权限配置

使用 `cb` 指令需在对应管理员组中添加以下权限，并重载权限或重启服务器：

```text
custombadges.manage
```

若执行时提示 `You need 'custombadges.manage' permission to use this command.`，请检查当前管理员组是否已正确配置该权限。

## 数据与迁移

称号数据自动保存于 `badges.txt`，格式为 `UserId;Title;Color`：

```text
76561198000000000;VIP;gold
76561198000000001;Galaxy;rainbow
```

- 日常建议通过 `cb` 指令管理，避免手动编辑导致格式错误。
- 在 **EXILED** 与 **LabAPI** 之间切换框架时，直接将原 `badges.txt` 复制到新框架的配置目录即可无缝沿用。

## 注意事项

- 替换或更新插件文件后请重启服务器。
- 升级插件前建议备份 `badges.txt`。
- 请确保安装的 `.dll` 与服务器当前插件框架匹配。
