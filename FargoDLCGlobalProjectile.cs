using FargowiltasSouls.Core.Toggler;
using FargowiltasSouls;
using FargowiltasSouls.Core.ModPlayers;
using Microsoft.Xna.Framework;
using System;
using System.Diagnostics.Metrics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using FargowiltasSoulsDLC.Base.Items;

namespace FargowiltasSoulsDLC
{
    class FargoDLCGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity
        {
            get
            {
                return true;
            }
        }

        private void KillPet(Projectile projectile, Player player, int buff, bool toggle)
        {
            FargoSoulsPlayer modPlayer = player.GetModPlayer<FargoSoulsPlayer>();

            if (player.FindBuffIndex(buff) == -1)
            {
                if (player.dead || !toggle || !modPlayer.VoidSoul || !modPlayer.PetsActive)
                {
                    projectile.Kill();
                }
            }
        }


        public override void AI(Projectile projectile)
        {
            Player player = Main.player[projectile.owner];

            switch (projectile.type)
            {
                #region pets

                case ProjectileID.BabyHornet:
                    KillPet(projectile, player, BuffID.BabyHornet, player.HasEffect<HornetPetEffect>());
                    break;

                case ProjectileID.Sapling:
                    KillPet(projectile, player, BuffID.PetSapling, player.HasEffect<SaplingPetEffect>());
                    break;

                case ProjectileID.BabyFaceMonster:
                    KillPet(projectile, player, BuffID.BabyFaceMonster, player.HasEffect<FaceMonsterPetEffect>());
                    break;

                case ProjectileID.CrimsonHeart:
                    KillPet(projectile, player, BuffID.CrimsonHeart, player.HasEffect<HeartPetEffect>());
                    break;

                case ProjectileID.MagicLantern:
                    KillPet(projectile, player, BuffID.MagicLantern, player.HasEffect<LanternPetEffect>());
                    break;

                case ProjectileID.MiniMinotaur:
                    KillPet(projectile, player, BuffID.MiniMinotaur, player.HasEffect<MinotaurPetEffect>());
                    break;

                case ProjectileID.BlackCat:
                    KillPet(projectile, player, BuffID.BlackCat, player.HasEffect<CatPetEffect>());
                    break;

                case ProjectileID.Wisp:
                    KillPet(projectile, player, BuffID.Wisp, player.HasEffect<WispPetEffect>());
                    break;

                case ProjectileID.CursedSapling:
                    KillPet(projectile, player, BuffID.CursedSapling, player.HasEffect<CursedSaplingPetEffect>());
                    break;

                case ProjectileID.EyeSpring:
                    KillPet(projectile, player, BuffID.EyeballSpring, player.HasEffect<EyespringPetEffect>());
                    break;

                case ProjectileID.Turtle:
                    KillPet(projectile, player, BuffID.PetTurtle, player.HasEffect<TurtlePetEffect>());
                    break;

                case ProjectileID.PetLizard:
                    KillPet(projectile, player, BuffID.PetLizard, player.HasEffect<LizardPetEffect>());
                    break;

                case ProjectileID.Truffle:
                    KillPet(projectile, player, BuffID.BabyTruffle, player.HasEffect<TrufflePetEffect>());
                    break;

                case ProjectileID.Spider:
                    KillPet(projectile, player, BuffID.PetSpider, player.HasEffect<SpiderPetEffect>());
                    break;

                case ProjectileID.Squashling:
                    KillPet(projectile, player, BuffID.Squashling, player.HasEffect<SquashlingPetEffect>());
                    break;

                case ProjectileID.BlueFairy:
                    KillPet(projectile, player, BuffID.FairyBlue, player.HasEffect<FairyPetEffect>());
                    break;

                case ProjectileID.TikiSpirit:
                    KillPet(projectile, player, BuffID.TikiSpirit, player.HasEffect<TikiPetEffect>());
                    break;

                case ProjectileID.Penguin:
                    KillPet(projectile, player, BuffID.BabyPenguin, player.HasEffect<PenguinPetEffect>());
                    break;

                case ProjectileID.BabySnowman:
                    KillPet(projectile, player, BuffID.BabySnowman, player.HasEffect<SnowmanPetEffect>());
                    break;

                case ProjectileID.BabyGrinch:
                    KillPet(projectile, player, BuffID.BabyGrinch, player.HasEffect<GrinchPetEffect>());
                    break;

                case ProjectileID.DD2PetGato:
                    KillPet(projectile, player, BuffID.PetDD2Gato, player.HasEffect<GatoPetEffect>());
                    break;

                case ProjectileID.Parrot:
                    KillPet(projectile, player, BuffID.PetParrot, player.HasEffect<ParrotPetEffect>());
                    break;

                case ProjectileID.Puppy:
                    KillPet(projectile, player, BuffID.Puppy, player.HasEffect<PuppyPetEffect>());
                    break;

                case ProjectileID.CompanionCube:
                    KillPet(projectile, player, BuffID.CompanionCube, player.HasEffect<CubePetEffect>());
                    break;

                case ProjectileID.DD2PetDragon:
                    KillPet(projectile, player, BuffID.PetDD2Dragon, player.HasEffect<DragonPetEffect>());
                    break;

                case ProjectileID.BabySkeletronHead:
                    KillPet(projectile, player, BuffID.BabySkeletronHead, player.HasEffect<DGPetEffect>());
                    break;

                case ProjectileID.BabyDino:
                    KillPet(projectile, player, BuffID.BabyDinosaur, player.HasEffect<DinoPetEffect>());
                    break;

                case ProjectileID.BabyEater:
                    KillPet(projectile, player, BuffID.BabyEater, player.HasEffect<EaterPetEffect>());
                    break;

                case ProjectileID.ShadowOrb:
                    KillPet(projectile, player, BuffID.ShadowOrb, player.HasEffect<OrbPetEffect>());
                    break;

                case ProjectileID.SuspiciousTentacle:
                    KillPet(projectile, player, BuffID.SuspiciousTentacle, player.HasEffect<TentaclePetEffect>());
                    break;

                case ProjectileID.DD2PetGhost:
                    KillPet(projectile, player, BuffID.PetDD2Ghost, player.HasEffect<FlickerPetEffect>());
                    break;

                case ProjectileID.ZephyrFish:
                    KillPet(projectile, player, BuffID.ZephyrFish, player.HasEffect<ZephyrPetEffect>());
                    break;

                case ProjectileID.SharkPup:
                    KillPet(projectile, player, BuffID.SharkPup, player.HasEffect<SharkPetEffect>());
                    break;

                case ProjectileID.DukeFishronPet:
                    KillPet(projectile, player, BuffID.DukeFishronPet, player.HasEffect<DukePetEffect>());
                    break;

                case ProjectileID.ChesterPet:
                    KillPet(projectile, player, BuffID.ChesterPet, player.HasEffect<ChesterPetEffect>());
                    break;

                case ProjectileID.GolemPet:
                    KillPet(projectile, player, BuffID.GolemPet, player.HasEffect<GolemPetEffect>());
                    break;

                case ProjectileID.LunaticCultistPet:
                    KillPet(projectile, player, BuffID.LunaticCultistPet, player.HasEffect<LCPetEffect>());
                    break;

                case ProjectileID.DD2BetsyPet:
                    KillPet(projectile, player, BuffID.DD2BetsyPet, player.HasEffect<BetsyPetEffect>());
                    break;

                case ProjectileID.DestroyerPet:
                    KillPet(projectile, player, BuffID.DestroyerPet, player.HasEffect<DestroyerPetEffect>());
                    break;

                case ProjectileID.QueenBeePet:
                    KillPet(projectile, player, BuffID.QueenBeePet, player.HasEffect<QBPetEffect>());
                    break;

                case ProjectileID.TwinsPet:
                    KillPet(projectile, player, BuffID.TwinsPet, player.HasEffect<TwinsPetEffect>());
                    break;

                case ProjectileID.PumpkingPet:
                    KillPet(projectile, player, BuffID.PumpkingPet, player.HasEffect<PumpkingPetEffect>());
                    break;

                case ProjectileID.FairyQueenPet:
                    KillPet(projectile, player, BuffID.FairyQueenPet, player.HasEffect<EoLPetEffect>());
                    break;

                case ProjectileID.MoonLordPet:
                    KillPet(projectile, player, BuffID.MoonLordPet, player.HasEffect<MLPetEffect>());
                    break;

                case ProjectileID.SkeletronPet:
                    KillPet(projectile, player, BuffID.SkeletronPet, player.HasEffect<SkeletronPetEffect>());
                    break;

                case ProjectileID.SkeletronPrimePet:
                    KillPet(projectile, player, BuffID.SkeletronPrimePet, player.HasEffect<PrimePetEffect>());
                    break;

                case ProjectileID.EyeOfCthulhuPet:
                    KillPet(projectile, player, BuffID.EyeOfCthulhuPet, player.HasEffect<EoCPetEffect>());
                    break;

                case ProjectileID.EaterOfWorldsPet:
                    KillPet(projectile, player, BuffID.EaterOfWorldsPet, player.HasEffect<EoWPetEffect>());
                    break;

                case ProjectileID.LilHarpy:
                    KillPet(projectile, player, BuffID.LilHarpy, player.HasEffect<HarpyPetEffect>());
                    break;

                case ProjectileID.MartianPet:
                    KillPet(projectile, player, BuffID.MartianPet, player.HasEffect<MartianPetEffect>());
                    break;

                case ProjectileID.DeerclopsPet:
                    KillPet(projectile, player, BuffID.DeerclopsPet, player.HasEffect<DeerclopsPetEffect>());
                    break;

                case ProjectileID.PlanteraPet:
                    KillPet(projectile, player, BuffID.PlanteraPet, player.HasEffect<PlanteraPetEffect>());
                    break;

                case ProjectileID.EverscreamPet:
                    KillPet(projectile, player, BuffID.EverscreamPet, player.HasEffect<EverscreamPetEffect>());
                    break;

                case ProjectileID.DD2OgrePet:
                    KillPet(projectile, player, BuffID.DD2OgrePet, player.HasEffect<OgrePetEffect>());
                    break;

                case ProjectileID.GlitteryButterfly:
                    KillPet(projectile, player, BuffID.GlitteryButterfly, player.HasEffect<ButterflyPetEffect>());
                    break;

                case ProjectileID.QueenSlimePet:
                    KillPet(projectile, player, BuffID.QueenSlimePet, player.HasEffect<QSPetEffect>());
                    break;

                case ProjectileID.IceQueenPet:
                    KillPet(projectile, player, BuffID.IceQueenPet, player.HasEffect<IceQueenPetEffect>());
                    break;

                case ProjectileID.BrainOfCthulhuPet:
                    KillPet(projectile, player, BuffID.BrainOfCthulhuPet, player.HasEffect<BoCPetEffect>());
                    break;

                case ProjectileID.SugarGlider:
                    KillPet(projectile, player, BuffID.SugarGlider, player.HasEffect<GliderPetEffect>());
                    break;

                case ProjectileID.KingSlimePet:
                    KillPet(projectile, player, BuffID.KingSlimePet, player.HasEffect<KSPetEffect>());
                    break;

                case ProjectileID.Plantero:
                    KillPet(projectile, player, BuffID.Plantero, player.HasEffect<PlanteroPetEffect>());
                    break;

                case ProjectileID.ShadowMimic:
                    KillPet(projectile, player, BuffID.ShadowMimic, player.HasEffect<MimicPetEffect>());
                    break;

                case ProjectileID.VoltBunny:
                    KillPet(projectile, player, BuffID.VoltBunny, player.HasEffect<VoltPetEffect>());
                    break;

                case ProjectileID.BabyRedPanda:
                    KillPet(projectile, player, BuffID.BabyRedPanda, player.HasEffect<PandaPetEffect>());
                    break;

                case ProjectileID.FennecFox:
                    KillPet(projectile, player, BuffID.FennecFox, player.HasEffect<FoxPetEffect>());
                    break;

                case ProjectileID.DynamiteKitten:
                    KillPet(projectile, player, BuffID.DynamiteKitten, player.HasEffect<KittenPetEffect>());
                    break;

                case ProjectileID.PigPet:
                    KillPet(projectile, player, BuffID.PigPet, player.HasEffect<PigmanPetEffect>());
                    break;

                case ProjectileID.BabyImp:
                    KillPet(projectile, player, BuffID.BabyImp, player.HasEffect<ImpPetEffect>());
                    break;

                case ProjectileID.BabyWerewolf:
                    KillPet(projectile, player, BuffID.BabyWerewolf, player.HasEffect<WerewolfPetEffect>());
                    break;

                case ProjectileID.GlommerPet:
                    KillPet(projectile, player, BuffID.GlommerPet, player.HasEffect<GlommerPetEffect>());
                    break;

                case ProjectileID.UpbeatStar:
                    KillPet(projectile, player, BuffID.UpbeatStar, player.HasEffect<EsteePetEffect>());
                    break;

                case ProjectileID.DirtiestBlock:
                    KillPet(projectile, player, BuffID.DirtiestBlock, player.HasEffect<DirtPetEffect>());
                    break;

                case ProjectileID.JunimoPet:
                    KillPet(projectile, player, BuffID.JunimoPet, player.HasEffect<JunimoPetEffect>());
                    break;

                case ProjectileID.Spiffo:
                    KillPet(projectile, player, BuffID.Spiffo, player.HasEffect<SpiffoPetEffect>());
                    break;

                case ProjectileID.BlueChickenPet:
                    KillPet(projectile, player, BuffID.BlueChickenPet, player.HasEffect<ChickenPetEffect>());
                    break;

                case ProjectileID.CavelingGardener:
                    KillPet(projectile, player, BuffID.CavelingGardener, player.HasEffect<CavelingPetEffect>());
                    break;

                #endregion

                default:
                    break;
            }

           
        }
    }
}
