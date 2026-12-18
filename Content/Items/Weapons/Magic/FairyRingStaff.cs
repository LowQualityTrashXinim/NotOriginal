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
	/// <summary>Ring at the cursor: radius 160 → 40 over 3 s; contact hits every 15 ticks, damage 60% → 200% as it shrinks.</summary>
	public class FairyRingStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(45, 14, 34, ModContent.ProjectileType<FairyRing>(), 1f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item29);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			R2.Cap(player.whoAmI, type, 2);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.PixieDust, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class FairyRing : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		private float T => 1f - Projectile.timeLeft / 180f;

		private float Radius => MathHelper.Lerp(160f, 40f, T);

		public override void AI() {
			for (int i = 0; i < 4; i++) {
				Vector2 at = Projectile.Center + Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * Radius;
				Dust.NewDustPerfect(at, DustID.PinkFairy, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.5f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Radius, targetHitbox);

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= MathHelper.Lerp(0.6f, 2f, T);

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
