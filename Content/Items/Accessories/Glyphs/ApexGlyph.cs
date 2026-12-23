using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ApexGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Pink;
		public override float DamageMult => 0.9f;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Apex>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 5).AddIngredient(ItemID.CrystalShard, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
