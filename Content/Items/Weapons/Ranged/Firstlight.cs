using System;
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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Firstlight : W5Gun
	{
		public override void SetDefaults() => Gun(200, 18, AmmoID.Arrow, 10f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item75, 24, 60);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<FirstlightArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Firstlight arrow: speeds up and grows, dealing more damage the farther it has flown.</summary>
	public class FirstlightArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 150;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0] += Projectile.velocity.Length();
			if (Projectile.velocity.Length() < 28f) {
				Projectile.velocity *= 1.025f;
			}
			Projectile.scale = MathHelper.Clamp(1f + Projectile.localAI[0] / 900f, 1f, 2.5f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, Projectile.scale * 0.5f, Projectile.scale * 0.5f, Projectile.scale * 0.4f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= MathHelper.Clamp(1f + Projectile.localAI[0] / 800f, 1f, 2.5f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			for (int i = 0; i < 10; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame).noGravity = true;
			}
			return true;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 230, 120), 0.5f, 0.06f);
			return false;
		}
	}
}
