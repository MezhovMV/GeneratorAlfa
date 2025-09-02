using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.IO;

namespace UniverseGenerator.Modal { 
        

        //------------------------------- ENUM CLASSES---------------------------------------------

        public enum BuildingMode
        {
            All,
            StartCastle,
            NeutralCastle
        }

        public enum BuildingType
        {
            T1,
            T1G,
            T2,
            T2G,
            T3,
            T3G,
            T4,
            T4G,
            T5,
            T5G,
            T6,
            T6G,
            T7,
            T7G,
            Tavern,
            Forge,
            Market1,
            Market2,
            GM1,
            GM2,
            GM3,
            GM4,
            GM5,
            Fort1,
            Fort2,
            Fort3,
            Gold1,
            Gold2,
            Gold3,
            Gold4,
            Asha,
            HavenTrainingGrounds,
            HavenHeroesMonument,
            HavenStables,
            HavenFarms,
            InfernoHellGates,
            InfernoDemonsGrow,
            InfernoHallOfHorror,
            InfernoSacrificialPit,
            NecromancyAmplifier,
            NecromancyUnholyTemple,
            NecromancyGraves,
            NecromancyDragonTombstone,
            PreserveAvengerGuild,
            PreserveAvengerBrotherhood,
            PreserveMysticPond,
            PreserveSparklingFountain,
            PreserveBloomingGrove,
            PreserveTreantSamplings,
            DungeonAltarOfElements,
            DungeonAltarOfPrimalChaos,
            DungeonRitualPit,
            DungeonTradePost,
            DungeonHallOfIntrigue,
            AcademyLibrary,
            AcademyArcaneForge,
            AcademyArtifactMerchant,
            AcademyTreasureCave,
            FortressRunicShrine1,
            FortressRunicShrine2,
            FortressRunicShrine3,
            FortressArena,
            FortressGuardPost,
            FortressStoneworks,
            FortressRunicAcademy,
            StrongholdHallOfTrial,
            StrongholdHallOfMastership,
            StrongholdHallOfMight,
            StrongholdGarbagePile,
            StrongholdTravellerShelter,
            StrongholdPileOfOurFoes,
            StrongholdSlaveMarket

        }

        public enum ArtifactType
        {
            None,
            SwordOfRuins,
            DwarfKingAxe,
            WandOfSpell,
            UnicornBow,
            TitansTrident,
            StaffOfTheUnderworld,
            Shackles,
            FourLeafClover,
            IceShield,
            Sextant,
            CrownOfLion,
            CrownOfManyEyes,
            ArmorOfForgottenHero,
            BreastplateOfPower,
            PedantOfMastery,
            NecklaceOfLion,
            NecklaceOfBloodyClaw,
            EvercoldIcycle,
            NecklaceOfVictory,
            RingOfLightningProtection,
            RingOfVitality,
            RingOfHaste,
            NightmarishRing,
            BootsOfSwiftJourney,
            GoldenHorseshoe,
            BootsOfOpenRoad,
            BootsOfMagicDefence,
            EndlessSackOfGold,
            EndlessBagOfGold,
            CapeOfLion,
            PhoenixFeatherCape,
            CloakOfMourning,
            TurbanOfEnlightenment,
            ChainMailOfEnlightenment,
            DragonScaleArmor,
            DragonScaleShield,
            DragonBoneGraves,
            DragonWingMantle,
            DragonTeethNecklace,
            DragonTalonCrown,
            DragonEyeRing,
            DragonFlameTongue,
            RobeOfSarIssa,
            StaffOfSarIssa,
            CrownOfSarIssa,
            RingOfSarIssa,
            DwarvenKingCuirass,
            DwarvenKingGreaves,
            DwarvenKingHelmet,
            DwarvenKingShield,
            ScrollOfSpell,
            NecromancerHelm,
            ArmorOfValor,
            WindstriderBoots,
            Moonblade,
            RingOfCelerity,
            ElementalWaistband,
            EmeraldSlippers,
            CloakOfSylanna,
            CursedWaistband,
            TunicOfFlesh,
            RingOfCaution,
            HelmOfChaos,
            PendantOfConflux,
            SandalsOfBlessed,
            SandroCloak,
            NecromancerRing,
            NecromancerAmulet,
            OgreClub,
            OgreShield,
            TomeOfChaos,
            TomeOfLight,
            TomeOfDark,
            TomeOfSummon,
            BeginnerMagicStick,
            RunicAxe,
            RunicHarness,
            SkullOfMarkal,
            BearhideWraps,
            DwarvenHammer,
            RuneOfFlame,
            TarotDesk,
            CrownOfLeadership,
            MaskOfDoppelganger,
            EdgeOfBalance,
            RingOfMachines,
            HornOfPlenty,
            RingOfUnsummon,
            BookOfPower,
            TreebornQuiver,
            RingOfSilence

        }

