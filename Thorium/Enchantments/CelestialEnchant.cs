//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.HealerItems;
//using ThoriumMod.Items.Tracker;
//using ThoriumMod.Items.BardItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class CelestialEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Celestial Enchantment");
//            /* Tooltip.SetDefault(
//@"'Harmonious energy embraces you'
//Pressing the 'Special Ability' key will summon an incredibly powerful aura around your cursor
//Creating this aura costs 150 mana"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "天界魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'谐能环绕着你'
//按下'特殊能力'键将在光标处召唤无比强大的光环
//召唤光环消耗150法力
//拥有飞升雕像的效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 6;
//            Item.value = 150000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.CelestialAura))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("CelestialCrown").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<CelestialCrown>()); 
//            recipe.AddIngredient(ModContent.ItemType<CelestialVestment>());
//            recipe.AddIngredient(ModContent.ItemType<CelestialLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<CelestialTrinity>());
//            recipe.AddIngredient(ModContent.ItemType<HealingRain>());
//            recipe.AddIngredient(ModContent.ItemType<AncientTome>());

//            recipe.AddTile(TileID.LunarCraftingStation);
//            recipe.Register();
//        }
//    }
//}
