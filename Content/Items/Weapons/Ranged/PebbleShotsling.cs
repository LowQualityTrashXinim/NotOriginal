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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Hold to wind up, release to fling 2–6 pebbles. A full wind-up adds a heavy stone that shatters into gravel.</summary>
	public class PebbleShotsling : W5Gun
	{
		public override void SetDefaults() {
			Gun(9, 20, AmmoID.None, 1f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item1, 26, 26);
			Item.useAmmo = AmmoID.None;
			Item.channel = true;
			Item.UseSound = null;
			Item.shoot = ModContent.ProjectileType<ShotslingCharge>();
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddIngredient(ItemID.StoneBlock, 30).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Pebble Shotsling charge: hold to wind up, release to fling 2–6 pebbles. A full wind-up adds a heavy stone.</summary>
	public class ShotslingCharge : ChargeHeld
	{
		protected override int MaxCharge => 50;

		protected override void ChargeEffects(Player owner, Vector2 aim, float charge) {
			if (Main.rand.NextFloat() < charge * 0.4f) {
				Dust.NewDustPerfect(owner.MountedCenter + aim * 20f, DustID.Stone, Main.rand.NextVector2Circular(1f, 1f), 0, default, 0.8f).noGravity = true;
			}
		}

		protected override void Release(Player owner, Vector2 aim, float charge) {
			int count = 2 + (int)(charge * 4);
			float speed = 7f + charge * 6f;
			for (int i = 0; i < count; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim.RotatedByRandom(0.22f) * speed * Main.rand.NextFloat(0.85f, 1.1f),
					ModContent.ProjectileType<SlingPebble>(), Projectile.damage, Projectile.knockBack, owner.whoAmI);
			}
			if (charge >= 1f) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim * speed, ModContent.ProjectileType<SlingPebble>(),
					Projectile.damage * 3, Projectile.knockBack * 2f, owner.whoAmI, 1);
			}
			SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.2f + charge * 0.3f }, owner.Center);
		}
	}

	/// <summary>Shotsling pebble. ai[0] = 1 for the heavy stone (bigger, pierces, shatters into gravel).</summary>
	public class SlingPebble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 1.8f;
				Projectile.Resize(18, 18);
				Projectile.penetrate = 3;
			}
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.22f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.04f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			}
			if (Projectile.ai[0] == 1 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-6, -2)),
						Type, Projectile.damage / 4 + 1, 0f, Projectile.owner);
				}
			}
		}
	}
}
