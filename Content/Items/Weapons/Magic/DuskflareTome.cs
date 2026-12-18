using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Casts alternate dawn and dusk flares. An enemy struck by both within 2 seconds is eclipsed for a heavy hit.</summary>
	public class DuskflareTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(150, 14, 18, ModContent.ProjectileType<DuskFlare>(), 12f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.duskNext = !w.duskNext;
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, w.duskNext ? 1 : 0);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>
	/// Duskflare Tome flare. ai[0] = 0 for a dawn flare (gold), 1 for a dusk flare (violet); casts alternate.
	/// An enemy struck by both within 2 s is eclipsed: a heavy extra hit.
	/// </summary>
	public class DuskFlare : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		private bool Dusk => Projectile.ai[0] == 1;

		public override void AI() {
			Projectile.frame = Dusk ? 1 : 0;
			Projectile.rotation += 0.2f;
			if (Dusk) {
				Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.9f);
			}
			else {
				Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.4f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (Dusk) {
				r.duskMark = 120;
			}
			else {
				r.dawnMark = 120;
			}
			if (r.duskMark > 0 && r.dawnMark > 0) {
				r.duskMark = r.dawnMark = 0;
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage * 3, 5f, Projectile.owner, W5Style.Void, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item74, target.Center);
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (Dusk) {
				for (int i = 0; i < 2; i++) {
					R2.Spawn(Projectile, Projectile.Center, Main.rand.NextVector2CircularEdge(5f, 5f), ModContent.ProjectileType<DuskMoth>(), Projectile.damage / 3);
				}
			}
			else {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 2f, Projectile.owner, W5Style.Light, DamageClass.Magic);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Dusk ? new Color(200, 150, 255, 120) : new Color(255, 220, 140, 120);
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.5f, 0.1f);
			return false;
		}
	}

	public class DuskMoth : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			if (++Projectile.frameCounter > 4) {
				Projectile.frameCounter = 0;
				Projectile.frame ^= 1;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null && Projectile.timeLeft < 140) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.06f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.25f, 0.7f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				target.GetGlobalNPC<ReworkNPC>().duskMark = 120;
			}
		}
	}
}
