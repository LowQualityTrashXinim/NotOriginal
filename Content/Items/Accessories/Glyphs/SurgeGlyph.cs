using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class SurgeGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Pink;
		public override float DamageMult => 1.1f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Surge>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofLight, 6).AddIngredient(ItemID.Wire, 25).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
