# 🌽 烧玉米小游戏

爷爷的玉米地，鸽子和爆米花。一个单文件写就的像素风休闲小游戏，双端可玩：**Windows 电脑版**（C# WinForms + GDI+）和**安卓手机版**（HTML5 Canvas + WebView 壳）。无广告、无内购、无联网，个人自制。

> 故事灵感：爷爷说整根玉米不去粒直接丢火里烧能做出爆米花，结果全烧焦了……于是就有了这个小游戏。

---

## 🎮 玩法

- **左键 / 点玉米**：剥粒做爆米花，1 个 +1，看你能爆多少个。
- **右键 / 开「整根烧」点玉米**：学爷爷整根扔火里烧着玩——只会烧焦哦。
- **点鸽子**：赶跑偷玉米的坏家伙，护住爷爷的收成。
- **设置**：难度（简单 / 普通 / 困难）、时长（30 / 60 / 90 秒 / 无尽）、音效、画面（全屏 / 窗口）、夜间模式。

### 三种结局

| 结局 | 触发条件 |
| --- | --- |
| 🟥 坏结局①「被爷爷打屁股」 | 时间到爆米花 0 个 |
| 🟥 坏结局②「被爷爷丢进火堆」 | 玉米全烧焦、没被鸽子叼走 |
| 🟩 好结局「朋友的力量」 | 无尽模式爆米花正好 **66 个**（67 都不行！）按 F 或点「召唤朋友」 |

---

## 📦 下载（所有版本）

> 历史安装包随版本演进一直有保留，下表为各版本成品直链。文件托管于字节跳动 media.doubao.com 公开下载接口，链接长期有效。

### 电脑版（Windows exe，双击即玩）

| 版本 | 说明 | 下载 |
| --- | --- | --- |
| **v1.0.1**（最新正式版） | 夜间模式 + 树枝柴堆真实火焰 + 草地场景 | [下载 exe](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/DI25b4BRmoAUGnxomyHc0Yxfnad) |
| v11 / 正式版 1.0 | 地址简化为「山东省」 | [下载 exe](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/EWKwbf5CQoLYnZxatohcM3XKnVb) |
| v10 | 站酷小薇字体 | [下载 exe](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/GnfXb5ThVopmcmxdJ6Qc4lgDn5e) |
| v9 | 自制合成音效（弃用系统提示音） | [下载 exe](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/VCuDbVjOfoi8ejxUyEYcfTCFnAd) |
| v7 及更早（末次编译） | 初版 → 无尽模式 → 双坏结局 → 主菜单 B 站按钮 | [下载 exe](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/Ej1obltX6obzM3xtLUMcSoc8nwh) |

### 安卓版（APK 直装，Android 5.0+）

