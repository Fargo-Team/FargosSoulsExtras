//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.ThrownItems;
//using ThoriumMod.Items.Donate;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class ShadeMasterEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Shade Master Enchantment");
//            /* Tooltip.SetDefault(
//@"'Live in the shadows, and strike with precision'
//50% of the damage you take is staggered over the next 10 seconds
//Effects of Shinobi Sigil"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "暗影大师魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'匿于阴影, 致命一击'
//所受伤害的50%将被分摊到接下来的10秒内
//扔烟雾弹进行传送,获得先发制人Buff
//召唤宠物黑猫");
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

//            string oldSetBonus = player.setBonus;
//            thorium.GetItem("ShadeMasterMask").UpdateArmorSet(player);
//            player.setBonus = oldSetBonus;

//            thorium.GetItem("ShinobiSigil").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<ShadeMasterMask>());
//            recipe.AddIngredient(ModContent.ItemType<ShadeMasterGarb>());
//            recipe.AddIngredient(ModContent.ItemType<ShadeMasterTreads>());
//            recipe.AddIngredient(ModContent.ItemType<ShinobiSigil>());
//            recipe.AddIngredient(ModContent.ItemType<ShadeKunai>(), 300);
//            recipe.AddIngredient(ModContent.ItemType<TechniqueShadowDance>());

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
