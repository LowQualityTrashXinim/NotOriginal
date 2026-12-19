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
	/// <summary>Prism minion: keeps its distance and fires a beam bolt every 30 ticks; a hit splits into three 40% bolts.</summary>
	public class PrismFamiliarStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(60, ModContent.BuffType<PrismFamiliarBuff>(), ModContent.ProjectileType<PrismFamiliar>(), ItemRarityID.Yellow, Item.sellPrice(gold: 4));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RadiantWingscale>(6).AddIngredient<PrismShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PrismFamiliarBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<PrismFamiliar>();
	}

	public class PrismFamiliar : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<PrismFamiliarBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
		}

		public override bool? CanDamage() => false;

		protected override void Attack(Player owner, NPC target) {
			MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 200f, 9f, 15f);
			if (Timer >= 30) {
				Timer = 0;
				Fire((target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f, ModContent.ProjectileType<FamiliarBeam>());
			}
			Projectile.rotation += 0.05f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.5f % 1f, 0.7f, 0.75f));
			return false;
		}
	}

	/// <summary>Prism Familiar beam. ai[0] = 1 for split pieces (don't split again).</summary>
	public class FamiliarBeam : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HShard";

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[0] == 0f && Projectile.owner == Main.myPlayer) {
				for (int i = -1; i <= 1; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Projectile.velocity.RotatedBy(i * 0.6f) * 0.8f, Type, Projectile.damage * 2 / 5, 0f, Projectile.owner, 1f);
					p.scale = 0.6f;
					p.timeLeft = 30;
				}
			}
		}

		public override Color? GetAlpha(Color lightColor) => Main.hslToRgb((Projectile.whoAmI * 0.13f + Main.GlobalTimeWrappedHourly) % 1f, 0.8f, 0.75f) with { A = 150 };
	}
}
