# CustomBadges

CustomBadges 是一个用于 **SCP: Secret Laboratory** 的自定义玩家称号插件。

插件可以根据玩家的 `UserId` 设置专属称号，并在玩家昵称上方显示指定的 **称号文字和颜色**。

项目同时提供：

- EXILED 版本
- LabAPI 版本

两个版本的功能基本一致，根据你的服务器使用的插件框架选择对应版本即可。

---

## 功能

- 为指定玩家设置自定义称号
- 自定义称号文字
- 自定义称号颜色
- 支持彩虹动态颜色
- 根据玩家 `UserId` 自动应用称号
- 玩家重新进入服务器后仍然保留称号
- 支持 RemoteAdmin 指令管理
- 支持新增称号
- 支持修改称号
- 支持删除称号
- 称号数据自动保存
- 支持权限控制，防止普通管理员随意修改称号
- EXILED 与 LabAPI 版本可以使用相同的称号数据

---

# 安装

请先确认你的服务器使用的是 **EXILED** 还是 **LabAPI**。

只需要安装其中一个版本，不需要同时安装两个版本。

---

## EXILED 安装

下载：

```txt
CustomBadges-Exiled.dll
```

将插件放入：

```txt
%APPDATA%\SCP Secret Laboratory\EXILED\Plugins\
```

例如：

```txt
C:\Users\Administrator\AppData\Roaming\SCP Secret Laboratory\EXILED\Plugins\
```

放入后重启服务器。

插件启动后会自动创建需要的配置文件和称号数据文件。

配置文件：

```txt
EXILED\Configs\custombadges.yml
```

称号数据默认保存在：

```txt
EXILED\Configs\badges.txt
```

---

## LabAPI 安装

下载：

```txt
CustomBadges-LabAPI.dll
```

将插件放入：

```txt
%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\<服务器端口>\
```

例如服务器端口为：

```txt
7777
```

那么路径通常为：

```txt
%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\7777\
```

放入后重启服务器。

插件启动后会自动创建配置文件和称号数据文件。

配置文件：

```txt
LabAPI\configs\<服务器端口>\CustomBadges-LabAPI\config.yml
```

称号数据文件默认保存在对应配置目录中的：

```txt
badges.txt
```

---

# 使用方法

插件提供 RemoteAdmin 指令：

```txt
cb
```

设置玩家称号：

```txt
cb <UserId> <称号> <颜色>
```

例如：

```txt
cb 76561198000000000 VIP gold
```

效果：

```txt
称号：VIP
颜色：gold
```

---

## 彩虹称号

将颜色设置为：

```txt
rainbow
```

即可使用动态彩虹称号。

例如：

```txt
cb 76561198000000000 Galaxy rainbow
```

玩家将获得：

```txt
Galaxy
```

彩虹动态颜色称号。

---

## 删除称号

只输入玩家 `UserId`：

```txt
cb <UserId>
```

例如：

```txt
cb 76561198000000000
```

即可删除该玩家的自定义称号。

---

# 权限

使用 `cb` 管理指令需要对应的管理权限。

默认权限：

```txt
custombadges.manage
```

请将该权限添加到需要使用 CustomBadges 管理指令的管理员组中。

如果执行指令时出现：

```txt
You need 'custombadges.manage' permission to use this command.
```

说明当前管理员没有 CustomBadges 管理权限。

添加：

```txt
custombadges.manage
```

权限后重新加载权限配置或重启服务器即可。

---

# 称号数据

插件会自动保存玩家称号，无需每次重启服务器后重新设置。

默认格式：

```txt
UserId;Title;Color
```

例如：

```txt
76561198000000000;VIP;gold
76561198000000001;Galaxy;rainbow
```

一般情况下建议直接通过 `cb` 指令管理称号，不需要手动修改该文件。

---

# EXILED 与 LabAPI

如果你的服务器安装的是：

```txt
EXILED
```

使用：

```txt
CustomBadges-Exiled.dll
```

如果你的服务器安装的是：

```txt
LabAPI
```

使用：

```txt
CustomBadges-LabAPI.dll
```

两个版本的称号数据格式一致。

如果以后从 EXILED 切换到 LabAPI，或者从 LabAPI 切换到 EXILED，可以直接复制原来的：

```txt
badges.txt
```

继续使用。

---

# 注意事项

- 修改插件文件后建议重启服务器。
- 请确保安装了与你服务器插件框架对应的版本。
- 不要同时安装 EXILED 和 LabAPI 两个版本。
- `rainbow` 为彩虹称号专用颜色关键字。
- 建议通过 `cb` 指令添加和删除称号。
- 升级插件前建议备份 `badges.txt`。
