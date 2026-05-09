## SO数据资产与场景接入说明

### 一、这套 SO 现在处于什么阶段

当前项目里的 `ScriptableObject` 体系已经具备两层能力：

- **数据层**：已经定义了资源、档位、环境、UI 主题、物品、事件六类 SO
- **消费层**：`DayLoopManager`、`InteriorViewController`、`ExteriorViewController` 已经能读取这些 SO

也就是说，**SO 结构已经不是孤立文件**，而是已经接进运行逻辑里了。现在要做的“落地到场景”，本质上是把当前的**文本化原型显示**，进一步替换为**真实场景对象、图片、面板、按钮和 prefab**。

---

### 二、当前代码里 SO 是怎么被接入的

#### 1. 入口：`DayLoopManager`

`DayLoopManager` 是整个场景运行时的总入口，它持有这些 SO 引用：

- `ResourceConfig[] ResourceConfigs`
- `EnvironmentConfig EnvironmentConfig`
- `UIThemeConfig ThemeConfig`
- `ItemConfig[] ItemConfigs`
- `EventConfig[] EventConfigs`

它的接入方式有两种：

- **方式 A：Inspector 手动拖拽**
  - 适合正式场景、章节关卡、特定关卡覆盖配置
- **方式 B：`Resources.Load()` 自动读取默认 SO**
  - 适合原型、空场景快速运行、演示环境

默认读取目录是：

- `Assets/Resources/ScriptableObjects/Resources`
- `Assets/Resources/ScriptableObjects/Environment`
- `Assets/Resources/ScriptableObjects/UI`
- `Assets/Resources/ScriptableObjects/Items`
- `Assets/Resources/ScriptableObjects/Events`

#### 2. 车内视角：`InteriorViewController`

当前已消费：

- `ResourceConfig`
- `ResourceTierConfig`
- `ItemConfig`

当前用途：

- 用 `ResourceConfig.ResourceName` 显示资源名称
- 用 `ResourceConfig.TierConfig` 查找资源当前档位
- 用 `ItemConfig.IsLuxury` 筛出“奢侈品角落”内容

后续在场景里应替换成：

- 资源图标：`ResourceConfig.Icon`
- 车内物资摆件：`ResourceConfig.InteriorPropSprite`
- 奢侈品摆件：`ItemConfig.InteriorPropSprite`
- 档位颜色：`ResourceTierVisual.TierColor`
- 档位图标：`ResourceTierVisual.TierSprite`

#### 3. 车外 / 地图视角：`ExteriorViewController`

当前已消费：

- `EnvironmentConfig`

当前用途：

- 读取天气文案：`WeatherVisual.FlavorText`
- 读取地形文案：`TerrainVisual.FlavorText`
- 读取地形行进倍率：`TerrainVisual.TravelSpeedMultiplier`

后续在场景里应替换成：

- 车外背景图：`WeatherVisual.BackgroundSprite` / `TerrainVisual.BackgroundSprite`
- 天气特效图：`WeatherVisual.WeatherEffectSprite`
- 地面层贴图：`TerrainVisual.GroundSprite`
- 环境色调：`WeatherVisual.SkyColor`、`WeatherVisual.AmbientColor`

#### 4. HUD / 主题：`UIThemeConfig`

当前 `ThemeConfig` 已接入 `DayLoopManager`，但 UI 主题还没有完全表现到 `HUDController` / 各面板的美术层上。

这意味着现在是：

- **数据入口已经有了**
- **场景表现还没完全消费**

所以后续第一优先级不是再加新的 SO，而是让现有 UI 控制器真正读取：

- `UIThemeConfig.GlobalFont`
- `ViewTheme.PrimaryColor`
- `ViewTheme.SecondaryColor`
- `ViewTheme.PanelBgColor`
- `ViewTheme.BackgroundSprite`
- `ButtonBgSprite`
- `PanelBorderSprite`

---

### 三、SO 到场景的对应关系

下面这张表是最重要的“接线图”。

