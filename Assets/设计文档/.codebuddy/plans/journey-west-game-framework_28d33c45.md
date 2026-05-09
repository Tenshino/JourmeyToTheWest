---
name: journey-west-game-framework
overview: 基于现有《游戏系统大纲》与《用户体验界面设计》两份文档，归纳出统一的游戏系统框架、核心玩法主循环、模块边界与阶段性开发计划表，作为后续实现蓝图。
todos:
  - id: unify-design
    content: 归纳双文档并产出统一玩法说明
    status: completed
  - id: define-framework
    content: 定义主循环与五大系统职责边界
    status: completed
    dependencies:
      - unify-design
  - id: design-ui-flow
    content: 规划车内车外地图扎营四类界面流程
    status: completed
    dependencies:
      - define-framework
  - id: prototype-core
    content: 用[skill:Unity Skill]搭建双视角与日循环原型
    status: completed
    dependencies:
      - design-ui-flow
  - id: prototype-environment
    content: 用[skill:Unity Level Design Patterns skill.]制作环境反馈原型
    status: completed
    dependencies:
      - prototype-core
  - id: review-unity-risks
    content: "用[skill:Unity: Avoid common Unity mistakes — lifecycle ordering, GetComponent caching, physics timing, and Unity's fake null.]审查框架风险"
    status: completed
    dependencies:
      - prototype-core
      - prototype-environment
---

## User Requirements

根据现有两份设计文档，提炼统一的游戏玩法方案，输出一套可直接指导后续原型制作的系统框架与阶段计划。内容需要覆盖系统归纳、界面分工、玩法主循环与实施顺序。

## Product Overview

这是一个以西进迁徙旅途为主题的生存管理游戏。核心体验围绕“一辆不断向西移动的家”展开：玩家既要维持车队生存资源，也要照顾家人情绪，并在旅途中做出每日行进与扎营决策。整体表现强调双视角体验：车内突出家庭、物资与情绪安全感，车外突出道路、环境、天气与旅途推进感。

## Core Features

- 双视角主界面：车内管理视角与车外行进视角互相切换
- 资源生存系统：面粉、肉、蔬菜、健康、心情等核心资源联动
- 每日行动决策：白天行进、黄昏扎营、夜晚结算构成主循环
- 事件驱动反馈：随机事件、条件事件、家人状态提醒共同影响后续选择
- 物资与家庭互动：物资视觉化、奢侈品角落、家人对话与状态提示增强代入感
- 轻量信息呈现：常驻 UI 精简，以关键警告、路线目标和推进按钮为主

## Tech Stack Selection

- 项目类型：Unity 2D 像素风格叙事生存管理游戏
- 核心开发语言：C#
- 数据组织：ScriptableObject 用于资源、事件、物品等静态配置
- 运行逻辑：Manager 驱动的日循环与系统结算
- UI 方案：Canvas、Panel、Button、TextMeshPro
- 场景表现：2D 分层场景、状态切换界面、轻量动态反馈

## Implementation Approach

以“主循环先行、系统解耦、界面承载反馈”为核心策略，先定义日常流程与系统边界，再把资源、行动、事件、物品、家庭交互映射到统一的数据与结算链路。高层流程为：早晨提示进入白天行进，玩家在车内/车外观察与交互，点击“继续赶路到黄昏”后快速结算白天过程，进入黄昏扎营选择，再进入夜晚事件与次日状态更新。

关键决策：

- 用统一日循环驱动所有系统，避免资源、事件、UI 各自独立导致状态失真。
- 用配置化数据承载事件、物品、资源规则，降低后续扩展成本。
- 车内与车外作为同一状态机下的两个观察视角，而不是两个孤立菜单。
- 先做四档可视化反馈而非逐数值映射，兼顾美术成本与信息清晰度。

性能与可靠性：

- 单日结算以固定顺序执行，核心复杂度可控制在 O(资源种类 + 事件候选数 + 家庭成员数)。
- 事件筛选应先按条件分组再判定，避免每日全量扫描扩展后失控。
- UI 仅响应状态变化刷新，避免高频重复重绘。
- 所有结算结果应由单一流程统一提交，防止多处修改同一状态造成不一致。

## Implementation Notes

- 优先复用文档中已明确的五大系统与四类界面，不额外扩展无必要的大系统。
- “继续赶路到黄昏”应作为主推进入口，保证节奏稳定，减少玩家在白天阶段的空转时间。
- 资源视觉化采用档位映射，降低资源图更新频率与素材制作压力。
- 事件提示分为普通提醒、状态警告、事件入口三级，控制信息噪音。
- 原型阶段先验证主循环、资源反馈和双视角切换，不提前投入复杂交易、保鲜、多人车队细节。

