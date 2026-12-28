# 六面世界行记 · Unity 开发入门

| 我现在要做什么 | 入口 |
| --- | --- |
| 把第一份工程共享给队友 | [第一次共享工程](Collaboration.md#第一次共享工程) |
| 分工、写代码、审查并联调 | [双人协作手册](Collaboration.md) · [Codex 规范](../AGENTS.md) |
| 讨论世界观、玩法或系统 | [设计讨论区](Design/README.md) |
| 确认开发工具和基础场景 | 继续阅读下方步骤 |

## 第一次打开

1. 安装 Git 和 Git LFS。首次使用 LFS 时运行 `git lfs install`。克隆仓库后在根目录运行 `git lfs pull`。
2. 以 [ProjectVersion.txt](../Game/ProjectSettings/ProjectVersion.txt) 中的版本为准，两台电脑安装相同的 Unity 6.3 LTS 编辑器。若已单独安装，可以在 Unity Hub 的 Installs 页面用 Locate 定位编辑器。
3. 在 Unity Hub 的 Projects 页面添加本地项目，选择仓库内的 `Game/` 文件夹。首次打开需要联网解析依赖。若提示升级项目，先核对编辑器版本和当前分支。
4. 打开 [Bootstrap.unity](../Game/Assets/Scenes/Bootstrap.unity)，确认 Console 无报错，Hierarchy 有主相机、方向光和全局 Volume。点击 Play，初始工程应显示天空背景。这里还没有角色、地图或玩法。
5. 打开 `Window > General > Test Runner`，进入 EditMode，运行 `Liumian.Tests.ProjectSetupTests`。它检查启动场景顺序、主相机、缺失脚本及 URP 配置。

原版 HTML 和源码快照仍放在仓库根目录，原版复建步骤见 [README](../README.md)。Unity 以官方 `com.unity.template.urp-blank@17.1.0` 为起点，保留输入动作、URP 和后处理设置。默认目标为 Windows 桌面。

## 把任务交给自己的 Codex

先在双方都能看到的 [任务单](../.github/ISSUE_TEMPLATE/task.md) 或聊天中约定范围。把下面这段填好，交给各自的 Codex。分工可以按任务轮换。

```text
先读仓库根目录 AGENTS.md，检查当前分支与工作区。
关联的设计或原型假设是 ______。
本次由我负责 ______，分支 ______。
可以修改 ______。另一人正在修改 ______，请保留这些文件。
双方约定的接口和数据单位是 ______。
这次由 ______ 负责接入，等待 ______ 完成。
完成后应能观察到 ______。请运行相关检查，列出结果和待验证项。
```

以营火休息为例，A 实现时间规则，B 做面板并负责接入。两个人都用“第 1 天 23:00 确认休息 120 分钟后进入第 2 天 01:00”作为验收例子。完整的文件分工、两份提示词和合入顺序见 [拆分任务示例](Collaboration.md#把一个玩法拆成两个人能并行的任务)。
