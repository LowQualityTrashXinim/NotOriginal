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
	/// <summary>Channelled beam toward the cursor; its length grows from 6 to 30 tiles over 2 s. Mana every 12 ticks.</summary>
	public class CandlelightCodex : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(18, 4, 12, ModContent.ProjectileType<WispStream>(), 1f, ItemRarityID.Green, Item.sellPrice(silver: 90), SoundID.Item34, false);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class WispStream : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		private float Length => MathHelper.Lerp(96f, 480f, Math.Min(1f, Projectile.localAI[0] / 120f));

		private Vector2 Dir => (W7.Cursor(Projectile) - Main.player[Projectile.owner].Center).SafeNormalize(Vector2.UnitX);

		public override void AI() {
			if (!W7.Channel(Projectile, 12)) {
				return;
			}
			Projectile.localAI[0]++;
			Player owner = Main.player[Projectile.owner];
			Projectile.Center = owner.Center;
			Vector2 d = Dir;
			for (int i = 0; i < 3; i++) {
				Dust.NewDustPerfect(owner.Center + d * Main.rand.NextFloat(20f, Length), DustID.GreenTorch, d.RotatedByRandom(0.3f) * 2f, 100, default, 1.3f).noGravity = true;
			}
			Lighting.AddLight(owner.Center + d * Length / 2f, 0.1f, 0.4f, 0.35f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			Vector2 c = Main.player[Projectile.owner].Center;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), c, c + Dir * Length, 16f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
