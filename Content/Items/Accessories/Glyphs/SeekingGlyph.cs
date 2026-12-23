using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class SeekingGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 0.9f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Seek>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
