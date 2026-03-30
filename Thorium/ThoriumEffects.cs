//using System;
//using System.Collections.Generic;
//using System.Linq;
//using Microsoft.Xna.Framework;
//using Terraria;
//using Terraria.Audio;
//using Terraria.ID;
//using Terraria.ModLoader;

//using ThoriumMod;
//using ThoriumMod.Projectiles;
//using ThoriumMod.Buffs;


//namespace FargowiltasSoulsDLC
//{
//    public partial class FargoDLCPlayer
//    {
//        private readonly Mod thorium = ModLoader.GetMod("ThoriumMod");

//        public bool FungusEnchant;
//        public bool WarlockEnchant;
//        public bool SacredEnchant;
//        public bool LivingWoodEnchant;
//        public bool DepthEnchant;
//        public bool KnightEnchant;
//        public bool IllumiteEnchant;
//        public bool JesterEnchant;
//        public bool WhiteDwarfEnchant;
//        public bool YewEnchant;
//        public bool CryoEnchant;
//        public bool TideHunterEnchant;
//        public bool BronzeEnchant;
//        public bool TideTurnerEnchant;
//        public bool AssassinEnchant;
//        public bool PyroEnchant;
//        public bool ThoriumEnchant;
//        public bool SpiritTrapperEnchant;
//        public bool LifeBloomEnchant;
//        public bool LichEnchant;
//        public bool DemonBloodEnchant;
//        public bool MixTape;
//        public bool ConduitEnchant;
//        //public bool DragonEnchant;
//        //public bool FleshEnchant;

//        public bool ThoriumSoul;

//        public void ThoriumResetEffects()
//        {
//            FungusEnchant = false;
//            WarlockEnchant = false;
//            SacredEnchant = false;
//            LivingWoodEnchant = false;
//            DepthEnchant = false;
//            KnightEnchant = false;
//            IllumiteEnchant = false;
//            JesterEnchant = false;
//            WhiteDwarfEnchant = false;
//            YewEnchant = false;
//            CryoEnchant = false;
//            TideHunterEnchant = false;
//            BronzeEnchant = false;
//            TideTurnerEnchant = false;
//            AssassinEnchant = false;
//            PyroEnchant = false;
//            ThoriumEnchant = false;
//            SpiritTrapperEnchant = false;
//            LifeBloomEnchant = false;
//            LichEnchant = false;
//            DemonBloodEnchant = false;
//            MixTape = false;
//            ConduitEnchant = false;
//            //DragonEnchant = false;
//            //FleshEnchant = false;

//            ThoriumSoul = false;
//        }

//        private void ThoriumPostUpdate()
//        {
//            if (SpiritTrapperEnchant && Player.ownedProjectileCounts[thorium.Find<ModProjectile>("SpiritTrapperSpirit").Type] >= 5)
//            {
//                Player.statLife += 10;
//                Player.HealEffect(10, true);
//                for (int num23 = 0; num23 < 5; num23++)
//                {
//                    Projectile.NewProjectile(Player.Center.X, Player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("SpiritTrapperVisual").Type, 0, 0f, Player.whoAmI, (float)num23, 0f);
//                }
//                for (int num24 = 0; num24 < 1000; num24++)
//                {
//                    Projectile projectile3 = Main.projectile[num24];
//                    if (projectile3.active && projectile3.type == thorium.Find<ModProjectile>("SpiritTrapperSpirit").Type)
//                    {
//                        projectile3.Kill();
//                    }
//                }
//            }
//        }

//        private void ThoriumModifyProj(Projectile proj, NPC target, int damage, bool crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();

//            if (FungusEnchant && !ThoriumSoul && Main.rand.Next(5) == 0)
//                target.AddBuff(thorium.Find<ModBuff>("Mycelium").Type, 120);

