
using System.Windows;
using UniverseGenerator.Modal;

namespace UniverseGenerator.View
{

    public partial class TemplateRoot : Window
    {
        private readonly Template template;
        public TemplateRoot(Template template)
        {
            this.template = template;
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
        private void BaseArmyMultiplier_Click(object sender, RoutedEventArgs e)
        {
            BaseArmy baseArmyMultiplier = new BaseArmy(template);
            baseArmyMultiplier.ShowDialog();
        }


        private void TemplateName_Click(object sender, RoutedEventArgs e)
        {
            TemplateName templateName = new TemplateName(template);
            templateName.ShowDialog();
        }

        private void Zones_Click(object sender, RoutedEventArgs e)
        {
            Zones zones = new Zones(template);
            zones.ShowDialog();
        }

        private void Connections_Click(object sender, RoutedEventArgs e)
        {   
            Connections connections = new Connections(template);
            connections.ShowDialog();

        }

        private void ArmyMultipliers_Click(object sender, RoutedEventArgs e)
        {
            ArmyMultiplier armyMultiplier = new ArmyMultiplier(template);
            armyMultiplier.ShowDialog();
        }

        private void CustomBuildingConfigs_Click(object sender, RoutedEventArgs e)
        {
            CustomBuildingConfigs customBuildingConfig = new CustomBuildingConfigs(template);
            customBuildingConfig.ShowDialog();

        }

        private void ScriptFeaturesConfig_Click(object sender, RoutedEventArgs e)
        {
            ScriptFeatureConfig scriptFeatureConfig = new ScriptFeatureConfig(template);
            scriptFeatureConfig.ShowDialog();
        }

        private void StartBuildingConfigs_Click(object sender, RoutedEventArgs e)
        {
            StartBuildingConfigs startBuildingConfigs = new StartBuildingConfigs(template);
            startBuildingConfigs.ShowDialog();
        }

        private void TerrainConfig_Click(object sender, RoutedEventArgs e)
        {
            TerrainConfig terrainConfig = new TerrainConfig(template);
            terrainConfig.ShowDialog();
        }

        private void ZoneRandomizationConfig_Click(object sender, RoutedEventArgs e)
        {
            ZoneRandomizationConfig zone = new ZoneRandomizationConfig(template);
            zone.ShowDialog();

        }

        private void GeneralDataClass_Click(object sender, RoutedEventArgs e)
        {
            GeneralData generalData = new GeneralData(template);
            generalData.ShowDialog();
        }

        private void EntitiesBanConfig_Click(object sender, RoutedEventArgs e)
        {
            EntitiesBanConfig entitiesBanConfig = new EntitiesBanConfig(template);
            entitiesBanConfig.ShowDialog();
        }
    }
}
