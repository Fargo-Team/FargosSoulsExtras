//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.BardItems;
//using ThoriumMod.Items.QueenJelly;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class JesterEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Jester Enchantment");
//            /* Tooltip.SetDefault(
//@"'Clowning around'
//Critical strikes ring a bell over your head, slowing all nearby enemies briefly
//Effects of Fan Letter"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "小丑魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'开个玩笑'
//暴击时在头顶鸣铃, 减缓周围敌人的速度
//拥有粉丝的信函的效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 2;
//            Item.value = 60000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            modPlayer.JesterEnchant = true;

//            thorium.GetItem("FanLetter").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyJesterMask");
//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyJesterShirt");
//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyJesterLeggings");
//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyLetter");
//            recipe.AddRecipeGroup("FargowiltasSoulsDLC:AnyTambourine");
//            recipe.AddIngredient(ModContent.ItemType<SkywareLute>());
 
//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
