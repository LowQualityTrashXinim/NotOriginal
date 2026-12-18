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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Combo: swings 1 and 2 fling ricocheting pebbles, swing 3 hurls a rolling boulder.</summary>
	public class Clawpick : W5Sword
	{
		public override void SetDefaults() {
			Sword(17, 22, 4f, ItemRarityID.Blue, Item.sellPrice(silver: 60), 40);
			Item.pick = 59;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<ClawPebble>();
			Item.shootSpeed = 7f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.clawCombo = (w.clawCombo + 1) % 3;
			if (w.clawCombo == 0) {
				Projectile.NewProjectile(source, position, new Vector2(Math.Sign(velocity.X == 0 ? player.direction : velocity.X) * 6f, -2f),
					ModContent.ProjectileType<ClawBoulder>(), damage, knockback * 2f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.6f }, position);
				return false;
			}
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.3f) + new Vector2(0, -2f), type, damage / 2, 1f, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Clawpick: a pebble that ricochets off the ground once.</summary>
	public class ClawPebble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.localAI[1]++ > 0) {
				return true;
			}
			if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > 0.1f) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				Projectile.velocity.X = -oldVelocity.X * 0.6f;
			}
			SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.4f, Pitch = 0.4f }, Projectile.Center);
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			}
		}
	}

	/// <summary>Clawpick combo finisher: a boulder that rolls along the ground, crushing what it passes.</summary>
	public class ClawBoulder : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.04f;
			if (Projectile.velocity.Y == 0f && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 4), Projectile.width, 4, DustID.Dirt, -Projectile.velocity.X * 0.2f, -1f);
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				return true; // hit a wall
			}
			Projectile.velocity.Y = 0f;
			return false;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.6f }, Projectile.Center);
			for (int i = 0; i < 14; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-4, 0));
			}
		}
	}
}