//            if (proj.type == thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type || proj.type == thorium.Find<ModProjectile>("PyroBurst").Type || proj.type == thorium.Find<ModProjectile>("LightStrike").Type || proj.type == thorium.Find<ModProjectile>("WhiteFlare").Type || proj.type == thorium.Find<ModProjectile>("CryoDamage").Type || proj.type == thorium.Find<ModProjectile>("MixtapeNote").Type || proj.type == thorium.Find<ModProjectile>("DragonPulse").Type)
//            {
//                return;
//            }

//            if (TideTurnerEnchant)
//            {
//                //tide turner daggers
//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.TideDaggers) && Player.ownedProjectileCounts[thorium.Find<ModProjectile>("TideDagger").Type] < 24 && proj.type != thorium.Find<ModProjectile>("ThrowingGuideFollowup").Type && proj.type != thorium.Find<ModProjectile>("TideDagger").Type && target.type != NPCID.TargetDummy && Main.rand.Next(5) == 0)
//                {
//                    FargoDLCGlobalProjectile.XWay(4, Player.position, thorium.Find<ModProjectile>("TideDagger").Type, 3, (int)(proj.damage * 0.75), 3);
//                    SoundEngine.PlaySound(SoundID.Item43, Player.position);
//                }
//                //mini crits
//                if (thoriumPlayer.tideOrb > 0 && !crit)
//                {
//                    float num = 30f;
//                    int num2 = 0;
//                    while ((float)num2 < num)
//                    {
//                        Vector2 vector = Vector2.UnitX * 0f;
//                        vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num2 * (6.28318548f / num)), default(Vector2)) * new Vector2(12f, 12f);
//                        vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(target.velocity), default(Vector2));
//                        int num3 = Dust.NewDust(target.Center, 0, 0, 176, 0f, 0f, 0, default(Color), 1f);
//                        Main.dust[num3].scale = 1.5f;
//                        Main.dust[num3].noGravity = true;
//                        Main.dust[num3].position = target.Center + vector;
//                        Main.dust[num3].velocity = target.velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 1f;
//                        int num4 = num2;
//                        num2 = num4 + 1;
//                    }
//                    crit = true;
//                    damage = (int)((double)damage * 0.75);
//                    thoriumPlayer.tideOrb--;
//                }
//            }

//            if (AssassinEnchant)
//            {
//                //assassin duplicate damage
//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.AssassinDamage) && Utils.NextFloat(Main.rand) < 0.1f)
//                {
//                    SoundEngine.PlaySound(SoundID.Item92, target.position);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)((float)proj.damage * 1.15f), 0f, Main.myPlayer, 0f, 0f);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//                //insta kill
//                if (target.type != NPCID.TargetDummy && target.lifeMax < 100000 && Utils.NextFloat(Main.rand) < 0.05f)
//                {
//                    if ((target.boss || NPCID.Sets.BossHeadTextures[target.type] > -1) && target.life < target.lifeMax * 0.05)
//                    {
//                        CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), new Color(135, 255, 45), "ERADICATED", false, false);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)(target.lifeMax * 1.25f), 0f, Main.myPlayer, 0f, 0f);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    }
//                    else if (NPCID.Sets.BossHeadTextures[target.type] < 0)
//                    {
//                        CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), new Color(135, 255, 45), "ERADICATED", false, false);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)(target.lifeMax * 1.25f), 0f, Main.myPlayer, 0f, 0f);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    }
//                }
//            }

//            if (PyroEnchant)
//            {
//                //pyro
//                target.AddBuff(24, 300, true);
//                target.AddBuff(thorium.Find<ModBuff>("Singed").Type, 300, true);

//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.PyromancerBursts) && proj.type != thorium.Find<ModProjectile>("PyroBurst").Type)
//                {
//                    Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("PyroBurst").Type, 100, 1f, Main.myPlayer, 0f, 0f);
//                    Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("PyroExplosion2").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//            }