| SO 类型 | 作用层 | 应绑定到场景中的什么对象 | 当前状态 | 下一步 |
| ---- | ---- | ---- | ---- | ---- |
| `ResourceConfig` | 资源表现 | HUD 资源条、车内资源摆件、资源图标 UI | 已有数据，部分已消费 | 绑定图标、摆件、颜色 |
| `ResourceTierConfig` | 档位视觉 | 资源条颜色、档位图标、档位说明文本 | 已有数据，文本已消费 | 绑定颜色和 Sprite |
| `EnvironmentConfig` | 外景表现 | 背景图层、地面图层、天气特效、灯光/色调 | 文本已消费 | 绑定背景 Sprite 与色调 |
| `UIThemeConfig` | 界面主题 | Canvas、Panel、Button、Text、背景图 | 仅入口存在 | 全量接入 UI 样式 |
| `ItemConfig` | 物品表现 | 车内摆件、物品栏图标、拾取点图标 | 奢侈品文本已消费 | 绑定 Sprite 与交互热点 |
| `EventConfig` | 事件表现 | 事件弹窗、选项按钮、临时背景覆盖 | 数据存在，未接入表现 | 做事件面板 prefab |

---

### 四、场景落地建议：推荐拆成 4 层

#### 1. Runtime Root 层

建议场景里建立一个根对象：

- `GameRoot`
  - `DayLoopManager`
  - `AudioSource`（后续）
  - `CameraController`（后续）

职责：

- 承载运行时总状态
- 统一持有 SO 引用
- 驱动日循环与视角切换

#### 2. UI 层

建议建立一个正式 Canvas：

- `UICanvas`
  - `HUDPanel`
  - `InteriorPanel`
  - `ExteriorPanel`
  - `MapPanel`
  - `CampPanel`
  - `EventPopupPanel`

职责：

- 由各 `Controller` 驱动刷新
- 面板本体做成 prefab
- 样式来自 `UIThemeConfig`

#### 3. World 表现层

建议建立一个车内/车外分层根对象：

- `WorldRoot`
  - `ExteriorRoot`
    - `SkyLayer`
    - `BackgroundLayer`
    - `GroundLayer`
    - `WeatherFxLayer`
    - `RouteMarker`
  - `InteriorRoot`
    - `WagonBody`
    - `ResourcePropsRoot`
    - `FamilyHotspotsRoot`
    - `LuxuryCornerRoot`

职责：

- 外景由 `EnvironmentConfig` 驱动贴图和色调
- 车内由 `ResourceConfig` / `ItemConfig` 驱动物资和摆件

#### 4. 数据入口层

建议建立一个专门的配置宿主对象：

- `GameConfigRoot`
  - `DayLoopManager` Inspector 中拖拽全部 SO

如果你想按章节切换配置，可以进一步做成：

- `Chapter01_Config`
- `Chapter02_Config`
- `Chapter03_Config`

每个章节都使用不同一套：

- `EnvironmentConfig`
- `UIThemeConfig`
- 事件表
- 物品表

---

### 五、真正落地到场景时，建议怎么做

#### 路线 A：先保留自动生成 UI，逐步替换

适合当前原型阶段。

步骤：

1. 保留 `DayLoopManager` 现有逻辑
2. 保留 `BuildPrototypeUI()` 作为兜底
3. 先创建正式 Canvas 和 Panel prefab
4. 把 `HUDController` / `InteriorViewController` / `ExteriorViewController` 改成：
   - 优先绑定现成场景对象
   - 找不到再自动创建
5. 最后再移除动态创建逻辑

优点：

- 风险最低
- 可以一块一块替换
- 不会因为 prefab 没配好就完全跑不起来

#### 当前代码已支持的绑定规则

现在这套原型已经进入“**场景对象优先，自动创建兜底**”模式：

- `DayLoopManager` 会优先寻找场景里现成的 `Canvas`
- 找到 `Canvas` 后，会把 `HUDController`、`InteriorViewController`、`ExteriorViewController`、`CampDecisionPanel` 挂在这个 `Canvas` 上
- 每个控制器在初始化时，都会优先查找同名子节点：
  - `HUDRoot`
  - `NavRoot`
  - `InteriorRoot`
  - `ExteriorRoot`
  - `CampRoot`
