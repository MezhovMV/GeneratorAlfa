using System.Windows;
using UniverseGenerator.Modal;
using UniverseGenerator.MVVM;

namespace UniverseGenerator.View
{

    public partial class ZoneWindow : Window
    {
        private readonly Template template;
        private Zone zone;
        public ZoneWindow(Template template, Zone zone)
        {
            this.template = template;
            this.zone = zone;
            ViewModelBase vm = new ViewModelBase();
            vm.SelectedTemplate = template;
            if (zone.AbandonedMines != null)
            {
                abandonnedMinesMin = zone.AbandonedMines.MinValue;
                abandonnedMinesMax = zone.AbandonedMines.MaxValue;
            }

            if (zone.UpgBuildingsDensity != null)
            {
                upgBuildingDencityMin = zone.UpgBuildingsDensity.MinValue;
                upgBuildingDencityMax = zone.UpgBuildingsDensity.MaxValue;
            }
           
            if (zone.TreasureDensity != null)
            {
                treasureDensityMin = zone.TreasureDensity.MinValue;
                treasureDensityMax = zone.TreasureDensity.MaxValue;
            }

            if (zone.TreasureChestDensity != null)
            {
                treasureChestDensityMin = zone.TreasureChestDensity.MinValue;
                treasureChestDensityMax = zone.TreasureChestDensity.MaxValue;
            }

            if (zone.Prisons != null)
            {
                prisonsMin = zone.Prisons.MinValue;
                prisonsMax = zone.Prisons.MaxValue;
            }

            if (zone.Prisons != null)
            {
                townGuardStrenghtMin = zone.Prisons.MinValue;
                townGuardStrenghtMax = zone.Prisons.MaxValue;
            }

            if (zone.ShopPoints != null)
            {
                shopPointsMin = zone.ShopPoints.MinValue;
                shopPointsMax = zone.ShopPoints.MaxValue;
            }

            if (zone.ShrinePoints != null)
            {
                shrinePointsMin = zone.ShrinePoints.MinValue;
                shrinePointsMax = zone.ShrinePoints.MaxValue;
            }

            if (zone.LuckMoralBuildingsDensity != null) 
            {
                luckMoralBuildingsDensityMin = zone.LuckMoralBuildingsDensity.MinValue;
                luckMoralBuildingsDensityMax = zone.LuckMoralBuildingsDensity.MaxValue;
            }

            if (zone.ResourceBuildingsDensity != null)
            {
                resourceBuildingsDensityMin = zone.ResourceBuildingsDensity.MinValue;
                resourceBuildingsDensityMax = zone.ResourceBuildingsDensity.MaxValue;
            }

            if (zone.TreasureBuildingPoints != null) 
            {
                treasureBuildingPointsMin = zone.TreasureBuildingPoints.MinValue;
                treasureChestDensityMax = zone.TreasureBuildingPoints.MaxValue;
            }

            if (zone.TreasureBlocksTotalValue != null) 
            {
                treasureBlocksTotalValueMin = zone.TreasureBlocksTotalValue.MinValue;
                treasureBlocksTotalValueMax = zone.TreasureBlocksTotalValue.MaxValue;
            }

            if (zone.DenOfThieves != null)
            {
                denOfThievesMin = zone.DenOfThieves.MinValue;
                denOfThievesMax = zone.DenOfThieves.MaxValue;
            }

            if (zone.RedwoodObservatoryDensity != null)
            {
                redwoodObservatoryDensityMin = zone.RedwoodObservatoryDensity.MinValue;
                redwoodObservatoryDensityMax = zone.RedwoodObservatoryDensity.MaxValue;
            }
            
            if (zone.Size != null) 
            {
                sizeMin = zone.Size.MinValue;
                sizeMax = zone.Size.MaxValue;
            }

            if (zone.ZoneStartPointX != null)
            {
                zoneStartPointXMin = zone.ZoneStartPointX.MinValue;
                zoneStartPointXMax = zone.ZoneStartPointX.MaxValue;
            }

            if (zone.ZoneStartPointY != null)
            {
                zoneStartPointYMin = zone.ZoneStartPointY.MinValue;
                zoneStartPointYMax = zone.ZoneStartPointY.MaxValue;
            }

            if (zone.MainTownStartPointX != null)
            {
                mainTownStartPointXMin = zone.MainTownStartPointX.MinValue;
                mainTownStartPointXMax = zone.MainTownStartPointX.MaxValue;
            }


            if (zone.MainTownStartPointY != null)
            {
                mainTownStartPointYMin = zone.MainTownStartPointY.MinValue;
                mainTownStartPointYMax = zone.MainTownStartPointY.MaxValue;
            }

            if (zone.MainTownRotationDirection != null)
            {
                mainTownRotationDirectionMin = zone.MainTownRotationDirection.MinValue;
                mainTownRotationDirectionMax = zone.MainTownRotationDirection.MaxValue;
            }
            if (zone.DistBetweenTreasureBlocks != null)
            {
                distBetweenTreasureBlocksMin = zone.DistBetweenTreasureBlocks.MinValue;
                distBetweenTreasureBlocksMax = zone.DistBetweenTreasureBlocks.MaxValue;
            }

            ZoneIdData = zone.ZoneId;
            if (zone.MirrorZoneId != null) 
            {
                MirrorZoneIdData = zone.MirrorZoneId;
            }

            if (zone.Town != null)
            { 
                TownData = zone.Town;
            }

            if (zone.TreasureBlocksScalingFromTownDist != null)
            {
                TreasureBlocks = zone.TreasureBlocksScalingFromTownDist;
            }

            DataContext = this;
            InitializeComponent();
        }
        //------------------------------------------Properties for int value configs ----------------------------------------------------
        private int? abandonnedMinesMin;
        public int? AbandonnedMinesMin
        {
            get { return abandonnedMinesMin; }
            set { abandonnedMinesMin = value; }
        }

