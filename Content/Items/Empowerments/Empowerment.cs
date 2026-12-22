using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Empowerments
{
	/// <summary>
	/// An Empowerment: a passive effect that is on while the item is favorited in your inventory and you have the power
	/// for it. Each costs 1 to 3 power (its tier); you start with 1 power and raise it (up to 12) with Empowerment Orbs.
	/// Override only the hooks you need; <see cref="EmpowermentPlayer"/> calls them for active empowerments only.
	/// Per-item state (timers, stacks) can live in fields: each favorited item is its own instance.
	/// </summary>
	public abstract class Empowerment : ModItem
	{
		/// <summary>Power it costs, which is also its tier (1 to 3).</summary>
		public virtual int Cost => 1;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = 1;
			Item.rare = Cost switch { 1 => ItemRarityID.Green, 2 => ItemRarityID.LightRed, _ => ItemRarityID.Yellow };
			Item.value = Item.sellPrice(gold: Cost * 2);
		}

		// ------------------------------------------------------------------ hooks (only called while active)

		/// <summary>Stats, every tick (after equipment).</summary>
		public virtual void UpdateEmpowered(Player player) { }

		/// <summary>Every tick, after movement: timers, auras, periodic attacks.</summary>
		public virtual void PostUpdate(Player player) { }

		/// <summary>Any hit you deal. item is set for melee swings, proj for projectiles (one of them may be null).</summary>
		public virtual void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) { }

		public virtual void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) { }

		public virtual void OnKill(Player player, NPC target) { }

		public virtual void ModifyHurt(Player player, ref Player.HurtModifiers modifiers) { }

		public virtual void OnHurt(Player player, Player.HurtInfo info) { }

		/// <summary>Return true to dodge the hit entirely.</summary>
		public virtual bool FreeDodge(Player player, Player.HurtInfo info) => false;

		/// <summary>Return false to stop the death.</summary>
		public virtual bool PreKill(Player player) => true;

		public virtual void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) { }

		/// <summary>After a weapon fires (for extra shots). Not called for spell cards.</summary>
		public virtual void OnShoot(Player player, Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) { }

		public virtual void ModifyHealLife(Player player, Item item, ref int healValue) { }

		/// <summary>Spell cards: after a card is used (not for free casts).</summary>
		public virtual void OnCardCast(Player player, CardDef card) { }

		/// <summary>Spell cards: change the cooldown (in seconds) of the card just used.</summary>
		public virtual void ModifyCardCooldown(Player player, CardDef card, ref float seconds) { }

		/// <summary>Spell cards: multiply the damage of the card being used.</summary>
		public virtual void ModifyCardDamage(Player player, CardDef card, ref float mult) { }

		public virtual void OnRespawn(Player player) { }

		/// <summary>Return false to save the ammo.</summary>
		public virtual bool CanConsumeAmmo(Player player, Item weapon, Item ammo) => true;

		/// <summary>Base damage numbers shown in the tooltip as {0}, {1}...; they scale with world progress like spell cards.</summary>
		public virtual float[] ScaledDamage => System.Array.Empty<float>();

		// ------------------------------------------------------------------ helpers

		protected static int Scaled(float baseDamage) => SpellCardLoader.Scaled(baseDamage);

		protected static IEntitySource Src(Player p) => p.GetSource_Misc("Empowerment");

		protected static Projectile Burst(Player p, Vector2 at, float tiles, int damage, W5Style style) =>
			W5.Burst(Src(p), at, tiles * 16f, damage, 3f, p.whoAmI, style, DamageClass.Generic);

		protected static Projectile Beam(Player p, Vector2 from, Vector2 to, int damage, W5Style style) =>
			W5.Beam(Src(p), from, to, damage, p.whoAmI, style, DamageClass.Generic, 14);

		/// <summary>A bolt (CardBolt). behaviour: 0 straight, 1 homing, 2 gravity, 3 accelerating.</summary>
		protected static Projectile Bolt(Player p, Vector2 from, Vector2 to, int damage, W5Style style, int behaviour = 0, float speed = 11f) {
			Projectile b = Projectile.NewProjectileDirect(Src(p), from, (to - from).SafeNormalize(Vector2.UnitX) * speed, ModContent.ProjectileType<CardBolt>(), damage, 2f, p.whoAmI, (int)style, behaviour, 0f);
			b.tileCollide = false;
			return b;
		}

		protected static List<NPC> Near(Vector2 at, float tiles, int except = -1) => SpellGearPlayer.Near(at, tiles, except);

		protected static void Text(Player p, Color color, string text) => CombatText.NewText(p.Hitbox, color, text);

		/// <summary>The item a hit came from: the swung item, or the item that fired the projectile (or its parent).</summary>
		protected static int SourceItem(Item item, Projectile proj) {
			if (item != null) {
				return item.type;
			}
			return proj != null && proj.TryGetGlobalProjectile(out ResonanceGlobalProjectile g) ? g.sourceItem : 0;
		}

		protected static bool From<T>(Item item, Projectile proj) where T : ModItem => SourceItem(item, proj) == ModContent.ItemType<T>();

		protected static bool Is<T>(Projectile proj) where T : ModProjectile => proj != null && proj.type == ModContent.ProjectileType<T>();

		protected static bool Holding<T>(Player p) where T : ModItem => p.HeldItem.type == ModContent.ItemType<T>();

		/// <summary>Whether the hit came from a summon (minion, sentry or their shots).</summary>
		protected static bool Summoned(Projectile proj) => proj != null && (proj.minion || proj.sentry || ProjectileID.Sets.MinionShot[proj.type] || ProjectileID.Sets.SentryShot[proj.type]);

		protected static bool Wearing(Player p, int type) {
			for (int i = 0; i < 10; i++) {
				if (p.armor[i].type == type) return true;
			}
			return false;
		}

		protected static EmpowermentPlayer E(Player p) => p.GetModPlayer<EmpowermentPlayer>();

		/// <summary>Whether a projectile was made by an Empowerment (its hits shouldn't make more attacks).</summary>
		protected static bool Proc(Projectile proj) => proj != null && proj.TryGetGlobalProjectile(out EmpowermentShot s) && s.fromEmpowerment;

		/// <summary>A hit from a weapon you used (not an Empowerment attack, not a spell card).</summary>
		protected static bool WeaponHit(Item item, Projectile proj) {
			if (item != null) return true;
			return proj != null && !Proc(proj) && !proj.GetGlobalProjectile<Common.Systems.SpellGearShot>().card;
		}

		/// <summary>The damage the held weapon would deal (with your bonuses).</summary>
		protected static int HeldDamage(Player p) => p.HeldItem.damage > 0 ? p.GetWeaponDamage(p.HeldItem) : 0;

		/// <summary>Enemy status from spell cards (root, fear...).</summary>
		protected static Common.Systems.CardNPC Status(NPC n) => n.GetGlobalNPC<Common.Systems.CardNPC>();

		// ------------------------------------------------------------------ tooltip

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			EmpowermentPlayer e = Main.LocalPlayer.GetModPlayer<EmpowermentPlayer>();
			string key = "Mods.NotOriginal.Empowerment.";
			float[] dmg = ScaledDamage;
			if (dmg.Length > 0) {
				object[] args = System.Array.ConvertAll(dmg, d => (object)Scaled(d));
				foreach (TooltipLine line in tooltips) {
					if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) line.Text = string.Format(line.Text, args);
				}
				tooltips.Add(new TooltipLine(Mod, "EmpScale", Language.GetTextValue("Mods.NotOriginal.Misc.CardScale")) { OverrideColor = Color.Gray });
			}
			tooltips.Insert(1, new TooltipLine(Mod, "EmpTier", Language.GetTextValue(key + "Tier", Cost)) { OverrideColor = TierColor });
			string state;
			Color color;
			if (!Item.favorited) {
				state = Language.GetTextValue(key + "Favorite");
				color = Color.Gray;
			}
			else if (e.IsActive(Item)) {
				state = Language.GetTextValue(key + "Active");
				color = new Color(140, 255, 150);
			}
			else {
				state = Language.GetTextValue(key + (e.HasActiveType(Type) ? "Duplicate" : "NoPower"), Cost);
				color = new Color(255, 120, 110);
			}
			tooltips.Add(new TooltipLine(Mod, "EmpState", state) { OverrideColor = color });
			tooltips.Add(new TooltipLine(Mod, "EmpPower", Language.GetTextValue(key + "Power", e.Used, e.Capacity)) { OverrideColor = Color.Gray });
		}

		Color TierColor => Cost switch { 1 => new Color(150, 220, 255), 2 => new Color(210, 150, 255), _ => new Color(255, 210, 110) };
	}
}
