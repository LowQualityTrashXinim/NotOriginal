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
	/// <summary>Wisp minion: hovers 8 tiles above the target and drops a molten droplet every 15 ticks.</summary>
	public class MagmaWispStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(22, ModContent.BuffType<MagmaWispBuff>(), ModContent.ProjectileType<MagmaWispMinion>(), ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 50));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 12).AddTile(TileID.Anvils).Register();
		}
	}

	public class MagmaWispBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MagmaWispMinion>();
	}

	public class MagmaWispMinion : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<MagmaWispBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
		}

		public override bool? CanDamage() => false;

		protected override void Attack(Player owner, NPC target) {
			MoveTowards(target.Center + new Vector2(target.velocity.X * 10f, -130f), 12f, 10f);
			if (Timer >= 15) {
				Timer = 0;
				Fire(new Vector2(Main.rand.NextFloat(-1f, 1f), 3f), ModContent.ProjectileType<MoltenDrop>());
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0f);
		}

		protected override void Animate() {
			base.Animate();
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 1f, 100, default, 1.1f).noGravity = true;
			}
		}
	}

	public class MoltenDrop : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 90;
			Projectile.scale = 0.5f;
		}

		public override void AI() => Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 120, 40));
			return false;
		}
	}
}
