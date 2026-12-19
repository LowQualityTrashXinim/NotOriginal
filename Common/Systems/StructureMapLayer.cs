using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Marks each abandoned structure on the map with its boss's summon item, once the player has seen that spot.
	/// Hovering the icon names the structure's boss.
	/// </summary>
	public class StructureMapLayer : ModMapLayer
	{
		public override void Draw(ref MapOverlayDrawContext context, ref string text) {
			foreach (var (pos, key) in AbandonedStructures.structures) {
				if (!Main.Map.IsRevealed(pos.X, pos.Y)) {
					continue;
				}
				int item = ProgressionKeys.SummonItem(key);
				Main.instance.LoadItem(item);
				Texture2D icon = TextureAssets.Item[item].Value;
				Vector2 at = new Vector2(pos.X + 1f, pos.Y);
				if (context.Draw(icon, at, Color.White, new SpriteFrame(1, 1), 1f, 1.4f, Alignment.Center).IsMouseOver) {
					text = Language.GetTextValue("Mods.NotOriginal.Progression.MapIcon", ProgressionKeys.BossName(key));
				}
			}
		}
	}
}