        public enum HeroType
        {
            NotSelected,
            Brand,
            Bersy,
            Egil,
            Ottar,
            Una,
            Ingvar,
            Skeggy,
            Vegeyr,
            Metlirn,
            Diraya,
            Gillion,
            Ossir,
            Nadaur,
            Elleshar,
            Linaas,
            Itil,
            Hero1,
            Hero2,
            Hero3,
            Hero4,
            Hero5,
            Hero6,
            Hero7,
            Hero8,
            Hero9,
            Orrin,
            Nathaniel,
            Ving,
            Sarge,
            Mardigo,
            Maeve,
            Brem,
            Christian,
            Efion,
            Deleb,
            Calid,
            Grok,
            Oddrema,
            Marder,
            Jazaz,
            Nymus,
            Eruina,
            Menel,
            Dalom,
            Inagost,
            Ferigl,
            Ohtarig,
            Almegir,
            Urunir,
            Faiz,
            Tan,
            Havez,
            Sufi,
            Razzak,
            Nur,
            Astral,
            Isher,
            Nemor,
            Gles,
            Tamika,
            Muscip,
            Straker,
            Effig,
            Pelt,
            Aberrar
        }

        public enum SpellType
        {
            None,
            MagicArrow,
            MagicFist,
            LightningBolt,
            IceBolt,
            Fireball,
            FrostRing,
            ChainLightning,
            MeteorShower,
            Implosion,
            Armageddon,
            Curse,
            Slow,
            DisruptingRay,
            Plague,
            Weakness,
            Forgetfullness,
            Berserk,
            Blind,
            Hypnotize,
            UnholyWord,
            Bless,
            Haste,
            Stoneskin,
            Dispel,
            Bloodlust,
            DeflectArrows,
            Antimagic,
            Teleport,
            CelestialShield,
            HolyWord,
            LandMine,
            WaspSwarm,
            Phantom,
            Earthquake,
            AnimateDead,
            SummonElementals,
            Resurrect,
            SummonBoat,
            DimensionDoor,
            TownPortal,
            SummonCreatures,
            ConjurePhoenix,
            Firewall,
            StoneSpikes,
            Sorrow,
            Vampirism,
            DeepFreeze,
            Regeneration,
            DivineVengeance,
            ArcaneCrystal,
            SummonHive,
            BladeBarrier,
            SummonAirElementals,
            SummonEarthElementals,
            SummonFireElementals,
            SummonWaterElementals
        }

        public enum TerrainType
        {
            Null,
            FirstPlayer,
            SecondPlayer,
            Terrain1,
            Terrain2,
            Terrain3,
            Terrain4,
            Terrain5,
            Terrain6
        }

        public enum BuildingTextureConfig
        {
            Null,
            DefaultDwellingByTerrain,
            DefaultDwellingByCreature,
            NeutralCreatureBuilding,
            TowerByCreature,
            TowerByTerrain,
            TowerGates,
            RunicChest,
            DwarvenCareer,
            WoodShelter,
            OreShelter,
            RandomChest,
            ArtsChest,
            GoldChest,
            ExpChest,
            ResourceChest,
            SpellsChest,
            PandoraBox,
            Random
        }



        //--------------------------------------SCRIPT SUPPORT CLASSES---------------------------------------------------

        public class CastleCaptureModelClass
        {
            public int CoordinateX { get; set; } = 0;
            public int CoordinateY { get; set; } = 0;
            public int? SearchRadius { get; set; } = 10;
            public int EventTimer { get; set; } = 1;
            public bool? DisableFortifications { get; set; } = true;
            public bool IsForcedFinalBattle { get; set; } = false;
        }

        public class ResourcesModel
        {
            public int Wood { get; set; } = 0;
            public int Ore { get; set; } = 0;
            public int Mercury { get; set; } = 0;
            public int Sulfur { get; set; } = 0;

            public int Gem { get; set; } = 0;
            public int Crystal { get; set; } = 0;
            public int Gold { get; set; } = 0;
        }


        public class GMRebuildModelClass
        {
            public int MinimalGMLevel { get; set; } = 1;
            public int MinimalWarCriesLeveL { get; set; } = 1;
            public ResourcesModel? RebuildCost { get; set; }
        }

        public class GloballyDisabledBuildingsModelClass
        {
            public List<BuildingType>? Buildings { get; set; }
        }

