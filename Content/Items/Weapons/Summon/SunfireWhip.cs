using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class SunfireWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<SunfireWhipProjectile>(), 110, 3f, 5f, 28);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 9);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeetleHusk, 6).AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient<StarlitPlume>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SunfireTag : ModBuff
	{
		public const int TagDamage = 15;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class SunfireWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<SunfireTag>();
		protected override Color LineColor => new Color(255, 170, 60);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 22;
			Projectile.WhipSettings.RangeMultiplier = 1.35f;
		}
	}
}
