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
	/// <summary>A glass bolt that breaks into four shards (50%) on any impact.</summary>
	public class GlassWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(12, 5, 20, ModContent.ProjectileType<GlassBolt>(), 10f, ItemRarityID.White, Item.sellPrice(silver: 30), SoundID.Item43);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Glass, 25).AddIngredient(ItemID.FallenStar).AddTile(TileID.GlassKiln).Register();
		}
	}

	public class GlassBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Glass, Vector2.Zero, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.5f }, Projectile.Center);
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 0f) {
				for (int i = 0; i < 4; i++) {
					Vector2 v = (-Projectile.velocity).SafeNormalize(Vector2.UnitY).RotatedBy(Main.rand.NextFloat(-1.2f, 1.2f)) * Main.rand.NextFloat(5f, 8f);
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, Type, Projectile.damage / 2, 0f, Projectile.owner, 1f);
					p.scale = 0.6f;
					p.timeLeft = 30;
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(210, 240, 255, 180);
	}
}
