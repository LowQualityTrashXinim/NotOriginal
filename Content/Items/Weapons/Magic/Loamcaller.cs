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
	/// <summary>Raises a rising earth pillar under the cursor (if there is ground within reach).</summary>
	public class Loamcaller : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(22, 10, 30, ModContent.ProjectileType<EarthPillar>(), 1f, ItemRarityID.Green, Item.sellPrice(silver: 80), SoundID.Item69);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (WorldHelper.TryFindGround(Main.MouseWorld.X, Main.MouseWorld.Y, out float gy)) {
				Projectile.NewProjectile(source, new Vector2(Main.MouseWorld.X, gy), Vector2.Zero, type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Loamcaller pillar: position is its base; grows to 7 tiles in 10 ticks, stays, then sinks.</summary>
	public class EarthPillar : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/RootSpike";

		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 50;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private float Height => 112f * Math.Min(1f, Projectile.localAI[0] / 10f) * Math.Min(1f, Projectile.timeLeft / 12f);

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				for (int i = 0; i < 16; i++) {
					Dust.NewDustDirect(Projectile.Center - new Vector2(20, 4), 40, 4, DustID.Dirt, 0, -4f);
				}
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
			targetHitbox.Intersects(new Rectangle((int)Projectile.Center.X - 14, (int)(Projectile.Center.Y - Height), 28, (int)Height));

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (!target.boss && target.knockBackResist > 0f) {
				target.velocity.Y = -10f * target.knockBackResist;
				target.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Color c = Lighting.GetColor(Projectile.Center.ToTileCoordinates()).MultiplyRGB(new Color(200, 150, 100));
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, c, 0f, new Vector2(tex.Width / 2f, tex.Height), new Vector2(1.6f, Height / tex.Height), SpriteEffects.None, 0);
			return false;
		}
	}
}
