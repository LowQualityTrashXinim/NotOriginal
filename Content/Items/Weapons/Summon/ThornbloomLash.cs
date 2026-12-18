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
	/// <summary>Whip. Tag +10; minion hits on the target sometimes throw a homing petal (50% of the hit).</summary>
	public class ThornbloomLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ThornbloomLashProjectile>(), 70, 2f, 4f, 28);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 7);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ThornbloomTag : W5Tag, ISummonTag
	{
		public int TagDamage => 10;

		public void OnMinionHit(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (Main.rand.NextBool(5) && projectile.type != ModContent.ProjectileType<StormPetal>()) {
				Projectile p = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), npc.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<StormPetal>(),
					Math.Max(1, damageDone / 2), 1f, projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
		}
	}

	public class ThornbloomLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ThornbloomTag>();
		protected override Color LineColor => new Color(230, 120, 170);
	}
}