        private int? abandonnedMinesMax;
        public int? AbandonnedMinesMax
        {
            get { return abandonnedMinesMax; }
            set { abandonnedMinesMax = value; }
        }



        private int? upgBuildingDencityMin;
        public int? UpgBuildingDencityMin
        {
            get { return upgBuildingDencityMin; }
            set { upgBuildingDencityMin = value; }
        }
        
        private int? upgBuildingDencityMax;
        public int? UpgBuildingDencityMax
        {
            get { return upgBuildingDencityMax; }
            set { upgBuildingDencityMax = value; }
        }

        private int? treasureDensityMin;
        public int? TreasureDensityMin
        {
            get { return treasureDensityMin; }
            set { treasureDensityMin = value; }
        }

        private int? treasureDensityMax;
        public int? TreasureDensityMax
        {
            get { return treasureDensityMax; }
            set { treasureDensityMax = value; }
        }

        private int? treasureChestDensityMin;
        public int? TreasureChestDensityMin
        {
            get { return treasureChestDensityMin; }
            set { treasureChestDensityMin = value; }
        }


        private int? treasureChestDensityMax;
        public int? TreasureChestDensityMax
        {
            get { return treasureChestDensityMax; }
            set { treasureChestDensityMax = value; }
        }

        private int? prisonsMin;
        public int? PrisonsMin
        {
            get { return prisonsMin; }
            set { prisonsMin = value; }
        }

        private int? prisonsMax;
        public int? PrisonsMax
        {
            get { return prisonsMax; }
            set { prisonsMax = value; }
        }

        private int? townGuardStrenghtMin;
        public int? TownGuardStrenghtMin
        {
            get { return townGuardStrenghtMin; }
            set { townGuardStrenghtMin = value; }
        }

        private int? townGuardStrenghtMax;
        public int? TownGuardStrenghtMax
        {
            get { return townGuardStrenghtMax; }
            set { townGuardStrenghtMax = value; }
        }

        private int? shopPointsMin;
        public int? ShopPointsMin
        {
            get { return shopPointsMin; }
            set { shopPointsMin = value; }
        }

        private int? shopPointsMax;
        public int? ShopPointsMax
        {
            get { return shopPointsMax; }
            set { shopPointsMax = value; }
        }

        private int? shrinePointsMin;
        public int? ShrinePointsMin
        {
            get { return shrinePointsMin; }
            set { shrinePointsMin = value; }
        }

        private int? shrinePointsMax;
        public int? ShrinePointsMax
        {
            get { return shrinePointsMax; }
            set { shrinePointsMax = value; }
        }

        private int? luckMoralBuildingsDensityMin;
        public int? LuckMoralBuildingsDensityMin
        {
            get { return luckMoralBuildingsDensityMin; }
            set { luckMoralBuildingsDensityMin = value; }
        }

        private int? luckMoralBuildingsDensityMax;
        public int? LuckMoralBuildingsDensityMax
        {
            get { return luckMoralBuildingsDensityMax; }
            set { luckMoralBuildingsDensityMax = value; }
        }

        private int? resourceBuildingsDensityMin;
        public int? ResourceBuildingsDensityMin
        {
            get { return resourceBuildingsDensityMin; }
            set { resourceBuildingsDensityMin = value; }
        }

        private int? resourceBuildingsDensityMax;
        public int? ResourceBuildingsDensityMax
        {
            get { return resourceBuildingsDensityMax; }
            set { resourceBuildingsDensityMax = value; }
        }

        private int? treasureBuildingPointsMin;
        public int? TreasureBuildingPointsMin
        {
            get { return treasureBuildingPointsMin; }
            set { treasureBuildingPointsMin = value; }
        }