//            if (BronzeEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.BronzeLightning) && Main.rand.Next(5) == 0 && proj.type != thorium.Find<ModProjectile>("LightStrike").Type && proj.type != thorium.Find<ModProjectile>("ThrowingGuideFollowup").Type)
//            {
//                target.immune[proj.owner] = 5;
//                Projectile.NewProjectile(target.Center.X, target.Center.Y - 600f, 0f, 15f, thorium.Find<ModProjectile>("LightStrike").Type, (int)(proj.damage / 4), 1f, proj.owner, 0f, 0f);
//            }

//            //white dwarf
//            if (WhiteDwarfEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.WhiteDwarf) && crit)
//            {
//                SoundEngine.PlaySound(SoundID.Item92, target.position);
//                Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("WhiteFlare").Type, (int)((float)target.lifeMax * 0.001f), 0f, Main.myPlayer, 0f, 0f);
//            }

//            //yew wood
//            if (YewEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.YewCrits) && !crit)
//            {
//                thoriumPlayer.yewChargeTimer = 120;
//                if (Player.ownedProjectileCounts[thorium.Find<ModProjectile>("YewVisual").Type] < 1)
//                {
//                    Projectile.NewProjectile(Player.Center.X, Player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("YewVisual").Type, 0, 0f, Player.whoAmI, 0f, 0f);
//                }
//                if (thoriumPlayer.yewCharge < 4)
//                {
//                    thoriumPlayer.yewCharge++;
//                }
//                else
//                {
//                    crit = true;
//                    damage = (int)((double)damage * 0.75);
//                    thoriumPlayer.yewCharge = 0;
//                }
//            }

//            //cryo
//            if (CryoEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.CryoDamage))
//            {
//                target.AddBuff(ModContent.BuffType<EnemyFrozen>(), 120, false);
//                Projectile.NewProjectile(target.Center, Vector2.Zero, ModContent.ProjectileType<ReactionNitrogen>(), 0, 0f, Main.myPlayer, 0f, 0f);
//            }

//            if (WarlockEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.WarlockWisps) && !(proj.ModProjectile is ThoriumProjectile && ((ThoriumProjectile)proj.ModProjectile).radiant))
//            {
//                //warlock
//                if (crit && Player.ownedProjectileCounts[thorium.Find<ModProjectile>("ShadowWisp").Type] < 15)
//                {
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, -2f, thorium.Find<ModProjectile>("ShadowWisp").Type, (int)((float)proj.damage * 0.75f), 0f, Main.myPlayer, 0f, 0f);
//                }
//            }
//        }

//        private void ThoriumModifyNPC(NPC target, Item item, int damage, bool crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();

//            if (FungusEnchant && !ThoriumSoul && Main.rand.Next(5) == 0)
//                target.AddBuff(thorium.Find<ModBuff>("Mycelium").Type, 120);

//            if (TideTurnerEnchant)
//            {
//                //tide turner daggers
//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.TideDaggers) && Player.ownedProjectileCounts[thorium.Find<ModProjectile>("TideDagger").Type] < 24 && target.type != NPCID.TargetDummy && Main.rand.Next(5) == 0)
//                {
//                    FargoDLCGlobalProjectile.XWay(4, Player.position, thorium.Find<ModProjectile>("TideDagger").Type, 3, (int)(item.damage * 0.75), 3);
//                    SoundEngine.PlaySound(SoundID.Item43, Player.position);
//                }
//                //mini crits
//                if (thoriumPlayer.tideOrb > 0 && !crit)
//                {
//                    float num = 30f;
//                    int num2 = 0;
//                    while ((float)num2 < num)
//                    {
//                        Vector2 vector = Vector2.UnitX * 0f;
//                        vector += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num2 * (6.28318548f / num)), default(Vector2)) * new Vector2(12f, 12f);
//                        vector = Utils.RotatedBy(vector, (double)Utils.ToRotation(target.velocity), default(Vector2));
//                        int num3 = Dust.NewDust(target.Center, 0, 0, 176, 0f, 0f, 0, default(Color), 1f);
//                        Main.dust[num3].scale = 1.5f;
//                        Main.dust[num3].noGravity = true;
//                        Main.dust[num3].position = target.Center + vector;
//                        Main.dust[num3].velocity = target.velocity * 0f + Utils.SafeNormalize(vector, Vector2.UnitY) * 1f;
//                        int num4 = num2;
//                        num2 = num4 + 1;
//                    }
//                    crit = true;
//                    damage = (int)((double)damage * 0.75);
//                    thoriumPlayer.tideOrb--;
//                }
//            }

