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
	public class PrismWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<PrismWhipProjectile>(), 36, 2f, 4.5f, 30);
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class PrismTag : ModBuff
	{
		public const int BoltDamage = 22;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class PrismWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<PrismTag>();
		protected override Color LineColor => Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 0.7f, 0.75f);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 18;
			Projectile.WhipSettings.RangeMultiplier = 1.1f;
		}
	}
}
