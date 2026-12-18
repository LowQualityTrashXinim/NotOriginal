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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class DandelionWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(10, 6, 30, ModContent.ProjectileType<DandelionPuff>(), 5f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item8);

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 4;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Daybloom, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Dandelion Wand puff: drifts, then bursts into seeds when an enemy comes close.</summary>
	public class DandelionPuff : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 360;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.velocity.Y += (float)Math.Sin(Projectile.timeLeft * 0.08f) * 0.03f;
			Projectile.rotation += 0.02f;
			if (Projectile.owner == Main.myPlayer && TargetingHelper.ClosestTarget(Projectile.Center, 90f) != null) {
				Projectile.Kill();
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item7 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 6; i++) {
				Vector2 v = (MathHelper.TwoPi * i / 6f + Main.rand.NextFloat(0.3f)).ToRotationVector2() * 7f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<DandelionSeed>(), Projectile.damage, 1f, Projectile.owner);
			}
		}
	}

	public class DandelionSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.velocity *= 0.98f;
		}
	}
}
