using System.Collections.Generic;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.SpellCards
{
	/// <summary>The spell cards of the three playstyles, 25 each, made from <see cref="Kit"/>. Damage and afflictions follow the world's progress.</summary>
	public static class StyleCardList
	{
		public static IEnumerable<CardDef> All() {
			yield return new CardDef { Name = "BristlingGuard", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 14f, Rarity = 0, BaseDamage = 12f, Effect = k => {
				Kit.Ring(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Leaf), 12);
				Kit.Boost(k.P, Stat.Defense, 8f, 6f);
			} };
			yield return new CardDef { Name = "Stonewall", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 18f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Defense, 15f, 7f); Kit.Boost(k.P, Stat.Speed, -0.1f, 7f);
			} };
			yield return new CardDef { Name = "Goad", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 14f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Pull(k.P, 30f);
				Kit.Boost(k.P, Stat.Defense, 8f, 6f); Kit.Boost(k.P, Stat.Thorns, 0.3f, 6f);
			} };
			yield return new CardDef { Name = "ShieldSlam", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 22f, Effect = k => {
				Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Steel), 8f, 9f);
			} };
			yield return new CardDef { Name = "MendingMoss", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 24f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Mend(k.P, 60f, 8f);
				Kit.Boost(k.P, Stat.Defense, 4f, 8f);
			} };
			yield return new CardDef { Name = "NettleRug", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 8f, Effect = k => {
				for (int i = 0; i < 6; i++) k.Later(i * 0.5f, () => { Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Leaf, Affliction.Bleed, 1), 8f); });
			} };
			yield return new CardDef { Name = "HoldTheLine", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 18f, Rarity = 0, BaseDamage = 10f, Effect = k => {
				Kit.Wall(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Steel), 8f);
			} };
			yield return new CardDef { Name = "BloodForIron", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Defense, 12f, 8f); Kit.Boost(k.P, Stat.Thorns, 0.4f, 8f);
				Kit.Miasma(k.P, 12f, Affliction.Bleed, 3, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "SwiftRetribution", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 30f, Effect = k => {
				Kit.Star(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Light), 8, 18f);
			} };
			yield return new CardDef { Name = "BarrierScript", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Barrier, 80f, 10f);
				k.Later(0.2f, () => { Kit.Refill(k.P); });
			} };
			yield return new CardDef { Name = "SeismicStomp", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 26f, Effect = k => {
				for (int i = 0; i < 3; i++) k.Later(i * 0.5f, () => { Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Sand), 12f, 5f); });
			} };
			yield return new CardDef { Name = "Oathkeeper", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 24f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Ward(k.P, 12f, 5f);
				Kit.Boost(k.P, Stat.Regen, 6f, 5f);
			} };
			yield return new CardDef { Name = "IronWill", Style = Playstyle.Tank, Types = CardType.Defensive | CardType.Utility, Cooldown = 22f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Cleanse(k.P);
				Kit.Boost(k.P, Stat.Resist, 0.15f, 6f);
			} };
			yield return new CardDef { Name = "HedgeMaze", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 18f, Rarity = 1, BaseDamage = 14f, Effect = k => {
				Kit.Root(k.P, 20f, 3f);
				Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Leaf, Affliction.Toxin, 2), 20f);
			} };
			yield return new CardDef { Name = "TauntingRoar", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 16f, Rarity = 1, BaseDamage = 18f, Effect = k => {
				Kit.Pull(k.P, 40f);
				k.Later(0.6f, () => { Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1.5f), 3f, W5Style.Music), 10f, 9f); });
			} };
			yield return new CardDef { Name = "CrimsonBulwark", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 24f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.HealShare(k.P, 0.2f);
				Kit.Boost(k.P, Stat.Thorns, 0.6f, 8f);
			} };
			yield return new CardDef { Name = "FrozenPhalanx", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 22f, Rarity = 2, BaseDamage = 30f, Effect = k => {
				Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Ice, Affliction.Frost, 5), 16f);
				Kit.Boost(k.P, Stat.Defense, 14f, 8f);
			} };
			yield return new CardDef { Name = "AvengingHalo", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 16f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.5f, () => { Kit.Star(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Light), 6, 14f); });
			} };
			yield return new CardDef { Name = "JuggernautMarch", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 26f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Defense, 20f, 6f); Kit.Boost(k.P, Stat.Speed, 0.3f, 6f);
				Kit.Boost(k.P, Stat.Damage, 0.15f, 6f);
			} };
			yield return new CardDef { Name = "MoltenCarapace", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 24f, Rarity = 2, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.75f, () => { Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Fire, Affliction.Burn, 2), 9f); });
				Kit.Boost(k.P, Stat.Defense, 10f, 6f);
			} };
			yield return new CardDef { Name = "GrandReprisal", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 24f, Rarity = 2, BaseDamage = 60f, Effect = k => {
				Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Steel, Affliction.Bleed, 5), 20f, 10f);
			} };
			yield return new CardDef { Name = "EarthenColossus", Style = Playstyle.Tank, Types = CardType.Offensive | CardType.Defensive, Cooldown = 30f, Rarity = 3, BaseDamage = 40f, Effect = k => {
				Kit.Boost(k.P, Stat.Defense, 30f, 10f); Kit.Boost(k.P, Stat.Thorns, 0.8f, 10f);
				for (int i = 0; i < 5; i++) k.Later(i * 2f, () => { Kit.Nova(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Sand), 16f, 6f); });
			} };
			yield return new CardDef { Name = "Unyielding", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 40f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Resist, 0.35f, 6f);
				Kit.HealShare(k.P, 0.25f);
			} };
			yield return new CardDef { Name = "CrownOfBrambles", Style = Playstyle.Tank, Types = CardType.Offensive, Cooldown = 30f, Rarity = 3, BaseDamage = 26f, Effect = k => {
				for (int i = 0; i < 10; i++) k.Later(i * 0.6f, () => { Kit.Ring(k.P, Kit.CardThorn(k.P, k.D(1f), 2f, W5Style.Leaf, Affliction.Bleed, 2), 14); });
			} };
			yield return new CardDef { Name = "AegisOfTheAncients", Style = Playstyle.Tank, Types = CardType.Defensive, Cooldown = 36f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				Kit.Ward(k.P, 18f, 8f);
				Kit.Boost(k.P, Stat.Barrier, 200f, 10f);
				k.Later(0.2f, () => { Kit.Refill(k.P); });
			} };
			yield return new CardDef { Name = "LooseArrows", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 9f, Rarity = 0, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 5; i++) k.Later(i * 0.4f, () => { Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Leaf), 2, Flight.Straight); });
			} };
			yield return new CardDef { Name = "PaperSwarm", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 10f, Rarity = 0, BaseDamage = 10f, Effect = k => {
				Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Light), 8);
			} };
			yield return new CardDef { Name = "SpinningTop", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 3; i++) k.Later(i * 2.9f, () => { Kit.Orbit(k.P, Kit.Card(k.P, k.D(1f), W5Style.Steel), 3, 6f, 2.9f); });
			} };
			yield return new CardDef { Name = "PocketDrone", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 16f, Rarity = 0, BaseDamage = 10f, Effect = k => {
				Kit.Turret(k.P, Kit.Card(k.P, k.D(1f), W5Style.Brass), 3, 10f);
			} };
			yield return new CardDef { Name = "FirecrackerString", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 12f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.25f, () => { Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Fire, Affliction.Burn, 1), 1, Flight.Sticky); });
			} };
			yield return new CardDef { Name = "PickUpThePace", Style = Playstyle.LivingWeapon, Types = CardType.Utility, Cooldown = 16f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Tempo, 0.3f, 8f);
			} };
			yield return new CardDef { Name = "Drizzle", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 12f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.4f, () => { Kit.Skyfall(k.P, Kit.Card(k.P, k.D(1f), W5Style.Water), 1); });
			} };
			yield return new CardDef { Name = "ExtraHelping", Style = Playstyle.LivingWeapon, Types = CardType.Utility, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Amount, 2f, 8f);
			} };
			yield return new CardDef { Name = "BladeCarousel", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 18f, Effect = k => {
				for (int i = 0; i < 3; i++) k.Later(i * 2.9f, () => { Kit.Orbit(k.P, Kit.Card(k.P, k.D(1f), W5Style.Steel, Affliction.Bleed, 1), 5, 8f, 2.9f); });
			} };
			yield return new CardDef { Name = "WildHunt", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 14f, Effect = k => {
				Kit.Spirits(k.P, Kit.Card(k.P, k.D(1f), W5Style.Lunar), 5, 8f);
			} };
			yield return new CardDef { Name = "LightningLoom", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 14f, Rarity = 1, BaseDamage = 16f, Effect = k => {
				for (int i = 0; i < 6; i++) k.Later(i * 0.5f, () => { Kit.Chain(k.P, Kit.Card(k.P, k.D(1f), W5Style.Electric), 5); });
			} };
			yield return new CardDef { Name = "Magnify", Style = Playstyle.LivingWeapon, Types = CardType.Utility, Cooldown = 18f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Reach, 0.5f, 8f); Kit.Boost(k.P, Stat.Might, 0.15f, 8f);
			} };
			yield return new CardDef { Name = "MinefieldWaltz", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 14f, Rarity = 1, BaseDamage = 24f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.4f, () => { Kit.Mine(k.P, Kit.Card(k.P, k.D(1f), W5Style.Fire), 6f); });
			} };
			yield return new CardDef { Name = "Pinwheel", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 14f, Rarity = 1, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.3f, () => { Kit.Ring(k.P, Kit.Card(k.P, k.D(1f), W5Style.Petal), 5); });
			} };
			yield return new CardDef { Name = "TwinCyclones", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 12f, Effect = k => {
				for (int i = 0; i < 2; i++) k.Later(i * 0.6f, () => { Kit.Twister(k.P, Kit.Card(k.P, k.D(1f), W5Style.Water)); });
			} };
			yield return new CardDef { Name = "Autopilot", Style = Playstyle.LivingWeapon, Types = CardType.Utility, Cooldown = 24f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Tempo, 0.4f, 10f); Kit.Boost(k.P, Stat.Might, 0.25f, 10f);
			} };
			yield return new CardDef { Name = "MeteorMetronome", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 26f, Effect = k => {
				for (int i = 0; i < 10; i++) k.Later(i * 0.6f, () => { Kit.Skyfall(k.P, Kit.Card(k.P, k.D(1f), W5Style.Fire, Affliction.Burn, 1), 2); });
			} };
			yield return new CardDef { Name = "PhantomBattery", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 22f, Rarity = 2, BaseDamage = 16f, Effect = k => {
				Kit.Turret(k.P, Kit.Card(k.P, k.D(1f), W5Style.Lunar), 0, 10f);
				Kit.Turret(k.P, Kit.Card(k.P, k.D(1f), W5Style.Electric), 1, 10f);
				Kit.Turret(k.P, Kit.Card(k.P, k.D(1f), W5Style.Light), 2, 10f);
			} };
			yield return new CardDef { Name = "HundredSwords", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 20; i++) k.Later(i * 0.15f, () => { Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Steel), 5); });
			} };
			yield return new CardDef { Name = "NovaPulse", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 26f, Effect = k => {
				for (int i = 0; i < 6; i++) k.Later(i * 0.8f, () => { Kit.Nova(k.P, Kit.Card(k.P, k.D(1f), W5Style.Star), 14f); });
			} };
			yield return new CardDef { Name = "HauntedParade", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 22f, Rarity = 2, BaseDamage = 18f, Effect = k => {
				for (int i = 0; i < 4; i++) k.Later(i * 1.5f, () => { Kit.Spirits(k.P, Kit.Card(k.P, k.D(1f), W5Style.Ink, Affliction.Hex, 1), 3, 5f); });
			} };
			yield return new CardDef { Name = "HandsOfAHundred", Style = Playstyle.LivingWeapon, Types = CardType.Utility, Cooldown = 34f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Amount, 4f, 10f); Kit.Boost(k.P, Stat.Tempo, 0.3f, 10f);
			} };
			yield return new CardDef { Name = "FallingHeavens", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 30f, Rarity = 3, BaseDamage = 30f, Effect = k => {
				for (int i = 0; i < 16; i++) k.Later(i * 0.3f, () => { Kit.Skyfall(k.P, Kit.Card(k.P, k.D(1f), W5Style.Star), 4); });
			} };
			yield return new CardDef { Name = "WorldEngine", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 32f, Rarity = 3, BaseDamage = 28f, Effect = k => {
				for (int i = 0; i < 10; i++) k.Later(i * 0.8f, () => { Kit.Star(k.P, Kit.Card(k.P, k.D(1f), W5Style.Light), 10, 26f); });
				Kit.Boost(k.P, Stat.Might, 0.3f, 8f);
			} };
			yield return new CardDef { Name = "LivingArsenal", Style = Playstyle.LivingWeapon, Types = CardType.Offensive, Cooldown = 32f, Rarity = 3, BaseDamage = 20f, Effect = k => {
				for (int i = 0; i < 16; i++) k.Later(i * 0.5f, () => { Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Steel), 4); Kit.Chain(k.P, Kit.Card(k.P, k.D(1f), W5Style.Electric), 4); });
			} };
			yield return new CardDef { Name = "Papercuts", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 10f, Rarity = 0, BaseDamage = 8f, Effect = k => {
				Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Light, Affliction.Bleed, 2), 6, Flight.Straight);
			} };
			yield return new CardDef { Name = "BadMushrooms", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.MiasmaAt(k.P, k.Within(40f), 9f, Affliction.Toxin, 5, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "HotPotato", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 10f, Rarity = 0, BaseDamage = 14f, Effect = k => {
				Kit.BlastAt(k.P, k.Within(40f), Kit.Card(k.P, k.D(1f), W5Style.Fire, Affliction.Burn, 4), 7f);
			} };
			yield return new CardDef { Name = "ColdSnapDraft", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Miasma(k.P, 16f, Affliction.Frost, 5, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "JinxedInk", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.MiasmaAt(k.P, k.Within(40f), 10f, Affliction.Hex, 4, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "LightTheFuse", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.DetonateAll(k.P, 35f, 1f);
			} };
			yield return new CardDef { Name = "RustRain", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 6f, Effect = k => {
				for (int i = 0; i < 5; i++) k.Later(i * 0.5f, () => { Kit.Skyfall(k.P, Kit.Card(k.P, k.D(1f), W5Style.Brass, Affliction.Rot, 2), 3); });
			} };
			yield return new CardDef { Name = "Steeping", Style = Playstyle.Debuffer, Types = CardType.Utility, Cooldown = 18f, Rarity = 0, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Lasting, 0.5f, 10f);
			} };
			yield return new CardDef { Name = "BleedTheBeast", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 14f, Rarity = 1, BaseDamage = 16f, Effect = k => {
				Kit.BlastAt(k.P, k.Within(40f), Kit.Card(k.P, k.D(1f), W5Style.Petal, Affliction.Bleed, 6), 6f);
			} };
			yield return new CardDef { Name = "CreepingFog", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				for (int i = 0; i < 8; i++) k.Later(i * 0.75f, () => { Kit.Miasma(k.P, 14f, Affliction.Toxin, 2, Kit.WorldTier()); });
			} };
			yield return new CardDef { Name = "Hexagram", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 14f, Effect = k => {
				Kit.Star(k.P, Kit.Card(k.P, k.D(1f), W5Style.Void, Affliction.Hex, 4), 6, 22f);
			} };
			yield return new CardDef { Name = "Overdose", Style = Playstyle.Debuffer, Types = CardType.Utility, Cooldown = 18f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Potency, 0.4f, 8f);
			} };
			yield return new CardDef { Name = "StaticField", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 0f, Effect = k => {
				for (int i = 0; i < 6; i++) k.Later(i * 0.75f, () => { Kit.Miasma(k.P, 16f, Affliction.Shock, 2, Kit.WorldTier()); });
			} };
			yield return new CardDef { Name = "BrittleBones", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 14f, Effect = k => {
				Kit.BlastAt(k.P, k.Within(40f), Kit.Card(k.P, k.D(1f), W5Style.Bone, Affliction.Rot, 5), 10f);
				Kit.Miasma(k.P, 20f, Affliction.Frost, 2, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "SteamExplosion", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 14f, Rarity = 1, BaseDamage = 24f, Effect = k => {
				Kit.MiasmaAt(k.P, k.Within(40f), 10f, Affliction.Burn, 3, Kit.WorldTier());
				Kit.MiasmaAt(k.P, k.Within(40f), 10f, Affliction.Frost, 3, Kit.WorldTier());
				k.Later(0.5f, () => { Kit.React(k.P, Affliction.Burn, Affliction.Frost, Kit.Card(k.P, k.D(1f), W5Style.Water), 8f); });
			} };
			yield return new CardDef { Name = "Outbreak", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 22f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.Miasma(k.P, 26f, Affliction.Toxin, 5, Kit.WorldTier());
				Kit.Miasma(k.P, 26f, Affliction.Rot, 3, Kit.WorldTier());
				Kit.Boost(k.P, Stat.Lasting, 0.3f, 10f);
			} };
			yield return new CardDef { Name = "Hemorrhage", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.MiasmaAt(k.P, k.Within(40f), 12f, Affliction.Bleed, 8, Kit.WorldTier());
				k.Later(3f, () => { Kit.DetonateAll(k.P, 40f, 1.3f); });
			} };
			yield return new CardDef { Name = "SevenCurses", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 22f, Rarity = 2, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 7; i++) k.Later(i * 0.4f, () => { Kit.Volley(k.P, Kit.Card(k.P, k.D(1f), W5Style.Void, Affliction.Hex, 2), 3); });
			} };
			yield return new CardDef { Name = "WildfireSeason", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 14f, Effect = k => {
				for (int i = 0; i < 6; i++) k.Later(i * 0.7f, () => { Kit.Ring(k.P, Kit.Card(k.P, k.D(1f), W5Style.Fire, Affliction.Burn, 3), 8); });
			} };
			yield return new CardDef { Name = "LeechPact", Style = Playstyle.Debuffer, Types = CardType.Offensive | CardType.Defensive, Cooldown = 24f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.Miasma(k.P, 22f, Affliction.Bleed, 5, Kit.WorldTier());
				for (int i = 0; i < 8; i++) k.Later(i * 1f, () => { Kit.Feed(k.P, 30f, 10); });
			} };
			yield return new CardDef { Name = "CriticalMass", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 22f, Rarity = 2, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Stacks, 8f, 8f); Kit.Boost(k.P, Stat.Potency, 0.2f, 8f);
				k.Later(8f, () => { Kit.DetonateAll(k.P, 50f, 1.5f); });
			} };
			yield return new CardDef { Name = "BlackPlague", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 32f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				for (int i = 0; i < 10; i++) k.Later(i * 0.8f, () => { Kit.Miasma(k.P, 22f, Affliction.Toxin, 3, Kit.WorldTier()); Kit.Miasma(k.P, 22f, Affliction.Hex, 2, Kit.WorldTier()); });
			} };
			yield return new CardDef { Name = "ChainExtinction", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 32f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				for (int i = 0; i < 4; i++) k.Later(i * 2f, () => { Kit.Miasma(k.P, 30f, Affliction.Burn, 4, Kit.WorldTier()); Kit.Miasma(k.P, 30f, Affliction.Shock, 4, Kit.WorldTier()); });
				k.Later(8.5f, () => { Kit.DetonateAll(k.P, 60f, 2f); });
			} };
			yield return new CardDef { Name = "TheFourRiders", Style = Playstyle.Debuffer, Types = CardType.Offensive, Cooldown = 34f, Rarity = 3, BaseDamage = 16f, Effect = k => {
				for (int i = 0; i < 4; i++) k.Later(i * 0.8f, () => { Kit.Ring(k.P, Kit.Card(k.P, k.D(1f), W5Style.Bone, Affliction.Bleed, 3), 16); });
				Kit.Miasma(k.P, 30f, Affliction.Toxin, 5, Kit.WorldTier());
				Kit.Miasma(k.P, 30f, Affliction.Rot, 5, Kit.WorldTier());
				Kit.Miasma(k.P, 30f, Affliction.Hex, 5, Kit.WorldTier());
			} };
			yield return new CardDef { Name = "TerminalDiagnosis", Style = Playstyle.Debuffer, Types = CardType.Offensive | CardType.Utility, Cooldown = 36f, Rarity = 3, BaseDamage = 0f, Effect = k => {
				Kit.Boost(k.P, Stat.Potency, 0.8f, 10f); Kit.Boost(k.P, Stat.Lasting, 0.5f, 10f); Kit.Boost(k.P, Stat.Stacks, 5f, 10f);
			} };
		}
	}
}
