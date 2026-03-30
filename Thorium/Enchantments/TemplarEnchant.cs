//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.HealerItems;
//using ThoriumMod.Items.BardItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class TemplarEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Templar Enchantment");
//            /* Tooltip.SetDefault(
//@"'For the church!'
//If an ally is below half health, you will gain increased healing abilities"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "圣殿骑士魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'为了教堂!'
//队友生命值低于一半时, 增强治疗能力");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 3;
//            Item.value = 80000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            string oldSetBonus = player.setBonus;
//            thorium.GetItem("TemplarsCirclet").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<TemplarsCirclet>());
//            recipe.AddIngredient(ModContent.ItemType<TemplarsTabard>());
//            recipe.AddIngredient(ModContent.ItemType<TemplarsLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<LifesGift>());
//            recipe.AddIngredient(ModContent.ItemType<TemplarsGrace>());
//            recipe.AddIngredient(ModContent.ItemType<Prophecy>());

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
