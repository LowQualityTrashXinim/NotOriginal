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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Spear. Each hit raises a coral spike out of the ground beneath the target a moment later.</summary>
	public class CoralHalberd : W5SpearItem
	{
		public override void SetDefaults() => Spear(48, 24, ModContent.ProjectileType<CoralHalberdProj>(), ItemRarityID.Pink, Item.sellPrice(gold: 4));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CoralHalberdProj : W5Spear
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (WorldHelper.TryFindGround(target.Center.X, target.Bottom.Y - 8f, out float gy)) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(target.Center.X, gy), Vector2.Zero, ModContent.ProjectileType<CoralSpike>(),
					Projectile.damage, 6f, Projectile.owner);
			}
		}
	}

	/// <summary>Coral Halberd: waits 15 ticks, then grows up out of the ground (position is its base).</summary>
	public class CoralSpike : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/RootSpike";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private float Grow => Math.Clamp((Projectile.localAI[0] - 15f) / 8f, 0f, 1f);

		public override void AI() {
			if (Projectile.localAI[0]++ == 15) {
				SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
		}

		public override bool? CanDamage() => Grow > 0.5f ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 10, (int)(Projectile.Center.Y - 72 * Grow), 20, (int)(72 * Grow)));

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Color c = new Color(255, 150, 140) * Projectile.Opacity;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c, 0f, new Vector2(tex.Width / 2f, tex.Height), new Vector2(1f, Grow * 1.2f), SpriteEffects.None, 0);
			return false;
		}
	}
}
