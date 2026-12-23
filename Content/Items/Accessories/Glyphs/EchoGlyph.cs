using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class EchoGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Yellow;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Echo>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 5).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
