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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Every bolt is fired again a second later from where you were standing.</summary>
	public class RecallScepter : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(54, 10, 18, ModContent.ProjectileType<RecallBolt>(), 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item43);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.GetModPlayer<Wave5Player>().QueueRecall(type, position, velocity, damage, knockback);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Recall Scepter bolt. ai[0] = 1 for the replayed copy.</summary>
	public class RecallBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.ai[0] == 1f ? new Color(170, 150, 255, 90) : new Color(230, 220, 255, 140), 0.4f, 0.1f);
			return false;
		}
	}
}
