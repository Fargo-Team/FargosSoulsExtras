//using Terraria;
//using Terraria.ID;
//using Terraria.ModLoader;
//using ThoriumMod;
//using Terraria.Localization;
//using ThoriumMod.Items.HealerItems;

//namespace FargowiltasSoulsDLC.Thorium.Enchantments
//{
//    public class BiotechEnchant : ModItem
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public override bool IsLoadingEnabled(Mod mod)/* tModPorter Suggestion: If you return false for the purposes of manual loading, use the [Autoload(false)] attribute on your class instead */
//        {
//            return ModLoader.GetMod("ThoriumMod") != null;
//        }
        
//        public override void SetStaticDefaults()
//        {
//            // DisplayName.SetDefault("Biotech Enchantment");
//            /* Tooltip.SetDefault(
//@"'Anyways, that's how I lost my medical license'
//A biotech probe will assist you in healing your allies
//Heals ally life equal to your bonus healing"); */
//            DisplayName.AddTranslation(GameCulture.Chinese, "生物工程魔石");
//            Tooltip.AddTranslation(GameCulture.Chinese, 
//@"'不管怎样, 这就是我怎么丢掉我的行医执照的'
//召唤一个生物工程探测器协助你治疗队友
//治疗量等于你的额外治疗量");
//        }

//        public override void SetDefaults()
//        {
//            Item.width = 20;
//            Item.height = 20;
//            Item.accessory = true;
//            ItemID.Sets.ItemNoGravity[Item.type] = true;
//            Item.rare = 6;
//            Item.value = 150000;
//        }

//        public override void UpdateAccessory(Player player, bool hideVisual)
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;

//            if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.BiotechProbe))
//            {
//                ThoriumPlayer thoriumPlayer = player.GetModPlayer<ThoriumPlayer>();
//                thoriumPlayer.essenceSet = true;
//                if (player.ownedProjectileCounts[thorium.Find<ModProjectile>("LifeEssence").Type] < 1)
//                {
//                    Projectile.NewProjectile(player.Center.X, player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("LifeEssence").Type, 0, 0f, player.whoAmI, 0f, 0f);
//                }
//            }
//        }

//        public override void AddRecipes()
//        {
//            if (!FargowiltasSoulsDLC.Instance.ThoriumLoaded) return;
            
//            Recipe recipe = CreateRecipe();

//            recipe.AddIngredient(ModContent.ItemType<LifeWeaverHood>());
//            recipe.AddIngredient(ModContent.ItemType<LifeWeaverGarment>());
//            recipe.AddIngredient(ModContent.ItemType<LifeWeaverLeggings>());
//            recipe.AddIngredient(ModContent.ItemType<LifeEssenceApparatus>());
//            recipe.AddIngredient(ModContent.ItemType<NullZoneStaff>());
//            recipe.AddIngredient(ModContent.ItemType<BarrierGenerator>());


//            recipe.AddTile(TileID.CrystalBall);
//            recipe.Register();
//        }
//    }
//}
