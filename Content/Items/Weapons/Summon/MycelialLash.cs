using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class MycelialLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<MycelialLashProjectile>(), 15, 1.5f, 4f, 30);
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Mycelial Lash: +4 minion damage; minion hits shed spores.</summary>
	public class MycelialTag : W5Tag
	{
		public const int TagDamage = 4;
		public const int SporeDamage = 12;
	}

	public class MycelialLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<MycelialTag>();
		protected override Color LineColor => new Color(90, 156, 255);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 16;
			Projectile.WhipSettings.RangeMultiplier = 0.9f;
		}
	}
}