        private int? treasureBuildingPointsMax;
        public int? TreasureBuildingPointsMax
        {
            get { return treasureBuildingPointsMax; }
            set { treasureBuildingPointsMax = value; }
        }

        private int? treasureBlocksTotalValueMin;
        public int? TreasureBlocksTotalValueMin
        {
            get { return treasureBlocksTotalValueMin; }
            set { treasureBlocksTotalValueMin = value; }
        }

        private int? treasureBlocksTotalValueMax;
        public int? TreasureBlocksTotalValueMax
        {
            get { return treasureBlocksTotalValueMax; }
            set { treasureBlocksTotalValueMax = value; }
        }

        private int? denOfThievesMin;
        public int? DenOfThievesMin
        {
            get { return denOfThievesMin; }
            set { denOfThievesMin = value; }
        }

        private int? denOfThievesMax;
        public int? TDenOfThievesMax
        {
            get { return denOfThievesMax; }
            set { denOfThievesMax = value; }
        }

        private int? redwoodObservatoryDensityMin;
        public int? RedwoodObservatoryDensityMin
        {
            get { return redwoodObservatoryDensityMin; }
            set { redwoodObservatoryDensityMin = value; }
        }

        private int? redwoodObservatoryDensityMax;
        public int? RedwoodObservatoryDensityMax
        {
            get { return redwoodObservatoryDensityMax; }
            set { redwoodObservatoryDensityMax = value; }
        }

        private int? sizeMin;
        public int? SizeMin
        {
            get { return sizeMin; }
            set { sizeMin = value; }
        }

        private int? sizeMax;
        public int? SizeMax
        {
            get { return sizeMax; }
            set { sizeMax = value; }
        }

        private int? zoneStartPointXMin;
        public int? ZoneStartPointXMin
        {
            get { return zoneStartPointXMin; }
            set { zoneStartPointXMin = value; }
        }

        private int? zoneStartPointXMax;
        public int? ZoneStartPointXMax
        {
            get { return zoneStartPointXMax; }
            set { zoneStartPointXMax = value; }
        }

        private int? zoneStartPointYMin;
        public int? ZoneStartPointYMin
        {
            get { return zoneStartPointYMin; }
            set { zoneStartPointYMin = value; }
        }

        private int? zoneStartPointYMax;
        public int? ZoneStartPointYMax
        {
            get { return zoneStartPointYMax; }
            set { zoneStartPointYMax = value; }
        }

        private int? mainTownStartPointXMin;
        public int? MainTownStartPointXMin
        {
            get { return mainTownStartPointXMin; }
            set { mainTownStartPointXMin = value; }
        }

        private int? mainTownStartPointXMax;
        public int? MainTownStartPointXMax
        {
            get { return mainTownStartPointXMax; }
            set { mainTownStartPointXMax = value; }
        }

        private int? mainTownStartPointYMin;
        public int? MainTownStartPointYMin
        {
            get { return mainTownStartPointYMin; }
            set { mainTownStartPointYMin = value; }
        }

        private int? mainTownStartPointYMax;
        public int? MainTownStartPointYMax
        {
            get { return mainTownStartPointYMax; }
            set { mainTownStartPointYMax = value; }
        }

        private int? mainTownRotationDirectionMin;
        public int? MainTownRotationDirectionMin
        {
            get { return mainTownRotationDirectionMin; }
            set { mainTownRotationDirectionMin = value; }
        }

        private int? mainTownRotationDirectionMax;
        public int? MainTownRotationDirectionMax
        {
            get { return mainTownRotationDirectionMax; }
            set { mainTownRotationDirectionMax = value; }
        }

        private int? distBetweenTreasureBlocksMin;
        public int? DistBetweenTreasureBlocksMin
        {
            get { return distBetweenTreasureBlocksMin; }
            set { distBetweenTreasureBlocksMin = value; }
        }

        private int? distBetweenTreasureBlocksMax;
        public int? DistBetweenTreasureBlocksMax
        {
            get { return distBetweenTreasureBlocksMax; }
            set { distBetweenTreasureBlocksMax = value; }
        }

        //-------------------------------------OTHER PRROPERTIES-----------------------------------------

        private bool? treasureBlocks;

        public bool? TreasureBlocks
        {
            get { return treasureBlocks; }
            set { treasureBlocks = value; }
        }

        private bool? townData;
        public bool? TownData
        {
            get { return townData; }
            set { townData = value; }
        }

        private int? mirrorZoneIdData;

        public int? MirrorZoneIdData
        {
            get { return mirrorZoneIdData; }
            set { mirrorZoneIdData = value; }
        }

        private int? zoneIdData;

        public int? ZoneIdData
        {
            get { return zoneIdData; }
            set { zoneIdData = value; }
        }

//---------------------------------------------------------------------------------------------------------------------



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
    }
}
