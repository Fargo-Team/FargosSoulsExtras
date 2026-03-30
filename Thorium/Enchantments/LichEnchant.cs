//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Lich;
//using ThoriumMod.Items.ThrownItems;
//using ThoriumMod.Items.Painting;
//using ThoriumMod.Items.HealerItems;
//using ThoriumMod.Items.SummonItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class LichEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Lich Enchantment");
//            /* Tooltip.SetDefault(
//@"'Embrace death...'
//Killing an enemy will release a soul fragment
//Touching a soul fragment greatly increases your movement and throwing speed briefly
//Your plague gas will linger in the air twice as long and your plague reactions will deal 20% more damage
//Effects of Phylactery"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "巫妖魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'拥抱死亡...'
//杀死敌人会释放灵魂碎片
//触摸灵魂碎片会在短时间内极大增加移动速度和投掷速度
//拥有巫妖之视效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 6;
//            Item.value = 200000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
//            //plague effect
//            thoriumPlayer.setPlague = true;
//            //lich effect
//            modPlayer.LichEnchant = true;

//            thorium.GetItem("Phylactery").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<LichCowl>());
//            recipe.AddIngredient(ModContent.ItemType<LichCarapace>());
//            recipe.AddIngredient(ModContent.ItemType<LichTalon>());
//            recipe.AddIngredient(ModContent.ItemType<PlagueDoctorEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<Phylactery>()); 
//            recipe.AddIngredient(ModContent.ItemType<SoulCleaver>());
            
//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
