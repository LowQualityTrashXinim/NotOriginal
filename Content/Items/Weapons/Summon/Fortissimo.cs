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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class Fortissimo : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<FortissimoProjectile>(), 150, 3f, 5f, 26);
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 15);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentStardust, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Fortissimo: +18 minion damage; every 8th minion hit sets off a crescendo.</summary>
	public class FortissimoTag : W5Tag
	{
		public const int TagDamage = 18;
		public const int CrescendoDamage = 160;
	}

	public class FortissimoProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<FortissimoTag>();
		protected override Color LineColor => new Color(255, 160, 220);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 24;
			Projectile.WhipSettings.RangeMultiplier = 1.45f;
		}
	}
}
