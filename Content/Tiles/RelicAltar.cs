using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NotOriginal.Content.Tiles
{
	/// <summary>3x2 altar found in the Relic shrines. Relic weapons take trophies here (a crafting station).</summary>
	public class RelicAltar : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileLavaDeath[Type] = false;
			Main.tileLighted[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
			TileObjectData.newTile.CoordinateHeights = new[] { 16, 18 };
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(230, 190, 110), CreateMapEntryName());
			DustType = DustID.GoldFlame;
		}

		public override bool RightClick(int i, int j) {
			Common.UI.RelicPanelSystem.Show(0);
			return true;
		}

		public override void MouseOver(int i, int j) {
			Player p = Main.LocalPlayer;
			p.noThrow = 2;
			p.cursorItemIconEnabled = true;
			p.cursorItemIconID = ModContent.ItemType<Items.Relics.OathboundBlade>();
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			float pulse = 0.8f + 0.2f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.7f);
			r = 0.55f * pulse;
			g = 0.42f * pulse;
			b = 0.18f * pulse;
		}
	}
}
