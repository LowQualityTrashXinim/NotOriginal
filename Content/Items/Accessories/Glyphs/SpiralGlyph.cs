using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class SpiralGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 1.12f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Spiral>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Seashell, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
