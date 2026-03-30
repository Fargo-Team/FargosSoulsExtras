//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using Terraria.Localization;
//using ThoriumMod.Items.ArcaneArmor;
//using ThoriumMod.Items.Hero;
//using ThoriumMod.Items.BardItems;
//using ThoriumMod.Items.ThrownItems;
//using FargowiltasSouls;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class FlightEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Flight Enchantment");
//            /* Tooltip.SetDefault(
//@"'The sky is your playing field'
//Increases flight time by 100%
//Effects of the Faberge Egg"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "飞羽魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'天空是你的游戏场'
//增加100%飞行时间");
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

//            FargoPlayer fargoPlayer = player.GetModPlayer<FargoPlayer>();
//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            fargoPlayer.wingTimeModifier += 1f;

//            thorium.GetItem("FabergeEgg").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<FlightMask>());
//            recipe.AddIngredient(ModContent.ItemType<FlightMail>());
//            recipe.AddIngredient(ModContent.ItemType<FlightBoots>());
//            recipe.AddIngredient(ModContent.ItemType<ChampionWing>());
//            recipe.AddIngredient(ModContent.ItemType<FabergeEgg>());
//            recipe.AddIngredient(ModContent.ItemType<Bolas>(), 300);

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
