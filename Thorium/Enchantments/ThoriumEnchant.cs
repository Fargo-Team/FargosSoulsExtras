//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Thorium;
//using ThoriumMod.Items.Dev;
//using ThoriumMod.Items.Painting;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class ThoriumEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Thorium Enchantment");
//            /* Tooltip.SetDefault(
//@"'It pulses with energy'
//Shortlived Divermen will occasionally spawn when hitting enemies
//Critical strikes ring a bell over your head, slowing all nearby enemies briefly
//Effects of Crietz, Band of Replenishment, and Fan Letter"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "瑟银魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'发出阵阵能量脉冲'
//攻击敌人时偶尔会召唤暂时存在的潜水员
//暴击短暂缓慢所有附近敌人
//拥有精准项链, 大恢复戒指和粉丝的信函的效果");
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

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
//            //diverman meme
//            modPlayer.ThoriumEnchant = true;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.Crietz))
//            {
//                thorium.GetItem("Crietz").UpdateAccessory(player, hideVisual);
//            }

//            thorium.GetItem("BandofReplenishment").UpdateAccessory(player, hideVisual);

//            Mod.GetItem("JesterEnchant").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<ThoriumHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<ThoriumMail>());
//            recipe.AddIngredient(ModContent.ItemType<ThoriumGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<JesterEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<Crietz>());
//            recipe.AddIngredient(ModContent.ItemType<BandofReplenishment>());

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
