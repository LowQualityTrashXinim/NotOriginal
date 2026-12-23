using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Global.AIModify;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class HelixGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 1.08f;

		public override void Inscribe(Projectile projectile) => Add<AIModify_HelixPattern>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Feather, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
