//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Microsoft.Xna.Framework;
//using Terraria.Localization;
//using ThoriumMod.Items.Lodestone;
//using ThoriumMod.Items.NPCItems;
//using ThoriumMod.Items.MiniBoss;
//using ThoriumMod.Items.BasicAccessories;
//using ThoriumMod.Items.Donate;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class LodestoneEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Lodestone Enchantment");
//            /* Tooltip.SetDefault(
//@"'Sturdy'
//Damage reduction is increased by 10% at every 25% segment of life
//Maximum damage reduction is reached at 30% while below 50% life
//Effects of Astro-Beetle Husk, Obsidian Scale, and Sandweaver's Tiara"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "地脉魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'坚实'
//生命值每下降25%, 增加10%伤害减免
//生命值低于50%时达到上限: 30%
//拥有太空甲虫壳效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 5;
//            Item.value = 150000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.ManaBoots))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("LodeStoneFaceGuard").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }

//            thorium.GetItem("AstroBeetleHusk").UpdateAccessory(player, true);
//            thorium.GetItem("ObsidianScale").UpdateAccessory(player, true);

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.SandweaversTiara))
//            {
//                thorium.GetItem("SandweaversTiara").UpdateAccessory(player, true);
//            }
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<LodeStoneFaceGuard>());
//            recipe.AddIngredient(ModContent.ItemType<LodeStoneChestGaurd>());
//            recipe.AddIngredient(ModContent.ItemType<LodeStoneShinGaurds>());
//            recipe.AddIngredient(ModContent.ItemType<AstroBeetleHusk>());
//            recipe.AddIngredient(ModContent.ItemType<ObsidianScale>());
//            recipe.AddIngredient(ModContent.ItemType<SandweaversTiara>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