        public class ForcedFinalBattleModelClass
        {
            public int Week { get; set; } = 1;
            public int Day { get; set; } = 1;
        }

        public class AdditionalStartCastleClass
        {
            public int StartCoordinateX { get; set; } = 0;
            public int StartCoordinateY { get; set; } = 0;
            public int SearchRadius { get; set; } = 10;
            public int TargetCoordinateX { get; set; } = 0;
            public int TargetCoordinateY { get; set; } = 0;
            public int TargetRadius { get; set; } = 10;

        }

        //--------------------------------------TERRAIN CONFIG SUPPORT CLASSES----------------------------------------------------------

        public class TerrainBuildingsConfigClass // Additional class to create new building
        {
            public bool? ClearBuildings { get; set; } = false;
            public List<string>? BuildingsToDelete { get; set; }
            public List<int>? BuildingsToAdd { get; set; }
            public bool? AddCreatureBanksPool { get; set; } = false;

        }

        //-----------------------------------------ZONE SUPPORT CLASSES---------------------------------------------------------------------
        public class IntValueConfig
        {
            public int? MinValue { get; set; }
            public int? MaxValue { get; set; }
        }

        public class ResourcesConfig
        {
            public IntValueConfig? Wood { get; set; }
            public IntValueConfig? Ore { get; set; }
            public IntValueConfig? Mercury { get; set; }
            public IntValueConfig? Crystals { get; set; }
            public IntValueConfig? Sulfur { get; set; }
            public IntValueConfig? Gems { get; set; }
            public IntValueConfig? Gold { get; set; }
        }

        public class CreatureModifier
        {
            public int Tier { get; set; } = 1;
            public double? CostMultiplier { get; set; }
            public double? ResourcesMultiplier { get; set; }
            public double? GrowMultiplier { get; set; }

        }

        public class CreatureTierReplacement
        {
            public int Tier { get; set; } = 1;
            public List<string>? CreatureIds { get; set; }
        }

        public class CreaturesConfiguration
        {
            public IntValueConfig? ReplacementsCount { get; set; }
            public bool? TerrainFaction { get; set; }
            public bool? NonPlayersFactions { get; set; }
            public bool? NoGrades { get; set; }
            public bool? Grades { get; set; }
            public bool? Neutrals { get; set; }
            public double? BaseCostMultiplier { get; set; }
            public double? BaseResourcesMultiplier { get; set; }
            public double? BaseGrowMultiplier { get; set; }
            public CreatureModifier? CreatureModifier { get; set; }
            public List<CreatureTierReplacement>? CreatureTierReplacements { get; set; }
            public bool? NonUniqueReplacements { get; set; }
        }

        public class RandomDwellingConfig
        {
            public int MinCount { get; set; } = 0;
            public int MaxCount { get; set; } = 0;
            public int? MinTiersCount { get; set; } = 7;
            public int? MaxTiersCount { get; set; } = 7;
            public bool? UniformDistribution { get; set; }
            public List<int>? AllowedTiers { get; set; } = new List<int> { 1, 2, 3, 4, 5, 6, 7, };
            public int? MinCountPerTiert { get; set; }
            public int? MaxCountPerTiert { get; set; }

        }

        public class DwellingValue
        {
            public int? T1 { get; set; }
            public int? T2 { get; set; }
            public int? T3 { get; set; }
            public int? T4 { get; set; }
            public int? T5 { get; set; }
            public int? T6 { get; set; }
            public int? T7 { get; set; }
        }

        public class StaticDwellingConfigs
        {
            public DwellingValue? DwellingValue { get; set; }
        }

        public class DwellingByPointsConfigDwellingPointsByFactionEntry
        {
            public string? Key { get; set; }
            public DwellingValue? Value { get; set; }
        }
        public class DwellingByPointsConfigMaxCountPerTierByFactionEntry
        {
            public string? Key { get; set; }
            public DwellingValue? Value { get; set; }
        }
        public class DwellingByPointsConfigMinCountPerTierByFactionEntry
        {
            public string? Key { get; set; }
            public DwellingValue? Value { get; set; }
        }

        public class DwellingByPointsConfig
        {
            public int PointsCount { get; set; } = 0;
            public DwellingValue? Value { get; set; }
            public DwellingByPointsConfigDwellingPointsByFactionEntry? DwellingPoints { get; set; }
            public int? MinTiersCount { get; set; }
            public int? MaxTiersCount { get; set; }
            public List<int>? AllowedTiers { get; set; } = new List<int> { 1, 2, 3, 4, 5, 6, 7, };
            public DwellingValue? MinCountPerTier { get; set; }
            public DwellingByPointsConfigMinCountPerTierByFactionEntry? MinCountPerTierByFaction { get; set; }
            public DwellingValue? MaxCountPerTier { get; set; }
            public DwellingByPointsConfigMaxCountPerTierByFactionEntry? MaxCountPerTierByFaction { get; set; }
        }

