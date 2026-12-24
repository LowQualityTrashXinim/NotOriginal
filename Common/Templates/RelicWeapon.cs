using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// A Relic weapon: one of four found in shrines (one of each per world). It doesn't scale with the world; it grows
	/// with the boss trophies installed into it at a Relic Altar (weapon + trophy -> weapon, keeping its upgrades). Each
	/// trophy adds base damage (<see cref="RelicTrophies.Power"/>), 1% critical strike chance, and an effect of its own,
	/// different for each weapon. Effects are implemented in each weapon's hooks with Has(Trophy.X).
	/// </summary>
	public abstract class RelicWeapon : ModItem
	{
		HashSet<Trophy> installed = new HashSet<Trophy>();

		public bool Has(Trophy t) => installed.Contains(t);
		public int Count => installed.Count;

		/// <summary>Localization group for this weapon's effects: Mods.NotOriginal.Relic.{Name}.{Trophy}.</summary>
		string Key(Trophy t) => "Mods.NotOriginal.Relic." + Name + "." + t;

		public override ModItem Clone(Item newEntity) {
			RelicWeapon clone = (RelicWeapon)base.Clone(newEntity);
			// base.Clone copies fields by reference; give the clone its own set.
			clone.installed = new HashSet<Trophy>(installed);
			return clone;
		}

		// ------------------------------------------------------------------ stats

		public int BonusDamage {
			get {
				int sum = 0;
				foreach (Trophy t in installed) sum += RelicTrophies.Power(t);
				return sum;
			}
		}

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage.Base += BonusDamage;

		public override void ModifyWeaponCrit(Player player, ref float crit) => crit += Count;

		public override void ModifyWeaponKnockback(Player player, ref StatModifier knockback) => knockback += 0.01f * Count;

		/// <summary>Use speed: +0.5% per trophy.</summary>
		public override float UseSpeedMultiplier(Player player) => 1f + 0.005f * Count;

		// ------------------------------------------------------------------ saving and syncing

		public override void SaveData(TagCompound tag) {
			List<string> names = new List<string>();
			foreach (Trophy t in installed) names.Add(t.ToString());
			tag["trophies"] = names;
		}

		public override void LoadData(TagCompound tag) {
			installed.Clear();
			foreach (string n in tag.GetList<string>("trophies")) {
				if (System.Enum.TryParse(n, out Trophy t)) installed.Add(t);
			}
		}

		public override void NetSend(BinaryWriter writer) {
			writer.Write((byte)installed.Count);
			foreach (Trophy t in installed) writer.Write((byte)t);
		}

		public override void NetReceive(BinaryReader reader) {
			installed.Clear();
			int n = reader.ReadByte();
			for (int i = 0; i < n; i++) installed.Add((Trophy)reader.ReadByte());
		}

		// ------------------------------------------------------------------ installing

		/// <summary>The first copy of this weapon in the local player's inventory (the one a recipe would use).</summary>
		RelicWeapon InInventory() {
			foreach (Item it in Main.LocalPlayer.inventory) {
				if (it.type == Type && it.ModItem is RelicWeapon r) return r;
			}
			return null;
		}

		public override void AddRecipes() {
			for (Trophy t = 0; t < Trophy.Count; t++) {
				Trophy trophy = t;
				int item = RelicTrophies.Item(t);
				if (item <= 0) continue;
				CreateRecipe()
					.AddIngredient(Type)
					.AddIngredient(item)
					.AddTile<RelicAltar>()
					.AddCondition(Language.GetText("Mods.NotOriginal.Relic.NotInstalled"), () => InInventory() is RelicWeapon r && !r.Has(trophy))
					.Register();
			}
		}

		public override void OnCreated(ItemCreationContext context) {
			if (context is not RecipeItemCreationContext rc) return;
			foreach (Item used in rc.ConsumedItems) {
				if (used.ModItem is RelicWeapon old && used.type == Type) {
					foreach (Trophy t in old.installed) installed.Add(t);
				}
			}
			foreach (Item used in rc.ConsumedItems) {
				for (Trophy t = 0; t < Trophy.Count; t++) {
					if (used.type == RelicTrophies.Item(t)) {
						installed.Add(t);
						CombatText.NewText(Main.LocalPlayer.Hitbox, new Color(255, 210, 120), Language.GetTextValue(Key(t)), true);
					}
				}
			}
		}

		// ------------------------------------------------------------------ panel and tooltip

		/// <summary>Installs a trophy (used by the relic panel near a Relic Altar).</summary>
		public void Install(Trophy t) {
			if (!installed.Add(t)) return;
			CombatText.NewText(Main.LocalPlayer.Hitbox, new Color(255, 210, 120), Language.GetTextValue(Key(t)), true);
		}

		// Right-clicking the relic in the inventory opens the relic panel (and doesn't use the item up).
		public override bool CanRightClick() => true;
		public override bool ConsumeItem(Player player) => false;
		public override void RightClick(Player player) => UI.RelicPanelSystem.Show(Type);

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			int last = tooltips.FindLastIndex(l => l.Mod == "Terraria" && l.Name.StartsWith("Tooltip"));
			if (last < 0) last = tooltips.Count - 1;
			tooltips.InsertRange(last + 1, new[] {
				new TooltipLine(Mod, "RelicCount", Language.GetTextValue("Mods.NotOriginal.Relic.Upgrades", Count, (int)Trophy.Count, BonusDamage, Count)) { OverrideColor = new Color(255, 210, 120) },
				new TooltipLine(Mod, "RelicPanel", Language.GetTextValue("Mods.NotOriginal.Relic.OpenPanel")) { OverrideColor = Color.Gray },
			});
		}

		// ------------------------------------------------------------------ effect hooks (called by RelicPlayer)

		/// <summary>Any hit by this weapon or a projectile it fired. proj is null for melee swings.</summary>
		public virtual void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Projectile proj) { }

		public virtual void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) { }

		public virtual void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) { }

		/// <summary>Every tick while this weapon is in the inventory (held or not).</summary>
		public virtual void RelicUpdate(Player player, bool held) { }

		public virtual void ModifyRelicHurt(Player player, ref Player.HurtModifiers modifiers, bool held) { }

		public virtual void OnRelicHurt(Player player, Player.HurtInfo info, bool held) { }

		/// <summary>Return false to stop the death.</summary>
		public virtual bool RelicPreKill(Player player, bool held) => true;

		// ------------------------------------------------------------------ helpers for effects

		/// <summary>The weapon's current damage (with all bonuses).</summary>
		protected int WeaponDamage(Player p) => p.GetWeaponDamage(Item);

		/// <summary>Effects use this source, so their hits don't trigger more effects.</summary>
		protected static IEntitySource Fx(Player p) => p.GetSource_Misc("Relic");

		protected Projectile Burst(Player p, Vector2 at, float tiles, int damage, W5Style style) =>
			W5.Burst(Fx(p), at, tiles * 16f, System.Math.Max(1, damage), 4f, p.whoAmI, style, Item.DamageType);

		protected Projectile Beam(Player p, Vector2 from, Vector2 to, int damage, W5Style style, int life = 14) =>
			W5.Beam(Fx(p), from, to, System.Math.Max(1, damage), p.whoAmI, style, Item.DamageType, life);

		/// <summary>A CardBolt: behaviour 0 straight, 1 homing, 2 gravity, 3 accelerating, 4 ricochet, 9 saw.</summary>
		protected Projectile Bolt(Player p, Vector2 from, Vector2 to, int damage, W5Style style, int behaviour = 0, float speed = 11f, float burstTiles = 0f) {
			Projectile b = Projectile.NewProjectileDirect(Fx(p), from, (to - from).SafeNormalize(Vector2.UnitX) * speed, ModContent.ProjectileType<CardBolt>(),
				System.Math.Max(1, damage), 2f, p.whoAmI, (int)style, behaviour, burstTiles * 16f);
			b.DamageType = Item.DamageType;
			b.tileCollide = behaviour == 4 || behaviour == 2;
			return b;
		}

		protected static List<NPC> Near(Vector2 at, float tiles, int except = -1) => Players.SpellGearPlayer.Near(at, tiles, except);

		protected static void Later(Player p, int ticks, System.Action a) => p.GetModPlayer<Players.CardPlayer>().Delay(ticks, a);

		// ------------------------------------------------------------------ helpers added with the second set of relics (v0.22)

		/// <summary>Fires any projectile (vanilla included) as a friendly effect of this weapon's class.</summary>
		protected Projectile Shot(Player p, int type, Vector2 from, Vector2 velocity, int damage, float knockback = 2f) {
			if (p.whoAmI != Main.myPlayer) return null;
			Projectile s = Projectile.NewProjectileDirect(Fx(p), from, velocity, type, System.Math.Max(1, damage), knockback, p.whoAmI);
			s.friendly = true;
			s.hostile = false;
			s.DamageType = Item.DamageType;
			return s;
		}

		/// <summary>A W5 tornado (CardTornado) that drifts along vel.</summary>
		protected Projectile Twister(Player p, Vector2 at, Vector2 vel, int damage, W5Style style) {
			if (p.whoAmI != Main.myPlayer) return null;
			Projectile t = Projectile.NewProjectileDirect(Fx(p), at, vel, ModContent.ProjectileType<CardTornado>(), System.Math.Max(1, damage), 1f, p.whoAmI, (int)style);
			t.DamageType = Item.DamageType;
			return t;
		}

		/// <summary>A beam dropped from the sky onto a point.</summary>
		protected Projectile Lightning(Player p, Vector2 onto, int damage, W5Style style) =>
			Beam(p, onto + new Vector2(Main.rand.NextFloat(-60f, 60f), -560f), onto, damage, style, 16);

		/// <summary>Hits an enemy directly with this weapon's class (no projectile, so no further effects).</summary>
		protected void Strike(Player p, NPC target, int damage, bool crit = false) {
			if (p.whoAmI != Main.myPlayer || !target.active || target.dontTakeDamage || target.friendly) return;
			p.StrikeNPCDirect(target, target.CalculateHitInfo(System.Math.Max(1, damage), target.Center.X > p.Center.X ? 1 : -1, crit, 0f, Item.DamageType));
		}

		protected static Vector2 AimFrom(Player p) => p.whoAmI == Main.myPlayer ? (Main.MouseWorld - p.MountedCenter).SafeNormalize(Vector2.UnitX * p.direction) : Vector2.UnitX * p.direction;
	}
}
