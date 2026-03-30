//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Dragon;
//using ThoriumMod.Items.NPCItems;
//using ThoriumMod.Items.ThrownItems;
//using ThoriumMod.Items.BardItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class DragonEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Dragon Enchantment");
//            /* Tooltip.SetDefault(
//@"'Made from mythical scales'
//Your attacks have a chance to unleash an explosion of Dragon's Flame
//Effects of Dragon Talon Necklace and Disco Music Player"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "绿龙魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'由神秘鳞片制成'
//攻击有概率释放龙焰爆炸
//拥有龙爪项链的效果
//召唤宠物小飞龙");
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

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.DragonFlames))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("DragonMask").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }
                
//            thorium.GetItem("DragonTalonNecklace").UpdateAccessory(player, hideVisual);
//            thorium.GetItem("TunePlayerMovementSpeed").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<DragonMask>());
//            recipe.AddIngredient(ModContent.ItemType<DragonBreastplate>());
//            recipe.AddIngredient(ModContent.ItemType<DragonGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<DragonTalonNecklace>());
//            recipe.AddIngredient(ModContent.ItemType<TunePlayerMovementSpeed>());
//            recipe.AddIngredient(ModContent.ItemType<EbonyTail>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
