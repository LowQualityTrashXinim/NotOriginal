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
	/// <summary>Ground sentry; a glyph every 25 ticks that curses (5 s, +10% summon damage).</summary>
	public class SphinxSentryStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(75, ModContent.ProjectileType<SphinxSentry>(), ItemRarityID.Yellow, Item.sellPrice(gold: 8));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SphinxSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 40;
			Projectile.height = 32;
			Projectile.friendly = false;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Settle();
			NPC t = SentryTarget(720f);
			if (t == null) {
				return;
			}
			Projectile.spriteDirection = t.Center.X > Projectile.Center.X ? 1 : -1;
			if (++Projectile.ai[0] >= 25 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				Projectile g = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0, 8f), (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f,
					ModContent.ProjectileType<SandGlyph>(), Projectile.damage, 1f, Projectile.owner);
				g.DamageType = DamageClass.Summon;
			}
		}
	}

	public class SandGlyph : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation += 0.15f;
			Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Vector2.Zero, 100, default, 0.8f).noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Wave7NPC.Of(target).cursed = 300;

		public override Color? GetAlpha(Color lightColor) => new Color(255, 220, 120, 180);
	}
}
