using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Star minions shoot small star bolts; each star also links to the next one with a damaging line (hits every 20 ticks).</summary>
	public class ConstellationStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(110, ModContent.BuffType<ConstellationBuff>(), ModContent.ProjectileType<ConstellationStar>(), ItemRarityID.Red, Item.sellPrice(gold: 12));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentStardust, 18).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ConstellationBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ConstellationStar>();
	}

	public class ConstellationStar : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<ConstellationBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		private Projectile NextStar {
			get {
				Projectile best = null;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == Type && p.owner == Projectile.owner && p.minionPos > Projectile.minionPos && (best == null || p.minionPos < best.minionPos)) {
						best = p;
					}
				}
				return best;
			}
		}

		protected override void Attack(Player owner, NPC target) {
			float a = Timer * 0.03f + Projectile.minionPos * 1.3f;
			MoveTowards(target.Center + a.ToRotationVector2() * 150f, 12f, 10f);
			if (Timer % 30 == 0) {
				Fire((target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f, ModContent.ProjectileType<FShard>(), 0.6f, 6f, 1f);
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (projHitbox.Intersects(targetHitbox)) {
				return true;
			}
			Projectile next = NextStar;
			float point = 0f;
			return next != null && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, next.Center, 8f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Projectile next = NextStar;
			if (next != null) {
				W5.DrawLine(Projectile.Center, next.Center, new Color(150, 200, 255, 0) * 0.6f, 2f);
			}
			R2.Glow(Projectile, new Color(200, 230, 255), 1.2f);
			return false;
		}
	}
}