        public class DependantDwellingConfig
        {
            public int ZoneId { get; set; } = 1;
            public int MinCount { get; set; } = 0;
            public int MaxCount { get; set; } = 0;
            public DwellingValue? MinTiersCount { get; set; }
            public DwellingValue? MaxTiersCount { get; set; }
            public bool? UniformDistribution { get; set; }
            public DwellingValue? MinCountPerTier { get; set; }
            public DwellingValue? MaxCountPerTier { get; set; }
            public bool IsCopyMode { get; set; } = false;

        }

        public class DwellingGenerationConfig
        {
            public BuildingTextureConfig? BuildingTexture { get; set; }
            public CreaturesConfiguration? CreaturesConfiguration { get; set; }
            public RandomDwellingConfig? RandomDwellingConfig { get; set; }
            public StaticDwellingConfigs? StaticDwellingConfigs { get; set; }
            public DwellingByPointsConfig? DwellingByPointsConfig { get; set; }
            public DependantDwellingConfig? DependantDwellingConfig { get; set; }
        }
        //--------------------------------------------------------------------------------

        public class CustomBuildingConfig // Support class for ShopBuildingConfigs field
        {
            public int? Id { get; set; }
            public int? Value { get; set; }
            public int? GuardStrenght { get; set; }

            public string? XdbRef { get; set; }

        }

        public class ArmyMultiplier // Support class for ArmyMultipliers field
        {
            // Humans, Inferno, Necropolis, Elves, Liga, Mages, Dwarfs, Horde
            public double? Humans { get; set; } = 1.0;
            public double? Inferno { get; set; } = 1.0;
            public double? Necropolis { get; set; } = 1.0;
            public double? Elves { get; set; } = 1.0;
            public double? Liga { get; set; } = 1.0;
            public double? Mages { get; set; } = 1.0;
            public double? Dwarfs { get; set; } = 1.0;
            public double? Horde { get; set; } = 1.0;

        }

        public class Connection // Support class for Connections field
        {
            //      "SourceZoneIndex": 4, "DestZoneIndex": 5, "IsMain": true, "GuardStrenght": 40
            public int SourceZoneIndex { get; set; }
            public int DestZoneIndex { get; set; }
            public bool? IsMain { get; set; }
            public int GuardStrenght { get; set; }

        }

        public class GeneralDataClass // Support class for GeneralData field
        {
        //      TO DO  put default values Mine1LevelGuardLevel	Mine2LevelGuardLevel MineGoldGuardLevel
        public bool? DisableDwellingIcon { get; set; } = false;
            public int? Mine1LevelGuardLevel { get; set; }
            public int? Mine2LevelGuardLevel { get; set; }
            public int? MineGoldGuardLevel { get; set; }
        }

        public class ZoneRandomizationConfigClass // Support class for ZoneRandomizationConfig field
        {
            public List<int>? ZonesToSwap { get; set; }
            public bool? IsSymmetricalSwap { get; set; }
            public List<int>? ZonesToRandomize { get; set; }

        }

        public class EntitiesBanConfigClass  //  Support class for EntitiesBanconfig field
        {
            public List<HeroType>? BannedHeroes { get; set; }
            public List<SpellType>? BannedSpells { get; set; }
            public List<ArtifactType>? BannedArtifacts { get; set; }



        }
        public class StartBuildingConfigClass
        {
            public bool? ApplyAllTerrains { get; set; }
            public TerrainType? TerrainType { get; set; }
            public List<BuildingType>? Buildings { get; set; }
            public BuildingMode? BuildingMode { get; set; }
        } // Support class for StartBuildingConfigs field

        public class ScriptFeatureConfigClass // Support class for ScriptFeaturesConfig field
        {
            public CastleCaptureModelClass? CastleCaptureProps { get; set; }
            public CastleCaptureModelClass? GMRebuildProps { get; set; }
            public GloballyDisabledBuildingsModelClass? GloballyDisabledBuildingsProps { get; set; }
            public ForcedFinalBattleModelClass? ForcedFinalBattleProps { get; set; }
            public List<AdditionalStartCastleClass>? AdditionalStartCastles { get; set; }

        }


