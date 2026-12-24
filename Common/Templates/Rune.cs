using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Templates
{
	/// <summary>Per-slot memory for a rune on the held weapon (counters, timers). Cleared when you switch weapons.</summary>
	public class RuneState
	{
		public int A, B, C;
		/// <summary>Cooldown in ticks; counts down by itself (see <see cref="Rune.Cool"/>).</summary>
		public int CD;
		public float F;
		public int Proj = -1, Proj2 = -1;
		/// <summary>Per-enemy counters (by NPC whoAmI).</summary>
		public readonly Dictionary<int, int> Marks = new();
	}

	/// <summary>
	/// A rune: crafted at the Rune Etcher, then etched into a weapon (right-click the rune; it goes into the weapon in your
	/// selected hotbar slot). A weapon holds up to <see cref="RuneGlobalItem.Slots"/> different runes; they work while you hold
	/// that weapon. Hits from projectiles count when the weapon fired them (the stat system's projectile source item).
	/// Rune attacks come from GetSource_Misc("Rune"), so they never trigger runes again.
	/// </summary>
	public abstract class Rune : ModItem
	{
		/// <summary>1 to 5: early, pre-Hardmode, early Hardmode, mid Hardmode, endgame.</summary>
		public virtual int Tier => 1;

		// ------------------------------------------------------------------ hooks (all run only while the weapon is held)

		public virtual void UpdateHeld(Player p, Item weapon, RuneState st) { }
		public virtual void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) { }
		public virtual void ModifyCrit(Player p, Item weapon, ref float crit, RuneState st) { }
		public virtual void UseSpeed(Player p, Item weapon, ref float mult, RuneState st) { }
		public virtual void ManaCost(Player p, Item weapon, ref float reduce, ref float mult, RuneState st) { }
		public virtual bool SaveAmmo(Player p, Item weapon, RuneState st) => false;
		/// <summary>proj is null for a melee hit with the item itself.</summary>
		public virtual void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) { }
		public virtual void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) { }
		public virtual void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) { }
		public virtual void Shoot(Player p, Item weapon, EntitySource_ItemUse_WithAmmo src, Vector2 pos, Vector2 vel, int type, int damage, float kb, RuneState st) { }
		public virtual void ModifyHurt(Player p, ref Player.HurtModifiers m, RuneState st) { }
		public virtual void OnHurt(Player p, Player.HurtInfo info, RuneState st) { }

		// ------------------------------------------------------------------ item

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = 99;
			Item.rare = Tier switch { 1 => ItemRarityID.Blue, 2 => ItemRarityID.Orange, 3 => ItemRarityID.Pink, 4 => ItemRarityID.Lime, _ => ItemRarityID.Red };
			Item.value = Item.sellPrice(silver: Tier * Tier * 20);
		}

		public override bool CanRightClick() => RuneEtching.CanEtch(Main.LocalPlayer, Type, out _);

		public override void RightClick(Player player) => RuneEtching.Etch(player, Type);

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			RuneEtching.CanEtch(Main.LocalPlayer, Type, out string why);
			tooltips.Add(new TooltipLine(Mod, "RuneEtch", why) { OverrideColor = new Color(170, 200, 255) });
		}

		// ------------------------------------------------------------------ helpers for rune effects

		protected static IEntitySource Src(Player p) => p.GetSource_Misc("Rune");
		protected static bool Mine(Player p) => p.whoAmI == Main.myPlayer;
		protected static bool Roll(float chance) => Main.rand.NextFloat() < chance;
		protected static int Pct(int damage, float frac) => Math.Max(1, (int)(damage * frac));
		protected static int HeldDamage(Player p) => p.HeldItem.damage > 0 ? p.GetWeaponDamage(p.HeldItem) : 0;
		protected static List<NPC> Near(Vector2 at, float tiles, int except = -1) => SpellGearPlayer.Near(at, tiles, except);
		protected static CardNPC Status(NPC n) => n.GetGlobalNPC<CardNPC>();
		protected static bool Boss(NPC n) => n.boss || NPCID.Sets.ShouldBeCountedAsBoss[n.type];

		protected static void Burst(Player p, Vector2 at, float tiles, int damage, W5Style style) {
			if (Mine(p)) W5.Burst(Src(p), at, tiles * 16f, damage, 3f, p.whoAmI, style, DamageClass.Generic);
		}

		protected static void Beam(Player p, Vector2 from, Vector2 to, int damage, W5Style style) {
			if (Mine(p)) W5.Beam(Src(p), from, to, damage, p.whoAmI, style, DamageClass.Generic, 14);
		}

		/// <summary>A bolt. behaviour: 0 straight, 1 homing, 2 gravity, 3 accelerating.</summary>
		protected static void Bolt(Player p, Vector2 from, Vector2 to, int damage, W5Style style, int behaviour = 0, float speed = 11f) {
			if (!Mine(p)) return;
			Projectile b = Projectile.NewProjectileDirect(Src(p), from, (to - from).SafeNormalize(Vector2.UnitX) * speed, ModContent.ProjectileType<CardBolt>(), damage, 2f, p.whoAmI, (int)style, behaviour, 0f);
			b.tileCollide = false;
		}

		protected static void Tornado(Player p, Vector2 at, Vector2 vel, int damage, W5Style style) {
			if (Mine(p)) Projectile.NewProjectile(Src(p), at, vel, ModContent.ProjectileType<CardTornado>(), damage, 1f, p.whoAmI, (int)style);
		}

		/// <summary>Hits an enemy directly (no projectile, so no rune or on-hit chains).</summary>
		protected static void Strike(Player p, NPC target, int damage) {
			if (!Mine(p) || !target.active || target.dontTakeDamage) return;
			p.StrikeNPCDirect(target, target.CalculateHitInfo(damage, target.Center.X > p.Center.X ? 1 : -1, false, 0f, DamageClass.Generic));
		}

		/// <summary>Keeps one orbiting bolt alive around the player while the weapon is held (index in st.Proj or st.Proj2).</summary>
		protected static void Orbit(Player p, RuneState st, bool second, W5Style style, int damage, float radius, float angle = 0f) {
			if (!Mine(p)) return;
			int idx = second ? st.Proj2 : st.Proj;
			int type = ModContent.ProjectileType<CardOrbiter>();
			if (idx >= 0 && idx < Main.maxProjectiles && Main.projectile[idx].active && Main.projectile[idx].type == type && Main.projectile[idx].owner == p.whoAmI) {
				Main.projectile[idx].timeLeft = Math.Max(Main.projectile[idx].timeLeft, 30);
				Main.projectile[idx].damage = damage;
				return;
			}
			int n = Projectile.NewProjectile(Src(p), p.Center, Vector2.Zero, type, damage, 1f, p.whoAmI, (int)style, angle, radius);
			if (second) st.Proj2 = n;
			else st.Proj = n;
		}

		protected static void Dusts(Vector2 at, int dust, int count, float speed) {
			for (int i = 0; i < count; i++) {
				Dust d = Dust.NewDustPerfect(at, dust, Main.rand.NextVector2Circular(speed, speed), 100, default, 1.2f);
				d.noGravity = true;
			}
		}

		// ------------------------------------------------------------------ helpers for vanilla-item runes (Everlasting-style)

		/// <summary>True while the player is swinging or firing.</summary>
		protected static bool Attacking(Player p) => p.ItemAnimationActive;

		/// <summary>Direction to the cursor (local player), or facing direction.</summary>
		protected static Vector2 Aim(Player p) => Mine(p) ? (Main.MouseWorld - p.MountedCenter).SafeNormalize(Vector2.UnitX * p.direction) : Vector2.UnitX * p.direction;

		/// <summary>Ready when the slot's cooldown has run out; starts it again.</summary>
		protected static bool Cool(RuneState st, int ticks) {
			if (st.CD > 0) return false;
			st.CD = ticks;
			return true;
		}

		/// <summary>Fires a vanilla projectile as a friendly rune attack (never triggers runes again).</summary>
		protected static Projectile Fire(Player p, int type, Vector2 from, Vector2 velocity, int damage, float knockback = 2f) {
			if (!Mine(p)) return null;
			Projectile pr = Projectile.NewProjectileDirect(Src(p), from, velocity, type, Math.Max(1, damage), knockback, p.whoAmI);
			pr.friendly = true;
			pr.hostile = false;
			return pr;
		}

		/// <summary>An even fan of projectiles toward a direction.</summary>
		protected static void Fan(Player p, int type, Vector2 from, Vector2 dir, int count, float spread, float speed, int damage) {
			for (int i = 0; i < count; i++) {
				float t = count == 1 ? 0f : MathHelper.Lerp(-spread, spread, i / (float)(count - 1));
				Fire(p, type, from, dir.RotatedBy(t) * speed, damage);
			}
		}

		/// <summary>A ring of projectiles around a point.</summary>
		protected static void Ring(Player p, int type, Vector2 at, int count, float speed, int damage) {
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) Fire(p, type, at, (off + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, damage);
		}

		/// <summary>A projectile dropped from the sky onto a point.</summary>
		protected static void FromSky(Player p, int type, Vector2 onto, float speed, int damage) {
			Vector2 from = onto + new Vector2(Main.rand.NextFloat(-120f, 120f), -620f);
			Fire(p, type, from, (onto - from).SafeNormalize(Vector2.UnitY) * speed, damage);
		}

		protected static void Text(Player p, Color c, string key) => CombatText.NewText(p.Hitbox, c, Language.GetTextValue("Mods.NotOriginal.Rune." + key));
	}
}

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// A rune that echoes a vanilla item (in the spirit of Everlasting's enchantments, but crafted, and usable on any weapon).
	/// Drawn as a rune stone of its tier with the echoed item's own sprite on it.
	/// </summary>
	public abstract class ItemEchoRune : Rune
	{
		/// <summary>The vanilla item this rune echoes.</summary>
		protected abstract int EchoItem { get; }

		public override string Texture => "NotOriginal/Content/Items/Runes/Echoes/EchoStone" + Math.Clamp(Tier, 1, 5);

		public override void PostDrawInInventory(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale) {
			DrawEcho(spriteBatch, position, scale, drawColor);
		}

		public override void PostDrawInWorld(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI) {
			DrawEcho(spriteBatch, Item.Center - Main.screenPosition, scale, lightColor);
		}

		void DrawEcho(Microsoft.Xna.Framework.Graphics.SpriteBatch sb, Vector2 center, float scale, Color color) {
			Main.instance.LoadItem(EchoItem);
			Microsoft.Xna.Framework.Graphics.Texture2D tex = Terraria.GameContent.TextureAssets.Item[EchoItem].Value;
			Rectangle src = Main.itemAnimations[EchoItem] != null ? Main.itemAnimations[EchoItem].GetFrame(tex) : tex.Frame();
			float fit = 18f / Math.Max(src.Width, src.Height);
			sb.Draw(tex, center, src, color, 0f, src.Size() / 2f, Math.Min(1f, fit) * scale * 0.75f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
		}
	}
}
