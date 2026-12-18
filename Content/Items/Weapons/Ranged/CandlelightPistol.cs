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
	/// <summary>Bullets drop an ember every 8 ticks (max 3 per bullet); embers hover 40 ticks then home for 30% damage.</summary>
	public class CandlelightPistol : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(18, 16, AmmoID.Bullet, 10f, ItemRarityID.Green, Item.sellPrice(silver: 80), SoundID.Item11, 30, 20);

		public void AmmoAI(Projectile p) {
			Wave7AmmoProjectile g = Wave7AmmoProjectile.Of(p);
			if (p.owner == Main.myPlayer && g.generation < 3 && ++p.localAI[2] % 8 == 0) {
				g.generation++;
				Projectile.NewProjectile(p.GetSource_FromThis(), p.Center, Vector2.Zero, ModContent.ProjectileType<WispEmber>(), Math.Max(1, p.damage * 3 / 10), 0f, p.owner);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(10).AddTile(TileID.Anvils).Register();
		}
	}

	public class WispEmber : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
			Projectile.scale = 0.6f;
		}

		public override void AI() {
			if (Projectile.localAI[0]++ < 40) {
				Projectile.velocity = new Vector2(0, -0.3f);
			}
			else {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.1f);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.35f);
		}

		public override bool? CanDamage() => Projectile.localAI[0] >= 40 ? null : false;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(106, 230, 200));
			return false;
		}
	}
}
