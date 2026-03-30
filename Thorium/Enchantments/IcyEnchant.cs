//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Icy;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class IcyEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Icy Enchantment");
//            /* Tooltip.SetDefault(
//@"'Cold to the touch'
//An icy aura surrounds you, freezing enemies that stay too long within it"); */

//            DisplayName.AddTranslation(GameCulture.Chinese, "碎冰魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'触感冰凉'
//环绕的冰锥将冰冻敌人
//拥有霜火粉袋的效果");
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

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.IcyBarrier))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("IcyBandana").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }
//        }
        
//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<IcyBandana>());
//            recipe.AddIngredient(ModContent.ItemType<IcyMail>());
//            recipe.AddIngredient(ModContent.ItemType<IcyGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<IceShard>());
//            recipe.AddIngredient(ModContent.ItemType<Blizzard>());
//            recipe.AddIngredient(ItemID.IceBoomerang);

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