- 如果这些节点已经在场景或 prefab 里存在，就**复用**
- 如果不存在，就按原型逻辑**自动创建**

这意味着你现在可以先搭一个正式 `Canvas`，然后只替换你想正式化的那几个 Panel，不需要一次性把整套 UI 都配完。

#### 推荐的最小场景层级

```text
UICanvas
├── HUDRoot
├── NavRoot
├── InteriorRoot
├── ExteriorRoot
└── CampRoot
```

建议：

- 每个 Root 下面的 `Text`、`Button` 子节点也尽量沿用脚本默认命名
- 这样 `UIFactory` 会直接复用现成节点，只补缺失的组件
- 你可以先只做 `HUDRoot` 和 `ExteriorRoot`，其余继续走自动创建


#### 路线 B：直接切到 prefab + 场景引用模式

适合你准备正式做 UI 结构时。

步骤：

1. 创建正式 `Canvas`
2. 建立 `HUDPanel`、`InteriorPanel`、`ExteriorPanel`、`CampPanel` prefab
3. 每个 prefab 建自己的 View 脚本
4. `DayLoopManager` 不再 `AddComponent` 动态生成，而是直接引用这些 View
5. 所有图片、色板、字体全部从 SO 读取

优点：

- 结构更干净
- 更贴近正式项目
- 美术和程序协作更明确

当前阶段我更建议你先走 **路线 A**。

---

### 六、在 Unity 场景里的实际操作顺序

#### 1. 创建正式场景骨架

现在可以直接用编辑器菜单一键生成：

- `JourneyToTheWest -> Setup Prototype Scene Skeleton`

它会自动补齐：

- `GameRoot`（挂 `DayLoopManager`）
- `UICanvas`（挂 `Canvas` / `CanvasScaler` / `GraphicRaycaster`）
- `EventSystem`
- `MainMenuRoot`
- `BackdropRoot`
- `InfoPanel`
- `HUDRoot`
- `NavRoot`
- `InteriorRoot`
- `ExteriorRoot`
- `CampRoot`
- `SuppliesRoot` / `FamilyStatusRoot` / `LuxuryCornerRoot`
- `SkyBand` / `TerrainBand` / `RoadBand`
- `CampSuppliesRoot`
- 各面板下的基础 `Text` / `Button` 子节点


主菜单当前推荐布局也已经调整为：

- **中间 `MainPanel`**：只保留标题、副标题和四个主操作按钮
- **左下 `InfoPanel`**：放存档状态、提示词、引导说明
- **全屏 `BackdropRoot`**：做暗色背景、地平线带、顶部氛围光这类装饰层
- **`DifficultyPanel` / `SettingsPanel`**：继续作为覆盖式面板切换显示

现在运行流程也已经调整为：


- 进入场景先显示主菜单
- 点击 `开始游戏` 后进入难度选择
- `简单 / 普通 / 困难` 会分别套用不同初始物资和家庭成员配置
- 只有正式进入游戏后，`HUDRoot / NavRoot / InteriorRoot / ExteriorRoot / CampRoot` 这些游戏内 UI 才会显示
- `继续游戏` 会读取最近一次自动存档


并且这个工具是**可重复执行**的：

- 已存在的同名对象会复用
- 缺失的组件会补齐
- 缺失的子节点会继续创建

如果你已经有 `Canvas`，也可以继续复用，后续只要把层级命名对齐到这些节点即可。


#### 2. 决定 SO 接入方式

你有两种用法：

- **方式 A：继续自动加载默认 SO**
  - 保持 `DayLoopManager` 上的 SO 字段为空
  - 运行时会从 `Resources/ScriptableObjects/...` 自动读取
- **方式 B：场景手动拖拽 SO**
  - 在 `DayLoopManager` Inspector 中拖入 `ResourceConfigs`、`EnvironmentConfig`、`ThemeConfig`、`ItemConfigs`、`EventConfigs`
  - 适合章节化、定制化场景

