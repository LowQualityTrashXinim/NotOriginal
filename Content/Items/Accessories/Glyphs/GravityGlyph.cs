using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class GravityGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Pink;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Gravity>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
