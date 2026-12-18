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
	public class KindlingTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(26, 8, 20, ModContent.ProjectileType<KindlingBolt>(), 9f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Kindling Tome bolt. Burns; killing a burning enemy makes it explode and spread the fire.</summary>
	public class KindlingBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.1f);
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			bool wasBurning = target.onFire || target.onFire2 || target.onFire3;
			target.AddBuff(BuffID.OnFire, 300);
			if (wasBurning && target.life <= 0 && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 110f, Projectile.damage, 4f, Projectile.owner, W5Style.Fire, DamageClass.Magic, target.whoAmI);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 120, 100);
	}
}
