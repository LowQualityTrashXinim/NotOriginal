using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ZigzagGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 1.15f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Zigzag>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
