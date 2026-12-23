using Terraria;
using Terraria.ID;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Global.AIModify;

namespace NotOriginal.Content.Items.Accessories.Glyphs
{
	public class ReboundGlyph : Glyph
	{
		protected override int Rarity => ItemRarityID.Orange;
		public override float DamageMult => 1.25f;

		public override void Inscribe(Projectile projectile) => Add<AIModify_PingPongPattern>(projectile);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.PinkGel, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