        public class TerrainCongigClass //  Support class for TerrainConfig field
        {
            public TerrainType? TerrainType { get; set; }
            public TerrainType? MirrorTerrainType { get; set; }
            public List<string>? BuildingsToDelete { get; set; }
            public List<int>? BuildingsToAdd { get; set; }
            public TerrainBuildingsConfigClass? NewLuckMoraleBuildings { get; set; }
            public TerrainBuildingsConfigClass? NewShopBuildings { get; set; }
            public TerrainBuildingsConfigClass? NewResourceGivers { get; set; }
            public TerrainBuildingsConfigClass? NewUpgradeBuildings { get; set; }
            public TerrainBuildingsConfigClass? NewShrines { get; set; }
            public TerrainBuildingsConfigClass? NewTreasuryBuildings { get; set; }
            public TerrainBuildingsConfigClass? NewBuffBuildings { get; set; }


        }

        public class Zone // Support class for Zones field
        {
            public int? ZoneId { get; set; }
            public TerrainType? TerrainType { get; set; }
            public int? MirrorZoneId { get; set; }
            public DwellingGenerationConfig? DwellingGenerationConfig { get; set; }
            public ResourcesConfig? MineGenerationConfig { get; set; }
            public IntValueConfig? AbandonedMines { get; set; }
            public IntValueConfig? UpgBuildingsDensity { get; set; }
            public IntValueConfig? TreasureDensity { get; set; }
            public IntValueConfig? TreasureChestDensity { get; set; }
            public IntValueConfig? Prisons { get; set; }
            public IntValueConfig? TownGuardStrenght { get; set; }
            public IntValueConfig? ShopPoints { get; set; }
            public IntValueConfig? ShrinePoints { get; set; }
            public IntValueConfig? LuckMoralBuildingsDensity { get; set; }
            public IntValueConfig? ResourceBuildingsDensity { get; set; }
            public IntValueConfig? TreasureBuildingPoints { get; set; }
            public IntValueConfig? TreasureBlocksTotalValue { get; set; }
            public IntValueConfig? DenOfThieves { get; set; }
            public IntValueConfig? RedwoodObservatoryDensity { get; set; }
            public IntValueConfig? Size { get; set; }
            public bool? Town { get; set; }
            public IntValueConfig? ZoneStartPointX { get; set; }
            public IntValueConfig? ZoneStartPointY { get; set; }
            public IntValueConfig? MainTownStartPointX { get; set; }
            public IntValueConfig? MainTownStartPointY { get; set; }
            public IntValueConfig? MainTownRotationDirection { get; set; }
            public bool? TreasureBlocksScalingFromTownDist { get; set; }
            public IntValueConfig? DistBetweenTreasureBlocks { get; set; }



        }
        public class Template //main template class
        {   
            public Template() { }
            public Template(string filename) 
            {
            string jsonString = File.ReadAllText(filename);
            Template read_template = JsonConvert.DeserializeObject<Template>(jsonString)!;
            ArmyMultipliers = read_template.ArmyMultipliers;
            ScriptFeaturesConfig = read_template.ScriptFeaturesConfig;
            TerrainConfig = read_template.TerrainConfig;
            ZoneRandomizationConfig = read_template.ZoneRandomizationConfig;
            Connections = read_template.Connections;
            Zones = read_template.Zones;
            TerrainConfig = read_template.TerrainConfig;
            EntitiesBanConfig = read_template.EntitiesBanConfig;
            BaseArmyMultiplier = read_template.BaseArmyMultiplier;
            TemplateName = read_template.TemplateName;
            GeneralData = read_template.GeneralData;
            CustomBuildingConfigs = read_template.CustomBuildingConfigs;
            }
            public string? TemplateName { get; set; } // done
            public List<Zone>? Zones { get; set; }
            public double? BaseArmyMultiplier { get; set; } = 1.0; // done
            public ArmyMultiplier? ArmyMultipliers { get; set; } // done
            public List<Connection>? Connections { get; set; } // done          to do rewrite
            public List<CustomBuildingConfig>? CustomBuildingConfigs { get; set; } //done
            public List<TerrainCongigClass>? TerrainConfig { get; set; } // partially done  TO DO  MirrorTerrain
            public ScriptFeatureConfigClass? ScriptFeaturesConfig { get; set; } // done
            public List<StartBuildingConfigClass>? StartBuildingConfigs { get; set; }  // done     
            public ZoneRandomizationConfigClass? ZoneRandomizationConfig { get; set; } // done
            public GeneralDataClass? GeneralData { get; set; } // done
            public EntitiesBanConfigClass? EntitiesBanConfig { get; set; } // done
            
            public string Deserialise()
        {
            var settings = new JsonSerializerSettings
            {
                Converters = { new StringEnumConverter() }
            };
            return JsonConvert.SerializeObject(this, settings);
           
        }
        }


    }




