using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.GlobalProjectiles;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ShardGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Pink;

		public override void Inscribe(Projectile projectile) => Add<GlyphMod_Shard>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 10).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
