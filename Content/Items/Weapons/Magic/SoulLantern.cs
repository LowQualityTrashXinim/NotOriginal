using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class SoulLantern : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(34, 20, 30, ModContent.ProjectileType<SoulLanternProj>(), 1f, ItemRarityID.LightRed, Item.sellPrice(gold: 2), SoundID.Item8);
			Item.width = 22;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.SoulofLight, 8).AddIngredient<SirenScale>(4).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Soul Lantern: circles its owner for 5 seconds, firing soul bolts at enemies.</summary>
	public class SoulLanternProj : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 26;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.ai[0]++;
			float angle = Projectile.ai[0] * 0.05f;
			Projectile.Center = owner.Center + angle.ToRotationVector2() * 70f;
			Projectile.velocity = Vector2.Zero;
			if (Projectile.ai[0] % 30 == 0 && Projectile.owner == Main.myPlayer) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
				if (target != null) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f,
						ModContent.ProjectileType<SoulBolt>(), Projectile.damage, 1f, Projectile.owner);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 1f);
	}

	public class SoulBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 400f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f, 0.06f);
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
