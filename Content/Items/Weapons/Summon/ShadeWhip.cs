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
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Dropped by Mirror Shades.</summary>
	public class ShadeWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ShadeWhipProjectile>(), 230, 3f, 5f, 26);
			Item.rare = ItemRarityID.Purple;
			Item.value = Item.sellPrice(gold: 20);
		}

		public override bool MeleePrefix() => true;
	}

	/// <summary>Shade Whip tag: +25 minion damage, and minion hits on the target have a 25% chance to strike again for half.</summary>
	public class ShadeTag : W5Tag
	{
		public const int TagDamage = 25;
	}

	/// <summary>Shade Whip: each hit adds a shade to the enemy; the third hit within 2 s tears them loose in a shade burst.</summary>
	public class ShadeWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ShadeTag>();
		protected override Color LineColor => new Color(120, 110, 200);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 26;
			Projectile.WhipSettings.RangeMultiplier = 1.5f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			base.OnHitNPC(target, hit, damageDone);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (r.shadeTime <= 0) {
				r.shades = 0;
			}
			r.shades++;
			r.shadeTime = 120;
			if (r.shades >= 3) {
				r.shades = 0;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<ShadeBurst>(),
					(int)(damageDone * 1.5f), 4f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
		}
	}

	public class ShadeBurst : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 140;
			Projectile.height = 140;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Projectile.timeLeft > 18 ? null : false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item103, Projectile.Center);
			}
			Projectile.rotation -= 0.12f;
			Projectile.Opacity = Projectile.timeLeft / 24f;
			Projectile.scale = 0.6f + (24 - Projectile.timeLeft) / 24f * 0.6f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(160, 140, 255));
			return false;
		}
	}
}
