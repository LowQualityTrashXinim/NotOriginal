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
	/// <summary>Air sentry; fires a wisp bolt every 40 ticks (20 while its owner is within 10 tiles).</summary>
	public class CandleSentryStaff : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(16, ModContent.ProjectileType<CandleSentry>(), ItemRarityID.Green, Item.sellPrice(silver: 90));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(10).AddTile(TileID.Anvils).Register();
		}
	}

	public class CandleSentry : W6AirSentry
	{
		protected override int Rate => Main.player[Projectile.owner].Distance(Projectile.Center) < 160f ? 20 : 40;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 16;
			Projectile.height = 30;
		}

		protected override void Fire(NPC target) {
			Projectile p = W6Shoot.Bolt(Projectile.GetSource_FromThis(), Projectile.Top, (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX) * 9f, Projectile.damage, 1f, Projectile.owner, 1, 1);
			p.DamageType = DamageClass.Summon;
		}

		protected override void Idle() {
			bool near = Main.player[Projectile.owner].Distance(Projectile.Center) < 160f;
			Lighting.AddLight(Projectile.Top, 0.1f, near ? 0.6f : 0.35f, near ? 0.5f : 0.3f);
			if (Main.rand.NextBool(near ? 2 : 5)) {
				Dust.NewDustPerfect(Projectile.Top + new Vector2(0, 2), DustID.GreenTorch, new Vector2(0, -1f), 100, default, 1f).noGravity = true;
			}
		}
	}
}
