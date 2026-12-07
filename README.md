# Love Not Allowed

> Global Game Jam 2025 · 48 小时团队作品 · 2D 横向跑酷

<!-- 录好 30 秒 GIF 后取消下一行注释，放到 docs/demo.gif -->
<!-- ![游戏演示](docs/demo.gif) -->

**试玩**：[Windows 构建 · Releases](https://github.com/blt-darklight/LoveNotAllowed/releases)（待上传，约 108 MB）

## 关于

《Love Not Allowed》是 2025 年 1 月 Global Game Jam（GGJ）期间，4 人团队在 48 小时内完成的 2D 跑酷游戏原型，基于 InfiniteRunnerEngine 框架开发。本人担任程序，负责 UI 系统与既有框架的接口对接。

- **团队**：4 人；Jam 期间的协作记录（101 次提交，本人 26 次）完整保留在 git 历史中
- **周期**：2025.01，Jam 实际开发 48 小时
- **引擎**：Unity 2022.3.62f3c1 / URP
- **定位**：本仓库为团队作品的作品集镜像，仅用于展示

## 玩法

- 基于 InfiniteRunnerEngine 的横向跑酷：角色持续前进，通过多段跳 / 超级跳越过障碍
- 场景道具以「情绪」为主题：烦躁、焦急、冷笑话、哭泣、惊叹、开心、鼓励、雷击等，拾取后改变角色状态（移动速度、跳跃力度、僵直、无敌等）；问号道具随机给予一种效果
- 双角色进度条 UI：按角色在轨道上的实时位置与标记点换算，驱动头像图标与 Slider，表现双方进程
- 流程：GameInit → GameStart（开场淡入）→ GameMain；Esc 暂停菜单支持继续 / 重开 / 退出，场景切换走淡入淡出遮罩

## 本人负责

- **UI 系统**：Esc 暂停菜单（`Time.timeScale` 控制）、主菜单继续 / 重开 / 退出、开场淡入与场景转场遮罩（Image alpha 渐变）
- **进度条 UI**：世界坐标与轨道标记点换算，驱动双角色头像图标与 Slider 实时位置（`slider.cs` / `sliderder.cs`）
- **框架接口对接**：在 InfiniteRunnerEngine 既有框架下完成跑酷玩法模块与场景流程的接入
- 相关代码：`Assets/Scripts/blt/bltScripts/`

## 技术栈

Unity 2022.3.62f3c1 · URP · Input System · Cinemachine · DOTween / Animation Sequencer · UniTask · TextMeshPro · Post Processing · InfiniteRunnerEngine（第三方跑酷框架）

## 运行

Unity 2022.3.62f3c1 打开工程 → 打开 `Assets/Scenes/GameScenes/GameInit.unity` → Play，从 GameStart 进入；或直接运行 Releases 中的 exe。首次打开需等待 Package 还原与资源导入。

构建场景顺序见 `ProjectSettings/EditorBuildSettings.asset`：`GameInit` → `GameStart` → `GameMain_Copy`。

## 说明

- 本仓库为团队作品的作品集镜像；`Assets/InfiniteRunnerEngine/`、`Assets/CRT-Free/` 等第三方资源版权归各自作者所有，仅随工程保留以便按原状运行。
- 仓库仅作展示用途，不含可直接运行的构建产物；可试玩版本请见 Releases。
