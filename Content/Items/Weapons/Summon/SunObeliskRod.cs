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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class SunObeliskRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(14, ModContent.ProjectileType<SunObelisk>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.SandBlock, 25).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Sun Obelisk: sweeps a beam of sunlight back and forth across its target. ai[0] = beam angle, ai[1] = active flag.</summary>
	public class SunObelisk : W5GroundSentry
	{
		public const float BeamLength = 520f;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 50;
		}

		private Vector2 Eye => Projectile.Top + new Vector2(0, 8);

		public override void AI() {
			Settle();
			Projectile.localAI[0]++;
			NPC target = SentryTarget(BeamLength);
			if (target == null) {
				Projectile.ai[1] = 0f;
				return;
			}
			Projectile.ai[1] = 1f;
			float baseAngle = (target.Center - Eye).ToRotation();
			Projectile.ai[0] = baseAngle + (float)Math.Sin(Projectile.localAI[0] * 0.05f) * 0.45f;
			Vector2 end = Eye + Projectile.ai[0].ToRotationVector2() * BeamLength;
			Lighting.AddLight(Vector2.Lerp(Eye, end, 0.5f), 0.8f, 0.7f, 0.3f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Vector2.Lerp(Eye, end, Main.rand.NextFloat()), DustID.GoldFlame, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.ai[1] != 1f) {
				return false;
			}
			float _ = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Eye, Eye + Projectile.ai[0].ToRotationVector2() * BeamLength, 12f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.ai[1] == 1f) {
				Vector2 end = Eye + Projectile.ai[0].ToRotationVector2() * BeamLength;
				W5.DrawLine(Eye, end, new Color(255, 220, 120, 0) * 0.5f, 10f);
				W5.DrawLine(Eye, end, new Color(255, 255, 230, 0) * 0.8f, 3f);
			}
			return true;
		}
	}
}
