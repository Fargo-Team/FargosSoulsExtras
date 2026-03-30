//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;

//namespace FargowiltasSoulsDLC.Thorium.Forces
//{
//    public class NiflheimForce : ModItem
//    {
//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Force of Niflheim");
//            /* Tooltip.SetDefault(
//@"'A world of mist, a sign of the dead...'
//All armor bonuses from Crier, Noble, Cyber Punk, Ornate, and Maestro
//Effects of Ring of Unity, Brass Cap, and Waxy Rosin
//Effects of Auto Tuner, Metal Music Player, and Diss Track
//Effects of Concert Tickets, Conductor's Baton, Full Score, and Metronome"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "尼福尔海姆之力");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'迷雾之界, 死亡的象征...'
//增加10%灵感回复
//咒音Buff能额外持续5秒
//音波暴击使玩家的咒音增幅提升到等级4
//掉落的灵感音符双倍强度, 短暂增加音波伤害
//按下'特殊能力'键循环切换增幅状态
//同样会召唤亡灵合唱团
//拥有团结之戒, 杂集磁带和恶魔音箱的效果
//拥有自动校音器, 音乐会门票和节拍器的效果
//拥有红色播放器, 棕色和播放器和紫色播放器的效果");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 11;
//            Item.value = 600000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            Mod.GetItem("NobleEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("CyberPunkEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("MaestroEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("CrierEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("OrnateEnchant").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(null, "CrierEnchant");
//            recipe.AddIngredient(null, "NobleEnchant");
//            recipe.AddIngredient(null, "CyberPunkEnchant");
//            recipe.AddIngredient(null, "OrnateEnchant");
//            recipe.AddIngredient(null, "MaestroEnchant");

//            recipe.AddTile(TileID.LunarCraftingStation);
//            recipe.Register();
//        }
//    }
//}
