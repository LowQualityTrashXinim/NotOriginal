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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Ground sentry; releases two bees every 45 ticks toward the nearest enemy.</summary>
	public class ApiaryStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(12, ModContent.ProjectileType<ApiarySentry>(), ItemRarityID.Orange, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeeWax, 14).AddIngredient(ItemID.Hive, 20).AddTile(TileID.Anvils).Register();
		}
	}

	public class ApiarySentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 28;
			Projectile.height = 30;
			Projectile.friendly = false;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Settle();
			NPC t = SentryTarget(600f);
			if (t != null && ++Projectile.ai[0] >= 45 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				for (int i = 0; i < 2; i++) {
					Projectile b = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, (t.Center - Projectile.Top).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.5f) * 5f,
						ProjectileID.Bee, Projectile.damage, 0f, Projectile.owner);
					b.DamageType = DamageClass.Summon;
				}
			}
		}
	}
}
