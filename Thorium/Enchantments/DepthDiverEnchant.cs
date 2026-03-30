//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Microsoft.Xna.Framework;
//using Terraria.Localization;
//using ThoriumMod.Items.Depths;
//using ThoriumMod.Items.QueenJelly;
//using ThoriumMod.Items.NPCItems;
//using ThoriumMod.Items.Painting;
//using ThoriumMod.Items.Donate;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class DepthDiverEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Depth Diver Enchantment");
//            /* Tooltip.SetDefault(
//@"'Become a selfless protector'
//Allows you and nearby allies to breathe underwater
//Grants the ability to swim
//You and nearby allies gain 10% increased damage and movement speed
//Effects of Sea Breeze Pendant, Bubble Magnet, and Drowned Doubloon"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "深渊潜游者魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'成为无私的保卫者'
//使你和附近的队友能够水下呼吸
//获得游泳能力
//你和附近的队友获得10%伤害和移动速度加成
//拥有海洋通行证, 泡泡磁铁和渊暗音箱的效果");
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

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.DepthDiverEffect))
//            {
//                for (int i = 0; i < 255; i++)
//                {
//                    Player player2 = Main.player[i];
//                    if (player2.active && Vector2.Distance(player2.Center, player.Center) < 250f)
//                    {
//                        player2.AddBuff(thorium.Find<ModBuff>("DepthSpeed").Type, 30, false);
//                        player2.AddBuff(thorium.Find<ModBuff>("DepthDamage").Type, 30, false);
//                        player2.AddBuff(thorium.Find<ModBuff>("DepthBreath").Type, 30, false);
//                    }
//                }
//            }

//            Mod.GetItem("OceanEnchant").UpdateAccessory(player, hideVisual);

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.DrownedDoubloon))
//            {
//                thorium.GetItem("DrownedDoubloon").UpdateAccessory(player, hideVisual);
//            }
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<DepthDiverHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<DepthDiverChestplate>());
//            recipe.AddIngredient(ModContent.ItemType<DepthDiverGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<OceanEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<DrownedDoubloon>());
//            recipe.AddIngredient(ModContent.ItemType<MagicConch>());
            
//            recipe.AddTile(TileID.DemonAltar);
//            recipe.Register();
//        }
//    }
//}
