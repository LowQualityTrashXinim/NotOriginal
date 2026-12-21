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
	/// <summary>Minion that cycles three forms every 5 s: dash (melee), bolts (ranged), bursts at the target (magic).</summary>
	public class PrimeSeedStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(200, ModContent.BuffType<PrimeSeedBuff>(), ModContent.ProjectileType<PrimeSeed>(), ItemRarityID.Purple, Item.sellPrice(gold: 30));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class PrimeSeedBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<PrimeSeed>();
	}

	public class PrimeSeed : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<PrimeSeedBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		private int Form => (int)(Main.GameUpdateCount / 300 % 3);

		public override bool? CanDamage() => Form == 0 ? null : false;

		protected override void Attack(Player owner, NPC target) {
			switch (Form) {
				case 0:
					if (Timer >= 24) {
						Timer = 0;
						Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 20f;
						Projectile.netUpdate = true;
					}
					break;
				case 1:
					MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 220f, 12f, 12f);
					if (Timer >= 14) {
						Timer = 0;
						Fire((target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f, ModContent.ProjectileType<FShard>(), 0.6f, 9f, 3f);
					}
					break;
				default:
					MoveTowards(target.Center - new Vector2(0, 160f), 12f, 12f);
					if (Timer >= 45) {
						Timer = 0;
						if (Projectile.owner == Main.myPlayer) {
							W5.Burst(Projectile.GetSource_FromThis(), target.Center, 90f, Projectile.damage, 4f, Projectile.owner, W5Style.Light, DamageClass.Summon);
						}
					}
					break;
			}
			Projectile.rotation += 0.1f;
		}

		public override bool PreDraw(ref Color lightColor) {
			Color[] c = { new Color(255, 160, 120), new Color(140, 255, 180), new Color(170, 150, 255) };
			R2.Glow(Projectile, c[Form]);
			return false;
		}
	}
}
