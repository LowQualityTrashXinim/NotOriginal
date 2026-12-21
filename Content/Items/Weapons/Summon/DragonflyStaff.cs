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
	/// <summary>Dragonfly minion: hovers near the target, then every 30 ticks darts through it in a straight line.</summary>
	public class DragonflyStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(9, ModContent.BuffType<DragonflyBuff>(), ModContent.ProjectileType<DragonflyMinion>(), ItemRarityID.White, Item.sellPrice(silver: 30));

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 12).AddIngredient(ItemID.FallenStar, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class DragonflyBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<DragonflyMinion>();
	}

	public class DragonflyMinion : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<DragonflyBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		protected override void Attack(Player owner, NPC target) {
			if (Timer < 14) {
				Projectile.velocity *= 0.97f;
			}
			else if (Timer < 30) {
				Vector2 side = target.Center + new Vector2(Math.Sign(Projectile.Center.X - target.Center.X) * 90f, -20f);
				MoveTowards(side, 10f, 8f);
			}
			else {
				Timer = 0;
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f;
				Projectile.netUpdate = true;
			}
			Projectile.rotation = Projectile.velocity.X * 0.03f;
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
		}

		protected override void Animate() {
			Projectile.frame = (int)(Main.GameUpdateCount / 2 % 2);
		}
	}
}
