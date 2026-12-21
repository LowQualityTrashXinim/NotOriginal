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
	/// <summary>Ghost minion: sweeps back and forth through its target, ignoring walls.</summary>
	public class HauntedLanternStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(92, ModContent.BuffType<HauntedLanternBuff>(), ModContent.ProjectileType<LanternGhost>(), ItemRarityID.Cyan, Item.sellPrice(gold: 6));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(4).AddIngredient(ItemID.Ectoplasm, 10).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class HauntedLanternBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<LanternGhost>();
	}

	public class LanternGhost : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<HauntedLanternBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 28;
			Projectile.alpha = 80;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 18;
		}

		protected override void Attack(Player owner, NPC target) {
			float side = (float)Math.Sin(Timer * 0.06f);
			MoveTowards(target.Center + new Vector2(side * 120f, -10f), 13f, 8f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.alpha = 80;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}
}