//            if (AssassinEnchant)
//            {
//                //assassin duplicate damage
//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.AssassinDamage) && Utils.NextFloat(Main.rand) < 0.1f)
//                {
//                    SoundEngine.PlaySound(SoundID.Item92, target.position);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)((float)item.damage * 1.15f), 0f, Main.myPlayer, 0f, 0f);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//                //insta kill
//                if (target.type != NPCID.TargetDummy && target.lifeMax < 100000 && Utils.NextFloat(Main.rand) < 0.05f)
//                {
//                    if ((target.boss || NPCID.Sets.BossHeadTextures[target.type] > -1) && target.life < target.lifeMax * 0.05)
//                    {
//                        CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), new Color(135, 255, 45), "ERADICATED", false, false);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)(target.lifeMax * 1.25f), 0f, Main.myPlayer, 0f, 0f);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    }
//                    else if (NPCID.Sets.BossHeadTextures[target.type] < 0)
//                    {
//                        CombatText.NewText(new Rectangle((int)target.position.X, (int)target.position.Y, target.width, target.height), new Color(135, 255, 45), "ERADICATED", false, false);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type, (int)(target.lifeMax * 1.25f), 0f, Main.myPlayer, 0f, 0f);
//                        Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("MeteorPlasma").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    }
//                }
//            }

//            if (PyroEnchant)
//            {
//                //pyro
//                target.AddBuff(24, 300, true);
//                target.AddBuff(thorium.Find<ModBuff>("Singed").Type, 300, true);

//                if (SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.PyromancerBursts))
//                {
//                    Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("PyroBurst").Type, 100, 1f, Main.myPlayer, 0f, 0f);
//                    Projectile.NewProjectile(((int)target.Center.X), ((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("PyroExplosion2").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//            }

//            if (BronzeEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.BronzeLightning) && Main.rand.Next(5) == 0)
//            {
//                target.immune[Player.whoAmI] = 5;
//                Projectile.NewProjectile(target.Center.X, target.Center.Y - 600f, 0f, 15f, thorium.Find<ModProjectile>("LightStrike").Type, (int)(item.damage / 4), 1f, Player.whoAmI, 0f, 0f);
//            }

//            //white dwarf
//            if (WhiteDwarfEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.WhiteDwarf) && crit)
//            {
//                SoundEngine.PlaySound(SoundID.Item92, target.position);
//                Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("WhiteFlare").Type, (int)((float)target.lifeMax * 0.001f), 0f, Main.myPlayer, 0f, 0f);
//            }

//            //yew wood
//            if (YewEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.YewCrits) && !crit)
//            {
//                thoriumPlayer.yewChargeTimer = 120;
//                if (Player.ownedProjectileCounts[thorium.Find<ModProjectile>("YewVisual").Type] < 1)
//                {
//                    Projectile.NewProjectile(Player.Center.X, Player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("YewVisual").Type, 0, 0f, Player.whoAmI, 0f, 0f);
//                }
//                if (thoriumPlayer.yewCharge < 4)
//                {
//                    thoriumPlayer.yewCharge++;
//                }
//                else
//                {
//                    crit = true;
//                    damage = (int)((double)damage * 0.75);
//                    thoriumPlayer.yewCharge = 0;
//                }
//            }

