//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;

//namespace FargowiltasSoulsDLC.Thorium.Forces
//{
//    public class AsgardForce : ModItem
//    {
//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }

//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Force of Asgard");
//            /* Tooltip.SetDefault(
//@"'What's this about Ragnarok?'
//All armor bonuses from Tide Turner, Assassin, and Pyromancer
//All armor bonuses from Dream Weaver and Rhapsodist
//Effects of Dart Pouch"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "阿斯加德之力");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'诸神黄昏是怎么回事?'
//每0.5秒产生一颗浮球
//每颗浮球都将增加防御力, 并使下一次投掷攻击变为小型暴击
//攻击有20%概率释放6把会追踪的波纹飞刀
//攻击有10%概率复制并增加15%伤害
//攻击有5%概率即死敌人
//攻击将焚烧目标及所有临近敌人
//按下'特殊能力'键开启以下效果:
//将你包裹在封闭泡泡中,
//释放熔火之灵的余烬,
//入梦并扭曲现实结构,
//获得无限灵感, 增加音波伤害和演奏速度,
//超载附近队友, 给予他们所有种类的3级咒音增幅
//召唤宠物女仆");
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

//            Mod.GetItem("TideTurnerEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("AssassinEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("PyromancerEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("DreamWeaverEnchant").UpdateAccessory(player, hideVisual);
//            Mod.GetItem("RhapsodistEnchant").UpdateAccessory(player, hideVisual);
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(null, "TideTurnerEnchant");
//            recipe.AddIngredient(null, "AssassinEnchant");
//            recipe.AddIngredient(null, "PyromancerEnchant");
//            recipe.AddIngredient(null, "DreamWeaverEnchant");
//            recipe.AddIngredient(null, "RhapsodistEnchant");

//            recipe.AddTile(ModLoader.GetMod("Fargowiltas").Find<ModTile>("CrucibleCosmosSheet").Type);
//            recipe.Register();
//        }
//    }
//}
