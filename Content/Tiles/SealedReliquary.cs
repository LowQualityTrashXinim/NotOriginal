using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NotOriginal.Content.Tiles
{
	/// <summary>
	/// A sealed chest left in a Hardmode key boss's abandoned structure. It can't be opened or broken before Hardmode;
	/// when Hardmode starts, AbandonedStructures turns it into a real chest with the boss's summon inside.
	/// </summary>
	public class SealedReliquary : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			Main.tileSpelunker[Type] = true;
			Main.tileOreFinderPriority[Type] = 450;
			TileID.Sets.HasOutlines[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.Origin = new Point16(0, 1);
			TileObjectData.newTile.LavaDeath = false;
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(180, 140, 220), this.GetLocalization("MapEntry"));
			DustType = DustID.PurpleTorch;
		}

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

		public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

		public override bool CanExplode(int i, int j) => false;

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = ItemID.GoldenKey;
		}

		public override bool RightClick(int i, int j) {
			Main.NewText(this.GetLocalization("Sealed").Value, 180, 140, 220);
			return true;
		}
	}
}
