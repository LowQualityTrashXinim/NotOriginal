using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ReturnGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Return>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.WoodenBoomerang, 1).AddTile(TileID.Anvils).Register();
		}
	}
}
