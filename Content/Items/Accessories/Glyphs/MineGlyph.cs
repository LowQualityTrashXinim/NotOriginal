using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class MineGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 0.95f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Mine>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Grenade, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
