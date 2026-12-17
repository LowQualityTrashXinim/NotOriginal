using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NotOriginal.Content.Tiles
{
	public abstract class TrophyTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileFrameImportant[Type] = true;
			Main.tileLavaDeath[Type] = true;
			TileID.Sets.FramesOnKillWall[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
			TileObjectData.addTile(Type);
			AddMapEntry(new Color(120, 85, 60), Language.GetText("MapObject.Trophy"));
			DustType = DustID.WoodFurniture;
		}
	}

	public class RootwardenTrophy : TrophyTile { }

	public class MimesisTrophy : TrophyTile { }

	public class GloomcapTrophy : TrophyTile { }

	public class CantorTrophy : TrophyTile { }

	public class ArchivistTrophy : TrophyTile { }

	public class CinderbellTrophy : TrophyTile { }

	public class RimeheartTrophy : TrophyTile { }

	public class HeraldTrophy : TrophyTile { }

	public class MatriarchTrophy : TrophyTile { }

	public class RefractorTrophy : TrophyTile { }

	public class OriginalTrophy : TrophyTile { }
}