## Architecture Design

### System Structure

- 流程层：管理一天内的早晨、白天、黄昏、夜晚四个阶段
- 数据层：资源、物品、事件、家庭成员、环境配置
- 规则层：资源消耗、行动结算、事件判定、心情与健康变化
- 表现层：车内界面、车外界面、地图/路线、黄昏扎营界面
- 反馈层：物资可视化、状态提示、事件弹窗、日志记录

### Module Relationships

- 日循环系统负责调度所有阶段与结算时机
- 资源系统为行动、事件、家庭状态提供基础输入
- 行动系统决定当日资源消耗、旅途推进与事件触发机会
- 事件系统根据资源、环境、家人状态输出变化结果
- UI 系统只读核心状态并提供玩家输入入口

```mermaid
graph TD
A[日循环系统] --> B[资源系统]
A --> C[行动系统]
A --> D[事件系统]
A --> E[家庭状态系统]
B --> D
C --> B
C --> D
D --> B
D --> E
B --> F[车内界面]
C --> G[车外界面]
A --> H[黄昏扎营界面]
A --> I[地图/路线界面]
```

## Directory Structure

### Directory Structure Summary

当前工作区只有设计文档，适合先把文档成果收束为统一设计基线，再在 Unity 项目中按模块落地。以下结构为后续实现建议，不视为当前已存在代码。

```text
f:/Work/UnityWork/JourneyToTheWest/
├── Assets/
│   ├── 设计文档/
│   │   ├── 游戏系统大纲.txt              # [参考] 资源、行动、事件、物品、UI 五大系统来源文档
│   │   └── 用户体验界面设计.txt          # [参考] 双视角、界面分工、旅途氛围与交互来源文档
│   ├── Scripts/
│   │   ├── Core/
│   │   │   └── DayLoopManager.cs        # [NEW] 日循环入口，负责阶段推进与统一结算
│   │   ├── Systems/
│   │   │   ├── ResourceSystem.cs        # [NEW] 食物、健康、心情等核心资源管理
│   │   │   ├── ActionSystem.cs          # [NEW] 行进、扎营、饮食选择与白天推进逻辑
│   │   │   ├── EventSystem.cs           # [NEW] 随机/条件事件判定与结果分发
│   │   │   ├── InventorySystem.cs       # [NEW] 物品、材料、装备与修理物资管理
│   │   │   └── FamilySystem.cs          # [NEW] 家庭成员状态、对话入口、情绪反馈
│   │   ├── UI/
│   │   │   ├── InteriorViewController.cs # [NEW] 车内物资可视化、热点交互、家人状态
│   │   │   ├── ExteriorViewController.cs # [NEW] 车外环境、天气、路线与推进按钮
│   │   │   ├── CampDecisionPanel.cs      # [NEW] 黄昏扎营选择与结果展示
│   │   │   └── HUDController.cs          # [NEW] 顶部轻量信息、警告提示、主导航
│   │   └── Data/
│   │       ├── ResourceConfig.cs        # [NEW] 资源配置定义
│   │       ├── ItemConfig.cs            # [NEW] 物品配置定义
│   │       └── EventConfig.cs           # [NEW] 事件配置定义
│   └── Art/
│       ├── Interior/                    # [NEW] 车内四档物资表现素材
│       └── Exterior/                    # [NEW] 地形、天气、季节分层素材
```

## Key Code Structures

建议优先固定以下关键模型边界，再进入实现：

- DayPhase：早晨、白天、黄昏、夜晚
- ActionType：舒适度过、凑合度过、简单度过、继续赶路
- ResourceState：面粉、肉、蔬菜、健康、心情、耐力等统一状态容器
- EventConfig：触发条件、影响结果、表现描述、可选分支

## Agent Extensions

### Skill

- **Unity Skill**
- Purpose: 在 Unity 中搭建原型场景、界面对象和基础交互流程
- Expected outcome: 快速得到可运行的双视角与主循环原型

- **Unity Level Design Patterns skill.**
- Purpose: 规划车外道路、地形、天气与季节变化的场景原型结构
- Expected outcome: 形成可验证旅途氛围与环境反馈的关卡/场景布局

- **Unity: Avoid common Unity mistakes — lifecycle ordering, GetComponent caching, physics timing, and Unity's fake null.**
- Purpose: 审查原型阶段常见生命周期、组件访问与性能风险
- Expected outcome: 降低后续返工，确保系统框架适合继续扩展

### SubAgent

- **code-explorer**
- Purpose: 当后续切换到完整 Unity 工程时，快速定位现有脚本、场景与资源结构
- Expected outcome: 在不重复摸索项目结构的前提下，精确衔接框架落地