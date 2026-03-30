//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.MagicItems;
//using ThoriumMod.Items.NPCItems;
//using ThoriumMod.Items.Blizzard;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class WhiteKnightEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("White Knight Enchantment");
//            /* Tooltip.SetDefault(
//@"'Protect e-girls at all costs'
//Enemies that attack friendly NPCs are marked as Villains
//You deal 50% bonus damage to Villains
//Effects of Shade Band"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "白骑士魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'不惜一切代价保护电工妹'
//攻击友善NPC的敌人将被标记为恶棍
//对恶棍造成50%额外伤害
//拥有暗影护符的效果
//召唤宠物小喵");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 5;
//            Item.value = 150000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
//            //shade band
//            thoriumPlayer.shadeBand = true;
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<WhiteKnightMask>());
//            recipe.AddIngredient(ModContent.ItemType<WhiteKnightTabard>());
//            recipe.AddIngredient(ModContent.ItemType<WhiteKnightLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<ShadeBand>());
//            recipe.AddIngredient(ModContent.ItemType<PrismiteStaff>());
//            recipe.AddIngredient(ModContent.ItemType<FrostFang>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}