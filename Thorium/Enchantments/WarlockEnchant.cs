//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.NPCs;
//using ThoriumMod.Items.HealerItems;
//using ThoriumMod.Items.Tracker;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class WarlockEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Warlock Enchantment");
//            /* Tooltip.SetDefault(
//@"'Better than a wizard'
//Critical strikes will generate up to 15 shadow wisps
//Pressing the 'Special Ability' key will unleash every stored shadow wisp towards your cursor's position
//Effects of Demon Tongue and Dark Effigy"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "术士魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'比巫师更强'
//暴击产生至多15个暗影魂火
//按下'特殊能力'键向光标方向释放所有存留的暗影魂火
//拥有恶魔之舌的效果
//召唤小恶魔攻击敌人");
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

//            FargoDLCPlayer modPlayer = player.GetModPlayer<FargoDLCPlayer>();
//            ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
//            //set bonus
//            thoriumPlayer.warlockSet = true;

//            //demon tongue
//            thoriumPlayer.darkAura = true;
//            thoriumPlayer.radiantLifeCost = 2;

//            //dark effigy
//            thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();

//            for (int i = 0; i < 200; i++)
//            {
//                NPC npc = Main.npc[i];
//                if (npc.active && !npc.friendly && (npc.shadowFlame || npc.GetGlobalNPC<ThoriumGlobalNPC>().lightLament) && npc.DistanceSQ(player.Center) < 1000000f)
//                {
//                    thoriumPlayer.effigy++;
//                }
//            }
//            if (thoriumPlayer.effigy > 0)
//            {
//                player.AddBuff(thorium.Find<ModBuff>("EffigyRegen").Type, 2, true);
//            }
//        }
        
//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<WarlockHood>());
//            recipe.AddIngredient(ModContent.ItemType<WarlockGarb>());
//            recipe.AddIngredient(ModContent.ItemType<WarlockLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<EbonEnchant>());
//            recipe.AddIngredient(ModContent.ItemType<DemonTongue>());
//            recipe.AddIngredient(ModContent.ItemType<Effigy>());
       

//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
