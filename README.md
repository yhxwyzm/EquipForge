# EquipForge

[English](README.en.md) | 简体中文

**EquipForge** 是一个面向半导体设备软件的开源、模块化 .NET 基础框架。

半导体设备在机械结构、工艺流程和硬件选型上通常具有较强的非标属性，但设备软件仍然反复需要一组相似的基础能力，例如设备状态、模块状态、报警、配方、审计、仿真，以及与硬件和上位系统集成的扩展边界。

EquipForge 的目标，就是把这些可以复用的共性能力抽象出来，同时不绑定具体设备类型、PLC 品牌、UI 框架、数据库或工厂通信协议。

> **项目状态：早期架构预览版。** 在首个稳定版本发布前，公共 API 可能发生变化。目前不建议直接用于生产设备。

## 为什么要做 EquipForge

EquipForge 并不试图统一每台半导体设备的工艺和控制逻辑。

它主要解决的是设备软件中重复出现的基础问题：

- 设备和模块的状态应该如何表示；
- HMI 应该如何获取设备状态，而不是直接读写 PLC 地址；
- 报警如何触发、确认、清除和保留历史；
- 配方如何定义、校验和管理版本；
- 没有真实硬件时，如何通过仿真继续开发和测试；
- 将来接入 PLC、机器人、运动控制、视觉或 SECS/GEM 时，如何避免污染核心业务代码。

不同设备仍然可以定义自己的模块、报警、配方字段、控制流程和操作界面。EquipForge 只为这些内容提供稳定的公共模型和扩展边界。

## 当前范围

第一个里程碑包含：

- 设备状态和模块状态快照；
- 报警生命周期管理：触发、确认、清除和历史记录；
- 强类型、可校验、带版本的配方；
- 可替换的内存实现，适用于仿真、测试和早期原型；
- 一个虚拟单腔设备示例；
- 覆盖当前 Runtime 行为的单元测试。

## 设计原则

1. **核心与具体设备无关**
   使用者自行定义设备模块、报警类型、配方内容和操作界面。

2. **核心与 UI 框架无关**
   Abstractions 不依赖 WPF、Prism、Avalonia 或其他 UI 技术。

3. **基础设施可以替换**
   数据库存储、HMI、工厂协议和硬件 SDK 都应作为可选适配器接入。

4. **优先支持仿真**
   即使没有 PLC、机器人或真实设备，也可以开发和验证应用层软件。

5. **HMI 不直接操作 PLC 地址**
   UI 只观察设备状态并表达用户意图，不把 PLC 点位和寄存器地址散落在 ViewModel 中。

6. **安全控制不放在 PC 框架中**
   硬实时控制、人员安全互锁和关键保护应由 PLC、安全 PLC、认证控制器或专用硬件负责。

## 架构边界

```text
设备项目的 HMI / 应用层
            |
            v
    EquipForge.Abstractions
            ^
            |
     EquipForge.Runtime
            ^
            |
 当前：Simulator / 未来：设备控制运行时
```

核心依赖规则：

- `EquipForge.Abstractions` 不依赖 UI、数据库、PLC SDK 或工厂协议；
- HMI 通过 `IEquipmentStatusSource` 等只读接口观察状态；
- 模拟器或未来的控制运行时通过 `IEquipmentStatusSink` 更新状态；
- 设备项目拥有具体的模块、报警定义和配方结构；
- 持久化、PLC、SECS/GEM 等能力以后通过独立包接入。

详细说明请查看[架构文档](docs/architecture.md)。

## 项目结构

```text
src/
  EquipForge.Abstractions/       与 UI 和基础设施无关的公共契约
  EquipForge.Runtime/            可替换的默认运行时实现
samples/
  EquipForge.VirtualEquipment/   虚拟单腔设备示例
tests/
  EquipForge.Runtime.Tests/      Runtime 行为测试
docs/
  architecture.md                架构范围和依赖规则
```

## 环境要求

- .NET 8 SDK 或更高版本

## 构建与运行

克隆仓库后，在项目根目录执行：

```powershell
dotnet restore EquipForge.sln
dotnet test EquipForge.sln --configuration Release
dotnet run --project samples/EquipForge.VirtualEquipment --configuration Release
```

虚拟设备示例会演示：

- 设备及模块初始化；
- 设备从空闲状态进入运行状态；
- 模块状态变化；
- 报警触发、确认和清除；
- 配方创建及版本信息。

## NuGet 包

当前已经准备了两个预览包，但尚未发布到 NuGet：

- `EquipForge.Abstractions`
- `EquipForge.Runtime`

可以在本地执行以下命令验证打包：

```powershell
dotnet pack EquipForge.sln --configuration Release --output artifacts/packages
```

当前预览版本为：

```text
0.1.0-alpha.1
```

## EquipForge 目前不包含什么

当前版本尚未包含：

- PLC、机器人、运动控制器或视觉 SDK 的具体接入；
- 自动工艺流程、状态机、异常恢复和设备控制运行时；
- 硬实时控制或安全互锁；
- SECS/GEM、GEM300 或 EDA；
- 生产级数据库持久化、身份认证、权限和审计存储；
- WPF/Prism HMI Shell。

这些能力不会直接塞进核心项目，而会在基础契约稳定后，以可选模块或适配器的形式逐步提供。

## 规划方向

近期计划：

1. 稳定设备状态、报警和配方契约；
2. 增加持久化抽象以及 JSON/SQLite 参考实现；
3. 增加一个最小化 WPF HMI 示例，同时保持核心项目与 WPF 解耦；
4. 增加用户命令、操作意图和审计事件契约；
5. 明确控制运行时边界，再逐步增加 PLC 等硬件适配器。

未来可能拆分出的扩展包包括：

```text
EquipForge.Hmi.Wpf
EquipForge.Hmi.Prism
EquipForge.Persistence.Json
EquipForge.Persistence.Sqlite
EquipForge.Communication.SecsGem
EquipForge.Control.Abstractions
EquipForge.Plc.*
```

这只是规划方向，不代表这些包已经实现或确定最终 API。

## 参与贡献

EquipForge 仍处于早期阶段。目前最有价值的贡献包括：

- 半导体设备软件中的真实使用场景；
- 对公共抽象和架构边界的讨论；
- 小而明确的功能改进；
- 单元测试、文档和示例；
- 不同类型设备的需求差异。

提交公共 API 修改前，请先阅读 [CONTRIBUTING.md](CONTRIBUTING.md)。

## 安全说明

EquipForge 是 PC 侧设备软件基础框架，不应被用作人员安全或硬实时保护的唯一实现。

与急停、安全门、机械限位、压力、温度等相关的关键保护，应由符合设备安全要求的控制器和硬件实现。安全问题的报告方式请查看 [SECURITY.md](SECURITY.md)。

## 开源许可

EquipForge 使用 [Apache License 2.0](LICENSE) 开源。
