using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// An accessory whose whole effect lives in its own class (the ore, gem and upgrade-line accessories). Override only the
	/// hooks you need; <see cref="GearPlayer"/> calls them for the ones being worn. Timers and counters can be plain fields.
	/// <para>To make an upgrade, extend the item it is made from: <c>class StormcopperTarge : CopperTarge</c>. It keeps
	/// everything the first one does, raises its numbers by overriding properties, and adds to a hook by overriding it and
	/// calling base. Items of the same line can't be worn together.</para>
	/// Attacks made here use the "Gear" source, so they never set off more accessory effects.
	/// </summary>
	public abstract class GearAccessory : ModItem, IGear
	{
		protected abstract int Rarity { get; }
		protected virtual int Defense => 0;
		/// <summary>Sell price in silver.</summary>
		protected virtual int Silver => 50;

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.defense = Defense;
			Item.value = Item.sellPrice(silver: Silver);
		}

		public sealed override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<GearPlayer>().active.Add(this);
			using (Fx.As(player, Type)) Update(player);
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) {
			if (equippedItem.ModItem is not GearAccessory a || incomingItem.ModItem is not GearAccessory b || a.GetType() == b.GetType()) return true;
			return !a.GetType().IsInstanceOfType(b) && !b.GetType().IsInstanceOfType(a);
		}

		/// <summary>Names the next item of the line, so players know there is one.</summary>
		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			foreach (GearAccessory g in ModContent.GetContent<GearAccessory>()) {
				if (g.GetType().BaseType != GetType()) continue;
				tooltips.Add(new TooltipLine(Mod, "UpgradesInto", Language.GetTextValue("Mods.NotOriginal.Gear.UpgradesInto", Lang.GetItemNameValue(g.Type), g.Type)) { OverrideColor = new Color(255, 214, 120) });
				break;
			}
		}

		// ------------------------------------------------------------------ hooks (only called while worn)

		/// <summary>Stats and timers, every tick.</summary>
		protected virtual void Update(Player p) { }
		/// <summary>End of the tick, when movement and the final max life and mana are known.</summary>
		public virtual void Late(Player p) { }
		public virtual void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) { }
		/// <summary>A hit of yours. proj is null for direct melee swings. Never called for attacks made by effects.</summary>
		public virtual void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) { }
		public virtual void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) { }
		/// <summary>Any kill of yours, including those by passive attacks and afflictions (<see cref="OnKill"/> only sees your own hits).</summary>
		public virtual void OnSlay(Player p, NPC target) { }
		public virtual void ModifyHurt(Player p, ref Player.HurtModifiers m) { }
		public virtual void OnHurt(Player p, Player.HurtInfo info) { }
		/// <summary>Return true to dodge the hit.</summary>
		public virtual bool Dodge(Player p, Player.HurtInfo info) => false;
		/// <summary>Return false to stop the death.</summary>
		public virtual bool PreKill(Player p) => true;
		public virtual void OnDrink(Player p) { }
		public virtual void OnMana(Player p, Item item, int spent) { }
		public virtual void ModifyPotion(Player p, ref int heal) { }

		// ------------------------------------------------------------------ helpers

		protected static IEntitySource Src(Player p) => p.GetSource_Misc("Gear");
		protected static bool Mine(Player p) => p.whoAmI == Main.myPlayer;
		protected static bool Roll(float chance) => Main.rand.NextFloat() < chance;
		/// <summary>A share of a damage number, but never less than min, so early effects aren't useless.</summary>
		protected static int Pct(int damage, float share, int min = 1) => Math.Max(min, (int)(damage * share));
		/// <summary>Your weapon's damage. While you hold something that isn't a weapon, the strongest one on your hotbar counts.</summary>
		protected static int Weapon(Player p) {
			if (p.HeldItem.damage > 0) return p.GetWeaponDamage(p.HeldItem);
			int best = 0;
			for (int i = 0; i < 10; i++) {
				if (p.inventory[i].damage > 0 && p.inventory[i].ammo == AmmoID.None) best = Math.Max(best, p.GetWeaponDamage(p.inventory[i]));
			}
			return best;
		}
		protected static List<NPC> Near(Vector2 at, float tiles, int except = -1) => SpellGearPlayer.Near(at, tiles, except);
		protected static CardNPC Status(NPC n) => n.GetGlobalNPC<CardNPC>();
		protected static GearNPC Marks(NPC n) => n.GetGlobalNPC<GearNPC>();
		protected static bool Boss(NPC n) => n.boss || NPCID.Sets.ShouldBeCountedAsBoss[n.type];
		/// <summary>False for dummies, critters and statue spawns, which shouldn't feed healing or coins.</summary>
		protected static bool Real(NPC n) => n.lifeMax > 5 && !n.immortal && !n.friendly && !n.CountsAsACritter && !n.SpawnedFromStatue;
		protected static bool Is(DamageClass type, DamageClass wanted) => type.CountsAsClass(wanted);
		protected static bool IsMinion(Projectile p) => p != null && (p.minion || p.sentry || ProjectileID.Sets.MinionShot[p.type] || ProjectileID.Sets.SentryShot[p.type]);
		protected static NPC Attacker(PlayerDeathReason r) => r != null && r.TryGetCausingEntity(out Entity e) && e is NPC n ? n : null;
		protected static bool FromShot(PlayerDeathReason r) => r != null && r.SourceProjectileType > 0;
		protected static bool Still(Player p) => p.velocity.LengthSquared() < 0.01f;

		protected static void Heal(Player p, int life) {
			if (Mine(p) && p.statLife < p.statLifeMax2) p.Heal(life);
		}

		protected static void Mana(Player p, int mana) {
			if (!Mine(p) || p.statMana >= p.statManaMax2) return;
			p.statMana = Math.Min(p.statManaMax2, p.statMana + mana);
			p.ManaEffect(mana);
		}

		protected static void Burst(Player p, Vector2 at, float tiles, int damage, W5Style style, float knockback = 3f) {
			if (Mine(p)) W5.Burst(Src(p), at, tiles * 16f, damage, knockback, p.whoAmI, style, DamageClass.Generic);
		}

		protected static void Beam(Player p, Vector2 from, Vector2 to, int damage, W5Style style) {
			if (Mine(p)) W5.Beam(Src(p), from, to, damage, p.whoAmI, style, DamageClass.Generic, 14);
		}

		/// <summary>A beam dropped from the sky onto a point.</summary>
		protected static void Pillar(Player p, Vector2 onto, int damage, W5Style style) => Beam(p, onto + new Vector2(Main.rand.NextFloat(-50f, 50f), -560f), onto, damage, style);

		/// <summary>A homing bolt that flies through walls.</summary>
		protected static void Bolt(Player p, Vector2 from, Vector2 to, int damage, W5Style style, float speed = 11f) {
			if (!Mine(p)) return;
			Projectile b = Projectile.NewProjectileDirect(Src(p), from, (to - from).SafeNormalize(Vector2.UnitX) * speed, ModContent.ProjectileType<CardBolt>(), damage, 2f, p.whoAmI, (int)style, 1f, 0f);
			b.tileCollide = false;
		}

		/// <summary>A vanilla projectile as a friendly effect.</summary>
		protected static void Fire(Player p, int type, Vector2 from, Vector2 velocity, int damage) {
			if (!Mine(p)) return;
			Projectile s = Projectile.NewProjectileDirect(Src(p), from, velocity, type, Math.Max(1, damage), 2f, p.whoAmI);
			s.friendly = true;
			s.hostile = false;
		}

		/// <summary>Pulls ordinary enemies toward a point.</summary>
		protected static void Pull(Vector2 to, float tiles, float speed) {
			foreach (NPC n in Near(to, tiles)) {
				if (!Boss(n) && n.knockBackResist > 0f) n.velocity += (to - n.Center).SafeNormalize(Vector2.Zero) * speed;
			}
		}

		/// <summary>Makes debuffs on you run out faster: one extra tick every so many.</summary>
		protected static void ShortenDebuffs(Player p, int every) {
			if (Main.GameUpdateCount % (uint)every != 0) return;
			for (int i = 0; i < Player.MaxBuffs; i++) {
				if (p.buffTime[i] > 2 && Main.debuff[p.buffType[i]] && !BuffID.Sets.NurseCannotRemoveDebuff[p.buffType[i]]) p.buffTime[i]--;
			}
		}
	}
}
