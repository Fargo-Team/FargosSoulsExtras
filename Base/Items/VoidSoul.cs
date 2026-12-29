using FargowiltasSouls.Content.Items.Accessories.Souls;
using FargowiltasSouls;
using Terraria;
using Terraria.ID;
using FargowiltasSouls.Core.Toggler;
using Terraria.ModLoader;
using FargowiltasSouls.Core.ModPlayers;
using FargowiltasSouls.Content.Items.Accessories.Enchantments;
using XPT.Core.Audio.MP3Sharp.Decoding;
using Microsoft.Xna.Framework;
using Header = FargowiltasSouls.Core.Toggler.Header;
using FargowiltasSouls.Core.Toggler.Content;
using FargowiltasSouls.Core.AccessoryEffectSystem;
using System;
using Terraria.DataStructures;

namespace FargowiltasSoulsDLC.Base.Items
{
    public class VoidSoul : BaseSoul
    {
        public override float DrawScaleMultiplier => 1f;
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
        }

        public override void SetDefaults()
        {
            base.SetDefaults();

            Item.rare = -12;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            FargoSoulsPlayer modPlayer = player.GetModPlayer<FargoSoulsPlayer>();
            modPlayer.VoidSoul = true;

            player.AddEffect<DinoPetEffect>(Item);
            player.AddEffect<EaterPetEffect>(Item);
            player.AddEffect<FaceMonsterPetEffect>(Item);
            player.AddEffect<GrinchPetEffect>(Item);
            player.AddEffect<HornetPetEffect>(Item);
            player.AddEffect<ImpPetEffect>(Item);
            player.AddEffect<PenguinPetEffect>(Item);
            player.AddEffect<PandaPetEffect>(Item);
            player.AddEffect<DGPetEffect>(Item);
            player.AddEffect<SnowmanPetEffect>(Item);
            player.AddEffect<TrufflePetEffect>(Item);
            player.AddEffect<WerewolfPetEffect>(Item);
            player.AddEffect<BerniePetEffect>(Item);
            player.AddEffect<CatPetEffect>(Item);
            player.AddEffect<ChickenPetEffect>(Item);
            player.AddEffect<CavelingPetEffect>(Item);
            player.AddEffect<ChesterPetEffect>(Item);
            player.AddEffect<CubePetEffect>(Item);
            player.AddEffect<CursedSaplingPetEffect>(Item);
            player.AddEffect<DirtPetEffect>(Item);
            player.AddEffect<KittenPetEffect>(Item);
            player.AddEffect<EsteePetEffect>(Item);
            player.AddEffect<EyespringPetEffect>(Item);
            player.AddEffect<FoxPetEffect>(Item);
            player.AddEffect<ButterflyPetEffect>(Item);
            player.AddEffect<GlommerPetEffect>(Item);
            player.AddEffect<DragonPetEffect>(Item);
            player.AddEffect<JunimoPetEffect>(Item);
            player.AddEffect<HarpyPetEffect>(Item);
            player.AddEffect<LizardPetEffect>(Item);
            player.AddEffect<MinotaurPetEffect>(Item);
            player.AddEffect<ParrotPetEffect>(Item);
            player.AddEffect<PigmanPetEffect>(Item);
            player.AddEffect<PlanteroPetEffect>(Item);
            player.AddEffect<GatoPetEffect>(Item);
            player.AddEffect<PuppyPetEffect>(Item);
            player.AddEffect<SaplingPetEffect>(Item);
            player.AddEffect<SpiderPetEffect>(Item);
            player.AddEffect<MimicPetEffect>(Item);
            player.AddEffect<SharkPetEffect>(Item);
            player.AddEffect<SpiffoPetEffect>(Item);
            player.AddEffect<SquashlingPetEffect>(Item);
            player.AddEffect<GliderPetEffect>(Item);
            player.AddEffect<TikiPetEffect>(Item);
            player.AddEffect<TurtlePetEffect>(Item);
            player.AddEffect<VoltPetEffect>(Item);
            player.AddEffect<ZephyrPetEffect>(Item);

            player.AddEffect<BetsyPetEffect>(Item);
            player.AddEffect<BoCPetEffect>(Item);
            player.AddEffect<DeerclopsPetEffect>(Item);
            player.AddEffect<DukePetEffect>(Item);
            player.AddEffect<EoWPetEffect>(Item);
            player.AddEffect<EverscreamPetEffect>(Item);
            player.AddEffect<EoCPetEffect>(Item);
            player.AddEffect<IceQueenPetEffect>(Item);
            player.AddEffect<KSPetEffect>(Item);
            player.AddEffect<LCPetEffect>(Item);
            player.AddEffect<MartianPetEffect>(Item);
            player.AddEffect<MLPetEffect>(Item);
            player.AddEffect<OgrePetEffect>(Item);
            player.AddEffect<PlanteraPetEffect>(Item);
            player.AddEffect<QBPetEffect>(Item);
            player.AddEffect<QSPetEffect>(Item);
            player.AddEffect<PrimePetEffect>(Item);
            player.AddEffect<SkeletronPetEffect>(Item);
            player.AddEffect<DestroyerPetEffect>(Item);
            player.AddEffect<TwinsPetEffect>(Item);

            player.AddEffect<OrbPetEffect>(Item);
            player.AddEffect<HeartPetEffect>(Item);
            player.AddEffect<LanternPetEffect>(Item);
            player.AddEffect<FairyPetEffect>(Item);
            player.AddEffect<FlickerPetEffect>(Item);
            player.AddEffect<WispPetEffect>(Item);
            player.AddEffect<TentaclePetEffect>(Item);
            player.AddEffect<PumpkingPetEffect>(Item);
            player.AddEffect<GolemPetEffect>(Item);
            player.AddEffect<EoLPetEffect>(Item);


        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.AmberMosquito)
                .AddIngredient(ItemID.EatersBone)
                .AddIngredient(ItemID.BoneRattle)
                .AddIngredient(ItemID.BabyGrinchMischiefWhistle)
                .AddIngredient(ItemID.Nectar)
                .AddIngredient(ItemID.HellCake)
                .AddIngredient(ItemID.Fish)
                .AddIngredient(ItemID.BambooLeaf)
                .AddIngredient(ItemID.BoneKey)
                .AddIngredient(ItemID.ToySled)
                .AddIngredient(ItemID.StrangeGlowingMushroom)
                .AddIngredient(ItemID.FullMoonSqueakyToy)
                .AddIngredient(ItemID.BerniePetItem)
                .AddIngredient(ItemID.UnluckyYarn)
                .AddIngredient(ItemID.ChesterPetItem)
                .AddIngredient(ItemID.CompanionCube)
                .AddIngredient(ItemID.CursedSapling)
                .AddIngredient(ItemID.BallOfFuseWire)
                .AddIngredient(ItemID.CelestialWand)
                .AddIngredient(ItemID.EyeSpring)
                .AddIngredient(ItemID.ExoticEasternChewToy)
                .AddIngredient(ItemID.BedazzledNectar)
                .AddIngredient(ItemID.GlommerPetItem)
                .AddIngredient(ItemID.DD2PetDragon)
                .AddIngredient(ItemID.BirdieRattle)
                .AddIngredient(ItemID.LizardEgg)
                .AddIngredient(ItemID.TartarSauce)
                .AddIngredient(ItemID.ParrotCracker)
                .AddIngredient(ItemID.PigPetItem)
                .AddIngredient(ItemID.MudBud)
                .AddIngredient(ItemID.DD2PetGato)
                .AddIngredient(ItemID.DogWhistle)
                .AddIngredient(ItemID.Seedling)
                .AddIngredient(ItemID.SpiderEgg)
                .AddIngredient(ItemID.OrnateShadowKey)
                .AddIngredient(ItemID.SharkBait)
                .AddIngredient(ItemID.MagicalPumpkinSeed)
                .AddIngredient(ItemID.EucaluptusSap)
                .AddIngredient(ItemID.TikiTotem)
                .AddIngredient(ItemID.Seaweed)
                .AddIngredient(ItemID.LightningCarrot)
                .AddIngredient(ItemID.ZephyrFish)
                .AddIngredient(ItemID.ShadowOrb)
                .AddIngredient(ItemID.CrimsonHeart)
                .AddIngredient(ItemID.MagicLantern)
                .AddIngredient(ItemID.FairyBell)
                .AddIngredient(ItemID.DD2PetGhost)
                .AddIngredient(ItemID.WispinaBottle)
                .AddIngredient(ItemID.SuspiciousLookingTentacle)
                .AddIngredient(ItemID.KingSlimePetItem)
                .AddIngredient(ItemID.EyeOfCthulhuPetItem)
                .AddIngredient(ItemID.EaterOfWorldsBossBag)
                .AddIngredient(ItemID.BrainOfCthulhuPetItem)
                .AddIngredient(ItemID.DeerclopsPetItem)
                .AddIngredient(ItemID.QueenBeePetItem)
                .AddIngredient(ItemID.SkeletronPetItem)
                .AddIngredient(ItemID.QueenSlimePetItem)
                .AddIngredient(ItemID.DestroyerPetItem)
                .AddIngredient(ItemID.TwinsPetItem)
                .AddIngredient(ItemID.SkeletronPrimePetItem)
                .AddIngredient(ItemID.DD2OgrePetItem)
                .AddIngredient(ItemID.PlanteraPetItem)
                .AddIngredient(ItemID.PumpkingPetItem)
                .AddIngredient(ItemID.EverscreamPetItem)
                .AddIngredient(ItemID.IceQueenPetItem)
                .AddIngredient(ItemID.DukeFishronPetItem)
                .AddIngredient(ItemID.GolemPetItem)
                .AddIngredient(ItemID.FairyQueenPetItem)
                .AddIngredient(ItemID.DD2BetsyPetItem)
                .AddIngredient(ItemID.MartianPetItem)
                .AddIngredient(ItemID.LunaticCultistPetItem)
                .AddIngredient(ItemID.MoonLordPetItem)
                .AddTile(ModContent.Find<ModTile>("Fargowiltas", "CrucibleCosmosSheet"))
                .Register();
        } 

        public static void AddPet(Player player, int petId, IEntitySource source)
        {
            if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[petId] < 1)
            {
                FargoSoulsUtil.NewSummonProjectile(source, player.Center, Vector2.Zero, petId, 0, 0, Main.myPlayer);
            }
        }
    }

    public class DinoPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.AmberMosquito;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyDino, player.GetSource_EffectItem<DinoPetEffect>()); 
        }
    }

    public class EaterPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EatersBone;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyEater, player.GetSource_EffectItem<EaterPetEffect>());
        }
    }

    public class FaceMonsterPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BoneRattle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyFaceMonster, player.GetSource_EffectItem<FaceMonsterPetEffect>());
        }
    }

    public class GrinchPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BabyGrinchMischiefWhistle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyGrinch, player.GetSource_EffectItem<GrinchPetEffect>());
        }
    }

    public class HornetPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.Nectar;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyHornet, player.GetSource_EffectItem<HornetPetEffect>());
        }
    }

    public class ImpPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.HellCake;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyImp, player.GetSource_EffectItem<ImpPetEffect>());
        }
    }

    public class PenguinPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.Fish;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Penguin, player.GetSource_EffectItem<PenguinPetEffect>());
        }
    }

    public class PandaPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BambooLeaf;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyRedPanda, player.GetSource_EffectItem<PandaPetEffect>());
        }
    }

    public class DGPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BoneKey;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabySkeletronHead, player.GetSource_EffectItem<DGPetEffect>());
        }
    }

    public class SnowmanPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ToySled;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabySnowman, player.GetSource_EffectItem<SnowmanPetEffect>());
        }
    }

    public class TrufflePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.StrangeGlowingMushroom;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Truffle, player.GetSource_EffectItem<TrufflePetEffect>());
        }
    }

    public class WerewolfPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.FullMoonSqueakyToy;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabyWerewolf, player.GetSource_EffectItem<WerewolfPetEffect>());
        }
    }

    public class BerniePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BerniePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BerniePet, player.GetSource_EffectItem<BerniePetEffect>());
        }
    }

    public class CatPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.UnluckyYarn;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BlackCat, player.GetSource_EffectItem<CatPetEffect>());
        }
    }

    public class ChickenPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BlueEgg;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BlueChickenPet, player.GetSource_EffectItem<ChickenPetEffect>());
        }
    }

    public class CavelingPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.GlowTulip;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.CavelingGardener, player.GetSource_EffectItem<CavelingPetEffect>());
        }
    }

    public class ChesterPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ChesterPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.ChesterPet, player.GetSource_EffectItem<ChesterPetEffect>());
        }
    }

    public class CubePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.CompanionCube;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.CompanionCube, player.GetSource_EffectItem<CubePetEffect>());
        }
    }

    public class CursedSaplingPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.CursedSapling;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.CursedSapling, player.GetSource_EffectItem<CursedSaplingPetEffect>());
        }
    }

    public class DirtPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DirtiestBlock;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DirtiestBlock, player.GetSource_EffectItem<DirtPetEffect>());
        }
    }

    public class KittenPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BallOfFuseWire;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DynamiteKitten, player.GetSource_EffectItem<KittenPetEffect>());
        }
    }

    public class EsteePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.CelestialWand;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.UpbeatStar, player.GetSource_EffectItem<EsteePetEffect>());
        }
    }

    public class EyespringPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EyeSpring;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.EyeSpring, player.GetSource_EffectItem<EyespringPetEffect>());
        }
    }

    public class FoxPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ExoticEasternChewToy;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.FennecFox, player.GetSource_EffectItem<FoxPetEffect>());
        }
    }

    public class ButterflyPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BedazzledNectar;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.GlitteryButterfly, player.GetSource_EffectItem<ButterflyPetEffect>());
        }
    }

    public class GlommerPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.GlommerPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.GlommerPet, player.GetSource_EffectItem<GlommerPetEffect>());
        }
    }

    public class DragonPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DD2PetDragon;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DD2PetDragon, player.GetSource_EffectItem<DragonPetEffect>());
        }
    }

    public class JunimoPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.JunimoPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.JunimoPet, player.GetSource_EffectItem<JunimoPetEffect>());
        }
    }

    public class HarpyPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BirdieRattle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.LilHarpy, player.GetSource_EffectItem<HarpyPetEffect>());
        }
    }

    public class LizardPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.LizardEgg;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.PetLizard, player.GetSource_EffectItem<LizardPetEffect>());
        }
    }

    public class MinotaurPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.TartarSauce;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.MiniMinotaur, player.GetSource_EffectItem<MinotaurPetEffect>());
        }
    }

    public class ParrotPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ParrotCracker;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Parrot, player.GetSource_EffectItem<ParrotPetEffect>());
        }
    }

    public class PigmanPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.PigPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.PigPet, player.GetSource_EffectItem<PigmanPetEffect>());
        }
    }

    public class PlanteroPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.MudBud;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Plantero, player.GetSource_EffectItem<PlanteroPetEffect>());
        }
    }

    public class GatoPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DD2PetGato;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DD2PetGato, player.GetSource_EffectItem<GatoPetEffect>());
        }
    }

    public class PuppyPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DogWhistle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Puppy, player.GetSource_EffectItem<PuppyPetEffect>());
        }
    }

    public class SaplingPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.Seedling;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Sapling, player.GetSource_EffectItem<SaplingPetEffect>());
        }
    }

    public class SpiderPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SpiderEgg;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BabySpider, player.GetSource_EffectItem<SpiderPetEffect>());
        }
    }

    public class MimicPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.OrnateShadowKey;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.ShadowMimic, player.GetSource_EffectItem<MimicPetEffect>());
        }
    }

    public class SharkPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SharkBait;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.SharkPup, player.GetSource_EffectItem<SharkPetEffect>());
        }
    }

    public class SpiffoPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SpiffoPlush;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Spiffo, player.GetSource_EffectItem<SpiffoPetEffect>());
        }
    }

    public class SquashlingPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.MagicalPumpkinSeed;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Squashling, player.GetSource_EffectItem<SquashlingPetEffect>());
        }
    }

    public class GliderPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EucaluptusSap;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.SugarGlider, player.GetSource_EffectItem<GliderPetEffect>());
        }
    }

    public class TikiPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.TikiTotem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.TikiSpirit, player.GetSource_EffectItem<TikiPetEffect>());
        }
    }

    public class TurtlePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.Seaweed;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Turtle, player.GetSource_EffectItem<TurtlePetEffect>());
        }
    }

    public class VoltPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.LightningCarrot;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.VoltBunny, player.GetSource_EffectItem<VoltPetEffect>());
        }
    }

    public class ZephyrPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ZephyrFish;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.ZephyrFish, player.GetSource_EffectItem<ZephyrPetEffect>());
        }
    }

    public class OrbPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.ShadowOrb;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.ShadowOrb, player.GetSource_EffectItem<OrbPetEffect>());
        }
    }

    public class HeartPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.CrimsonHeart;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.CrimsonHeart, player.GetSource_EffectItem<HeartPetEffect>());
        }
    }

    public class LanternPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.MagicLantern;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.MagicLantern, player.GetSource_EffectItem<LanternPetEffect>());
        }
    }

    public class FairyPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.FairyBell;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BlueFairy, player.GetSource_EffectItem<FairyPetEffect>());
        }
    }

    public class FlickerPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DD2PetGhost;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DD2PetGhost, player.GetSource_EffectItem<FlickerPetEffect>());
        }
    }

    public class WispPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.WispinaBottle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.Wisp, player.GetSource_EffectItem<WispPetEffect>());
        }
    }

    public class TentaclePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SuspiciousLookingTentacle;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.SuspiciousTentacle, player.GetSource_EffectItem<TentaclePetEffect>());
        }
    }

    public class KSPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.KingSlimePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.KingSlimePet, player.GetSource_EffectItem<KSPetEffect>());
        }
    }

    public class EoCPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EyeOfCthulhuPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.EyeOfCthulhuPet, player.GetSource_EffectItem<EoCPetEffect>());
        }
    }

    public class EoWPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EaterOfWorldsPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.EaterOfWorldsPet, player.GetSource_EffectItem<EoWPetEffect>());
        }
    }

    public class BoCPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.BrainOfCthulhuPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.BrainOfCthulhuPet, player.GetSource_EffectItem<BoCPetEffect>());
        }
    }

    public class DeerclopsPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DeerclopsPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DeerclopsPet, player.GetSource_EffectItem<DeerclopsPetEffect>());
        }
    }

    public class QBPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.QueenBeePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.QueenBeePet, player.GetSource_EffectItem<QBPetEffect>());
        }
    }

    public class SkeletronPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SkeletronPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.SkeletronPet, player.GetSource_EffectItem<SkeletronPetEffect>());
        }
    }

    public class QSPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.QueenSlimePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.QueenSlimePet, player.GetSource_EffectItem<QSPetEffect>());
        }
    }

    public class DestroyerPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DestroyerPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DestroyerPet, player.GetSource_EffectItem<DestroyerPetEffect>());
        }
    }

    public class TwinsPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.TwinsPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.TwinsPet, player.GetSource_EffectItem<TwinsPetEffect>());
        }
    }

    public class PrimePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.SkeletronPrimePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.SkeletronPrimePet, player.GetSource_EffectItem<PrimePetEffect>());
        }
    }

    public class OgrePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DD2OgrePetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DD2OgrePet, player.GetSource_EffectItem<OgrePetEffect>());
        }
    }

    public class PlanteraPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.PlanteraPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.PlanteraPet, player.GetSource_EffectItem<PlanteraPetEffect>());
        }
    }

    public class PumpkingPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.PumpkingPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.PumpkingPet, player.GetSource_EffectItem<PumpkingPetEffect>());
        }
    }

    public class EverscreamPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.EverscreamPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.EverscreamPet, player.GetSource_EffectItem<EverscreamPetEffect>());
        }
    }

    public class IceQueenPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.IceQueenPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.IceQueenPet, player.GetSource_EffectItem<IceQueenPetEffect>());
        }
    }

    public class DukePetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DukeFishronPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DukeFishronPet, player.GetSource_EffectItem<DukePetEffect>());
        }
    }

    public class GolemPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.GolemPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.GolemPet, player.GetSource_EffectItem<GolemPetEffect>());
        }
    }

    public class EoLPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.FairyQueenPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.FairyQueenPet, player.GetSource_EffectItem<EoLPetEffect>());
        }
    }

    public class BetsyPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.DD2BetsyPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.DD2BetsyPet, player.GetSource_EffectItem<BetsyPetEffect>());
        }
    }

    public class MartianPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.MartianPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.MartianPet, player.GetSource_EffectItem<MartianPetEffect>());
        }
    }

    public class LCPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.LunaticCultistPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.LunaticCultistPet, player.GetSource_EffectItem<LCPetEffect>());
        }
    }

    public class MLPetEffect : AccessoryEffect
    {
        public override Header ToggleHeader => Header.GetHeader<PetHeader>();
        public override int ToggleItemType => ItemID.MoonLordPetItem;
        public override void PostUpdateEquips(Player player)
        {
            VoidSoul.AddPet(player, ProjectileID.MoonLordPet, player.GetSource_EffectItem<MLPetEffect>());
        }
    }
}
