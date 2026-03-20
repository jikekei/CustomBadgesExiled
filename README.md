# CustomBadgesExiled

`CustomBadgesExiled` 是一个用于 SCP: Secret Laboratory 的 EXILED 插件，支持按 `UserId` 给玩家设置自定义称号，并包含彩虹称号效果。

`CustomBadgesExiled` is an EXILED plugin for SCP: Secret Laboratory that lets admins assign custom badges to players by `UserId`, including support for animated rainbow colors.

## 功能 / Features

- RemoteAdmin command `cb` to create, update, or delete a badge.
- Persistent storage in a simple text file: one badge per line.
- Rainbow badge mode with configurable colors and refresh speed.
- Permission-based access control, with optional compatibility for the old `owner` group check.
- Clean project structure ready to publish on GitHub.

## 指令用法 / Command Usage

```txt
cb <UserId> <Title> <Color>
cb <UserId>
```

示例 / Examples:

```txt
cb 76561198000000000 VIP gold
cb 76561198000000000 Galaxy rainbow
cb 76561198000000000
```

## 称号文件格式 / Badge File Format

存储格式如下 / Badges are stored as:

```txt
UserId;Title;Color
```

示例 / Example:

```txt
76561198000000000;VIP;gold
76561198000000001;Galaxy;rainbow
```

## 配置项 / Configuration

主要配置项如下 / The main config values are:

- `ManagePermission`: permission node required for the command.
- `LegacyOwnerGroupName`: fallback group name for older server setups.
- `BadgeFilePath`: file path used to store badge data.
- `RainbowInterval`: delay between rainbow color changes.
- `RainbowColors`: ordered list of colors used in rainbow mode.

## 项目结构 / Repository Structure

```txt
CustomBadgesExiled/
  Commands/
  BadgeRepository.cs
  BadgeService.cs
  Plugin.cs
  PluginConfig.cs
  TitleInfo.cs
  README.md
```

## 说明 / Notes

- This project refactors the original script into a maintainable plugin layout.
- The original command behavior is preserved: one argument removes a badge, three arguments set a badge.
- `rainbow` is treated as a special color keyword.
