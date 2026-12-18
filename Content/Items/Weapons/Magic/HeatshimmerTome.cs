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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Each cast leaves a mirage at your position that recasts the bolt (free) 30 ticks later, aimed at the same point.</summary>
	public class HeatshimmerTome : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(24, 7, 24, ModContent.ProjectileType<ShimmerBolt>(), 10f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item20, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<HeatMirage>(), damage, knockback, player.whoAmI, Main.MouseWorld.X, Main.MouseWorld.Y);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class ShimmerBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 90;
		}

		public override void AI() => Dust.NewDustPerfect(Projectile.Center, DustID.Sand, Vector2.Zero, 100, new Color(255, 200, 120), 1f).noGravity = true;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 200, 120));
			return false;
		}
	}

	/// <summary>Heatshimmer mirage: stands where you cast (ai[0..1] = the target point) and recasts after 30 ticks.</summary>
	public class HeatMirage : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/AfterimageBlast";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 42;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.Opacity = 0.5f * Math.Min(1f, Projectile.timeLeft / 10f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, -1f, 150, new Color(255, 220, 160), 0.8f).noGravity = true;
			}
			if (Projectile.timeLeft == 10 && Projectile.owner == Main.myPlayer) {
				Vector2 v = (new Vector2(Projectile.ai[0], Projectile.ai[1]) - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<ShimmerBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
				SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Player owner = Main.player[Projectile.owner];
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(255, 210, 150, 0) * Projectile.Opacity, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