#### 3. 开始逐个替换正式 Panel

先在 `UICanvas` 下建立这些节点：

- `HUDRoot`
- `NavRoot`
- `InteriorRoot`
- `ExteriorRoot`
- `CampRoot`

脚本会自动：

- 复用这些节点
- 自动补 `RectTransform` / `Image` / `Text` / `Button`
- 在你没补齐子节点时继续兜底

#### 4. 优先替换最值得正式化的两个面板

推荐顺序：

- **先做 `HUDRoot`**：最容易验证 `UIThemeConfig` 的颜色、字体、字号有没有生效
- **再做 `ExteriorRoot`**：最适合继续挂背景图、天气图层、路线信息
- **第三步做 `InteriorRoot`**：后续把资源图标、奢侈品角落摆件逐步替进来
- **最后做 `CampRoot`**：等夜间交互更完整时再精修

### 七、最推荐的第一批落地顺序


#### 第一步：先让 `UIThemeConfig` 真正接管 UI 颜色

目标：

- `HUDPanel` 背景色跟 `ViewMode` 变化
- `InteriorPanel` / `ExteriorPanel` 颜色不再写死
- 文本大小与字体从 `UIThemeConfig` 读取

这是最容易看到成果的一步。

#### 第二步：让 `ResourceConfig` 接管车内资源图标与摆件

目标：

- 车内每种资源有一个图标位
- 档位颜色跟 `ResourceTierConfig` 同步
- 奢侈品角落显示 `ItemConfig.InteriorPropSprite`

#### 第三步：让 `EnvironmentConfig` 接管外景背景

目标：

- 不同天气切换背景色 / 背景图
- 不同地形切换地面图层
- 行进速度倍率在界面上有可视化反馈

#### 第四步：做 `EventPopupPanel`

目标：

- 事件插图来自 `EventConfig.EventIllustration`
- 选项按钮图标来自 `EventConfig.OptionIcon`
- 特殊事件可覆盖外景背景 `BackgroundOverride`

---

### 七、推荐的 prefab / 组件 对应关系

#### 1. HUDPanel

建议字段：

- `Image HeaderBackground`
- `Text TitleText`
- `Text LogText`
- `Text AlertText`
- `Button InteriorButton`
- `Button ExteriorButton`
- `Button MapButton`
- `Button TravelButton`

SO 读取来源：

- `UIThemeConfig`
- `ViewTheme`

#### 2. InteriorPanel

建议字段：

- `Transform ResourceSlotRoot`
- `Transform FamilySlotRoot`
- `Transform LuxuryCornerRoot`
- `Image Background`

SO 读取来源：

- `ResourceConfig`
- `ResourceTierConfig`
- `ItemConfig`
- `UIThemeConfig`

#### 3. ExteriorPanel

建议字段：

- `Image SkyImage`
- `Image BackgroundImage`
- `Image GroundImage`
- `Image WeatherFxImage`
- `Text RouteText`
- `Text TerrainText`
- `Text WeatherText`

SO 读取来源：

- `EnvironmentConfig`
- `UIThemeConfig`

#### 4. EventPopupPanel

建议字段：

- `Image Illustration`
- `Text DescriptionText`
- `Text ResultText`
- `Button OptionA`
- `Button OptionB`

SO 读取来源：

- `EventConfig`
- `UIThemeConfig`

---

### 八、每种 SO 的字段应该怎么理解

#### 1. `ResourceConfig`

一份 `ResourceConfig` = 一种资源的总配置。

例如：

- `Flour.asset`
- `Meat.asset`
- `Vegetables.asset`
- `Health.asset`
- `Mood.asset`
- `Stamina.asset`

关键字段：

- `ResourceName`：显示名
- `Icon`：HUD / 资源栏图标
- `TierConfig`：引用一份档位映射 SO
- `InteriorPropSprite`：车内摆件图
- `InteriorAccentColor`：该资源强调色
- `Description`：说明文本

#### 2. `ResourceTierConfig`

一份 `ResourceTierConfig` = 一种资源的档位配置。

例如：

