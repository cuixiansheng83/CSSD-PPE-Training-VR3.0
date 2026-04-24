# CSSD-PPE-Training-VR

消毒供应中心个人防护用品穿脱训练 VR App。项目面向 Meta Quest 3S，使用 Unity C#、OpenXR、XR Interaction Toolkit 和 Meta XR SDK 生态构建，首版交互以手柄射线点击为主，后续可扩展抓取交互、手势识别和流程考核数据上报。

> 注意：本项目提供训练软件框架。穿戴与脱卸顺序、评分标准和文案应由医院感染管理、消毒供应中心带教老师或本机构 SOP 审核后配置。

## 仓库结构

```text
CSSD-PPE-Training-VR/
├── Assets/
│   ├── Scenes/
│   ├── Scripts/
│   │   ├── PPEItem.cs
│   │   ├── PPETrainingManager.cs
│   │   ├── DonningManager.cs
│   │   ├── DoffingManager.cs
│   │   ├── ScoreManager.cs
│   │   ├── UIHintPanel.cs
│   │   └── TrainingFlowManager.cs
│   ├── Prefabs/
│   ├── Materials/
│   ├── UI/
│   └── Data/
├── Packages/
│   └── manifest.json
├── ProjectSettings/
│   └── ProjectVersion.txt
├── README.md
├── .gitignore
├── LICENSE
└── CHANGELOG.md
```

## 功能说明

### 学习模式

展示 6 类个人防护用品：

- 圆帽
- 医用外科口罩
- 防护面屏
- 防护手套
- 隔离衣
- 专用鞋

用户通过手柄射线点击任意 PPE 后，系统显示该用品的用途、防护部位和注意事项。

### 穿戴训练模式

用户按顺序选择 PPE。系统根据 `DonningManager` Inspector 中配置的 `donningSequence` 判断顺序是否正确。

- 正确：对应 PPE 显示到虚拟人物身上。
- 错误：弹出提示“当前步骤不正确，请重新判断穿戴顺序。”

### 脱卸训练模式

完成穿戴训练后进入脱卸训练。系统根据 `DoffingManager` Inspector 中配置的 `doffingSequence` 判断脱卸顺序。

- 正确：对应 PPE 从虚拟人物身上隐藏。
- 错误：弹出提示“该步骤存在污染风险，请重新判断脱卸顺序。”

### 评分反馈

训练结束后显示：

- 穿戴顺序正确率
- 脱卸顺序正确率
- 错误步骤数量
- 总用时
- 总分
- 个性化改进建议

## Unity 版本建议

- 推荐：Unity 2022.3 LTS。
- 也可使用 Unity 6 LTS，但需要重新验证 XR Interaction Toolkit、OpenXR 和 Meta XR SDK 版本兼容性。
- 安装 Unity 时勾选 Android Build Support、Android SDK & NDK Tools、OpenJDK。

## Meta Quest 3S 配置要求

- 设备：Meta Quest 3S。
- 平台：Android APK。
- 架构：ARM64。
- 图形 API：OpenGLES3 或 Vulkan。首版建议先使用 OpenGLES3 降低兼容性风险。
- XR 后端：OpenXR。
- 交互：首版使用 XR Ray Interactor + UI/XR Simple Interactable 点击。
- SDK：安装 Meta XR SDK 或 Meta XR All-in-One SDK，并运行 Meta Project Setup Tool 检查项目配置。

## 如何打开项目

1. 使用 Unity Hub 打开本仓库根目录 `CSSD-PPE-Training-VR/`。
2. Unity 首次打开时会根据 `Packages/manifest.json` 解析依赖。
3. 如果 Package Manager 提示升级 OpenXR、XR Interaction Toolkit 或 Input System，优先保持同一 Unity LTS 推荐版本内的兼容升级。
4. 通过 Package Manager 安装 Meta XR SDK 或 Meta XR All-in-One SDK。
5. 打开 `Edit > Project Settings > XR Plug-in Management`，在 Android 页签启用 OpenXR。
6. 在 OpenXR Feature Groups 中启用 Meta Quest 相关支持项，并启用 Oculus Touch Controller Profile。

## Unity 场景配置步骤

### 1. 创建主场景

1. 在 `Assets/Scenes/` 下创建 `MainTraining.unity`。
2. 打开 `File > Build Settings`，将 `MainTraining.unity` 加入 Scenes In Build。

### 2. 创建 XR 玩家对象

1. 安装 XR Interaction Toolkit 后，导入默认输入动作资源。
2. 在场景中创建 `XR Origin (Action-based)`。
3. 给左右手控制器添加 `XR Ray Interactor` 和射线可视化组件。
4. 场景中保留 `EventSystem`，并使用 `XR UI Input Module`。
5. World Space Canvas 上添加 `Tracked Device Graphic Raycaster`，用于手柄射线点击 UI。

### 3. 创建虚拟人物和 PPE 可视对象

1. 在场景中创建虚拟人物根对象，例如 `AvatarRoot`。
2. 在虚拟人物下创建或导入 6 个 PPE 可视子对象：
   - `Worn_Cap`
   - `Worn_SurgicalMask`
   - `Worn_FaceShield`
   - `Worn_Gloves`
   - `Worn_IsolationGown`
   - `Worn_DedicatedShoes`
3. 初始状态可以全部隐藏，运行时由脚本控制显示与隐藏。

### 4. 创建 PPE 选项

可以使用 World Space Canvas Button，也可以使用 3D 物体 + `XR Simple Interactable`。

每个 PPE 选项都挂载 `PPEItem.cs`，并配置：

