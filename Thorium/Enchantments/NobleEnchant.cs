//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.BardItems;
//using ThoriumMod.Items.Misc;
//using ThoriumMod.Items.Scouter;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class NobleEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Noble Enchantment");
//            /* Tooltip.SetDefault(
//@"'Rich with culture'
//Inspiration notes that drop are twice as potent and increase your symphonic damage briefly
//Effects of Ring of Unity, Brass Cap, and Waxy Rosin"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "贵族魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'富有, 并且有教养'
//咒音Buff能额外持续5秒
//拥有杂集磁带, 团结之戒和恶魔音箱的效果");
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

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
            
//            thorium.GetItem("RingofUnity").UpdateAccessory(player, hideVisual);
//            thorium.GetItem("BrassCap").UpdateAccessory(player, hideVisual);
//            thorium.GetItem("WaxyRosin").UpdateAccessory(player, hideVisual);

//            //noble set bonus
//            thoriumPlayer.setNoble = true;
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<NoblesHat>());
//            recipe.AddIngredient(ModContent.ItemType<NoblesJerkin>());
//            recipe.AddIngredient(ModContent.ItemType<NoblesLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<RingofUnity>());
//            recipe.AddIngredient(ModContent.ItemType<BrassCap>());
//            recipe.AddIngredient(ModContent.ItemType<WaxyRosin>());

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
