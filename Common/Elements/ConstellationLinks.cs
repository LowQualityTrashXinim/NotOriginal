using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Weapons.Elemental;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// The six partners of every elemental weapon, C1 to C6. A constellation is on while its partner is in your inventory, worn,
	/// or in an open Void Bag. Partners start near the weapon's own stage and get later toward C6. Edit this list directly.
	/// </summary>
	public class ConstellationLinks : ModSystem
	{
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();

		static void L<TArm>(params int[] partners) where TArm : ElementalArm => Constellations.Table[ModContent.ItemType<TArm>()] = partners;

		public override void PostSetupContent() {
			Constellations.Table.Clear();
			L<Mendfrost>(ItemID.IceBlade, ItemID.BandofRegeneration, T<Content.Items.Accessories.Combos.HoarfrostBand>(), ItemID.HandWarmer, T<Content.Items.Accessories.FrozenTear>(), T<Content.Items.Accessories.Debuffer.PermafrostBrooch>());
			L<PopcrackerPrimer>(ItemID.Sunfury, T<Content.Items.Accessories.EmberPouch>(), ItemID.MagmaStone, T<Content.Items.Accessories.LivingWeapon.ImpsMatchbox>(), T<Content.Items.Accessories.PrimordialEmber>(), T<Content.Items.Accessories.LivingWeapon.SupernovaSeed>());
			L<WestwindOath>(T<Content.Items.Accessories.LivingWeapon.SparrowFeather>(), ItemID.CloudinaBottle, T<Content.Items.Accessories.Combos.ZephyrCharm>(), ItemID.PaladinsShield, T<Content.Items.Accessories.LivingWeapon.HurricanePlume>(), T<Content.Items.Accessories.Tank.AegisOfFinalDawn>());
			L<VioletDecree>(T<Content.Items.Accessories.StaticCoil>(), ItemID.MagicMirror, ItemID.Muramasa, T<Content.Items.Accessories.Debuffer.LivewireBracelet>(), T<Content.Items.Accessories.LivingWeapon.TeslaHeart>(), T<Content.Items.Accessories.Debuffer.VortexStaticCrown>());
			L<Dawnwing>(ItemID.FieryGreatsword, ItemID.MagmaStone, ItemID.WarriorEmblem, T<Content.Items.Accessories.PhoenixPlume>(), T<Content.Items.Accessories.Combos.EmberOfGods>(), T<Content.Items.Accessories.Tank.SolarReprisalPendant>());
			L<Chalkbloom>(T<Content.Items.Accessories.Gems.AmberBrooch>(), T<Content.Items.Accessories.GraniteCore>(), ItemID.FlowerBoots, T<Content.Items.Accessories.Ores.TungstenBulwark>(), ItemID.PaladinsShield, T<Content.Items.Weapons.Melee.Genesis>());
			L<HymnOfBreezes>(ItemID.BeesKnees, ItemID.FairyWings, T<Content.Items.Accessories.FeatherAnklet>(), ItemID.DaedalusStormbow, T<Content.Items.Accessories.LivingWeapon.WindUpMouseKey>(), T<Content.Items.Accessories.HeraldsFeather>());
			L<TidereadersAlmanac>(ItemID.WaterBolt, ItemID.BandofStarpower, T<Content.Items.Accessories.Gems.SapphirePendant>(), ItemID.CelestialMagnet, T<Content.Items.Accessories.LunarCompass>(), T<Content.Items.Accessories.Debuffer.MoonblightEye>());
			L<MidsummerFlare>(ItemID.HellwingBow, ItemID.FlareGun, T<Content.Items.Accessories.LivingWeapon.FlintBox>(), ItemID.MagicQuiver, T<Content.Items.Accessories.Debuffer.SolarFeverHeart>(), T<Content.Items.Accessories.Combos.EmberOfGods>());
			L<WanderingMaple>(ItemID.Katana, ItemID.CloudinaBottle, T<Content.Items.Weapons.Melee.GaleSaber>(), T<Content.Items.Accessories.LivingWeapon.CherryBlossomFan>(), T<Content.Items.Accessories.SunleafBloom>(), T<Content.Items.Weapons.Melee.Petalstorm>());
			L<TwoFacedTide>(ItemID.Trident, T<Content.Items.Weapons.Ranged.SirensCall>(), ItemID.DaedalusStormbow, ItemID.NeptunesShell, T<Content.Items.Weapons.Melee.RiptideTrident>(), T<Content.Items.Accessories.Tank.LeviathanScute>());
			L<BedrockContract>(ItemID.ObsidianShield, T<Content.Items.Accessories.Tank.MountainKingsBelt>(), ItemID.CobaltShield, T<Content.Items.Accessories.Combos.BedrockBoots>(), ItemID.PaladinsShield, T<Content.Items.Accessories.Tank.HeartOfTheWorldTurtle>());
			L<WintersGrudge>(T<Content.Items.Accessories.Ores.IronKnuckle>(), ItemID.Frostbrand, ItemID.FrozenTurtleShell, T<Content.Items.Weapons.Melee.Rimecleaver>(), T<Content.Items.Weapons.Melee.GlacierMaul>(), T<Content.Items.Accessories.FrozenHeart>());
			L<NightbaneVigil>(ItemID.DarkLance, T<Content.Items.Accessories.Builds.PhantomShroud>(), T<Content.Items.Accessories.EctoplasmVeil>(), ItemID.MasterNinjaGear, T<Content.Items.Weapons.Melee.MothwingScythe>(), T<Content.Items.Weapons.Melee.UmbraEdge>());
			L<FirstSnow>(ItemID.IceSickle, T<Content.Items.Accessories.Lines.IciclePin>(), ItemID.BlizzardinaBottle, ItemID.NorthPole, T<Content.Items.Accessories.Debuffer.AbsoluteZeroOrb>(), T<Content.Items.Weapons.Melee.Mirrorbreaker>());
			L<LastUsher>(T<Content.Items.Weapons.Magic.SoulLantern>(), ItemID.CharmofMyths, T<Content.Items.Accessories.PhoenixPlume>(), ItemID.PutridScent, T<Content.Items.Accessories.Debuffer.BlackDeathLantern>(), T<Content.Items.Accessories.Tank.HeartOfTheWorldTurtle>());
			L<Frostlotus>(ItemID.IceBow, ItemID.FrozenTurtleShell, T<Content.Items.Accessories.LivingWeapon.FractalSnowflake>(), ItemID.MagicQuiver, T<Content.Items.Accessories.Debuffer.StardustFrostbiteFang>(), T<Content.Items.Weapons.Ranged.Firstlight>());
			L<ScraphuntersBow>(ItemID.SnowballCannon, T<Content.Items.Accessories.Builds.KeenLens>(), T<Content.Items.Accessories.Debuffer.DeepWinterVial>(), ItemID.IceBow, T<Content.Items.Weapons.Ranged.FrostboreRifle>(), T<Content.Items.Accessories.PermafrostBand>());
			L<MoonjellyGrimoire>(ItemID.BandofRegeneration, ItemID.JellyfishNecklace, T<Content.Items.Accessories.SirensLullaby>(), T<Content.Items.Accessories.TidepoolCharm>(), T<Content.Items.Accessories.SirensHeart>(), ItemID.CharmofMyths);
			L<ThicketWarden>(T<Content.Items.Weapons.Ranged.Barkbow>(), ItemID.NaturesGift, T<Content.Items.Accessories.PollinatorsWreath>(), T<Content.Items.Accessories.SporeSac>(), T<Content.Items.Accessories.BloomSeed>(), T<Content.Items.Accessories.Debuffer.VenomousHeartroot>());
			L<WhiteViperPharmacopeia>(ItemID.Bezoar, ItemID.NaturesGift, T<Content.Items.Accessories.Lines.SnakeTooth>(), T<Content.Items.Accessories.Alchemy.AntidoteVial>(), T<Content.Items.Accessories.VenomGland>(), T<Content.Items.Accessories.Debuffer.PhilosophersPoisonVial>());
			L<BubblingDosage>(T<Content.Items.Accessories.Debuffer.LeakyVial>(), T<Content.Items.Accessories.Tank.HoneyedHeart>(), T<Content.Items.Accessories.TidepoolCharm>(), T<Content.Items.Weapons.Melee.Undertow>(), T<Content.Items.Weapons.Magic.BubblePrison>(), ItemID.BubbleGun);
			L<EmberLioness>(ItemID.FeralClaws, ItemID.ObsidianSkull, T<Content.Items.Accessories.PyromancersKit>(), ItemID.CrossNecklace, ItemID.FireGauntlet, T<Content.Items.Accessories.Tank.SolarReprisalPendant>());
			L<OnisCudgel>(T<Content.Items.Accessories.Tank.BoarTuskCollar>(), ItemID.PowerGlove, T<Content.Items.Accessories.Tank.BerserkersSkull>(), T<Content.Items.Accessories.Tank.WarlordsStandardBadge>(), ItemID.MechanicalGlove, T<Content.Items.Accessories.Tank.ColossusTreads>());
			L<SeveredCrane>(ItemID.HandWarmer, T<Content.Items.Accessories.LivingWeapon.SparrowFeather>(), ItemID.FrozenTurtleShell, T<Content.Items.Accessories.GlacialCore>(), T<Content.Items.Accessories.PermafrostBand>(), T<Content.Items.Accessories.Debuffer.AbsoluteZeroOrb>());
			L<FoxfireFolio>(T<Content.Items.Accessories.Gems.TopazPendant>(), ItemID.ManaFlower, T<Content.Items.Accessories.Debuffer.IonStormPendant>(), ItemID.NimbusRod, T<Content.Items.Accessories.LivingWeapon.ConductorsBatonPin>(), T<Content.Items.Accessories.LivingWeapon.StormcallersDrum>());
			L<LotusDancer>(ItemID.FlowerBoots, ItemID.JellyfishNecklace, T<Content.Items.Weapons.Magic.AbyssalConch>(), T<Content.Items.Accessories.LivingWeapon.DancingSkull>(), T<Content.Items.Weapons.Magic.BloomheartStaff>(), T<Content.Items.Accessories.Debuffer.NebulaContagionFlower>());
			L<ColdIronKnuckles>(ItemID.FeralClaws, T<Content.Items.Accessories.Ores.IronKnuckle>(), ItemID.Shackle, ItemID.PowerGlove, ItemID.BerserkerGlove, T<Content.Items.Accessories.FrostbiteSpurs>());
			L<JackalsVerdict>(T<Content.Items.Weapons.Melee.MirageKhopesh>(), ItemID.AnkhCharm, T<Content.Items.Weapons.Ranged.JackalFangs>(), ItemID.EyeoftheGolem, T<Content.Items.Accessories.Tank.VortexRetortBell>(), T<Content.Items.Weapons.Melee.KhopeshOfKings>());
			L<SleightOfFlame>(ItemID.MagicDagger, T<Content.Items.Accessories.Combos.GamblersKit>(), ItemID.MoltenFury, T<Content.Items.Accessories.LivingWeapon.JugglersKnivesBelt>(), ItemID.SorcererEmblem, T<Content.Items.Weapons.Ranged.Doppelganger>());
			L<RaincourtBlade>(ItemID.Umbrella, ItemID.Katana, T<Content.Items.Weapons.Melee.Tidebreaker>(), ItemID.NimbusRod, T<Content.Items.Weapons.Melee.SpectrumKatana>(), T<Content.Items.Accessories.LivingWeapon.StormJar>());
			L<DreamseedCodex>(ItemID.NaturesGift, T<Content.Items.Accessories.SeedlingPouch>(), ItemID.LeafBlower, T<Content.Items.Weapons.Magic.BloomSceptre>(), T<Content.Items.Accessories.Debuffer.CodexOfEveryCurse>(), T<Content.Items.Accessories.PolymathsSpark>());
			L<DriftersHalo>(ItemID.LuckyHorseshoe, ItemID.FairyWings, T<Content.Items.Accessories.HeraldsFeather>(), ItemID.CelestialMagnet, T<Content.Items.Accessories.Combos.ZephyrCharm>(), T<Content.Items.Accessories.Tank.NebulaPenanceSkull>());
			L<MirroredSyllogism>(ItemID.MagicMirror, T<Content.Items.Accessories.Tank.MirrorOfReprisal>(), ItemID.ChlorophyteClaymore, T<Content.Items.Accessories.AnnotatedCodex>(), T<Content.Items.Accessories.LookingGlass>(), T<Content.Items.Weapons.Melee.Mirrorpike>());
			L<VinehookCleaver>(ItemID.IvyWhip, T<Content.Items.Accessories.HuntersSnare>(), T<Content.Items.Accessories.LivingEcosystem>(), ItemID.ChlorophyteClaymore, ItemID.StaticHook, T<Content.Items.Weapons.Melee.MossheartClaymore>());
			L<LoadedDice>(ItemID.MagicDagger, T<Content.Items.Accessories.BoneDice>(), T<Content.Items.Accessories.Combos.GamblersKit>(), ItemID.PutridScent, T<Content.Items.Accessories.LivingWeapon.MarksmansGhostEye>(), T<Content.Items.Accessories.LivingWeapon.OrreryOrb>());
			L<RosethornParasol>(ItemID.Umbrella, ItemID.Shotgun, T<Content.Items.Accessories.Gems.RubyBrooch>(), ItemID.TacticalShotgun, T<Content.Items.Accessories.ThornyCorsage>(), T<Content.Items.Weapons.Melee.Genesis>());
			L<CloudcraneFan>(ItemID.CloudinaBottle, ItemID.ShinyRedBalloon, T<Content.Items.Accessories.CometStompers>(), ItemID.GravityGlobe, T<Content.Items.Accessories.Combos.SunbloomCorsage>(), T<Content.Items.Accessories.Combos.StarfirePlume>());
			L<PerfumersLamp>(ItemID.FlowerofFire, T<Content.Items.Accessories.Alchemy.PlagueCenser>(), ItemID.HelFire, T<Content.Items.Accessories.PollenSachet>(), T<Content.Items.Accessories.Debuffer.CursedFlameCenser>(), T<Content.Items.Accessories.Debuffer.SolarFeverHeart>());
			L<SharkwakeAlmanac>(ItemID.SharkToothNecklace, ItemID.WaterWalkingBoots, T<Content.Items.Weapons.Magic.AbyssalConch>(), ItemID.Flipper, ItemID.RazorbladeTyphoon, T<Content.Items.Weapons.Ranged.LeviathanHarpoon>());
			L<SilkenShears>(ItemID.ClothierVoodooDoll, T<Content.Items.Accessories.GraniteCore>(), T<Content.Items.Accessories.Tank.WeepingAngelDoll>(), T<Content.Items.Accessories.Combos.MarionetteOssuary>(), T<Content.Items.Accessories.PuppeteersStrings>(), T<Content.Items.Accessories.MatriarchsVeil>());
			L<NightwatchRapier>(ItemID.PhoenixBlaster, T<Content.Items.Weapons.Melee.EmberRapier>(), T<Content.Items.Weapons.Melee.Riposte>(), ItemID.VampireKnives, T<Content.Items.Accessories.DuelistsSash>(), T<Content.Items.Accessories.Tank.VortexRetortBell>());
			L<ThundersRepose>(T<Content.Items.Accessories.StaticCoil>(), T<Content.Items.Weapons.Ranged.ThunderheadLauncher>(), ItemID.AvengerEmblem, ItemID.InfluxWaver, T<Content.Items.Accessories.LivingWeapon.StormcallersDrum>(), T<Content.Items.Accessories.Tank.StardustBastionKey>());
			L<EncoreOfTears>(T<Content.Items.Accessories.ManaThimble>(), T<Content.Items.Accessories.CrackedBell>(), ItemID.StarVeil, ItemID.CharmofMyths, T<Content.Items.Accessories.LivingWeapon.ChoirOfTheVoidBell>(), T<Content.Items.Accessories.LookingGlass>());
			L<SovereignTidecall>(ItemID.NeptunesShell, T<Content.Items.Accessories.Aegis.BrimmingChalice>(), T<Content.Items.Accessories.SirensHeart>(), T<Content.Items.Weapons.Magic.AbyssalConch>(), ItemID.RazorbladeTyphoon, T<Content.Items.Weapons.Magic.Amen>());
			L<CrimsonDebt>(T<Content.Items.Accessories.Tank.BloodOathCollar>(), ItemID.SanguineStaff, T<Content.Items.Accessories.Aegis.SanguineReliquary>(), T<Content.Items.Accessories.ReapersLedger>(), ItemID.DeathSickle, T<Content.Items.Weapons.Melee.Apotheosis>());
		}

		public override void Unload() => Constellations.Table.Clear();
	}
}
