//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Geode;
//using ThoriumMod.Items.Misc;
//using ThoriumMod.Items.NPCItems;
//using ThoriumMod.Items.Tracker;
//using ThoriumMod.Items.BasicAccessories;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class GeodeEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Geode Enchantment");
//            /* Tooltip.SetDefault(
//@"'Made from the most luxurious of materials'
//50% increased mining speed
//Shows the location of enemies, traps, and treasures
//Light is emitted from the player
//Effects of Crystaline Charm and Crystal Spear Tip"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "晶体魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'用极尽奢华的材料制成'
//增加50%采掘速度
//显示敌人，陷阱和宝藏位置
//散发光芒
//召唤魔法灯笼, 振奋魔镜和海神宝盒");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 4;
//            Item.value = 120000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            string oldSetBonus = player.setBonus;
//            thorium.GetItem("GeodeHelmet").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;

//            thorium.GetItem("CrystalineCharm").UpdateAccessory(player, hideVisual);
//            thorium.GetItem("CrystalSpearTip").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<GeodeHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<GeodeChestplate>());
//            recipe.AddIngredient(ModContent.ItemType<GeodeGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<CrystalineCharm>());
//            recipe.AddIngredient(ModContent.ItemType<CrystalSpearTip>());
//            recipe.AddIngredient(ModContent.ItemType<GnomePick>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
