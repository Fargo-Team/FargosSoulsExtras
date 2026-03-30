//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.SummonItems;
//using ThoriumMod.Items.Consumable;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class LivingWoodEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Living Wood Enchantment");
//            /* Tooltip.SetDefault(
//@"'Become one with nature'
//Summons a living wood sapling
//+1 maximum minions"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "生命木魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'与自然融为一体'
//召唤具有追踪攻击能力的小树苗
//拥有植物纤维绳索宝典的效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 1;
//            Item.value = 40000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            string oldSetBonus = player.setBonus;
//            thorium.GetItem("LivingWoodMask").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;
//            //free boi
//            modPlayer.LivingWoodEnchant = true;
//            modPlayer.AddMinion(SoulConfig.Instance.thoriumToggles.SaplingMinion, thorium.Find<ModProjectile>("MinionSapling").Type, 10, 2f);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<LivingWoodMask>());
//            recipe.AddIngredient(ModContent.ItemType<LivingWoodChestguard>());
//            recipe.AddIngredient(ModContent.ItemType<LivingWoodBoots>());
//            recipe.AddIngredient(ModContent.ItemType<LivingWoodSprout>());
//            recipe.AddIngredient(ModContent.ItemType<AntlionStaff>());
//            recipe.AddIngredient(ModContent.ItemType<ChiTea>(), 5);

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
