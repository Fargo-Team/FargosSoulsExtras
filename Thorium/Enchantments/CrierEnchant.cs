//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.BardItems;
//using ThoriumMod.Items.Donate;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class CrierEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Crier Enchantment");
//            /* Tooltip.SetDefault(
//@"'Nothing to cry about'
//Your symphonic empowerments will last an additional 3 seconds
//Effects of Lucky Rabbit's Foot"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "传迅员魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'没什么可说的'
//增加10%灵感回复
//拥有音符的效果");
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
//            thorium.GetItem("BardCap").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;

//            thorium.GetItem("LuckyRabbitsFoot").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<BardCap>());
//            recipe.AddIngredient(ModContent.ItemType<BardChest>());
//            recipe.AddIngredient(ModContent.ItemType<BardLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<LuckyRabbitsFoot>());
//            recipe.AddIngredient(ModContent.ItemType<WoodenWhistle>());
//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyBugleHorn");

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
