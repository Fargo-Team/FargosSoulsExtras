//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Steel;
//using ThoriumMod.Items.Thorium;
//using ThoriumMod.Items.BasicAccessories;
//using ThoriumMod.Items.HealerItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class SteelEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");
//        public int timer;

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Steel Enchantment");
//            /* Tooltip.SetDefault(
//@"'Expertly forged by the Blacksmith'
//10% damage reduction at Full HP
//Effects of Spiked Bracers"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "钢魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'铁匠精心打造'
//满血时增加33%伤害减免
//拥有尖刺索的效果");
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

//            //steel effect
//            if (player.statLife == player.statLifeMax2)
//            {
//                player.endurance += .1f;
//            }

//            thorium.GetItem("SpikedBracer").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<SteelHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<SteelChestplate>());
//            recipe.AddIngredient(ModContent.ItemType<SteelGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<ThoriumShield>());
//            recipe.AddIngredient(ModContent.ItemType<SpikedBracer>());
//            recipe.AddIngredient(ModContent.ItemType<SteelBlade>());

           
//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
