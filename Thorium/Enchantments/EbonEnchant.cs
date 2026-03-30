//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.HealerItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class EbonEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Ebon Enchantment");
//            /* Tooltip.SetDefault(
//@"'Great for brooding'
//Corrupts your radiant powers, causing them to take on dark forms and deal additional effects
//Effects of Dark Heart"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "黑檀魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'适合沉思'
//腐化你的光辉之力, 使它们转化为暗面形态并造成额外效果");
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

//            string oldSetBonus = player.setBonus;
//            thorium.GetItem("EbonHood").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;

//            thorium.GetItem("DarkHeart").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<EbonHood>());
//            recipe.AddIngredient(ModContent.ItemType<EbonCloak>());
//            recipe.AddIngredient(ModContent.ItemType<EbonLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<DarkHeart>());
//            recipe.AddIngredient(ModContent.ItemType<LeechBolt>());
//            recipe.AddIngredient(ModContent.ItemType<ShadowWand>());

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
