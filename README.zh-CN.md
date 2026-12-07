<p align="center">
  <img src="docs/assets/banner.svg" alt="Foxhole Combat Lab" width="100%">
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.zh-CN.md"><strong>简体中文</strong></a>
</p>

<p align="center">
  <a href="https://github.com/stictt/Foxhole-Combat-Lab/releases/latest"><img alt="最新版本" src="https://img.shields.io/github/v/release/stictt/Foxhole-Combat-Lab"></a>
  <a href="https://github.com/stictt/Foxhole-Combat-Lab/actions/workflows/ci.yml"><img alt="构建状态" src="https://github.com/stictt/Foxhole-Combat-Lab/actions/workflows/ci.yml/badge.svg"></a>
  <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet">
  <a href="LICENSE"><img alt="MIT 许可证" src="https://img.shields.io/badge/code%20license-MIT-blue"></a>
</p>

# Foxhole Combat Lab

**Foxhole Combat Lab** 是一个面向
[Foxhole](https://www.foxholegame.com/) 装甲战斗研究的开源模拟器。项目包含
.NET 8 模拟核心、Monte Carlo 坦克对决、WPF 桌面应用，以及可实时调整参数的穿透实验室。

项目的目的不是给出一辆“绝对最强”的坦克，而是让每项战斗假设都清晰、可复现并便于比较。

> [!IMPORTANT]
> 本项目是非官方社区工具，与 Siege Camp 无隶属或赞助关系。载具目录已纳入
> **1.68** 测试分支公告中的平衡改动。[数据与计时假设](docs/ARCHITECTURE.md#update-168-data)。

## 主要功能

| 模块 | 功能 |
|---|---|
| 载具目录 | 37 辆用于对决模拟的坦克，加上 24 辆早期装甲战斗载具；包含生命值、Tank Armour、穿透率、抗性类型、子系统、机动、维修和武器安装数据 |
| 武器与弹药 | 35 种弹药、13 种伤害类型、陆上和海上载具抗性、独立弹匣、逐发或整匣装填 |
| 野战武器 | 16 门可作为实验室射击来源的手推火炮 |
| 一对一对决 | 双阵营载具对战，所有选中的车载武器独立射击 |
| 批量比较 | 一辆目标载具对战指定目录内的全部敌方载具，并运行四组装甲场景 |
| 穿透实验室 | 实时显示穿透率、距离与角度修正、伤害、装甲磨损、DPM、致残/摧毁时间和子系统暴击率 |
| 内置资料库 | 弹药、抗性、坦克、机制、伤害图标和 Official Foxhole Wiki 链接 |
| 本地化 | 俄语、英语和简体中文，设置会自动保存 |

## 模拟流程

战斗按外层时间步推进，但武器事件会保留时间步内部的小数秒偏移。因此，
1.5 秒的射击周期不会被向上取整为 2 秒。

```mermaid
flowchart LR
    A["坦克、武器与初始装甲"] --> B["推进距离和武器计时器"]
    B --> C["安排所有可射击武器"]
    C --> D["计算穿透率"]
    D --> E{"是否穿透？"}
    E -- "否" --> B
    E -- "是" --> F["应用抗性与生命伤害"]
    F --> G["磨损 Tank Armour"]
    G --> H{"目标被摧毁？"}
    H -- "否" --> B
    H -- "是" --> I["汇总统计"]
```

对于需要与 Tank Armour 交互的弹药：

```text
P = clamp(M × max(Pbase, min(已损失装甲 %, Pmax)) + R + A, 0, 100)
```

- `Pbase`：目标载具的基础穿透率；
- `Pmax`：外部修正前，装甲状态能够提供的最大穿透率；
- `M`：弹药穿透倍率；
- `R`：弹药支持时的近距离加成；
- `A`：弹药支持时的角度加成。

穿透后，原始伤害先经过目标伤害抗性。最终伤害会降低生命值，并在弹药支持时磨损
Tank Armour。下一发炮弹将使用新的装甲状态，因此穿透率可能上升。

伤害抗性与 Tank Armour 在模型中彼此独立。目标可使用 Unarmoured、
Light Armour 或 Heavy Armour，并且可以有或没有 Tank Armour。当前资料库
已将这一差异用于装甲车、超轻型坦克、登陆装甲运兵车、半履带车和装甲火箭平台。
因此，Light Armour 抗性配置本身并不表示载具没有 Tank Armour。

三辆半履带车被记录为空的可拆卸三脚架武器座，而不是虚构的内置武器。
兼容的架设武器单独保存，以便以后在界面中配置载具装备。

每门武器都有独立的弹匣、备弹、射击冷却和装填状态。同一辆坦克上的多门武器可以并行工作。

详细设计请参阅：[架构与模拟说明](docs/ARCHITECTURE.md)。

## 研究模式

### 1 × 1 对决

选择一辆 Warden 和一辆 Colonial 载具、参与计算的武器、距离、随机角度范围和四组装甲场景。
默认场景为：

1. Warden 100% / Colonial 100%；
2. Warden 100% / Colonial 60%；
3. Warden 60% / Colonial 100%；
4. Warden 60% / Colonial 60%。

启用射程优势时，先进入有效射程的一门武器可提前射击一次。如果双方已经能互相射击，则没有额外首发。

### 批量比较

选择目标阵营、目标坦克和敌方目录：主战坦克、Battle/Super Tanks、完整坦克目录，
或 Armoured Fighting Vehicles。AFV 目录每个敌对阵营包含 12 辆载具，共 24 辆。
模拟器会运行全部跨阵营组合，并按目标坦克的平均胜率排序。

还可以将敌方武器限制为装甲战斗弹药，从而排除 Tremola 等非标准来源。
Armoured Fighting Vehicles 组是例外：载具会使用全部固定武器，包括机枪和
轻型武器，因为这些武器可以对 Light Armour 目标造成伤害。

## 交互式穿透实验室

实验室支持：

- 围绕目标旋转攻击方向；
- 比较正面、侧面和后部命中；
- 调整距离、目标生命值和剩余 Tank Armour；
- 选择独立弹药、载具的固定武器，或野战武器；
- 查看完整穿透率构成；
- 比较原始伤害和抗性后的伤害；
- 估算装甲磨损与下一发穿透率；
- 计算 DPM、预计射击数、致残时间和摧毁时间；
- 查看履带、油箱和炮塔/火炮的暴击率。

### 空袭

选择飞机、武器、单次攻击使用的弹药量，以及爆心到目标的距离。可比较对坦克、
其他陆上载具、野战火炮和小型舰船的伤害。实验室会显示单次命中伤害、剩余生命值，
以及使目标失能或将其摧毁所需的命中次数。若射击间隔已知，还会显示从首次命中
开始计算的时间。不模拟飞行轨迹、散布或多次攻击之间的装填。

实验室可将对决目录中的全部 61 辆载具作为目标，并可将 56 辆武装载具的固定
武器作为射击来源。在批量比较中，选择 AFV 编组后，研究载具和对手都限定为
各自阵营的 AFV。没有固定武器的载具保持无武装状态。

## 下载可直接运行的版本

请从 [GitHub Releases](https://github.com/stictt/Foxhole-Combat-Lab/releases/latest)
下载最新版本：

- `win-x64` — 推荐用于绝大多数 Intel 或 AMD Windows 电脑；
- `win-arm64` — 用于 Windows on ARM 设备。

ZIP 包已包含 .NET 运行时。解压所选文件后运行 `FoxholeCombatLab.exe`，
无需另行安装 .NET。可使用 `SHA256SUMS.txt` 校验下载文件。

> [!NOTE]
> 当前程序尚未进行代码签名，因此 Windows SmartScreen 可能显示“未知发布者”
> 警告。请仅从本仓库下载，并在需要时核对 SHA-256。

## 构建与运行

需要 Windows 10/11 和
[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)。

```powershell
git clone https://github.com/stictt/Foxhole-Combat-Lab.git
cd Foxhole-Combat-Lab
dotnet build .\FoxholeCombatLab.sln -c Release
dotnet run --project .\src\FoxholeCombatSim.Desktop -c Release
```

运行或打包静态 Web 版本：

```powershell
dotnet run --project .\src\FoxholeCombatSim.Web -c Release
.\tools\Publish-Web.ps1
```

脚本会生成 `artifacts/packages/FoxholeCombatLab-Web-CloudflareDrop.zip`。
压缩包根目录包含 `index.html`，可直接拖放到
[Cloudflare Drop](https://www.cloudflare.com/drop/)。所有模拟均在浏览器本地
运行，不需要 API 或数据库，设置保存在浏览器中。

运行检查：

```powershell
dotnet run --project .\tests\FoxholeCombatSim.Tests -c Release
dotnet run --project .\tests\FoxholeCombatSim.Desktop.Tests -c Release
```

当前包含 **57 项核心模拟检查**和 **15 项桌面、设置、本地化与目录检查**。

## 当前精度边界

- 子系统失效尚未改变对决中的坦克行为；
- 距离参数表示交战开始位置；可选的射程优势首发后，战斗会抽象地接近到
  短射程武装载具的最大射程，之后的机动与脱离尚未模拟；
- 物理命中箱和大多数弹道被抽象化；
- 对决使用角度加成范围，实验室圆盘采用近似命中区域几何；
- 尚未模拟火炮部署和持续燃烧伤害；Tremola 在四秒后爆炸，模型假定目标仍在爆炸范围内；
- 可拆卸三脚架武器目前以兼容的空武器座保存，尚不能作为载具装备选择；
  因此其基础载具在批量比较中保持无武装状态；
- Foxhole 更新后需要重新核对目录数据。

模拟结果应视为研究估计，而不是实服战斗结果的保证。

## 参与贡献

欢迎提交数据修正、新机制、测试、翻译和界面改进。提交 pull request 前请阅读
[CONTRIBUTING.md](CONTRIBUTING.md)。

## 许可证

原创源代码和项目文档采用 [MIT License](LICENSE)。Foxhole 名称、游戏数据和
Wiki 衍生资源仍遵循其各自的所有权和许可条款。详情见
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。
