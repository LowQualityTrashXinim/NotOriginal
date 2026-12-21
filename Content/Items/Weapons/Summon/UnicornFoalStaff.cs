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
	/// <summary>Charging minion (every 40 ticks); while charging it drops rainbow trail pieces (1 s, 30% damage).</summary>
	public class UnicornFoalStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(46, ModContent.BuffType<UnicornFoalBuff>(), ModContent.ProjectileType<UnicornFoal>(), ItemRarityID.Pink, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RoyalGelatin>(6).AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.UnicornHorn, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class UnicornFoalBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<UnicornFoal>();
	}

	public class UnicornFoal : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<UnicornFoalBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 32;
			Projectile.height = 26;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		protected override void Attack(Player owner, NPC target) {
			if (Timer >= 40) {
				Timer = 0;
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f;
				Projectile.netUpdate = true;
			}
			else if (Timer > 22) {
				MoveTowards(target.Center + new Vector2(Math.Sign(Projectile.Center.X - target.Center.X) * 160f, -30f), 10f, 10f);
			}
			if (Timer < 18 && Timer % 3 == 0) {
				Fire(Vector2.Zero, ModContent.ProjectileType<RainbowTrail>(), 0.3f);
			}
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
		}
	}

	public class RainbowTrail : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() => Projectile.Opacity = Projectile.timeLeft / 60f;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, Main.hslToRgb((Projectile.whoAmI * 0.09f) % 1f, 0.9f, 0.7f));
			return false;
		}
	}
}