//            if (CryoEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.CryoDamage))
//            {
//                target.AddBuff(ModContent.BuffType<EnemyFrozen>(), 120, false);
//                Projectile.NewProjectile(target.Center, Vector2.Zero, ModContent.ProjectileType<ReactionNitrogen>(), 0, 0f, Main.myPlayer, 0f, 0f);
//            }

//            if (WarlockEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.WarlockWisps))
//            {
//                //warlock
//                if (crit && Player.ownedProjectileCounts[thorium.Find<ModProjectile>("ShadowWisp").Type] < 15)
//                {
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, -2f, thorium.Find<ModProjectile>("ShadowWisp").Type, (int)((float)item.damage * 0.75f), 0f, Main.myPlayer, 0f, 0f);
//                }
//            }
//        }

//        private void ThoriumHitProj(Projectile proj, NPC target, int damage, bool crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();

//            if (SpiritTrapperEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.SpiritTrapperWisps) && !proj.minion)
//            {
//                if (target.life < 0 && target.value > 0f)
//                {
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, -2f, thorium.Find<ModProjectile>("SpiritTrapperSpirit").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//                if (target.boss || NPCID.Sets.BossHeadTextures[target.type] > -1)
//                {
//                    thoriumPlayer.setSpiritTrapperHit++;
//                }
//            }

//            //tide hunter
//            if (TideHunterEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.TideFoam) && crit)
//            {
//                for (int n = 0; n < 10; n++)
//                {
//                    int num10 = Dust.NewDust(target.position, target.width, target.height, 217, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 100, default(Color), 1f);
//                    Main.dust[num10].noGravity = true;
//                    Main.dust[num10].noLight = true;
//                }
//                for (int num11 = 0; num11 < 200; num11++)
//                {
//                    NPC npc = Main.npc[num11];
//                    if (npc.active && npc.FindBuffIndex(thorium.Find<ModBuff>("Oozed").Type) < 0 && !npc.friendly && Vector2.Distance(npc.Center, target.Center) < 80f)
//                    {
//                        npc.AddBuff(thorium.Find<ModBuff>("Oozed").Type, 90, false);
//                    }
//                }
//            }

//            if (LichEnchant && target.life <= 0)
//            {
//                Projectile.NewProjectile(target.Center.X, target.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("SoulFragment").Type, 0, 0f, proj.owner, 0f, 0f);
//                for (int num26 = 0; num26 < 5; num26++)
//                {
//                    int num27 = Dust.NewDust(proj.position, proj.width, proj.height, 55, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 150, default(Color), 0.75f);
//                    Main.dust[num27].noGravity = true;
//                }
//                for (int num28 = 0; num28 < 5; num28++)
//                {
//                    int num29 = Dust.NewDust(proj.position, proj.width, proj.height, thorium.Find<ModDust>("HarbingerDust").Type, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 100, default(Color), 1f);
//                    Main.dust[num29].noGravity = true;
//                }
//            }

//            //life bloom
//            if (LifeBloomEnchant && target.type != NPCID.TargetDummy && Main.rand.Next(4) == 0 && thoriumPlayer.setLifeBloomMax < 50)
//            {
//                for (int l = 0; l < 10; l++)
//                {
//                    int num7 = Dust.NewDust(target.position, target.width, target.height, 44, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
//                    Main.dust[num7].noGravity = true;
//                }
//                int num8 = Main.rand.Next(1, 4);
//                Player.statLife += num8;
//                Player.HealEffect(num8, true);
//                thoriumPlayer.setLifeBloomMax += num8;
//            }

