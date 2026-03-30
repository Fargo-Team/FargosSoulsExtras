//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.DemonBlood;
//using ThoriumMod.Items.BasicAccessories;
//using ThoriumMod.Items.HealerItems;
//using ThoriumMod.Items.ThrownItems;
//using ThoriumMod.Items.Consumable;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class DemonBloodEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Demon Blood Enchantment");
//            /* Tooltip.SetDefault(
//@"'Infused with Corrupt Blood'
//Dealing damage will grant you a 'Blood Charge'
//At maximum charges, your next attack will deal 2x damage and heal you for 20% of the damage dealt
//Consecutive attacks against enemies might drop flesh, which grants bonus life and damage
//Effects of Vampire Gland and Vile Flail-Core"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "魔血魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'注满了腐化之血'
//攻击提供'蓄血'Buff
//充能完毕时, 你的下一次攻击会造成双倍伤害, 并将伤害的20%转化为治疗
//连续攻击敌人时概率掉落肉, 拾取肉会获得额外生命并增加伤害
//拥有吸血鬼试剂, 魔血徽章和邪恶链锤核心的效果
//拥有血魔音箱和黄色播放器的效果
//召唤宠物泡泡虫");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 7;
//            Item.value = 200000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.DemonBloodEffect))
//            {
//                FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//                modPlayer.DemonBloodEnchant = true;
//            }

//            Mod.GetItem("FleshEnchant").UpdateAccessory(player, true);
//            thorium.GetItem("VileCore").UpdateAccessory(player, true);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<DemonBloodHelmet>());
//            recipe.AddIngredient(ModContent.ItemType<DemonBloodBreastPlate>());
//            recipe.AddIngredient(ModContent.ItemType<DemonBloodGreaves>());
//            recipe.AddIngredient(ModContent.ItemType<FleshEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<VileCore>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
