using System.Globalization;
using System.Windows;
using FoxholeCombatSim.Data;

namespace FoxholeCombatSim.Desktop.Localization;

public static class LocalizationService
{
    private static readonly IReadOnlyDictionary<
        string,
        IReadOnlyDictionary<string, string>> Translations =
        new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["ru"] = new Dictionary<string, string>
            {
                ["AppTitle"] = "Foxhole Combat Lab",
                ["HeaderProduct"] = "COMBAT LAB",
                ["HeaderSubtitle"] = "Исследовательский симулятор бронетехники",
                ["GameDataVersion"] = $"ДАННЫЕ ИГРЫ {GameData.Version}",
                ["LanguageLabel"] = "ЯЗЫК",
                ["ResearchModeLabel"] = "РЕЖИМ",
                ["DuelMode"] = "Дуэль 1 × 1",
                ["MassComparisonMode"] = "Массовое сравнение",
                ["BattlePair"] = "БОЕВАЯ ПАРА",
                ["VehicleRoster"] = "СОСТАВ КАТАЛОГА",
                ["MainBattleTanks"] = "Основные боевые танки",
                ["BattleAndSuperTanks"] = "Battle Tanks и Super Tanks",
                ["AllVehicles"] = "Вся танковая техника",
                ["ArmouredFightingVehicles"] =
                    "Armoured Fighting Vehicles",
                ["VehicleRosterSummary"] =
                    "Доступно: Warden — {0}, Colonial — {1}",
                ["Warden"] = "Warden",
                ["Colonial"] = "Colonial",
                ["SimulationParameters"] = "ПАРАМЕТРЫ СИМУЛЯЦИИ",
                ["RunsPerScenario"] = "Прогонов на сценарий",
                ["DistancePrefix"] = "Дистанция: ",
                ["MetresSuffix"] = " м",
                ["AnglePrefix"] = "Случайный угловой бонус: 0–",
                ["PercentagePointsSuffix"] = " п.п.",
                ["Scenarios"] = "СЦЕНАРИИ БРОНИ",
                ["ScenarioSettingsHint"] =
                    "Четыре пары остатка Tank Armour сохраняются автоматически.",
                ["OpeningShot"] =
                    "Бесплатный выстрел за преимущество дальности",
                ["DuelRangeAdjustmentWarning"] =
                    "Выбрано {0:0.#} м, но одна из машин достаёт только до {1:0.#} м. Основной бой будет рассчитан с {1:0.#} м.",
                ["MassRangeAdjustmentWarning"] =
                    "В {0} из {1} боёв выбранные {2:0.#} м превышают дальность одного из участников. Для основной фазы дистанция сократится индивидуально — минимум до {3:0.#} м.",
                ["MassSelectedRangeAdjustmentWarning"] =
                    "Орудия выбранной машины достают до {0:0.#} м при выбранных {1:0.#} м. Для основной фазы дистанция скорректируется в {2} из {3} боёв — минимум до {4:0.#} м.",
                ["RunSimulation"] = "ЗАПУСТИТЬ РАСЧЁТ",
                ["RunMassSimulation"] = "ЗАПУСТИТЬ МАССОВЫЙ РАСЧЁТ",
                ["ExportCsv"] = "ЭКСПОРТ CSV",
                ["ReadyForResearch"] = "ГОТОВО К ИССЛЕДОВАНИЮ",
                ["EmptyStateTitle"] =
                    "Выберите машины и вооружение, задайте параметры и запустите расчёт.",
                ["EmptyStateDescription"] =
                    "Здесь появятся вероятность победы, длительность боя, количество выстрелов и пробитий.",
                ["SimulationResult"] = "РЕЗУЛЬТАТ МОДЕЛИРОВАНИЯ",
                ["MassSetup"] = "МАССОВОЕ СРАВНЕНИЕ",
                ["MassSubjectFaction"] = "Фракция исследуемой машины",
                ["MassOpponentRoster"] = "Состав противников",
                ["MassSelectedTank"] = "Исследуемая машина",
                ["MassOpponentCount"] = "Будет проверено противников: {0}",
                ["MassOpponentAmmoRestriction"] =
                    "Противники используют только танковые боеприпасы. Машины без подходящего боеприпаса остаются без выстрела.",
                ["MassOpponentAllWeapons"] =
                    "Бронемашины используют всё штатное вооружение, включая пулемёты и лёгкие орудия.",
                ["NoFixedWeapons"] =
                    "У базовой машины нет штатного вооружения. Она участвует в расчёте как невооружённая.",
                ["MassReady"] = "ГОТОВО К МАССОВОМУ ИССЛЕДОВАНИЮ",
                ["MassEmptyTitle"] =
                    "Выберите одну машину и состав противников, затем запустите массовый расчёт.",
                ["MassEmptyDescription"] =
                    "Здесь появится рейтинг выбранной машины против каждого соперника по четырём сценариям брони.",
                ["MassResult"] = "РЕЗУЛЬТАТ МАССОВОГО СРАВНЕНИЯ",
                ["MassHeaderTitle"] = "{0} против {1} соперников",
                ["MassAverageVictory"] = "СРЕДНЯЯ ПОБЕДА",
                ["MassOpponentsTested"] = "ПРОТИВНИКОВ",
                ["MassTotalBattles"] = "ВСЕГО БОЁВ",
                ["MassSubjectVictory"] = "Выбранная машина",
                ["MassOpponentVictory"] = "Противник",
                ["MassDrawsDisplay"] =
                    "Взаимное {0:0.00}% · тайм-аут {1:0.00}%",
                ["Against"] = "  против  ",
                ["RunsCalculationPrefix"] = " прогонов на сценарий · расчёт ",
                ["WardenVictory"] = "ПОБЕДА WARDEN",
                ["ColonialVictory"] = "ПОБЕДА COLONIAL",
                ["MutualDestruction"] = "ВЗАИМНОЕ",
                ["AverageTime"] = "СРЕДНЕЕ ВРЕМЯ",
                ["ScenarioComparison"] = "СРАВНЕНИЕ СЦЕНАРИЕВ",
                ["DetailedStatistics"] = "ПОДРОБНАЯ СТАТИСТИКА",
                ["Scenario"] = "Сценарий",
                ["MutualShort"] = "Взаимное",
                ["Time"] = "Время",
                ["Shots"] = "Выстрелы",
                ["Penetrations"] = "Пробития",
                ["ModelLimitations"] =
                    "Tremola взрывается через 4 секунды. Модель пока не учитывает модули, движение, развёртывание артиллерии и горение. Огнемётные машины могут давать тайм-аут.",
                ["LocalCalculation"] =
                    "Локальный расчёт · данные не отправляются в сеть",
                ["StatusReady"] = "Готов к расчёту",
                ["StatusParametersChanged"] =
                    "Параметры изменены — запустите расчёт",
                ["StatusCalculating"] = "Расчёт: {0:N0} боёв…",
                ["StatusCompleted"] = "Готово: {0:N0} боёв",
                ["StatusCsvSaved"] = "CSV сохранён: {0}",
                ["StatusSettingsFailed"] = "Настройки не сохранены: {0}",
                ["StatusLanguageChanged"] = "Язык интерфейса изменён",
                ["ErrorSelectTanks"] = "Выберите обе машины.",
                ["ErrorSelectWeapons"] =
                    "У каждой вооружённой машины должно быть выбрано хотя бы одно орудие.",
                ["ErrorSelectMassTank"] = "Выберите исследуемую машину.",
                ["ErrorSelectMassWeapons"] =
                    "Выберите хотя бы одно орудие исследуемой машины.",
                ["ErrorNoMassOpponents"] =
                    "В выбранном составе нет противников.",
                ["ErrorIterations"] =
                    "Количество прогонов должно быть больше нуля.",
                ["ErrorRunBeforeExport"] = "Сначала запустите симуляцию.",
                ["ErrorRunTitle"] = "Не удалось запустить симуляцию",
                ["ErrorExportTitle"] = "Не удалось сохранить CSV",
                ["SaveDialogTitle"] = "Сохранить статистику",
                ["CsvFilter"] = "CSV (*.csv)|*.csv",
                ["TankNotSelected"] = "Машина не выбрана",
                ["Armour"] = "брони",
                ["PenetrationChance"] = "пробития",
                ["Magazine"] = "магазин",
                ["ArmourCaption"] = "Остаток брони W {0:0}% / C {1:0}%",
                ["ScenarioBoth"] = "Оба танка: {0}% брони",
                ["ScenarioSplit"] =
                    "Warden: {0}%, Colonial: {1}% брони",
                ["SecondsSuffix"] = " с",
                ["TankClassAssaultTank"] = "Штурмовой танк",
                ["TankClassBattleTank"] = "Боевой танк",
                ["TankClassCruiserTank"] = "Крейсерский танк",
                ["TankClassDestroyerTank"] = "Истребитель танков",
                ["TankClassLightInfantryTank"] = "Лёгкий пехотный танк",
                ["TankClassLightTank"] = "Лёгкий танк",
                ["TankClassScoutTank"] = "Разведывательный танк",
                ["TankClassSiegeTank"] = "Осадный танк",
                ["TankClassSuperTank"] = "Супертанк",
                ["ArmouredFightingVehicleClassArmouredCar"] =
                    "Бронеавтомобиль",
                ["ArmouredFightingVehicleClassArmouredRocketPlatform"] =
                    "Бронированная ракетная платформа",
                ["ArmouredFightingVehicleClassTankette"] = "Танкетка",
                ["ArmouredFightingVehicleClassLandingApc"] =
                    "Десантный БТР",
                ["ArmouredFightingVehicleClassHalfTrack"] =
                    "Полугусеничная машина"
            },
            ["en"] = new Dictionary<string, string>
            {
                ["AppTitle"] = "Foxhole Combat Lab",
                ["HeaderProduct"] = "COMBAT LAB",
                ["HeaderSubtitle"] = "Armoured vehicle research simulator",
                ["GameDataVersion"] = $"GAME DATA {GameData.Version}",
                ["LanguageLabel"] = "LANGUAGE",
                ["ResearchModeLabel"] = "MODE",
                ["DuelMode"] = "1 × 1 duel",
                ["MassComparisonMode"] = "Mass comparison",
                ["BattlePair"] = "COMBAT PAIR",
                ["VehicleRoster"] = "VEHICLE ROSTER",
                ["MainBattleTanks"] = "Main battle tanks",
                ["BattleAndSuperTanks"] = "Battle Tanks and Super Tanks",
                ["AllVehicles"] = "All tanks",
                ["ArmouredFightingVehicles"] =
                    "Armoured Fighting Vehicles",
                ["VehicleRosterSummary"] =
                    "Available: Warden — {0}, Colonial — {1}",
                ["Warden"] = "Warden",
                ["Colonial"] = "Colonial",
                ["SimulationParameters"] = "SIMULATION PARAMETERS",
                ["RunsPerScenario"] = "Runs per scenario",
                ["DistancePrefix"] = "Distance: ",
                ["MetresSuffix"] = " m",
                ["AnglePrefix"] = "Random angle bonus: 0–",
                ["PercentagePointsSuffix"] = " p.p.",
                ["Scenarios"] = "ARMOUR SCENARIOS",
                ["ScenarioSettingsHint"] =
                    "Four remaining Tank Armour pairs are saved automatically.",
                ["OpeningShot"] = "Free opening shot for a range advantage",
                ["DuelRangeAdjustmentWarning"] =
                    "The selected distance is {0:0.#} m, but one vehicle reaches only {1:0.#} m. The main fight is calculated at {1:0.#} m.",
                ["MassRangeAdjustmentWarning"] =
                    "In {0} of {1} fights, the selected {2:0.#} m exceeds one participant's range. The main phase closes per matchup — as low as {3:0.#} m.",
                ["MassSelectedRangeAdjustmentWarning"] =
                    "The selected vehicle reaches {0:0.#} m at a chosen distance of {1:0.#} m. The main phase adjusts distance in {2} of {3} fights — as low as {4:0.#} m.",
                ["RunSimulation"] = "RUN SIMULATION",
                ["RunMassSimulation"] = "RUN MASS COMPARISON",
                ["ExportCsv"] = "EXPORT CSV",
                ["ReadyForResearch"] = "READY FOR RESEARCH",
                ["EmptyStateTitle"] =
                    "Choose vehicles and weapons, set the parameters, and run the simulation.",
                ["EmptyStateDescription"] =
                    "Win probability, battle duration, shots, and penetrations will appear here.",
                ["SimulationResult"] = "SIMULATION RESULT",
                ["MassSetup"] = "MASS COMPARISON",
                ["MassSubjectFaction"] = "Subject vehicle faction",
                ["MassOpponentRoster"] = "Opponent roster",
                ["MassSelectedTank"] = "Subject vehicle",
                ["MassOpponentCount"] = "Opponents to test: {0}",
                ["MassOpponentAmmoRestriction"] =
                    "Opponents use armoured-combat ammunition only. Vehicles without eligible ammunition remain unable to fire.",
                ["MassOpponentAllWeapons"] =
                    "Armoured vehicles use all fixed weapons, including machine guns and light armament.",
                ["NoFixedWeapons"] =
                    "The base vehicle has no fixed weapon. It enters the simulation unarmed.",
                ["MassReady"] = "READY FOR MASS RESEARCH",
                ["MassEmptyTitle"] =
                    "Choose one vehicle and an opponent roster, then run the mass comparison.",
                ["MassEmptyDescription"] =
                    "A ranked comparison against every opponent across four armour scenarios will appear here.",
                ["MassResult"] = "MASS COMPARISON RESULT",
                ["MassHeaderTitle"] = "{0} versus {1} opponents",
                ["MassAverageVictory"] = "AVERAGE WIN RATE",
                ["MassOpponentsTested"] = "OPPONENTS",
                ["MassTotalBattles"] = "TOTAL BATTLES",
                ["MassSubjectVictory"] = "Subject vehicle",
                ["MassOpponentVictory"] = "Opponent",
                ["MassDrawsDisplay"] =
                    "Mutual {0:0.00}% · timeout {1:0.00}%",
                ["Against"] = "  versus  ",
                ["RunsCalculationPrefix"] = " runs per scenario · calculated in ",
                ["WardenVictory"] = "WARDEN VICTORY",
                ["ColonialVictory"] = "COLONIAL VICTORY",
                ["MutualDestruction"] = "MUTUAL",
                ["AverageTime"] = "AVERAGE TIME",
                ["ScenarioComparison"] = "SCENARIO COMPARISON",
                ["DetailedStatistics"] = "DETAILED STATISTICS",
                ["Scenario"] = "Scenario",
                ["MutualShort"] = "Mutual",
                ["Time"] = "Time",
                ["Shots"] = "Shots",
                ["Penetrations"] = "Penetrations",
                ["ModelLimitations"] =
                    "Tremola detonates after four seconds. The model omits subsystems, movement, artillery deployment, and burning. Flame-only vehicles may time out.",
                ["LocalCalculation"] =
                    "Local calculation · no data is sent over the network",
                ["StatusReady"] = "Ready to calculate",
                ["StatusParametersChanged"] =
                    "Parameters changed — run the simulation",
                ["StatusCalculating"] = "Calculating {0:N0} battles…",
                ["StatusCompleted"] = "Complete: {0:N0} battles",
                ["StatusCsvSaved"] = "CSV saved: {0}",
                ["StatusSettingsFailed"] = "Settings were not saved: {0}",
                ["StatusLanguageChanged"] = "Interface language changed",
                ["ErrorSelectTanks"] = "Select both vehicles.",
                ["ErrorSelectWeapons"] =
                    "Select at least one weapon for each armed vehicle.",
                ["ErrorSelectMassTank"] = "Select a subject vehicle.",
                ["ErrorSelectMassWeapons"] =
                    "Select at least one weapon for the subject vehicle.",
                ["ErrorNoMassOpponents"] =
                    "The selected roster contains no opponents.",
                ["ErrorIterations"] = "The number of runs must be greater than zero.",
                ["ErrorRunBeforeExport"] = "Run a simulation first.",
                ["ErrorRunTitle"] = "Unable to run the simulation",
                ["ErrorExportTitle"] = "Unable to save the CSV",
                ["SaveDialogTitle"] = "Save statistics",
                ["CsvFilter"] = "CSV (*.csv)|*.csv",
                ["TankNotSelected"] = "No vehicle selected",
                ["Armour"] = "armour",
                ["PenetrationChance"] = "penetration",
                ["Magazine"] = "magazine",
                ["ArmourCaption"] = "Armour remaining W {0:0}% / C {1:0}%",
                ["ScenarioBoth"] = "Both tanks: {0}% armour",
                ["ScenarioSplit"] =
                    "Warden: {0}%, Colonial: {1}% armour",
                ["SecondsSuffix"] = " s",
                ["TankClassAssaultTank"] = "Assault Tank",
                ["TankClassBattleTank"] = "Battle Tank",
                ["TankClassCruiserTank"] = "Cruiser Tank",
                ["TankClassDestroyerTank"] = "Destroyer Tank",
                ["TankClassLightInfantryTank"] = "Light Infantry Tank",
                ["TankClassLightTank"] = "Light Tank",
                ["TankClassScoutTank"] = "Scout Tank",
                ["TankClassSiegeTank"] = "Siege Tank",
                ["TankClassSuperTank"] = "Super Tank",
                ["ArmouredFightingVehicleClassArmouredCar"] =
                    "Armoured Car",
                ["ArmouredFightingVehicleClassArmouredRocketPlatform"] =
                    "Armoured Rocket Platform",
                ["ArmouredFightingVehicleClassTankette"] = "Tankette",
                ["ArmouredFightingVehicleClassLandingApc"] = "Landing APC",
                ["ArmouredFightingVehicleClassHalfTrack"] = "Half-Track"
            },
            ["zh-Hans"] = new Dictionary<string, string>
            {
                ["AppTitle"] = "Foxhole 战斗实验室",
                ["HeaderProduct"] = "战斗实验室",
                ["HeaderSubtitle"] = "装甲车辆研究模拟器",
                ["GameDataVersion"] = $"游戏数据 {GameData.Version}",
                ["LanguageLabel"] = "语言",
                ["ResearchModeLabel"] = "模式",
                ["DuelMode"] = "1 对 1 决斗",
                ["MassComparisonMode"] = "批量比较",
                ["BattlePair"] = "对战车辆",
                ["VehicleRoster"] = "车辆范围",
                ["MainBattleTanks"] = "主战坦克",
                ["BattleAndSuperTanks"] = "战斗坦克与超级坦克",
                ["AllVehicles"] = "全部坦克",
                ["ArmouredFightingVehicles"] =
                    "Armoured Fighting Vehicles",
                ["VehicleRosterSummary"] =
                    "可用：Warden — {0}，Colonial — {1}",
                ["Warden"] = "Warden",
                ["Colonial"] = "Colonial",
                ["SimulationParameters"] = "模拟参数",
                ["RunsPerScenario"] = "每个场景运行次数",
                ["DistancePrefix"] = "距离：",
                ["MetresSuffix"] = " 米",
                ["AnglePrefix"] = "随机角度加成：0–",
                ["PercentagePointsSuffix"] = " 个百分点",
                ["Scenarios"] = "装甲场景",
                ["ScenarioSettingsHint"] =
                    "四组剩余 Tank Armour 百分比会自动保存。",
                ["OpeningShot"] = "射程优势提供一次免费首发射击",
                ["DuelRangeAdjustmentWarning"] =
                    "已选择 {0:0.#} 米，但其中一辆载具的射程只有 {1:0.#} 米。主要战斗将按 {1:0.#} 米计算。",
                ["MassRangeAdjustmentWarning"] =
                    "在 {1} 场战斗中的 {0} 场，所选 {2:0.#} 米超出一方射程。主要阶段会按各场分别缩短距离，最低至 {3:0.#} 米。",
                ["MassSelectedRangeAdjustmentWarning"] =
                    "所选载具射程为 {0:0.#} 米，当前距离为 {1:0.#} 米。主要阶段将在 {3} 场中的 {2} 场调整距离，最低至 {4:0.#} 米。",
                ["RunSimulation"] = "开始模拟",
                ["RunMassSimulation"] = "开始批量比较",
                ["ExportCsv"] = "导出 CSV",
                ["ReadyForResearch"] = "准备开始研究",
                ["EmptyStateTitle"] =
                    "选择载具和武器，设置参数，然后开始模拟。",
                ["EmptyStateDescription"] =
                    "胜率、战斗时长、射击数和穿透数将在此显示。",
                ["SimulationResult"] = "模拟结果",
                ["MassSetup"] = "批量比较",
                ["MassSubjectFaction"] = "研究载具阵营",
                ["MassOpponentRoster"] = "对手范围",
                ["MassSelectedTank"] = "研究载具",
                ["MassOpponentCount"] = "将测试对手：{0}",
                ["MassOpponentAmmoRestriction"] =
                    "对手仅使用装甲战斗弹药。没有符合条件弹药的载具将无法开火。",
                ["MassOpponentAllWeapons"] =
                    "装甲战斗载具使用全部固定武器，包括机枪和轻型武器。",
                ["NoFixedWeapons"] =
                    "基础载具没有固定武器，将以无武装状态参加模拟。",
                ["MassReady"] = "准备批量研究",
                ["MassEmptyTitle"] =
                    "选择一辆载具和对手范围，然后开始批量比较。",
                ["MassEmptyDescription"] =
                    "此处将显示该载具在四种装甲场景下对战每个对手的排名。",
                ["MassResult"] = "批量比较结果",
                ["MassHeaderTitle"] = "{0} 对战 {1} 个对手",
                ["MassAverageVictory"] = "平均胜率",
                ["MassOpponentsTested"] = "对手数量",
                ["MassTotalBattles"] = "总战斗数",
                ["MassSubjectVictory"] = "研究载具",
                ["MassOpponentVictory"] = "对手",
                ["MassDrawsDisplay"] =
                    "同归于尽 {0:0.00}% · 超时 {1:0.00}%",
                ["Against"] = "  对战  ",
                ["RunsCalculationPrefix"] = " 次/场景 · 计算耗时 ",
                ["WardenVictory"] = "WARDEN 胜率",
                ["ColonialVictory"] = "COLONIAL 胜率",
                ["MutualDestruction"] = "同归于尽",
                ["AverageTime"] = "平均时间",
                ["ScenarioComparison"] = "场景比较",
                ["DetailedStatistics"] = "详细统计",
                ["Scenario"] = "场景",
                ["MutualShort"] = "同归于尽",
                ["Time"] = "时间",
                ["Shots"] = "射击",
                ["Penetrations"] = "穿透",
                ["ModelLimitations"] =
                    "Tremola 在四秒后爆炸。模型暂未包含子系统、移动、火炮部署及燃烧。仅装备喷火器的车辆可能超时。",
                ["LocalCalculation"] = "本地计算 · 不会通过网络发送数据",
                ["StatusReady"] = "准备计算",
                ["StatusParametersChanged"] = "参数已更改——请重新开始模拟",
                ["StatusCalculating"] = "正在计算 {0:N0} 场战斗…",
                ["StatusCompleted"] = "完成：{0:N0} 场战斗",
                ["StatusCsvSaved"] = "CSV 已保存：{0}",
                ["StatusSettingsFailed"] = "设置未保存：{0}",
                ["StatusLanguageChanged"] = "界面语言已更改",
                ["ErrorSelectTanks"] = "请选择双方载具。",
                ["ErrorSelectWeapons"] = "每辆有武装的载具至少选择一种武器。",
                ["ErrorSelectMassTank"] = "请选择研究载具。",
                ["ErrorSelectMassWeapons"] = "请为研究载具至少选择一种武器。",
                ["ErrorNoMassOpponents"] = "所选范围内没有对手。",
                ["ErrorIterations"] = "运行次数必须大于零。",
                ["ErrorRunBeforeExport"] = "请先运行模拟。",
                ["ErrorRunTitle"] = "无法运行模拟",
                ["ErrorExportTitle"] = "无法保存 CSV",
                ["SaveDialogTitle"] = "保存统计数据",
                ["CsvFilter"] = "CSV (*.csv)|*.csv",
                ["TankNotSelected"] = "未选择载具",
                ["Armour"] = "装甲",
                ["PenetrationChance"] = "穿透率",
                ["Magazine"] = "弹匣",
                ["ArmourCaption"] = "剩余装甲 W {0:0}% / C {1:0}%",
                ["ScenarioBoth"] = "双方坦克：{0}% 装甲",
                ["ScenarioSplit"] =
                    "Warden：{0}%，Colonial：{1}% 装甲",
                ["SecondsSuffix"] = " 秒",
                ["TankClassAssaultTank"] = "突击坦克",
                ["TankClassBattleTank"] = "战斗坦克",
                ["TankClassCruiserTank"] = "巡洋坦克",
                ["TankClassDestroyerTank"] = "坦克歼击车",
                ["TankClassLightInfantryTank"] = "轻型步兵坦克",
                ["TankClassLightTank"] = "轻型坦克",
                ["TankClassScoutTank"] = "侦察坦克",
                ["TankClassSiegeTank"] = "攻城坦克",
                ["TankClassSuperTank"] = "超级坦克",
                ["ArmouredFightingVehicleClassArmouredCar"] = "装甲车",
                ["ArmouredFightingVehicleClassArmouredRocketPlatform"] =
                    "装甲火箭平台",
                ["ArmouredFightingVehicleClassTankette"] = "超轻型坦克",
                ["ArmouredFightingVehicleClassLandingApc"] =
                    "登陆装甲运兵车",
                ["ArmouredFightingVehicleClassHalfTrack"] = "半履带车"
            }
        };

    public static IReadOnlyList<LanguageOption> Languages { get; } =
    [
        new LanguageOption("ru", "Русский"),
        new LanguageOption("en", "English"),
        new LanguageOption("zh-Hans", "简体中文")
    ];

    public static string CurrentLanguageCode { get; private set; } = "ru";

    public static bool IsSupported(string? code) =>
        code is not null && Translations.ContainsKey(code);

    public static void ApplyLanguage(string? code)
    {
        var normalizedCode = IsSupported(code) ? code! : "ru";
        CurrentLanguageCode = normalizedCode;

        var cultureName = normalizedCode switch
        {
            "en" => "en-US",
            "zh-Hans" => "zh-CN",
            _ => "ru-RU"
        };
        var culture = CultureInfo.GetCultureInfo(cultureName);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;

        if (Application.Current is null)
        {
            return;
        }

        foreach (var (key, value) in Translations[normalizedCode])
        {
            Application.Current.Resources[key] = value;
        }

        foreach (var (key, value) in WikiLocalization.GetTranslations(
                     normalizedCode))
        {
            Application.Current.Resources[key] = value;
        }
    }

    public static string Get(string key)
    {
        if (Translations[CurrentLanguageCode].TryGetValue(key, out var value))
        {
            return value;
        }

        if (WikiLocalization.TryGet(CurrentLanguageCode, key, out var wikiValue))
        {
            return wikiValue;
        }

        return Translations["ru"].TryGetValue(key, out var fallback)
            ? fallback
            : key;
    }

    public static string Format(string key, params object[] arguments) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), arguments);

    public static string FormatArmourScenario(int warden, int colonial) =>
        warden == colonial
            ? Format("ScenarioBoth", warden)
            : Format("ScenarioSplit", warden, colonial);
}
