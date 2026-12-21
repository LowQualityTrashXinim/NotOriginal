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
	/// <summary>Mole minion: tunnels (invisible, harmless) to below its target, then bursts upward through it every 50 ticks.</summary>
	public class MoleWhistle : W5MinionStaff
	{
		public override void SetDefaults() => Staff(14, ModContent.BuffType<MoleBuff>(), ModContent.ProjectileType<TunnelMole>(), ItemRarityID.Blue, Item.sellPrice(silver: 70));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddTile(TileID.Anvils).Register();
		}
	}

	public class MoleBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<TunnelMole>();
	}

	public class TunnelMole : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<MoleBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		public override bool? CanDamage() => Projectile.alpha < 100 && Projectile.velocity.Y < -2f ? null : false;

		protected override void Attack(Player owner, NPC target) {
			if (Timer < 35) {
				Projectile.alpha = 255;
				MoveTowards(target.Bottom + new Vector2(0, 50f), 14f, 6f);
				if (Main.rand.NextBool(3) && Projectile.Distance(target.Bottom) < 120f) {
					Dust.NewDustDirect(target.BottomLeft, target.width, 4, DustID.Dirt, 0, -2f);
				}
			}
			else if (Timer == 35) {
				Projectile.alpha = 0;
				Projectile.velocity = new Vector2(0, -14f);
				SoundEngine.PlaySound(SoundID.Dig, Projectile.Center);
				for (int i = 0; i < 10; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt, 0, -4f);
				}
			}
			else if (Timer > 55) {
				Timer = 0;
			}
			else {
				Projectile.velocity.Y += 0.6f;
			}
			Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
		}
	}
}
