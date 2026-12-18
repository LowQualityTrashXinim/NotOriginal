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
	public class StarlaceWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<StarlaceWhipProjectile>(), 95, 3f, 5f, 28);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Starlace Whip tag: minion hits on this enemy call down small stars.</summary>
	public class StarlaceTag : ModBuff
	{
		public const int StarDamage = 30;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class StarlaceWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<StarlaceTag>();
		protected override Color LineColor => new Color(255, 230, 150);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 22;
			Projectile.WhipSettings.RangeMultiplier = 1.4f;
		}
	}
}
