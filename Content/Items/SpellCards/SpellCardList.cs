using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.SpellCards
{
	/// <summary>
	/// Every spell card (generated from /home/claude/scripts/cards/cards.py; tooltips live in the localization file).
	/// Base damage is multiplied by <see cref="SpellCardLoader.Scale"/>.
	/// </summary>
	public static class SpellCardList
	{
		public static IEnumerable<CardDef> All() {
			yield return new CardDef { Name = "Fireball", Types = CardType.Offensive, Cooldown = 10f, Rarity = 0, BaseDamage = 60f, Effect = k => { k.Bolt(W5Style.Fire, 12f, 0, 4f); k.Sound(SoundID.Item20); } };
			yield return new CardDef { Name = "FrostOrb", Types = CardType.Offensive, Cooldown = 10f, Rarity = 0, BaseDamage = 45f, Effect = k => { k.Bolt(W5Style.Ice, 9f, 1, 3f); k.Sound(SoundID.Item28); } };
			yield return new CardDef { Name = "InkBomb", Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 55f, Effect = k => { k.Bolt(W5Style.Ink, 10f, 2, 5f); k.Sound(SoundID.Item1); } };
			yield return new CardDef { Name = "StarSpread", Types = CardType.Offensive, Cooldown = 8f, Rarity = 0, BaseDamage = 20f, Effect = k => { k.Bolt(W5Style.Star, 13f, 0, 0f, 1, 5, 0.6f); k.Sound(SoundID.Item9); } };
			yield return new CardDef { Name = "HolyLance", Types = CardType.Offensive, Cooldown = 8f, Rarity = 0, BaseDamage = 70f, Effect = k => { k.Ray(W5Style.Light, 40f); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "ChainLightning", Types = CardType.Offensive, Cooldown = 9f, Rarity = 1, BaseDamage = 50f, Effect = k => { k.Chain(W5Style.Electric, 5, 20f); k.Sound(SoundID.Item94); } };
			yield return new CardDef { Name = "Meteor", Types = CardType.Offensive, Cooldown = 15f, Rarity = 1, BaseDamage = 120f, Effect = k => { k.Rain(W5Style.Fire, 1, 0f, 6f); k.Sound(SoundID.Item88); } };
			yield return new CardDef { Name = "Starfall", Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 30f, Effect = k => { k.Rain(W5Style.Star, 8, 8f, 2f); k.Sound(SoundID.Item9); } };
			yield return new CardDef { Name = "Blizzard", Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 20f, Effect = k => { k.Rain(W5Style.Ice, 12, 9f); k.Sound(SoundID.Item28); } };
			yield return new CardDef { Name = "BoneNova", Types = CardType.Offensive, Cooldown = 9f, Rarity = 0, BaseDamage = 25f, Effect = k => { k.Ring(W5Style.Bone, 12, 10f); k.Sound(SoundID.Item2); } };
			yield return new CardDef { Name = "PetalStorm", Types = CardType.Offensive, Cooldown = 12f, Rarity = 1, BaseDamage = 18f, Effect = k => { k.Bolt(W5Style.Petal, 8f, 1, 0f, 1, 10, 2.4f); } };
			yield return new CardDef { Name = "VoidOrb", Types = CardType.Offensive, Cooldown = 14f, Rarity = 2, BaseDamage = 80f, Effect = k => { k.Bolt(W5Style.Void, 4f, 0, 0f, -1); k.Sound(SoundID.Item117); } };
			yield return new CardDef { Name = "Thunderclap", Types = CardType.Offensive, Cooldown = 12f, Rarity = 1, BaseDamage = 70f, Effect = k => { var hit = new System.Collections.Generic.HashSet<int>(); for (int i = 0; i < 3; i++) { NPC n = null; float best = 480f; foreach (NPC m in Main.ActiveNPCs) { if (m.CanBeChasedBy() && !hit.Contains(m.whoAmI) && m.Distance(k.Cursor) < best) { best = m.Distance(k.Cursor); n = m; } } if (n == null) break; hit.Add(n.whoAmI); k.Beam(n.Center - new Vector2(0f, 600f), n.Center, W5Style.Electric); } k.Sound(SoundID.Item122); } };
			yield return new CardDef { Name = "Moonbeam", Types = CardType.Offensive, Cooldown = 10f, Rarity = 1, BaseDamage = 90f, Effect = k => { k.Beam(k.Cursor - new Vector2(0f, 700f), k.Cursor + new Vector2(0f, 200f), W5Style.Lunar); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "NoteVolley", Types = CardType.Offensive, Cooldown = 9f, Rarity = 0, BaseDamage = 22f, Effect = k => { k.Bolt(W5Style.Music, 9f, 1, 0f, 1, 6, 1.6f); k.Sound(SoundID.Item26); } };
			yield return new CardDef { Name = "FrostSpirits", Types = CardType.Offensive, Cooldown = 20f, Rarity = 1, BaseDamage = 30f, Effect = k => { k.Orbit(W5Style.Ice, 4, 8f, 6f); } };
			yield return new CardDef { Name = "FlameWheel", Types = CardType.Offensive, Cooldown = 18f, Rarity = 1, BaseDamage = 25f, Effect = k => { k.Orbit(W5Style.Fire, 6, 6f, 4f); } };
			yield return new CardDef { Name = "RadiantTower", Types = CardType.Offensive, Cooldown = 25f, Rarity = 1, BaseDamage = 25f, Effect = k => { k.Field(CardField.Kind.Damage, k.Cursor, 7f, 10f, k.Dmg); } };
			yield return new CardDef { Name = "Singularity", Types = CardType.Offensive, Cooldown = 18f, Rarity = 2, BaseDamage = 80f, Effect = k => { k.Field(CardField.Kind.Pull, k.Cursor, 5f, 4f, k.Dmg); k.Sound(SoundID.Item117); } };
			yield return new CardDef { Name = "Execution", Types = CardType.Offensive, Cooldown = 12f, Rarity = 1, BaseDamage = 150f, Effect = k => { k.C.strikeHits = 1; k.Fx(CardFx.Strike, 5f, k.Dmg); } };
			yield return new CardDef { Name = "StrikeSpell", Types = CardType.Offensive, Cooldown = 15f, Rarity = 0, BaseDamage = 30f, Effect = k => { k.C.strikeHits = 5; k.Fx(CardFx.Strike, 10f, k.Dmg); } };
			yield return new CardDef { Name = "Ignite", Types = CardType.Offensive, Cooldown = 15f, Rarity = 0, BaseDamage = 20f, Effect = k => { k.Debuff(BuffID.OnFire3, 5f, 20f); k.Burst(k.P.Center, 6f, W5Style.Fire); k.Sound(SoundID.Item74); } };
			yield return new CardDef { Name = "Flashfreeze", Types = CardType.Offensive, Cooldown = 16f, Rarity = 1, BaseDamage = 20f, Effect = k => { k.Debuff(ModContent.BuffType<Chilled>(), 4f, 20f); k.Debuff(BuffID.Frostburn2, 4f, 20f); k.Burst(k.P.Center, 6f, W5Style.Ice); k.Sound(SoundID.Item28); } };
			yield return new CardDef { Name = "Hex", Types = CardType.Offensive, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Debuff(BuffID.Ichor, 8f, 25f); k.Debuff(BuffID.BetsysCurse, 8f, 25f); k.Sound(SoundID.Item103); } };
			yield return new CardDef { Name = "MarkOfDeath", Types = CardType.Offensive, Cooldown = 15f, Rarity = 1, BaseDamage = 0f, Effect = k => { NPC n = k.Nearest(40f, k.Cursor); if (n != null) { k.C.markTarget = n.whoAmI; k.Fx(CardFx.Mark, 10f); } } };
			yield return new CardDef { Name = "PiercingArrow", Types = CardType.Offensive, Cooldown = 8f, Rarity = 0, BaseDamage = 60f, Effect = k => { k.Bolt(W5Style.Steel, 22f, 0, 0f, 10); k.Sound(SoundID.Item5); } };
			yield return new CardDef { Name = "Boomerang", Types = CardType.Offensive, Cooldown = 8f, Rarity = 0, BaseDamage = 40f, Effect = k => { Projectile p = W6Shoot.Bolt(k.Src, k.P.Center, k.Dir * 12f, k.Dmg, 3f, k.P.whoAmI, HColor.Steel, 5, 0, true); p.DamageType = DamageClass.Generic; } };
			yield return new CardDef { Name = "BlinkBolt", Types = CardType.Offensive, Cooldown = 9f, Rarity = 1, BaseDamage = 70f, Effect = k => { Projectile p = W6Shoot.Bolt(k.Src, k.P.Center, k.Dir * 10f, k.Dmg, 3f, k.P.whoAmI, HColor.Ink, 6); p.DamageType = DamageClass.Generic; } };
			yield return new CardDef { Name = "Comet", Types = CardType.Offensive, Cooldown = 12f, Rarity = 1, BaseDamage = 80f, Effect = k => { k.Bolt(W5Style.Star, 6f, 3, 4f); k.Sound(SoundID.Item9); } };
			yield return new CardDef { Name = "LunarCross", Types = CardType.Offensive, Cooldown = 14f, Rarity = 2, BaseDamage = 55f, Effect = k => { k.Beam(k.Cursor - new Vector2(600f, 0f), k.Cursor + new Vector2(600f, 0f), W5Style.Lunar); k.Beam(k.Cursor - new Vector2(0f, 600f), k.Cursor + new Vector2(0f, 600f), W5Style.Lunar); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "SolarFlare", Types = CardType.Offensive, Cooldown = 12f, Rarity = 1, BaseDamage = 45f, Effect = k => { for (int i = -1; i <= 1; i++) k.Beam(k.P.Center, k.P.Center + k.Dir.RotatedBy(i * 0.3f) * 480f, W5Style.Fire); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "Earthsplitter", Types = CardType.Offensive, Cooldown = 12f, Rarity = 0, BaseDamage = 35f, Effect = k => { for (int i = 1; i <= 6; i++) k.Burst(k.P.Bottom + new Vector2(System.Math.Sign(k.Dir.X == 0 ? 1 : k.Dir.X) * i * 56f, -16f), 2f, W5Style.Sand); k.Sound(SoundID.Item69); } };
			yield return new CardDef { Name = "BrambleSnare", Types = CardType.Offensive, Cooldown = 14f, Rarity = 0, BaseDamage = 40f, Effect = k => { k.Burst(k.Cursor, 5f, W5Style.Leaf); k.Field(CardField.Kind.Poison, k.Cursor, 5f, 5f, 0); } };
			yield return new CardDef { Name = "Overload", Types = CardType.Offensive, Cooldown = 20f, Rarity = 2, BaseDamage = 200f, Effect = k => { int pay = k.P.statLife / 10; if (pay > 0) { k.P.statLife -= pay; CombatText.NewText(k.P.Hitbox, Color.Red, pay); } k.Burst(k.P.Center, 9f, W5Style.Electric, 1f, 8f); k.Sound(SoundID.Item94); } };
			yield return new CardDef { Name = "BloodPact", Types = CardType.Offensive, Cooldown = 30f, Rarity = 2, BaseDamage = 0f, Effect = k => { int pay = k.P.statLife / 4; k.P.statLife = System.Math.Max(1, k.P.statLife - pay); CombatText.NewText(k.P.Hitbox, Color.Red, pay); k.Fx(CardFx.Fury, 8f, 50); k.Sound(SoundID.NPCDeath1); } };
			yield return new CardDef { Name = "Berserk", Types = CardType.Offensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Berserk, 6f); k.Sound(SoundID.Roar); } };
			yield return new CardDef { Name = "Precision", Types = CardType.Offensive, Cooldown = 40f, Rarity = 3, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Precision, 4f); k.Sound(SoundID.Item4); } };
			yield return new CardDef { Name = "ThousandCuts", Types = CardType.Offensive, Cooldown = 15f, Rarity = 1, BaseDamage = 12f, Effect = k => { for (int i = 0; i < 20; i++) { Projectile p = W6Shoot.Bolt(k.Src, k.Cursor, Main.rand.NextVector2CircularEdge(7f, 7f), k.Dmg, 1f, k.P.whoAmI, HColor.Steel, 1, 0, true); p.DamageType = DamageClass.Generic; } k.Sound(SoundID.Item71); } };
			yield return new CardDef { Name = "Executioner", Types = CardType.Offensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Executioner, 10f); } };
			yield return new CardDef { Name = "Kindling", Types = CardType.Offensive, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Ignite, 10f); } };
			yield return new CardDef { Name = "Frostbite", Types = CardType.Offensive, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Frostbite, 10f); } };
			yield return new CardDef { Name = "Venomtip", Types = CardType.Offensive, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Venom, 10f); } };
			yield return new CardDef { Name = "Resonance", Types = CardType.Offensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Echo, 8f); } };
			yield return new CardDef { Name = "Focus", Types = CardType.Offensive, Cooldown = 25f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Focus, 10f, 15); } };
			yield return new CardDef { Name = "Frenzy", Types = CardType.Offensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Frenzy, 8f, 25); } };
			yield return new CardDef { Name = "PrismRay", Types = CardType.Offensive, Cooldown = 12f, Rarity = 2, BaseDamage = 40f, Effect = k => { k.Beam(k.P.Center, k.P.Center + k.Dir.RotatedBy(-0.08f) * 560f, W5Style.Fire); k.Beam(k.P.Center, k.P.Center + k.Dir * 560f, W5Style.Leaf); k.Beam(k.P.Center, k.P.Center + k.Dir.RotatedBy(0.08f) * 560f, W5Style.Water); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "HealingField", Types = CardType.Defensive, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Field(CardField.Kind.Heal, k.P.Center, 8f, 10f, System.Math.Max(1, k.P.statLifeMax2 / 50)); } };
			yield return new CardDef { Name = "Mend", Types = CardType.Defensive, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.HealPct(0.2f); k.Sound(SoundID.Item4); } };
			yield return new CardDef { Name = "SecondWind", Types = CardType.Defensive, Cooldown = 40f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.HealPct(0.1f); k.Fx(CardFx.Regen, 10f, 8); } };
			yield return new CardDef { Name = "Ward", Types = CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Ward, 6f, 25); } };
			yield return new CardDef { Name = "Evasion", Types = CardType.Defensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Evasion, 15f); } };
			yield return new CardDef { Name = "Protection", Types = CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Protection, 15f); } };
			yield return new CardDef { Name = "Invincibility", Types = CardType.Defensive, Cooldown = 60f, Rarity = 3, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Invincible, 2f); k.Sound(SoundID.Item29); } };
			yield return new CardDef { Name = "Barrier", Types = CardType.Defensive, Cooldown = 35f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Field(CardField.Kind.Ward, k.P.Center, 6f, 6f, 0); k.Sound(SoundID.Item37); } };
			yield return new CardDef { Name = "Purify", Types = CardType.Defensive, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Cleanse(); k.Sound(SoundID.Item4); } };
			yield return new CardDef { Name = "ThornMantle", Types = CardType.Offensive | CardType.Defensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Thorns, 10f); } };
			yield return new CardDef { Name = "Stoneskin", Types = CardType.Defensive, Cooldown = 25f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Stoneskin, 8f); } };
			yield return new CardDef { Name = "Sanctuary", Types = CardType.Defensive, Cooldown = 40f, Rarity = 2, BaseDamage = 0f, Effect = k => { k.Field(CardField.Kind.Sanctuary, k.P.Center, 7f, 8f, 0); } };
			yield return new CardDef { Name = "FrostArmor", Types = CardType.Offensive | CardType.Defensive, Cooldown = 25f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.FrostArmor, 10f); } };
			yield return new CardDef { Name = "ManaShield", Types = CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.ManaShield, 10f); } };
			yield return new CardDef { Name = "LastStand", Types = CardType.Defensive, Cooldown = 90f, Rarity = 3, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.LastStand, 15f); } };
			yield return new CardDef { Name = "Lifesteal", Types = CardType.Offensive | CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Lifesteal, 8f); } };
			yield return new CardDef { Name = "AbsorbShield", Types = CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.C.absorb = k.P.statLifeMax2 / 5; k.Fx(CardFx.Absorb, 10f); } };
			yield return new CardDef { Name = "Repel", Types = CardType.Offensive | CardType.Defensive, Cooldown = 15f, Rarity = 0, BaseDamage = 10f, Effect = k => { k.Push(10f, 14f); k.Burst(k.P.Center, 10f, W5Style.Steel, 1f, 12f); k.Sound(SoundID.Item14); } };
			yield return new CardDef { Name = "CounterStance", Types = CardType.Offensive | CardType.Defensive, Cooldown = 12f, Rarity = 1, BaseDamage = 90f, Effect = k => { k.Fx(CardFx.Counter, 3f, k.Dmg); } };
			yield return new CardDef { Name = "IceBlock", Types = CardType.Defensive, Cooldown = 45f, Rarity = 2, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Invincible, 2f); k.Buff(BuffID.Frozen, 2f); k.HealPct(0.15f); k.Sound(SoundID.Item30); } };
			yield return new CardDef { Name = "CrystalSkin", Types = CardType.Defensive, Cooldown = 25f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.C.crystalHits = 3; k.Fx(CardFx.CrystalSkin, 15f); } };
			yield return new CardDef { Name = "WardingRune", Types = CardType.Defensive, Cooldown = 40f, Rarity = 2, BaseDamage = 0f, Effect = k => { k.Field(CardField.Kind.Ward, k.Cursor, 9f, 10f, 0); k.Sound(SoundID.Item37); } };
			yield return new CardDef { Name = "VampiricPylon", Types = CardType.Offensive | CardType.Defensive, Cooldown = 25f, Rarity = 1, BaseDamage = 20f, Effect = k => { k.Field(CardField.Kind.Vampire, k.Cursor, 6f, 8f, k.Dmg); } };
			yield return new CardDef { Name = "HolyNova", Types = CardType.Offensive | CardType.Defensive, Cooldown = 30f, Rarity = 2, BaseDamage = 60f, Effect = k => { k.Burst(k.P.Center, 8f, W5Style.Light); k.HealPct(0.1f); k.Sound(SoundID.Item29); } };
			yield return new CardDef { Name = "FlameShield", Types = CardType.Offensive | CardType.Defensive, Cooldown = 25f, Rarity = 1, BaseDamage = 20f, Effect = k => { k.Fx(CardFx.Bulwark, 6f, 10); k.Orbit(W5Style.Fire, 4, 6f, 3.5f); } };
			yield return new CardDef { Name = "Obsidian", Types = CardType.Defensive, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.ObsidianSkin, 120f); k.Buff(BuffID.Warmth, 120f); } };
			yield return new CardDef { Name = "Leap", Types = CardType.Utility, Cooldown = 2f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Jump, 2f, 300); } };
			yield return new CardDef { Name = "Blink", Types = CardType.Utility, Cooldown = 6f, Rarity = 0, BaseDamage = 0f, Effect = k => { Vector2 to = k.Within(30f); k.Teleport(to); } };
			yield return new CardDef { Name = "Dash", Types = CardType.Utility, Cooldown = 3f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.P.velocity = k.Dir * 18f; k.Sound(SoundID.Item66); } };
			yield return new CardDef { Name = "Recall", Types = CardType.Utility, Cooldown = 60f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.P.RemoveAllGrapplingHooks(); k.P.Spawn(PlayerSpawnContext.RecallFromItem); k.Sound(SoundID.Item6); } };
			yield return new CardDef { Name = "Rocket", Types = CardType.Utility, Cooldown = 5f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.P.velocity.Y = -20f; k.Fx(CardFx.NoFall, 5f); k.Sound(SoundID.Item61); } };
			yield return new CardDef { Name = "Feather", Types = CardType.Utility, Cooldown = 10f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Featherfall, 60f); } };
			yield return new CardDef { Name = "GravityFlip", Types = CardType.Utility, Cooldown = 10f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Gravitation, 30f); } };
			yield return new CardDef { Name = "WaterWalk", Types = CardType.Utility, Cooldown = 10f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.WaterWalking, 120f); k.Buff(BuffID.Flipper, 120f); k.Buff(BuffID.Gills, 120f); } };
			yield return new CardDef { Name = "Lantern", Types = CardType.Utility, Cooldown = 10f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Shine, 180f); k.Buff(BuffID.NightOwl, 180f); } };
			yield return new CardDef { Name = "Spelunk", Types = CardType.Utility, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Spelunker, 120f); } };
			yield return new CardDef { Name = "HuntersSight", Types = CardType.Utility, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Hunter, 120f); k.Buff(BuffID.Dangersense, 120f); } };
			yield return new CardDef { Name = "Swiftness", Types = CardType.Utility, Cooldown = 15f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Swiftness, 60f); } };
			yield return new CardDef { Name = "Miner", Types = CardType.Utility, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Mining, 120f); k.Buff(BuffID.Builder, 120f); } };
			yield return new CardDef { Name = "Excavate", Types = CardType.Utility, Cooldown = 2f, Rarity = 0, BaseDamage = 0f, Effect = k => { int[] soft = { TileID.Dirt, TileID.Stone, TileID.Sand, TileID.Mud, TileID.SnowBlock, TileID.IceBlock, TileID.ClayBlock, TileID.Silt, TileID.Slush, TileID.Ash, TileID.Grass, TileID.JungleGrass, TileID.MushroomGrass, TileID.CorruptGrass, TileID.CrimsonGrass, TileID.HallowedGrass, TileID.Ebonstone, TileID.Crimstone, TileID.Pearlstone, TileID.Sandstone, TileID.HardenedSand, TileID.Granite, TileID.Marble, TileID.AshGrass }; if (k.P.Distance(k.Cursor) > 480f) return; k.Tiles(k.Cursor, 3, (x, y) => { Tile t = Main.tile[x, y]; if (t.HasTile && System.Array.IndexOf(soft, (int)t.TileType) >= 0) { WorldGen.KillTile(x, y); if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y); } }); k.Sound(SoundID.Item14); } };
			yield return new CardDef { Name = "Lucky", Types = CardType.Utility, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Lucky, 120f); } };
			yield return new CardDef { Name = "Angler", Types = CardType.Utility, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Fishing, 180f); k.Buff(BuffID.Sonar, 180f); k.Buff(BuffID.Crate, 180f); } };
			yield return new CardDef { Name = "Calm", Types = CardType.Utility, Cooldown = 20f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Calm, 180f); } };
			yield return new CardDef { Name = "Hover", Types = CardType.Utility, Cooldown = 10f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Hover, 4f); if (k.P.velocity.Y > 0f) k.P.velocity.Y = 0f; } };
			yield return new CardDef { Name = "Climb", Types = CardType.Utility, Cooldown = 15f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Climb, 30f); } };
			yield return new CardDef { Name = "CloudStep", Types = CardType.Utility, Cooldown = 15f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.DoubleJump, 30f); } };
			yield return new CardDef { Name = "RocketBoots", Types = CardType.Utility, Cooldown = 20f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Rocket, 10f); } };
			yield return new CardDef { Name = "Clarity", Types = CardType.Utility, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.ManaPct(0.5f); k.Fx(CardFx.ManaFlow, 10f); } };
			yield return new CardDef { Name = "GoldRush", Types = CardType.Utility, Cooldown = 60f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.GoldRush, 30f); } };
			yield return new CardDef { Name = "Cartography", Types = CardType.Utility, Cooldown = 60f, Rarity = 1, BaseDamage = 0f, Effect = k => { if (Main.netMode != NetmodeID.Server) { k.Tiles(k.P.Center, 100, (x, y) => Main.Map.Update(x, y, 255)); Main.refreshMap = true; } k.Sound(SoundID.Item4); } };
			yield return new CardDef { Name = "Fetch", Types = CardType.Utility, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { foreach (Item it in Main.ActiveItems) { if (it.Distance(k.P.Center) < 960f) { it.Center = k.P.Center; it.velocity = Vector2.Zero; if (Main.netMode == NetmodeID.MultiplayerClient) NetMessage.SendData(MessageID.SyncItem, -1, -1, null, it.whoAmI); } } k.Sound(SoundID.Item4); } };
			yield return new CardDef { Name = "Quiver", Types = CardType.Utility, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Quiver, 30f); } };
			yield return new CardDef { Name = "Ritual", Types = CardType.Offensive | CardType.Utility, Cooldown = 60f, Rarity = 2, BaseDamage = 0f, Effect = k => { k.Fx(CardFx.Summon, 30f, 1); } };
			yield return new CardDef { Name = "BlinkStrike", Types = CardType.Offensive | CardType.Utility, Cooldown = 10f, Rarity = 1, BaseDamage = 70f, Effect = k => { Vector2 to = k.Within(25f); if (k.Teleport(to)) k.Burst(k.P.Center, 4f, W5Style.Ink); } };
			yield return new CardDef { Name = "DashStrike", Types = CardType.Offensive | CardType.Utility, Cooldown = 6f, Rarity = 0, BaseDamage = 40f, Effect = k => { Vector2 start = k.P.Center; k.P.velocity = k.Dir * 18f; k.Beam(start, start + k.Dir * 240f, W5Style.Steel); k.Sound(SoundID.Item66); } };
			yield return new CardDef { Name = "MeteorDive", Types = CardType.Offensive | CardType.Utility, Cooldown = 10f, Rarity = 1, BaseDamage = 90f, Effect = k => { k.P.velocity = new Vector2(0f, 20f); k.Fx(CardFx.NoFall, 3f); k.Burst(k.P.Center, 5f, W5Style.Fire); k.Burst(k.P.Center + new Vector2(0f, 160f), 5f, W5Style.Fire); k.Sound(SoundID.Item88); } };
			yield return new CardDef { Name = "Rebound", Types = CardType.Defensive | CardType.Utility, Cooldown = 10f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.P.velocity = -k.Dir * 14f + new Vector2(0f, -4f); k.Fx(CardFx.Invincible, 1f); k.Sound(SoundID.Item66); } };
			yield return new CardDef { Name = "ShadowStep", Types = CardType.Defensive | CardType.Utility, Cooldown = 15f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.P.velocity = k.Dir * 16f; k.Fx(CardFx.Invincible, 1.5f); k.Sound(SoundID.Item66); } };
			yield return new CardDef { Name = "SmokeBomb", Types = CardType.Defensive | CardType.Utility, Cooldown = 30f, Rarity = 0, BaseDamage = 0f, Effect = k => { k.Buff(BuffID.Invisibility, 15f); k.Fx(CardFx.Invincible, 1f); for (int i = 0; i < 40; i++) Dust.NewDustPerfect(k.P.Center, DustID.Smoke, Main.rand.NextVector2Circular(5f, 5f), 100, default, 2f); } };
			yield return new CardDef { Name = "Swap", Types = CardType.Defensive | CardType.Utility, Cooldown = 10f, Rarity = 1, BaseDamage = 0f, Effect = k => { NPC n = k.Nearest(30f, k.Cursor); if (n != null && !n.boss) { Vector2 a = k.P.Center, b = n.Center; if (k.Teleport(b)) { n.Center = a; n.netUpdate = true; } } } };
			yield return new CardDef { Name = "NovaLeap", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 15f, Rarity = 2, BaseDamage = 50f, Effect = k => { k.Burst(k.P.Center, 6f, W5Style.Light); k.P.velocity.Y = -14f; k.HealPct(0.05f); k.Sound(SoundID.Item29); } };
			yield return new CardDef { Name = "Tempest", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 25f, Rarity = 2, BaseDamage = 30f, Effect = k => { k.Fx(CardFx.Haste, 6f, 20); k.Fx(CardFx.Ward, 6f, 10); k.Orbit(W5Style.Electric, 3, 6f, 4f); } };
			yield return new CardDef { Name = "Phoenix", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 60f, Rarity = 3, BaseDamage = 80f, Effect = k => { k.Burst(k.P.Center, 8f, W5Style.Fire); k.HealPct(0.25f); k.Fx(CardFx.LastStand, 15f); k.Sound(SoundID.Item74); } };
			yield return new CardDef { Name = "Thicket", Types = CardType.Offensive | CardType.Defensive, Cooldown = 30f, Rarity = 1, BaseDamage = 25f, Effect = k => { k.Fx(CardFx.Bulwark, 8f, 10); k.Fx(CardFx.Regen, 8f, 4); k.Burst(k.P.Center, 6f, W5Style.Leaf); k.Field(CardField.Kind.Poison, k.P.Center, 6f, 8f, 0); } };
			yield return new CardDef { Name = "Eclipse", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 45f, Rarity = 3, BaseDamage = 120f, Effect = k => { k.Burst(k.Cursor, 8f, W5Style.Void); k.Fx(CardFx.Ward, 8f, 20); k.Fx(CardFx.Haste, 8f, 20); k.Sound(SoundID.Item62); } };
			yield return new CardDef { Name = "WildCard", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 20f, Rarity = 2, BaseDamage = 0f, Effect = k => { SpellCardList.CastRandom(k.P); } };
			yield return new CardDef { Name = "CopyCard", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 15f, Rarity = 3, BaseDamage = 0f, Effect = k => { SpellCardList.CastLast(k.P); } };
			yield return new CardDef { Name = "Gearturn", Types = CardType.Offensive | CardType.Defensive | CardType.Utility, Cooldown = 30f, Rarity = 3, BaseDamage = 0f, Effect = k => { k.HealPct(0.1f); k.ManaPct(0.5f); k.Fx(CardFx.Fury, 6f, 15); k.Fx(CardFx.Frenzy, 6f, 15); k.Sound(SoundID.Item37); } };
			yield return new CardDef { Name = "Judgement", Types = CardType.Offensive | CardType.Defensive, Cooldown = 40f, Rarity = 3, BaseDamage = 150f, Effect = k => { for (int i = -2; i <= 2; i++) { Vector2 at = k.Cursor + new Vector2(i * 96f, 0f); k.Beam(at - new Vector2(0f, 700f), at + new Vector2(0f, 120f), W5Style.Light); } k.Fx(CardFx.Ward, 5f, 15); k.Sound(SoundID.Item72); } };
			yield return new CardDef { Name = "Hourglass", Types = CardType.Defensive | CardType.Utility, Cooldown = 45f, Rarity = 2, BaseDamage = 0f, Effect = k => { k.HealPct(0.3f); k.Cleanse(); k.Sound(SoundID.Item6); } };
			yield return new CardDef { Name = "Mirrorball", Types = CardType.Offensive | CardType.Defensive, Cooldown = 20f, Rarity = 1, BaseDamage = 30f, Effect = k => { k.Orbit(W5Style.Light, 5, 8f, 5f); k.Fx(CardFx.Evasion, 8f); } };
			yield return new CardDef { Name = "Lullaby", Types = CardType.Defensive | CardType.Utility, Cooldown = 30f, Rarity = 1, BaseDamage = 0f, Effect = k => { k.Debuff(BuffID.Confused, 4f, 20f); k.Debuff(BuffID.Slow, 4f, 20f); k.Sound(SoundID.Item26); } };
			yield return new CardDef { Name = "Spellbreaker", Types = CardType.Offensive | CardType.Defensive, Cooldown = 25f, Rarity = 2, BaseDamage = 60f, Effect = k => { foreach (Projectile pr in Main.ActiveProjectiles) if (pr.hostile && pr.Distance(k.P.Center) < 240f) pr.Kill(); k.Burst(k.P.Center, 6f, W5Style.Void); k.Sound(SoundID.Item103); } };
			yield return new CardDef { Name = "Waypoint", Types = CardType.Utility, Cooldown = 5f, Rarity = 1, BaseDamage = 0f, Effect = k => { if (k.C.waypointTime > 0) { k.Teleport(k.C.waypoint); k.C.waypointTime = 0; } else { k.C.waypoint = k.P.Center; k.C.waypointTime = 10800; CombatText.NewText(k.P.Hitbox, Color.LightGoldenrodYellow, "Marked"); } } };
		}

		/// <summary>Wild Card: a random card's effect (never another Wild or Copy Card).</summary>
		public static void CastRandom(Player p) {
			CardDef pick;
			do {
				pick = SpellCardLoader.Cards[Main.rand.Next(SpellCardLoader.Cards.Count)];
			} while (pick.Name == "WildCard" || pick.Name == "CopyCard");
			CombatText.NewText(p.Hitbox, new Color(255, 220, 120), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Items." + pick.Name + ".DisplayName"));
			SpellCard.Cast(p, pick);
		}

		/// <summary>Copy Card: the last card used, if any.</summary>
		public static void CastLast(Player p) {
			int last = p.GetModPlayer<CardPlayer>().lastCard;
			if (last >= 0 && last < SpellCardLoader.Cards.Count) {
				SpellCard.Cast(p, SpellCardLoader.Cards[last]);
			}
		}
	}
}
