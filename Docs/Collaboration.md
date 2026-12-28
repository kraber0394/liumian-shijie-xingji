# 两个人怎样用 Codex 开发六面世界行记

| 你现在的情况 | 从哪一步开始 |
| --- | --- |
| 工程还在一人本地，准备第一次发给队友 | [第一次共享工程](#第一次共享工程) |
| 第一次加入，想拿到队友已经分享的版本 | [队友怎样拿到工程](#队友怎样拿到工程) |
| 已有工程，准备和队友一起做一个玩法 | [拆分任务](#把一个玩法拆成两个人能并行的任务) · [日常开发和合入](#日常开发和合入) |
| 两个人碰到了同一文件，或者需要换人接手 | [冲突与临时换人](#冲突与临时换人) |
| 增加新成员或新玩法模块 | [扩展分工](#怎样扩展到更多人和系统) |

安装见 [Unity 入门](Unity.md)，玩法讨论见 [设计区](Design/README.md)。

## 先弄清楚谁能看到什么

| 放在哪里 | 用来做什么 | 对方什么时候能看到 |
| --- | --- | --- |
| 各自的 Codex 对话 | 分析问题、写代码、检查结果 | 另一边不会自动收到，需要把关键结论写进共享记录 |
| 本地文件和 commit（提交） | 保存正在做的改动和可回退的版本 | 还在本机，提交后也要推送才能共享 |
| GitHub 上的分支 | 让对方拿到某个版本 | 推送后，对方可以拉取检查 |
| Issue（任务单）或共享聊天 | 约定分工、谁在改哪个文件、谁在等谁 | 双方都能读到时就可协调，重要决定再写回设计文档 |
| Pull Request（PR，合并请求） | 让另一人检查改动、复验结果，再合入主线 | PR 更新后要核对最新提交，审查通过的旧版本可能已经变化 |

让两边的 Codex 都从**仓库根目录**开始工作，Unity Hub 打开各自副本内的 **`Game/`**。同一个人并行跑两个写代码的会话，也要给它们不同的工作目录和分支。

## 第一次共享工程

这个步骤只做一次。两人要拿到同一套场景、资源标识和依赖版本。若初始化仍在本地 `setup/unity-urp`，先由持有工程的人完成以下步骤。队友可以先做玩法讨论，避免各自新建一套 Unity 工程。

**持有工程的人**在仓库根目录检查当前分支和文件。下文命令按阶段使用，遇到报错先停在当前步骤。提交、推送和发布由本人操作，或明确交给自己的 Codex。

```shell
git status -sb
git branch --show-current
git fetch origin
git log --oneline HEAD..origin/main
```

确认在初始化分支，逐项检查新增文件。若主线有新提交，先看对方改了什么。下面的暂存范围只适合首次初始化，已有其他改动时请按实际文件缩小范围。

```shell
git add -- .gitattributes AGENTS.md .github Docs Game/.editorconfig Game/.gitignore Game/Assets Game/Packages Game/ProjectSettings
git diff --cached --stat
git diff --cached --check
git diff --cached --name-status
```

确认没有 `Library/`、日志、许可证、个人设置或原版快照改动，再创建本地提交。

```shell
git commit -m "初始化 Unity URP 工程和协作规范"
git fetch origin
git log --oneline HEAD..origin/main
```

最后一条若列出新提交，先保存并关闭 Unity，在工作区干净的初始化分支上运行 `git merge --no-edit origin/main`，处理冲突并复验。确认工程能打开、两项测试通过，再推送。

```shell
git push -u origin setup/unity-urp
```

在 GitHub 上发起 PR，目标分支选 `main`，来源选 `setup/unity-urp`。首次 PR 可直接复制 [PR 模板](../.github/pull_request_template.md)。模板合入默认分支后，GitHub 才会在相应入口提供它们。

## 队友怎样拿到工程

第一次加入先安装 Git 和 Git LFS，再执行下面的命令。已有本地仓库就进入原仓库，从 `git fetch origin` 开始，先保存自己的修改并确认工作区干净。

```shell
git lfs install
git clone https://github.com/kraber0394/liumian-shijie-xingji.git
cd liumian-shijie-xingji
git fetch origin
git ls-tree --name-only origin/main -- Game
```

- **输出 `Game`**，主线上已经有工程，直接跳到下面的「同步主线」。不用查找历史初始化分支。
- **没有输出**，先确认对方已经推送初始化分支。若分支还只在对方电脑上，暂时无法检出。对方推送后再运行一次 `git fetch origin`。

**仅审查尚未合入的初始化 PR 时**，执行下面两条命令。如果自己的工作区有改动，先保留现场，用后文的独立审查目录方法，把示例分支换成 `origin/setup/unity-urp`。

```shell
git switch --detach origin/setup/unity-urp
git lfs pull
```

这里用临时检出查看对方版本。按 [Unity 入门](Unity.md) 打开 `Game/`，检查启动场景和两项 EditMode 测试。发现问题就反馈给分支作者，避免在临时检出上直接开发。

### 同步主线

PR 合入后，两人都先保存并关闭 Unity，检查 `git status -sb`。工作区干净后执行下列命令。若快进失败，先查看本地额外提交并保留现场。

```shell
git switch main
git pull --ff-only origin main
git lfs pull
```

此时双方都应能看到 `AGENTS.md`、`Docs/`、`Game/ProjectSettings/ProjectVersion.txt` 和同一个启动场景。

## 把一个玩法拆成两个人能并行的任务

下面的任务号、分支、接口和文件名都是教学示例。当前空白工程没有休息功能。建议第一轮只验证一个问题，玩家在营火边确认休息后，游戏时间和界面能否一致地跨过午夜？

### 1. 先用一句话约定验收

**第 1 天 23:00，确认休息 120 分钟，界面显示第 2 天 01:00。取消不推进时间，同一次确认只结算一次。**

这个例子来自 [游戏设计讨论区](Design/README.md)。时间规则仍在讨论时，可把任务标成原型，记录观察结果。正式实现则链接已确认的设计条目。

### 2. 认领文件和接入责任

用一张 [任务单](../.github/ISSUE_TEMPLATE/task.md) 或一条双方可见的消息记录下表。例子中你是 A，朋友是 B，下个功能可以交换角色。

| 谁 | 分支 | 交付物与可改范围 | 等待关系 |
| --- | --- | --- | --- |
| A 负责时间规则 | `feat/42-rest-time` | `Game/Assets/Scripts/Simulation/Time/`、对应 EditMode 测试 | 不依赖面板 |
| B 负责交互 | `feat/42-rest-panel` | `Game/Assets/Prefabs/Rest/`、`Game/Assets/Scripts/Presentation/Rest/` 和独立预览场景 | 面板可先做，最终接入等待 A |
| B 负责本轮接入，A 复验 | 沿用面板分支 | B 独占 `Game/Assets/Scenes/Bootstrap.unity`，接入真实时钟，A 按验收例子复查 | A 的 PR 先合入，B 同步后再提交最终版本 |

B 可以先在独立 Prefab 里排版，用预览数据验证按钮和显示。若两边都要首次新建 `Scripts/`，先由 A 提交共用目录的 `.meta` 和最小接口，B 同步后再往里面放脚本。这样可以避免同一目录生成两套 GUID。

### 3. 两个 Codex 收到同一份约定

| 需要说清的内容 | 本次约定 |
| --- | --- |
| 谁持有时间 | 模拟层持有唯一的世界时间。UI 展示返回结果 |
| 输入输出 | 传入整数分钟，返回是否成功、结束日和分钟数，失败时返回原因 |
| 边界行为 | 取消不发请求，非正时长不改变状态，等待结果时禁止重复确认 |
| 谁能改接口 | A 维护共享定义。若修改参数或单位，先把变化告诉 B，再一起更新调用和测试 |

**给 A 的 Codex**

```text
先读 AGENTS.md 和任务 42 的约定。只负责时间规则与 EditMode 测试。
先检查已有时间状态和程序集，复用现有定义。需要新增共享路径时先列出来。
验证 23:00 加 120 分钟、恰好跨到午夜和非法时长。
保留队友改动，别改 UI、场景和包配置。交付时列出 B 应该怎样调用、测试结果和剩余风险。
```

**给 B 的 Codex**

```text
先读 AGENTS.md 和任务 42 的约定。只负责休息面板和本次场景接入。
先在独立 Prefab 里做确认、取消、结果显示。可用预览数据，不在 UI 中另写时间结算。
等 A 的代码合入并同步后，接入真实时间接口，检查有没有重复绑定按钮。
复验跨日、取消和重复点击，报告实际看到的结果。没有完成联调的部分请单列。
```

如果 Codex 读不到任务单，把验收句、分工表和接口约定贴到它的对话里。遇到阻塞时，在共享记录写明缺哪个输入、由谁补充、哪些部分仍可继续。

## 日常开发和合入

### 1. 每人在自己的电脑上开分支

每次新任务先看 `git status -sb`。确认工作区干净，保存并关闭该副本的 Unity，再从最新的远端主线开分支。下面是 A 的命令，B 把分支名换成 `feat/42-rest-panel`。继续已有任务直接回到已有分支。

```shell
git fetch origin
git switch --no-track -c feat/42-rest-time origin/main
git status -sb
```

这时可以打开 Unity。各自的修改只影响本地副本，任何一方都不必等另一人结束编辑。

### 2. 作者自测，提交自己的改动

- **规则代码**运行相应的 EditMode 测试，覆盖正常、边界和失败情况。工程自带的两项测试只检查启动场景和 URP。
- **界面和场景**打开对应场景，进入 Play Mode 操作。检查 Console、缺失脚本、引用、重复点击和切换场景后的行为。用预览数据验证过的项目单独标出。
- **存档、ID 或数据**说明旧数据如何读取。用副本验证存取，避免覆盖正在游玩的存档。
- **文档**核对结论状态、相对链接和命令前提，不需要启动 Unity。

保存文件，检查 `git status --short` 和 `git diff`。新文件要单独看内容。举例，若本次只新增一个面板且其父目录已经入库，可以这样暂存。其他脚本、首次新增的目录与对应 `.meta` 按实际路径逐项添加。

```shell
git add -- Game/Assets/Prefabs/Rest/RestPanel.prefab Game/Assets/Prefabs/Rest/RestPanel.prefab.meta
git diff --cached --name-status
git diff --cached --check
git diff --cached
git lfs ls-files
```

检查文件齐全且能编译。若 Unity 自动生成的 YAML 有行尾空格提示，先确认含义，不要批量去空格。确认当前在自己的任务分支，再提交并推送。

```shell
git branch --show-current
git commit -m "增加营火休息面板"
git push -u origin HEAD
```

### 3. 先合 A，再把真实接口接进 B

A 发起面向 `main` 的 PR，写清调用示例、测试路径和影响。B 按下节审查。A 合入后，B 先提交自己的独立进度，保存并关闭 Unity，确认工作区干净且当前分支为 `feat/42-rest-panel`。

```shell
git fetch origin
git log --oneline HEAD..origin/main
git merge --no-edit origin/main
```

合并遇到冲突先看下方处理表。成功后 B 接入 A 的实际实现，去掉正式运行路径里的预览数据，在 Unity 中重新验收，按上节提交并推送。B 的 PR 由 A 复验。若此时主线又改了相关文件，先同步再重测。

只涉及一个人就能完成的小改动，用一个分支和一个 PR 即可。多个 PR 共用一个任务时，先合入的 PR 只关联任务，最终验收后再关单。

### 4. 审查人怎样看到对方的代码

先看 PR 的变更文件和最新提交号。对照任务，查找意外的项目设置变化、遗漏的资源和重复逻辑。需要在本机运行时，可以用 `git worktree` 在旁边创建独立的审查目录，无需切换自己正在开发的分支。

下例中 B 要复验 A 的分支。审查目录要选一个未使用的路径，预留 Unity 导入缓存所需的磁盘空间。

```shell
git fetch origin
git worktree add --detach ../liumian-check-42 origin/feat/42-rest-time
git -C ../liumian-check-42 lfs pull
git -C ../liumian-check-42 rev-parse --short HEAD
git -C ../liumian-check-42 log --oneline HEAD..origin/main
```

核对提交号与 PR 一致。最后一条若列出新主线提交，检查是否影响本功能，必要时请作者同步再复验。打开审查目录下的 `Game/`，重复 PR 的验收步骤。这个目录固定在创建时的版本。作者追加修复后，先重新 fetch，再在干净的审查副本中检出新的提交。

`git -C` 只改变该条命令的执行目录。请从 `../liumian-check-42/` **新开 Codex 会话**，把 PR 页面上的提交号填入下方提示词。原会话留在自己的任务分支。由审查人确认实际体验。

```text
这是独立审查目录。先读 AGENTS.md，运行 git rev-parse --show-toplevel 和 git rev-parse HEAD。
预期 PR 提交号为 ______。若不匹配，先报出差异，避免审错版本。
匹配后用 git diff origin/main...HEAD 只读审查，核对任务验收条件。
重点找边界错误、重复结算、存档不兼容、遗漏的 .meta 和未接入的预览数据。
按影响列出可复现的问题、文件位置、预期与实际结果。标明哪些只是推断。
不要改文件、代我批准、发评论或合并。
```

### 5. 合入后交接

合入前由另一人核对最新提交。合入后，接入人复查主线能打开、功能能走通，再释放共享文件。双方下一项任务从更新后的 `origin/main` 开始，避免在已合入的旧分支上继续叠功能。

一条有效的交接消息可以这样写。示例中的结果要换成实际观察。

> 时间规则已合入，见 PR 和提交号。跨日用例已通过，实际按钮还没测。B 可以同步主线接入面板。启动场景仍由 B 占用，联调后请 A 复验一次取消和连续点击。

## 冲突与临时换人

| 遇到的事情 | 先做什么 | 何时能继续 |
| --- | --- | --- |
| 两人都需要改启动场景 | 由接入人保留场景，另一人把改动做成独立 Prefab，提供挂载步骤 | 接入人在最新版本挂载并检查引用后释放场景 |
| 合并时 C# 冲突 | 查看 `git status` 和双方差异，按接口约定整合行为。只暂存解决好的文件 | 全部解决后用 `git merge --continue` 完成合并，再编译复测，确认后推送 |
| 场景、Prefab、二进制或 GUID 冲突 | 保留两边原始提交。确认该沿用哪份资产与 GUID，再在 Unity 重放另一边的修改。不要整批选择一方 | 两人核对引用和运行效果，完成合并后再推送 |
| 队友临时停工 | 原作者交代已推送提交、仍在本地的内容、占用文件和测试进度 | 接手者从明确的远端提交开自己的分支。未上传的工作不能靠分支名恢复 |
| 设计有分歧 | 在「讨论中的」记下各自预期和最小验证。继续没有争议的部分 | 结论明确后更新设计与受影响的任务，再接入正式规则 |

## 怎样扩展到更多人和系统

**按瓶颈增加分工。** 两个人时可以兼任多个角色。一项工作只有一位当前负责人，下一项任务可以轮换。增加成员时先交出一个可独立验收的成果。

| 出现的需求 | 新增的独立工作 | 仍需共同约定的内容 |
| --- | --- | --- |
| 第三人做地图或美术 | 独立区域场景、建筑或角色 Prefab，在预览场景验收 | 比例、碰撞层、挂载位置、资源命名、谁接入入口 |
| 第四人做事件与数值 | 维护一个区域或一组事件的数据与测试样例 | 稳定 ID、时间单位、数据格式、旧档处理 |
| 多个玩法都在改时间 | 由一人维护世界时钟，休息、旅行和修行各自提供消耗与触发条件 | 时间只推进一次，跨日事件顺序可复验 |
| 同一批文件频繁冲突 | 按区域拆场景，按功能拆 Prefab 和数据文件。按需给公共模块安排维护者 | 接口变化提前通知调用方，保留主线可运行 |
| PR 越来越多 | 把反复手查的静态规则和 EditMode 用例逐步自动化 | 约定哪些检查必须通过，画面与操作体验仍由人验收 |

**第一批代码的建议。** 游戏模拟可从一个 `Liumian.Simulation` 程序集开始，界面和场景读取模拟结果。现有 [测试程序集](../Game/Assets/Tests/Editor/Liumian.Editor.Tests.asmdef) 需要直接测试模拟代码时，由一人补充程序集引用。等旅行、经济、战斗确实需要独立维护时再拆分。新增内容优先复用已有的时间、ID 和存档规则。

这些分支、角色和模块均为参考方案。仓库现有配置见 [AGENTS.md](../AGENTS.md)。GitHub 操作说明可查 [任务模板](https://docs.github.com/en/communities/using-templates-to-encourage-useful-issues-and-pull-requests/configuring-issue-templates-for-your-repository)、[PR 模板](https://docs.github.com/en/communities/using-templates-to-encourage-useful-issues-and-pull-requests/creating-a-pull-request-template-for-your-repository) 和 [Git worktree](https://git-scm.com/docs/git-worktree)。
