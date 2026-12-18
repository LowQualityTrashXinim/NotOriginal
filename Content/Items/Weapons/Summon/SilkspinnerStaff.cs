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
	/// <summary>Ground sentry; spits a web every 35 ticks. Webbed (3 s): slowed, +15% summon damage taken.</summary>
	public class SilkspinnerStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(30, ModContent.ProjectileType<SilkspinnerSentry>(), ItemRarityID.LightRed, Item.sellPrice(gold: 2));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SpiderFang, 12).AddIngredient(ItemID.Cobweb, 30).AddTile(TileID.Anvils).Register();
		}
	}

	public class SilkspinnerSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 22;
			Projectile.friendly = false;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Settle();
			NPC t = SentryTarget(560f);
			if (t != null) {
				Projectile.spriteDirection = t.Center.X > Projectile.Center.X ? 1 : -1;
				if (++Projectile.ai[0] >= 35 && Projectile.owner == Main.myPlayer) {
					Projectile.ai[0] = 0;
					Projectile w = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f,
						ModContent.ProjectileType<SpunWeb>(), Projectile.damage, 0f, Projectile.owner);
					w.DamageType = DamageClass.Summon;
				}
			}
		}
	}

	public class SpunWeb : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WebSpit;

		public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 90;
		}

		public override void AI() => Projectile.rotation += 0.2f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Wave7NPC.Of(target).webbed = 180;
	}
}
