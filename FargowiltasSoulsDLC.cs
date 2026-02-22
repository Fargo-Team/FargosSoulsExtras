using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Titan;

namespace FargowiltasSoulsDLC
{
    public class FargowiltasSoulsDLC : Mod
    {
        internal static FargowiltasSoulsDLC Instance;
        internal bool ThoriumLoaded;

        public override void Load()
        {
            Instance = this;

            //if (ModLoader.GetMod("ThoriumMod") != null)
            //{
            //    AddToggle("ThoriumHeader", "Thorium Toggles", "ThoriumSoul", "ffffff");

            //    //AddToggle("ThoriumCrystalScorpionConfig", "Crystal Scorpion", "ConjuristsSoul", "ffffff");
            //    AddToggle("ThoriumYumasPendantConfig", "Yuma's Pendant", "ConjuristsSoul", "ffffff");
            //    AddToggle("ThoriumHeadMirrorConfig", "Head Mirror", "GuardianAngelsSoul", "ffffff");
            //    //AddToggle("ThoriumAirWalkersConfig", "Air Walkers", "SupersonicSoul", "ffffff");

            //    AddToggle("MuspelheimForce", "Force of Muspelheim", "MuspelheimForce", "ffffff");
            //    AddToggle("ThoriumBeeBootiesConfig", "Bee Booties", "BulbEnchant", "ffffff");
            //    AddToggle("ThoriumSaplingMinionConfig", "Sapling Minion", "LivingWoodEnchant", "ffffff");

            //    AddToggle("JotunheimForce", "Force of Jotunheim", "JotunheimForce", "ffffff");
            //    AddToggle("ThoriumTideFoamConfig", "Tide Hunter Foam", "TideHunterEnchant", "ffffff");
            //    AddToggle("ThoriumYewCritsConfig", "Yew Wood Crits", "YewWoodEnchant", "ffffff");
            //    AddToggle("ThoriumCryoDamageConfig", "Cryo-Magus Damage", "CryomancerEnchant", "ffffff");
            //    AddToggle("ThoriumIcyBarrierConfig", "Icy Barrier", "IcyEnchant", "ffffff");
            //    AddToggle("ThoriumWhisperingTentaclesConfig", "Whispering Tentacles", "WhisperingEnchant", "ffffff");

            //    AddToggle("AlfheimForce", "Force of Alfheim", "AlfheimForce", "ffffff");
            //    AddToggle("ThoriumCherubMinionConfig", "Li'l Cherub Minion", "SacredEnchant", "ffffff");

            //    AddToggle("ThoriumWarlockWispsConfig", "Warlock Wisps", "WarlockEnchant", "ffffff");
            //    AddToggle("ThoriumDevilMinionConfig", "Li'l Devil Minion", "WarlockEnchant", "ffffff");
            //    AddToggle("ThoriumBiotechProbeConfig", "Biotech Probe", "BiotechEnchant", "ffffff");

            //    AddToggle("NiflheimForce", "Force of Niflheim", "NiflheimForce", "ffffff");
            //    AddToggle("ThoriumMixTapeConfig", "Mix Tape", "NobleEnchant", "ffffff");
            //    AddToggle("ThoriumCyberStatesConfig", "Cyber Punk States", "CyberPunkEnchant", "ffffff");
            //    AddToggle("ThoriumMetronomeConfig", "Metronome", "MaestroEnchant", "ffffff");
            //    AddToggle("ThoriumMarchingBandConfig", "Marching Band Effect", "MarchingBandEnchant", "ffffff");

            //    AddToggle("SvartalfheimForce", "Force of Svartalfheim", "SvartalfheimForce", "ffffff");
            //    AddToggle("ThoriumEyeoftheStormConfig", "Eye of the Storm", "GraniteEnchant", "ffffff");
            //    AddToggle("ThoriumBronzeLightningConfig", "Bronze Lightning", "BronzeEnchant", "ffffff");
            //    AddToggle("ThoriumIncandescentSparkConfig", "Incandescent Spark", "DurasteelEnchant", "ffffff");
            //    AddToggle("ThoriumGreedyMagnetConfig", "Greedy Magnet", "DurasteelEnchant", "ffffff");
            //    AddToggle("ThoriumConduitShieldConfig", "Conduit Shield", "ConduitEnchant", "ffffff");

            //    AddToggle("MidgardForce", "Force of Midgard", "MidgardForce", "ffffff");
            //    AddToggle("ThoriumLodestoneConfig", "Lodestone Resistance", "LodestoneEnchant", "ffffff");
            //    AddToggle("ThoriumBeholderEyeConfig", "Eye of the Beholder", "ValadiumEnchant", "ffffff");
            //    AddToggle("ThoriumIllumiteMissileConfig", "Illumite Missile", "IllumiteEnchant", "ffffff");
            //    AddToggle("ThoriumTerrariumSpiritsConfig", "Terrarium Spirits", "TerrariumEnchant", "ffffff");
            //    AddToggle("ThoriumDiverConfig", "Spawn Divers", "ThoriumEnchant", "ffffff");
            //    AddToggle("ThoriumCrietzConfig", "Crietz", "ThoriumEnchant", "ffffff");
            //    AddToggle("ThoriumJesterBellConfig", "Jester Bell", "JesterEnchant", "ffffff");

            //    AddToggle("VanaheimForce", "Force of Vanaheim", "VanaheimForce", "ffffff");
            //    AddToggle("ThoriumFolvAuraConfig", "Folv's Aura", "FolvEnchant", "ffffff");
            //    AddToggle("ThoriumFolvBoltsConfig", "Folv's Bolts", "FolvEnchant", "ffffff");
            //    AddToggle("ThoriumManaBootsConfig", "Mana-Charged Rocketeers", "MalignantEnchant", "ffffff");
            //    AddToggle("ThoriumWhiteDwarfConfig", "White Dwarf Flares", "WhiteDwarfEnchant", "ffffff");
            //    AddToggle("ThoriumCelestialAuraConfig", "Celestial Aura", "CelestialEnchant", "ffffff");
            //    AddToggle("ThoriumAscensionStatueConfig", "Ascension Statuette", "CelestialEnchant", "ffffff");

            //    AddToggle("HelheimForce", "Force of Helheim", "HelheimForce", "ffffff");
            //    AddToggle("ThoriumSpiritWispsConfig", "Spirit Trapper Wisps", "SpiritTrapperEnchant", "ffffff");
            //    AddToggle("ThoriumDreadConfig", "Dread Speed", "DreadEnchant", "ffffff");
            //    AddToggle("ThoriumDragonFlamesConfig", "Dragon Flames", "DragonEnchant", "ffffff");
            //    AddToggle("ThoriumDemonBloodConfig", "Demon Blood Effect", "DemonBloodEnchant", "ffffff");
            //    AddToggle("ThoriumFleshDropsConfig", "Flesh Drops", "FleshEnchant", "ffffff");
            //    AddToggle("ThoriumVampireGlandConfig", "Vampire Gland", "FleshEnchant", "ffffff");
            //    AddToggle("ThoriumBerserkerConfig", "Berserker Effect", "BerserkerEnchant", "ffffff");
            //    AddToggle("ThoriumSlagStompersConfig", "Slag Stompers", "MagmaEnchant", "ffffff");
            //    AddToggle("ThoriumSpringStepsConfig", "Spring Steps", "MagmaEnchant", "ffffff");
            //    AddToggle("ThoriumHarbingerOverchargeConfig", "Harbinger Overcharge", "HarbingerEnchant", "ffffff");
            //    AddToggle("ThoriumPlagueFlaskConfig", "Plague Lord's Flask", "PlagueDoctorEnchant", "ffffff");

            //    AddToggle("AsgardForce", "Force of Asgard", "AsgardForce", "ffffff");
            //    AddToggle("ThoriumTideGlobulesConfig", "Tide Turner Globules", "TideTurnerEnchant", "ffffff");
            //    AddToggle("ThoriumTideDaggersConfig", "Tide Turner Daggers", "TideTurnerEnchant", "ffffff");
            //    AddToggle("ThoriumAssassinDamageConfig", "Assassin Damage", "AssassinEnchant", "ffffff");
            //    AddToggle("ThoriumpyromancerBurstsConfig", "Pyromancer Bursts", "PyromancerEnchant", "ffffff");


            //    AddToggle("ThoriumKickPetalConfig", "Kick Petal", "BulbEnchant", "ffffff");
            //    AddToggle("ThoriumMagmaConfig", "Magma Effects", "MagmaEnchant", "ffffff");
            //    AddToggle("ThoriumDepthDiverEffectConfig", "Depth Diver Effect", "DepthDiverEnchant", "ffffff");
            //    AddToggle("ThoriumDrownedDoubloonConfig", "Drowned Doubloon", "DepthDiverEnchant", "ffffff");
            //    AddToggle("ThoriumIncandescentSparkConfig", "Incandescent Spark", "DurasteelEnchant", "ffffff");

            //    AddToggle("ThoriumNoviceClericConfig", "Novice Cleric Effect", "NoviceClericEnchant", "ffffff");
            //    AddToggle("ThoriumJungleHeartConfig", "Heart of the Jungle", "LifeBloomEnchant", "ffffff");
            //    AddToggle("ThoriumSandstoneJumpConfig", "Sandstone Jump", "SandstoneEnchant", "ffffff");
            //    AddToggle("ThoriumKarmicHolderConfig", "Karmic Holder", "SacredEnchant", "ffffff");

            //    AddToggle("ThoriumSandweaversTiaraConfig", "Sandweaver's Tiara", "LodestoneEnchant", "ffffff");
            //    AddToggle("ThoriumPlasmaGeneratorConfig", "Plasma Generator", "PyromancerEnchant", "ffffff");



            //}
            //else
            //{
            //    AddToggle("ThoriumHeader", "Enable Thorium for these Toggles", "", "ffffff");
            //}
        }

