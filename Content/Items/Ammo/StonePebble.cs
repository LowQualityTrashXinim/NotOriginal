using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Ammo
{
	/// <summary>Sling ammo for the Farshot Sling. 25 from one stone block, by hand.</summary>
	public class StonePebble : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 99;

		public override void SetDefaults() {
			Item.width = 10;
			Item.height = 10;
			Item.damage = 3;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 1f;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.ammo = Type;
			Item.shoot = ModContent.ProjectileType<FarshotStone>();
			Item.shootSpeed = 1f;
			Item.value = Item.sellPrice(copper: 1);
		}

		public override void AddRecipes() {
			CreateRecipe(25).AddIngredient(ItemID.StoneBlock).Register();
		}
	}

	/// <summary>A slung pebble: falls after a moment, and gains 10% damage per 8 tiles flown (max +100%).</summary>
	public class FarshotStone : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/ClawPebble";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0] += Projectile.velocity.Length();
			if (Projectile.localAI[1]++ > 20) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 12f);
			}
			Projectile.rotation += 0.25f;
			if (Projectile.localAI[0] > 16 * 40 && Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Smoke, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.SourceDamage *= 1f + Math.Min(1f, 0.1f * (int)(Projectile.localAI[0] / (16f * 8f)));

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			}
		}
	}
}