//            //demon blood
//            if (DemonBloodEnchant && target.type != NPCID.TargetDummy && !thoriumPlayer.bloodChargeExhaust)
//            {
//                thoriumPlayer.bloodCharge++;
//                //thoriumPlayer.bloodc bloodChargeTimer = 120;
//                if (Player.ownedProjectileCounts[thorium.Find<ModProjectile>("DemonBloodVisual").Type] < 1)
//                {
//                    Projectile.NewProjectile(Player.Center.X, Player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("DemonBloodVisual").Type, 0, 0f, Player.whoAmI, 0f, 0f);
//                }
//                if (thoriumPlayer.bloodCharge >= 5)
//                {
//                    Player.statLife += damage / 5;
//                    Player.HealEffect(damage / 5, true);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("BloodBoom").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    damage = (int)((float)damage * 2f);
//                    Player.AddBuff(thorium.Find<ModBuff>("DemonBloodExhaust").Type, 600, true);
//                    thoriumPlayer.bloodCharge = 0;
//                }
//            }

//            if (proj.type == thorium.Find<ModProjectile>("MeteorPlasmaDamage").Type || proj.type == thorium.Find<ModProjectile>("PyroBurst").Type || proj.type == thorium.Find<ModProjectile>("LightStrike").Type || proj.type == thorium.Find<ModProjectile>("WhiteFlare").Type || proj.type == thorium.Find<ModProjectile>("CryoDamage").Type || proj.type == thorium.Find<ModProjectile>("MixtapeNote").Type || proj.type == thorium.Find<ModProjectile>("DragonPulse").Type)
//            {
//                return;
//            }

//            //mixtape
//            if (MixTape && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.MixTape) && crit && proj.type != thorium.Find<ModProjectile>("MixtapeNote").Type)
//            {
//                int num23 = Main.rand.Next(3);
//                SoundEngine.PlaySound(SoundID.Item73, target.position);
//                for (int n = 0; n < 5; n++)
//                {
//                    Projectile.NewProjectile(target.Center.X, target.Center.Y, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), thorium.Find<ModProjectile>("MixtapeNote").Type, (int)((float)proj.damage * 0.25f), 2f, proj.owner, (float)num23, 0f);
//                }
//            }

//            if (ThoriumEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.ThoriumDivers) && NPC.CountNPCS(thorium.Find<ModNPC>("Diverman").Type) < 5 && Main.rand.Next(20) == 0)
//            {
//                int diver = NPC.NewNPC((int)target.Center.X, (int)target.Center.Y, thorium.Find<ModNPC>("Diverman").Type);
//                Main.npc[diver].AddBuff(BuffID.ShadowFlame, 9999999);
//                Main.npc[diver].AddBuff(BuffID.CursedInferno, 9999999);
//            }
//        }

//        private void ThoriumHitNPC(NPC target, Item item, bool crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();

//            if (SpiritTrapperEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.SpiritTrapperWisps) && !item.CountsAsClass(DamageClass.Summon))
//            {
//                if (target.life < 0 && target.value > 0f)
//                {
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, -2f, thorium.Find<ModProjectile>("SpiritTrapperSpirit").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                }
//                if (target.boss || NPCID.Sets.BossHeadTextures[target.type] > -1)
//                {
//                    thoriumPlayer.setSpiritTrapperHit++;
//                }
//            }

//            //tide hunter
//            if (TideHunterEnchant && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.TideFoam) && crit)
//            {
//                for (int n = 0; n < 10; n++)
//                {
//                    int num10 = Dust.NewDust(target.position, target.width, target.height, 217, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 100, default(Color), 1f);
//                    Main.dust[num10].noGravity = true;
//                    Main.dust[num10].noLight = true;
//                }
//                for (int num11 = 0; num11 < 200; num11++)
//                {
//                    NPC npc = Main.npc[num11];
//                    if (npc.active && npc.FindBuffIndex(thorium.Find<ModBuff>("Oozed").Type) < 0 && !npc.friendly && Vector2.Distance(npc.Center, target.Center) < 80f)
//                    {
//                        npc.AddBuff(thorium.Find<ModBuff>("Oozed").Type, 90, false);
//                    }
//                }
//            }