- `Item Id`：建议使用稳定英文 ID，例如 `cap`、`surgical_mask`、`face_shield`、`gloves`、`isolation_gown`、`dedicated_shoes`。
- `Display Name`：中文名称。
- `Purpose`：用途。
- `Protected Area`：防护部位。
- `Attention Notes`：注意事项。
- `Worn Visual`：拖入虚拟人物身上的对应 PPE 可视对象。

如果使用 UI Button，将 Button 拖到 `PPEItem.button`。如果使用 `XR Simple Interactable`，在 Select Entered 事件中调用对应对象的 `PPEItem.Select()`。

### 5. 创建管理器对象

在场景中新建空对象 `TrainingSystem`，挂载以下脚本并建立引用：

| 脚本 | 推荐挂载对象 | 主要 Inspector 配置 |
| --- | --- | --- |
| `TrainingFlowManager.cs` | `TrainingSystem` | 拖入各 Manager、学习/穿戴/脱卸/结果 UI 根对象 |
| `PPETrainingManager.cs` | `TrainingSystem` 或 `PPETrainingManager` | 将 6 个 `PPEItem` 拖入 `Ppe Items` |
| `DonningManager.cs` | `TrainingSystem` 或 `DonningManager` | 配置 `Donning Sequence` |
| `DoffingManager.cs` | `TrainingSystem` 或 `DoffingManager` | 配置 `Doffing Sequence` |
| `ScoreManager.cs` | `TrainingSystem` 或 `ScoreManager` | 绑定结果面板和各结果文本 |
| `UIHintPanel.cs` | 提示面板根对象 | 绑定标题文本和正文文本 |
| `PPEItem.cs` | 每个 PPE 选项对象 | 配置 PPE 内容、按钮、穿戴显示对象 |

### 6. 配置训练顺序

训练顺序不要写死在代码里，应在 Inspector 中拖拽配置。

示例穿戴顺序，仅用于原型测试，正式版本请按本机构 SOP 审核：

```text
专用鞋 -> 圆帽 -> 医用外科口罩 -> 隔离衣 -> 防护面屏 -> 防护手套
```

示例脱卸顺序，仅用于原型测试，正式版本请按本机构 SOP 审核：

```text
防护手套 -> 防护面屏 -> 隔离衣 -> 医用外科口罩 -> 圆帽 -> 专用鞋
```

### 7. 配置 UI 流程按钮

建议创建以下按钮：

- `学习模式`：调用 `TrainingFlowManager.BeginLearningMode()`
- `开始穿戴训练`：调用 `TrainingFlowManager.BeginDonningMode()`
- `重新训练`：调用 `TrainingFlowManager.RestartTraining()`

穿戴完成后，`TrainingFlowManager` 会自动进入脱卸训练。脱卸完成后会自动进入评分反馈。

## 如何运行场景

1. 打开 `Assets/Scenes/MainTraining.unity`。
2. 确认 `TrainingSystem` 中所有引用都已配置。
3. 点击 Play。
4. 在 Game 视图中先使用鼠标点击验证 UI 逻辑。
5. 连接 Quest 3S 后，使用 XR Device Simulator 或真机测试手柄射线点击。

## Android APK 打包说明

1. 打开 `File > Build Settings`。
2. 选择 Android，点击 `Switch Platform`。
3. 打开 `Project Settings > Player > Android`：
   - Company Name：填写组织名。
   - Product Name：`CSSD-PPE-Training-VR`。
   - Minimum API Level：建议 Android 10.0 或更高。
   - Target Architectures：仅勾选 ARM64。
   - Scripting Backend：IL2CPP。
   - Api Compatibility Level：`.NET Standard 2.1`。
4. 打开 `Project Settings > XR Plug-in Management > Android`：
   - 启用 OpenXR。
   - 在 OpenXR 配置中启用 Meta Quest 相关 Feature Group。
5. 打开 Meta Project Setup Tool，修复所有 Required 项。
6. Quest 3S 开启开发者模式并允许 USB 调试。
7. 在 Build Settings 中选择 `Build And Run`，生成并安装 APK。

## 后续扩展方向

- 将 PPE 内容迁移为 ScriptableObject 或 JSON 数据表，支持不同科室 SOP 套件。
- 增加 3D 抓取交互：手套、口罩、面屏等可由用户抓取并放置到正确位置。
- 增加手势识别：识别佩戴、拉紧、摘除、手卫生等关键动作。
- 增加污染风险可视化：错误脱卸时高亮污染区域或显示飞溅/接触路径。
- 增加教学回放：训练结束后逐步回放错误步骤。
- 增加本地或云端成绩记录：按学员、班组、岗位统计训练结果。
- 增加多语言 UI：中文、英文及院内术语版本。

## GitHub 管理说明

- 本仓库已包含 Unity 项目 `.gitignore`。
- 不要提交 `Library/`、`Temp/`、`Obj/`、`Build/`、`Builds/`、`Logs/` 等本地缓存目录。
- 推荐提交 `Assets/`、`Packages/`、`ProjectSettings/`、`README.md`、`LICENSE`、`CHANGELOG.md`。
- 团队协作时建议统一 Unity 版本，并在 Pull Request 中说明是否修改了场景、Prefab、Package 或 ProjectSettings。

## 参考文档

- [Unity OpenXR package documentation](https://docs.unity3d.com/Packages/com.unity.xr.openxr@latest)
- [Unity XR Interaction Toolkit documentation](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@latest)
- [Meta XR SDK documentation](https://developers.meta.com/horizon/documentation/unity/)
