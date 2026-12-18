using System;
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
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>After a 1 s pause, the next shot is a huge piercing blast.</summary>
	public class Overture : W5Gun
	{
		public override void SetDefaults() => Gun(120, 10, AmmoID.Bullet, 14f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item11, 60, 26);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			bool ready = Main.GameUpdateCount - w5.overtureLastShot >= 60 + Item.useTime;
			w5.overtureLastShot = Main.GameUpdateCount;
			if (ready) {
				Projectile.NewProjectile(source, position, velocity * 1.2f, ModContent.ProjectileType<OvertureBlast>(), damage * 4, knockback * 3f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item92, position);
				return false;
			}
			return true;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0 && Main.GameUpdateCount - player.GetModPlayer<Wave5Player>().overtureLastShot >= 60 + Item.useTime && Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 20f, -4f), DustID.PinkTorch, new Vector2(0, -1f), 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Overture's opening blast: large, piercing, fast.</summary>
	public class OvertureBlast : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 2;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.9f, 0.5f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 200, 240, 120), 0.5f, 0.06f);
			return false;
		}
	}
}