- `FlourTiers.asset`
- `MoodTiers.asset`

内部每一项 `ResourceTierVisual` 表示一个区间：

- `TierName`
- `MinAmount`
- `MaxAmount`
- `TierSprite`
- `TierColor`
- `TierDescription`

这份 SO 决定“当前数值看起来是什么状态”。

#### 3. `EnvironmentConfig`

一份 `EnvironmentConfig` = 一套区域环境模板。

里面包括：

- `WeatherVisual[]`
- `TerrainVisual[]`
- `SeasonVisual[]`

可以理解为“当前章节的大环境表现库”。

#### 4. `UIThemeConfig`

一份 `UIThemeConfig` = 一套 UI 风格方案。

里面包括：

- `GlobalFont`
- `ViewThemes`
- `ButtonBgSprite`
- `PanelBorderSprite`
- `DividerSprite`
- `DangerColor`
- `SafeColor`
- `NeutralColor`

每个 `ViewTheme` 对应一个 `ViewMode`：

- `Interior`
- `Exterior`
- `Map`
- `Camp`

#### 5. `ItemConfig`

一份 `ItemConfig` = 一个具体物品。

关键字段：

- `ItemName`
- `IsLuxury`
- `Icon`
- `InteriorPropSprite`
- `WorldPickupSprite`
- `EffectDescription`
- `RestoreResourceName`
- `RestoreAmount`

#### 6. `EventConfig`

一份 `EventConfig` = 一个事件模板。

关键字段：

- `EventName`
- `RequiredTerrain`
- `RequiredWeather`
- `EventIllustration`
- `OptionIcon`
- `BackgroundOverride`
- `Description`
- `ResultSummary`
- `ResourceEffectNote`
- `MoodEffectNote`

---

### 九、你接下来在 Unity 里可以怎么操作

#### 如果你现在就想把 SO 落到场景里

按这个顺序做：

1. 执行菜单 `JourneyToTheWest → Generate Default SO Assets`
2. 在 `SampleScene` 新建一个 `GameRoot`
3. 给 `GameRoot` 挂上 `DayLoopManager`
4. 先不手拖 SO，直接运行，确认 `Resources` 自动加载正常
5. 然后新建正式 `Canvas`
6. 先做 `HUDPanel` 和 `ExteriorPanel`
7. 再让面板里的 `Image` / `Text` 逐步改为读取 `ThemeConfig` / `EnvironmentConfig`
8. 再补 `InteriorPanel`
9. 最后补 `EventPopupPanel`

#### 如果你准备开始 prefab 化

建议先做四个 prefab：

- `HUDPanel.prefab`
- `InteriorPanel.prefab`
- `ExteriorPanel.prefab`
- `CampPanel.prefab`

然后做一层 `SceneUIBinder` 或 `PrototypeSceneReferences`，专门把这些 prefab / 场景引用集中交给 `DayLoopManager`。

---

### 十、我对当前项目的建议结论

当前最合理的推进顺序是：

1. **保留现在的自动生成原型逻辑作为兜底**
2. **开始搭正式场景 Canvas 和 Panel prefab**
3. **优先让 `UIThemeConfig` 和 `EnvironmentConfig` 接管视觉层**
4. **再让 `ResourceConfig` / `ItemConfig` 接管车内物件层**
5. **最后做 `EventConfig` 的事件弹窗层**

换句话说：

**SO 已经有了，下一步不是继续造数据，而是把 SO 绑定到场景对象上，让图片、颜色、字体、摆件和事件弹窗真正用起来。**

---

### 十一、后续如果继续开发，最值得我直接帮你做的内容

我建议下一步我可以直接替你做以下两项之一：

- **方案 A**：把当前动态生成 UI 改成“场景可绑定 + 自动兜底”的半 prefab 架构
- **方案 B**：直接创建一套 `SceneUIBinder / SceneReference` 脚本，把 SO、Panel、Image、Text 全部连起来

如果你要我继续，我建议优先做 **方案 B**，因为这一步做完，你的 SO 才算真正从“有数据”进入“能驱动画面”。
