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
	public class ChorusLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ChorusLashProjectile>(), 50, 2f, 4.5f, 28);
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Chorus Lash: +8 minion damage; minion hits also strike a second enemy for half.</summary>
	public class ChorusTag : W5Tag
	{
		public const int TagDamage = 8;
	}

	public class ChorusLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ChorusTag>();
		protected override Color LineColor => new Color(190, 170, 255);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1.15f;
		}
	}
}