//            if (LichEnchant && target.life <= 0)
//            {
//                Projectile.NewProjectile(target.Center.X, target.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("SoulFragment").Type, 0, 0f, Player.whoAmI, 0f, 0f);
//                for (int num26 = 0; num26 < 5; num26++)
//                {
//                    int num27 = Dust.NewDust(target.position, target.width, target.height, 55, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 150, default(Color), 0.75f);
//                    Main.dust[num27].noGravity = true;
//                }
//                for (int num28 = 0; num28 < 5; num28++)
//                {
//                    int num29 = Dust.NewDust(target.position, target.width, target.height, thorium.Find<ModDust>("HarbingerDust").Type, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 100, default(Color), 1f);
//                    Main.dust[num29].noGravity = true;
//                }
//            }

//            //life bloom
//            if (LifeBloomEnchant && target.type != NPCID.TargetDummy && Main.rand.Next(4) == 0 && thoriumPlayer.setLifeBloomMax < 50)
//            {
//                for (int l = 0; l < 10; l++)
//                {
//                    int num7 = Dust.NewDust(target.position, target.width, target.height, 44, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 1f);
//                    Main.dust[num7].noGravity = true;
//                }
//                int num8 = Main.rand.Next(1, 4);
//                Player.statLife += num8;
//                Player.HealEffect(num8, true);
//                thoriumPlayer.setLifeBloomMax += num8;
//            }

//            //demon blood
//            if (DemonBloodEnchant && target.type != NPCID.TargetDummy && !thoriumPlayer.bloodChargeExhaust)
//            {
//                thoriumPlayer.bloodCharge++;
//                //thoriumPlayer.timer bloodChargeTimer = 120;
//                if (Player.ownedProjectileCounts[thorium.Find<ModProjectile>("DemonBloodVisual").Type] < 1)
//                {
//                    Projectile.NewProjectile(Player.Center.X, Player.Center.Y, 0f, 0f, thorium.Find<ModProjectile>("DemonBloodVisual").Type, 0, 0f, Player.whoAmI, 0f, 0f);
//                }
//                if (thoriumPlayer.bloodCharge >= 5)
//                {
//                    Player.statLife += item.damage / 5;
//                    Player.HealEffect(item.damage / 5, true);
//                    Projectile.NewProjectile((float)((int)target.Center.X), (float)((int)target.Center.Y), 0f, 0f, thorium.Find<ModProjectile>("BloodBoom").Type, 0, 0f, Main.myPlayer, 0f, 0f);
//                    item.damage = (int)((float)item.damage * 2f);
//                    Player.AddBuff(thorium.Find<ModBuff>("DemonBloodExhaust").Type, 600, true);
//                    thoriumPlayer.bloodCharge = 0;
//                }
//            }

//            //mixtape
//            if (MixTape && SoulConfig.Instance.GetValue(SoulConfig.Instance.thoriumToggles.MixTape) && crit)
//            {
//                int num23 = Main.rand.Next(3);
//                SoundEngine.PlaySound(SoundID.Item73, target.position);
//                for (int n = 0; n < 5; n++)
//                {
//                    Projectile.NewProjectile(target.Center.X, target.Center.Y, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), thorium.Find<ModProjectile>("MixtapeNote").Type, (int)((float)item.damage * 0.25f), 2f, Player.whoAmI, (float)num23, 0f);
//                }
//            }
//        }

//        private void ThoriumDamage(float dmg)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();
//            thoriumPlayer.radiantBoost += dmg;
//            thoriumPlayer.symphonicDamage += dmg;
//        }

//        private void ThoriumCrit(int crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();
//            thoriumPlayer.radiantCrit += crit;
//            thoriumPlayer.symphonicCrit += crit;
//        }

//        private void ThoriumCritEquals(int crit)
//        {
//            ThoriumPlayer thoriumPlayer = Player.GetModPlayer<ThoriumPlayer>();
//            thoriumPlayer.radiantCrit = crit;
//            thoriumPlayer.symphonicCrit = crit;
//        }
//    }
//}
