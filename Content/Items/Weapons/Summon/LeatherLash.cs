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
	/// <summary>Whip. Tag: +4, and minion hits on the target crit 10% of the time.</summary>
	public class LeatherLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<LeatherLashProjectile>(), 20, 1.5f, 4f, 30);
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 60);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ShadowAntler>(5).AddIngredient(ItemID.Leather, 6).AddIngredient(ItemID.Rope, 20).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class LeatherTag : W5Tag, ISummonTag
	{
		public int TagDamage => 4;

		public void ModifyMinionHit(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (Main.rand.NextBool(10)) {
				modifiers.SetCrit();
			}
		}
	}

	public class LeatherLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<LeatherTag>();
		protected override Color LineColor => new Color(150, 100, 60);
	}
}
