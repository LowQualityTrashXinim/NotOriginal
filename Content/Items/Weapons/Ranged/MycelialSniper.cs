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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Sniper. Bullets drop a spore every 5 ticks (2 s, burst for 25% when touched).</summary>
	public class MycelialSniper : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() {
			Gun(150, 36, AmmoID.Bullet, 16f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item40, 68, 24);
			Item.crit = 20;
		}

		public void AmmoAI(Projectile p) {
			if (p.owner == Main.myPlayer && ++p.localAI[2] % 5 == 0) {
				Projectile.NewProjectile(p.GetSource_FromThis(), p.Center, Vector2.Zero, ModContent.ProjectileType<SporeMote>(), p.damage / 4, 0f, p.owner);
			}
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.Bullet) {
				type = ProjectileID.BulletHighVelocity;
			}
		}

		public override void HoldItem(Player player) => player.scope = true;

		public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShroomiteBar, 12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SporeMote : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.scale = 0.5f;
		}

		public override void AI() {
			Projectile.velocity = new Vector2(0, -0.15f);
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
			Lighting.AddLight(Projectile.Center, 0.05f, 0.1f, 0.3f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 5; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(90, 156, 255));
			return false;
		}
	}
}