        //public void AddToggle(String toggle, String name, String item, String color)
        //{
        //    ModTranslation text = CreateTranslation(toggle);
        //    text.SetDefault("[i:" + Instance.ItemType(item) + "][c/" + color + ": " + name + "]");
        //    AddTranslation(text);
        //}

        public override void PostSetupContent()
        {
            try
            {
                ThoriumLoaded = ModLoader.GetMod("ThoriumMod") != null;
            }
            catch (Exception e)
            {
                Logger.Error("FargowiltasSoulsDLC PostSetupContent Error: " + e.StackTrace + e.Message);
            }
        }

        public override void AddRecipes()/* tModPorter Note: Removed. Use ModSystem.AddRecipes */
        {
            if (ThoriumLoaded)
            {
                ThoriumRecipes();
            }

            //if (SoALoaded)
            //{
            //    SoARecipes();
            //}


        }

        private void ThoriumRecipes()
        {
            Mod thorium = ModLoader.GetMod("ThoriumMod");

            //jester mask
            RecipeGroup group = new RecipeGroup(() => Lang.misc[37] + " Jester Mask", thorium.Find<ModItem>("JestersMask").Type, thorium.Find<ModItem>("JestersMask2").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyJesterMask", group);
            //jester shirt
            group = new RecipeGroup(() => Lang.misc[37] + " Jester Shirt", thorium.Find<ModItem>("JestersShirt").Type, thorium.Find<ModItem>("JestersShirt2").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyJesterShirt", group);
            //jester legging
            group = new RecipeGroup(() => Lang.misc[37] + " Jester Leggings", thorium.Find<ModItem>("JestersLeggings").Type, thorium.Find<ModItem>("JestersLeggings2").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyJesterLeggings", group);
            //evil wood tambourine
            group = new RecipeGroup(() => Lang.misc[37] + " Evil Wood Tambourine", thorium.Find<ModItem>("EbonWoodTambourine").Type, thorium.Find<ModItem>("ShadeWoodTambourine").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyTambourine", group);
            //fan letter
            group = new RecipeGroup(() => Lang.misc[37] + " Fan Letter", thorium.Find<ModItem>("FanLetter").Type, thorium.Find<ModItem>("FanLetter2").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyLetter", group);
            //bugle horn
            group = new RecipeGroup(() => Lang.misc[37] + " Bugle Horn", thorium.Find<ModItem>("GoldenBugleHorn").Type, thorium.Find<ModItem>("PlatinumBugle").Type);
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyBugleHorn", group);

            //titan 
            group = new RecipeGroup(() => Lang.misc[37] + " Titan Headgear", ModContent.ItemType<TitanHelmet>(), ModContent.ItemType<TitanMask>(), ModContent.ItemType<TitanHeadgear>());
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyTitanHelmet", group);

        }

        private void SoARecipes()
        {
            // Flarium
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyFlariumHelmet",
                new RecipeGroup(() => Lang.misc[37] + " Flarium Helmet",
                    ModContent.ItemType<FlariumCowl>(), ModContent.ItemType<FlariumHelmet>(), ModContent.ItemType<FlariumHood>(), ModContent.ItemType<FlariumCrown>(), ModContent.ItemType<FlariumMask>()));

            // Asthraltite
            RecipeGroup.RegisterGroup("FargowiltasSoulsDLC:AnyAstralHelmet",
                new RecipeGroup(() => Lang.misc[37] + " Asthraltite Helmet",
                    ModContent.ItemType<AsthralMelee>(), ModContent.ItemType<AsthralRanged>(), ModContent.ItemType<AsthralMage>(), ModContent.ItemType<AsthralSummon>(), ModContent.ItemType<AsthralThrown>()));
        }

    }
}