| 版本 | 说明 | 下载 |
| --- | --- | --- |
| **v1.0.1**（最新正式版） | 夜间模式 + 树枝柴堆真实火焰 + 草地场景 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/SxrgbX7usofXwkx8oz4cpLBUntb) |
| v1.0（正式版） | 竖屏大界面定版 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/WLy6bTJwqonn9Vxs89ucKM78nWe) |
| v14 | 移除全屏切换按钮 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/Yy1vbGGQ0oFlqNxmtpocXhlXndf) |
| v13 | 手机端放大界面（1 逻辑像素 = 1 屏幕像素） | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/Ol2hbByeDoMpoXx2xi5c7qAcnh2) |
| v12 | 手机端改竖屏 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/UDM4bfdsMoS2eaxnn5WcU0Tbn3V) |
| v11 | 地址简化为「山东省」 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/Mp7Db81WnoAmRsxQdHFcaYYQnnc) |
| v10 | 站酷小薇字体 | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/HXWSbGJ5foGB2xxsoNncQQXXn9e) |
| v8 | 首个安卓 APK | [下载 APK](https://media.doubao.com/space/api/box/stream/download/all_by_mount_point/ZfasbDNLwop9huxvio5cNVgHnge) |

官方下载站「玉米小屋」：<https://4mu1r8q0vrpqs.doubao.link/app/app_17mrse4m48v>

---

## 📜 版本历史

| 版本 | 更新内容 |
| --- | --- |
| v1 | 初版 + 主菜单 |
| v1.5 | 坏结局①门槛降为「爆米花 0」 |
| v2 | 默认全屏 + 双坏结局动画（打屁股 / 丢火堆，可点击跳过） |
| v3 | 无尽模式 + 好结局「朋友的力量」（爆米花严格 == 66） |
| v4 | 爆米花改逐个 +1 计数 |
| v5 | 「玉米小屋」下载站上线并设公开 |
| v6 | 手机在线版（触屏全适配） |
| v7 | 主菜单加「我的 b 站号」按钮（仅游戏内） |
| v8 | 手机在线版下线；网站加折叠选项卡；安卓 APK 上架；鸿蒙「敬请期待」 |
| v9 | 电脑版音效弃用系统提示音，改程序内合成 7 种 WAV |
| v10 | 双端字体改「站酷小薇」 |
| v11 | 地址简化：「山东省无棣县张义井村」→「山东省」 |
| v12 | 手机版改竖屏 |
| v13 | 手机版放大界面（1 逻辑像素 = 1 屏幕像素） |
| v14 | 移除无用的「全屏切换」按钮 |
| **1.0** | 定版为正式版 |
| **1.0.1** | 小更新：新增夜间模式开关；火堆改为树枝柴堆 + 真实火焰；火堆旁改草地；好结局「朋友的力量」门槛 666 → 66 |

> 版本命名规范：正式版用三段式 `X.Y.Z`；小更新/补丁→修订号 +1（1.0.1、1.0.2…）；大更新→次版本号 +1（1.1、1.2…1.9→2.0）；测试版格式 `beta_X.Y.Z`，稳定后去掉 beta 转正式。

---

## 📁 目录结构

```
.
├── windows/                  # 电脑版（C# WinForms）
│   ├── Game.cs               #   单文件游戏源码（v1.0.1）
│   └── build.bat             #   编译脚本
├── android/                  # 安卓版（HTML5 Canvas + WebView）
│   ├── AndroidManifest.xml
│   ├── build.sh              #   构建脚本（开源版，密钥/密码走环境变量）
│   ├── make_icon.py          #   生成应用图标
│   ├── src/com/laomushi/corn/MainActivity.java
│   ├── res/values/strings.xml
│   └── assets/
│       ├── game.html         #   手机版单文件源码（v1.0.1）
│       ├── chars.txt         #   字体子集用字符集
│       └── embed_site_font.py#   字体内嵌脚本
└── website/                  # 官方下载站「玉米小屋」
    ├── index.html            #   网站源码（字体 base64 已剥离，见字体章节）
    └── embed_site_font.py    #   见 android/assets/
```

---

## 🔨 构建

### 电脑版（Windows）

1. 准备字体子集 `zcool-game.ttf`（见下方「字体」章节）。
2. 在 `windows/` 目录运行 `build.bat`（使用系统自带 .NET Framework 4.x 的 `csc.exe`）。
3. 产物为 `烧玉米小游戏.exe`。

### 安卓版（Linux / macOS）

1. 准备 Android SDK build-tools（`aapt2`、`d8`、`zipalign`、`apksigner`、`aapt`）、`android.jar`、`ecj.jar`，放入 `tools/` 或用环境变量 `ANDROID_BUILD_TOOLS`、`ANDROID_JAR`、`ECJ_JAR` 指定。
2. 准备字体子集 `zcool-game.ttf` 到 `android/assets/`。
3. 准备签名密钥并导出密码环境变量 `KEYSTORE`、`KEYSTORE_ALIAS`、`KEYSTORE_PASS`（发布请使用自己的正式签名）。
4. 运行 `bash build.sh`，产物为 `烧玉米.apk`。

---

## 🔤 字体

双端与网站均使用 **[站酷小薇体（ZCOOL XiaoWei）](https://www.zcool.com.cn/special/zcoolfonts/)**，一款免费商用中文字体（个人 / 商业用途均免费，需保留版权声明，详见站酷字体官方授权说明）。

- 仓库不含字体二进制文件。请自行从站酷官方下载字体源，再用 `embed_site_font.py` 按 `chars.txt` 做字符子集化，生成 `zcool-game.ttf`（游戏用）与 `zcool-xiaowei.woff2`（网站用）。
- 网站 `website/index.html` 已将内嵌 base64 字体剥离为外部引用，运行 `embed_site_font.py <字体源.woff2> <index.html>` 可还原完整内嵌版。

---

## 📄 开源协议

本项目以 [MIT License](LICENSE) 开源。代码可自由使用、修改、分发（含商用），但需保留版权声明。

**注意**：仓库不含任何签名密钥（`corn.keystore`）与密钥密码，也不会出现。若你自行打包发布，请务必使用自己的签名。

---

## ⚠️ 免责声明

- 这是个人学习 / 娱乐性质的自制小游戏，功能简单，无任何商业目的。
- Windows 版为单文件 .NET 可执行程序，个别杀毒软件可能误报（未签名），选择「保留 / 允许」即可。
- 游戏内容为卡通化玩笑（坏结局里的“打屁股 / 丢火堆”均为夸张演出，可点击跳过），请勿模仿现实中的危险行为。
