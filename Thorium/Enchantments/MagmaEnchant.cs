//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.Magma;
//using ThoriumMod.Items.Misc;
//using ThoriumMod.Items.BasicAccessories;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class MagmaEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Magma Enchantment");
//            /* Tooltip.SetDefault(
//@"'Bursting with heat'
//Inflicts fire damage on melee attack
//Increases effectiveness of On Fire! and Singed debuffs
//Effects of Spring Steps, Slag Stompers, and Molten Spear Tip"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "熔岩魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'充斥热能'
//火焰环绕着你的盔甲和近战武器
//随着时间的推移,被你点燃或烧伤的敌人会受到额外的伤害
//拥有弹簧鞋, 熔渣重踏和炽热枪尖的效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = ItemRarityID.Green;
//            Item.value = 60000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.MagmaEffect))
//            {
//                string oldSetBonus = player.setBonus;
//                thorium.GetItem("MagmaHelmet").UpdateArmorSet(player);
//                player.setBonus = oldSetBonus;
//            }

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.SpringSteps))
//            {
//                thorium.GetItem("SpringSteps").UpdateAccessory(player, hideVisual);
//            }
                
//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.SlagStompers))
//            {
//                thorium.GetItem("SlagStompers").UpdateAccessory(player, hideVisual);
//            }

//            thorium.GetItem("MoltenSpearTip").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<MagmaHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<MagmaChestGuard>());
//            recipe.AddIngredient(ModContent.ItemType<MagmaGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<SpringSteps>());
//            recipe.AddIngredient(ModContent.ItemType<SlagStompers>());
//            recipe.AddIngredient(ModContent.ItemType<MoltenSpearTip>());

//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
