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
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class Inkwell : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(76, 12, 22, ModContent.ProjectileType<InkPot>(), 10f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item1);
			Item.width = 22;
			Item.height = 26;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			velocity.Y -= 3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Bottle).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Inkwell pot: lobbed, shatters into a puddle.</summary>
	public class InkPot : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
			Projectile.rotation += 0.2f * Math.Sign(Projectile.velocity.X);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.5f }, Projectile.Center);
			for (int i = 0; i < 12; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -2f).noGravity = true;
			}
			if (Projectile.owner == Main.myPlayer) {
				Vector2 spot = Projectile.Center;
				if (WorldHelper.TryFindGround(spot.X, spot.Y, out float ground) && ground - spot.Y < 160f) {
					spot.Y = ground - 10f;
				}
				// A pot that lands on one of your puddles feeds it instead (up to three times): wider, stronger, refreshed.
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == Projectile.owner && p.ModProjectile is InkPuddle puddle && puddle.Stacks < 3
						&& Math.Abs(p.Center.X - spot.X) < p.width / 2f + 20f && Math.Abs(p.Center.Y - spot.Y) < 50f) {
						puddle.Feed(Projectile.damage / 2);
						return;
					}
				}
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero, ModContent.ProjectileType<InkPuddle>(), Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}

	public class InkPuddle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 110;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		/// <summary>ai[0] = times this puddle has been fed by another pot (0-3).</summary>
		public int Stacks => (int)Projectile.ai[0];

		public void Feed(int damage) {
			Projectile.ai[0]++;
			Projectile.damage += damage / 2;
			Projectile.timeLeft = 240;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item86, Projectile.Center);
		}

		public override void AI() {
			// Width follows the stack count on every client (ai[0] is synced).
			int want = 110 + Stacks * 50;
			if (Projectile.width != want) {
				Vector2 c = Projectile.Center;
				Projectile.width = want;
				Projectile.Center = c;
				Projectile.scale = want / 110f;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, 0, -1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Inked>(), 90);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.2f) * Projectile.Opacity;
	}
}
