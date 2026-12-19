using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Hand-drawn layouts for the abandoned structures, built cell by cell. Rows run top to bottom and
	/// <see cref="FloorRow"/> is the row that sits at ground level; rows below it are dug into the ground.
	/// Legend:
	///   ' ' leave the world as it is      '.' empty                       ':' empty, wall A behind
	///   ';' empty, wall B behind          '#' block A (wall A behind)     '=' block B (wall A behind)
	///   '/' block A, solid bottom-right   '\' block A, solid bottom-left  'r' block A, no wall
	///   'g' accent block (wall A behind)  'G' accent block, no wall       'L' leaves, no wall
	///   'p' platform (wall A behind)      't' torch (wall A behind)       'f' fence wall, empty
	///   'C' the chest's bottom-left corner (the cell to its right and the two above must be empty)
	/// </summary>
	public sealed class Blueprint
	{
		public string[] Rows;
		public int FloorRow;
		public ushort BlockA, BlockB, Accent, AccentBare, Leaves;
		public ushort WallA, WallB, Fence;
		public int TorchStyle;
		/// <summary>Surface tile the structure must stand on, or 0 for an underground structure.</summary>
		public ushort Ground;

		public int Width {
			get {
				int w = 0;
				foreach (string r in Rows) {
					w = Math.Max(w, r.Length);
				}
				return w;
			}
		}

		public char At(int x, int y) => x < Rows[y].Length ? Rows[y][x] : ' ';

		/// <summary>Builds the structure with its floor row at <paramref name="floorY"/>. Returns the chest's bottom-left cell.</summary>
		public Point16 Build(int left, int floorY) {
			int top = floorY - FloorRow;
			Point16 chest = new Point16(-1, -1);
			// Pass 1: clear every cell the layout touches and set its wall.
			for (int y = 0; y < Rows.Length; y++) {
				for (int x = 0; x < Rows[y].Length; x++) {
					char c = Rows[y][x];
					if (c == ' ') {
						continue;
					}
					int i = left + x, j = top + y;
					WorldGen.KillTile(i, j, noItem: true);
					Main.tile[i, j].ClearTile();
					Main.tile[i, j].LiquidAmount = 0;
					WorldGen.KillWall(i, j);
					ushort wall = c switch {
						';' => WallB,
						'f' => Fence,
						'.' or 'r' or 'G' or 'L' => (ushort)0,
						_ => WallA
					};
					if (wall != 0) {
						WorldGen.PlaceWall(i, j, wall, mute: true);
					}
				}
			}
			// Pass 2: blocks, with slopes.
			for (int y = 0; y < Rows.Length; y++) {
				for (int x = 0; x < Rows[y].Length; x++) {
					int i = left + x, j = top + y;
					ushort block = Rows[y][x] switch {
						'#' or '/' or '\\' or 'r' => BlockA,
						'=' => BlockB,
						'g' => Accent,
						'G' => AccentBare,
						'L' => Leaves,
						_ => (ushort)0
					};
					if (block == 0) {
						continue;
					}
					WorldGen.PlaceTile(i, j, block, mute: true, forced: true);
					Tile t = Main.tile[i, j];
					if (Rows[y][x] == '/') {
						t.Slope = SlopeType.SlopeDownRight;
					}
					else if (Rows[y][x] == '\\') {
						t.Slope = SlopeType.SlopeDownLeft;
					}
				}
			}
			// Pass 3: things that need the blocks and walls in place.
			for (int y = 0; y < Rows.Length; y++) {
				for (int x = 0; x < Rows[y].Length; x++) {
					int i = left + x, j = top + y;
					switch (Rows[y][x]) {
						case 'p':
							WorldGen.PlaceTile(i, j, TileID.Platforms, mute: true, forced: true);
							break;
						case 't':
							WorldGen.PlaceTile(i, j, TileID.Torches, mute: true, forced: true, style: TorchStyle);
							break;
						case 'C':
							chest = new Point16(i, j);
							break;
					}
				}
			}
			// Prop the floor up so it doesn't hang over a dip.
			if (Ground != 0) {
				for (int x = 0; x < Rows[FloorRow].Length; x++) {
					if (At(x, FloorRow) == ' ') {
						continue;
					}
					for (int j = floorY + 1; j < floorY + 16 && !Main.tile[left + x, j].HasTile; j++) {
						WorldGen.PlaceTile(left + x, j, TileID.Dirt, mute: true, forced: true);
					}
				}
			}
			for (int y = 0; y < Rows.Length; y++) {
				for (int x = 0; x < Rows[y].Length; x++) {
					WorldGen.SquareTileFrame(left + x, top + y);
				}
			}
			return chest;
		}
	}

	public static class StructureBlueprints
	{
		public static readonly Blueprint Rootwarden = new Blueprint {
			FloorRow = 15,
			BlockA = TileID.LivingWood, BlockB = TileID.LivingWood, Accent = TileID.EmeraldGemspark, AccentBare = TileID.EmeraldGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.LivingWoodUnsafe, WallB = WallID.LivingWoodUnsafe, Fence = WallID.LivingWoodUnsafe, TorchStyle = 0,
			Ground = TileID.Grass,
			Rows = new[] {
				"        LLLLLLL",
				"     LLLLLLLLLLLLL",
				"   LLLLLLLLLLLLLLLLL",
				"   LLLL/#######\\LLLL",
				"     LL#:::::::#LL",
				"       #:t:::t:#",
				"       #:::::::#",
				"       #:::::::#",
				"       #ppppppp#",
				"      ##:::::::##",
				"      #::t:::t::#",
				"     /#:::::::::#\\",
				"    /##:::::::::##\\",
				"   /###.:::::::.###\\",
				"  /####...C.....####\\",
				" r#####rrrrrrrrr#####r",
				"r  r  r    r    r  r  r",
				"   r   r   r   r   r"
			}
		};

		public static readonly Blueprint Lanternkeeper = new Blueprint {
			FloorRow = 16,
			BlockA = TileID.GrayBrick, BlockB = TileID.StoneSlab, Accent = TileID.TopazGemspark, AccentBare = TileID.TopazGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.GrayBrick, WallB = WallID.GrayBrick, Fence = WallID.WroughtIronFence, TorchStyle = 5,
			Ground = TileID.Grass,
			Rows = new[] {
				"          /\\",
				"         /##\\",
				"         #::#",
				"         #t:#",
				"         #::#",
				"        /#gg#\\",
				"       /##::##\\",
				"      /#:::::::#\\  /\\",
				"     /#:::::::::#\\/##\\",
				"    /##:t:::::t:###::#\\",
				"     #:::::::::::#::::#",
				"     #:::::::::::#:t::#",
				"     #:::::::::::#::::#",
				"     #:::::::::::.::::#",
				"  g  .:::::::::::.::::.g",
				" fff .::::C::::::.::::.fff",
				"#########################="
			}
		};

		public static readonly Blueprint Matriarch = new Blueprint {
			FloorRow = 14,
			BlockA = TileID.SandstoneBrick, BlockB = TileID.GoldBrick, Accent = TileID.AmberGemspark, AccentBare = TileID.AmberGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.SandstoneBrick, WallB = WallID.SandstoneBrick, Fence = WallID.SandstoneBrick, TorchStyle = 16,
			Ground = TileID.Sand,
			Rows = new[] {
				"   /\\                 /\\",
				"   ##                 ##",
				"   gg       /\\        gg",
				"   ##      /##\\       ##",
				"   ##     /#gg#\\      ##",
				"   ##    /######\\     ##",
				"   ##   /#::::::#\\    ##",
				"   ##  /##:t::t:##\\   ##",
				"   ## /###::::::###\\  ##",
				"   ##/####::::::####\\ ##",
				"   ######.::::::.######",
				"  /######.::::::.######\\",
				" /#######...C......#######\\",
				"/###########=====##########",
				"############################"
			}
		};

		public static readonly Blueprint Burrowmother = new Blueprint {
			FloorRow = 13,
			BlockA = TileID.Dirt, BlockB = TileID.WoodenBeam, Accent = TileID.TopazGemspark, AccentBare = TileID.TopazGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.DirtUnsafe, WallB = WallID.DirtUnsafe, Fence = WallID.DirtUnsafe, TorchStyle = 0,
			Ground = 0,
			Rows = new[] {
				"             ........            ........",
				"          ..............      ..............",
				"   ....  ....::::::::::....  ....::::::::::....  ....",
				" .......:::::::::::::::::::..:::::::::::::::::::.......",
				"..::::::::::=::::::::=::::::::::::::=::::::::=::::::::..",
				".:::::::::::=:::t::::=:::::g::::g:::=::::t:::=:::::::::.",
				".::t::::::::=::::::::=::::::::::::::=::::::::=:::::::t:.",
				".:::::pppppp=pppppppp=pppppppppppppp=pppppppp=pppppp:::.",
				"..::::::::::=::::::::=::::::::::::::=::::::::=:::::::..",
				" ..:::::::::=::::::::=::::::::::::::=::::::::=::::::..",
				"  .:::::::::=::::::::=:::::g::::g:::=::::::::=::::::.",
				"  ..::::::::=::::::::=::::::::::::::=::::::::=:::::..",
				"   .::::::::=::::::::=::::::C:::::::=::::::::=:::::.",
				"   ################################################"
			}
		};

		public static readonly Blueprint Refractor = new Blueprint {
			FloorRow = 14,
			BlockA = TileID.MarbleBlock, BlockB = TileID.MarbleBlock, Accent = TileID.AmethystGemspark, AccentBare = TileID.DiamondGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.MarbleBlock, WallB = WallID.Glass, Fence = WallID.MarbleBlock, TorchStyle = 20,
			Ground = TileID.Grass,
			Rows = new[] {
				"          GGGGGGG",
				"       GGG/#####\\GGG",
				"     GG/##;;;;;;;##\\GG",
				"    G/#;;;;;;;;;;;;;#\\G",
				"    ##;;;;;;;;;;;;;;;##",
				"    #g;;;;;;;;;;;;;;;g#",
				"    #.;;;;;;;;;;;;;;;.#",
				"    #.;;t;;;;;;;;;t;;.#",
				"    #.;;;;;;;;;;;;;;;.#",
				"    #.;;;;;;;;;;;;;;;.#",
				"    #.;;;;;;;;;;;;;;;.#",
				"    #.;;;;;;C;;;;;;;;.#",
				"  ggggggggggggggggggggggg",
				"  #######################",
				" #########################"
			}
		};

		public static readonly Blueprint Mirrin = new Blueprint {
			FloorRow = 16,
			BlockA = TileID.StoneSlab, BlockB = TileID.GrayBrick, Accent = TileID.RubyGemspark, AccentBare = TileID.RubyGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.StoneSlab, WallB = WallID.StoneSlab, Fence = WallID.WroughtIronFence, TorchStyle = 0,
			Ground = TileID.Grass,
			Rows = new[] {
				"  # # #          # # #",
				"  #####          #####",
				"  #:::#          #:::#",
				"  #:t:#  #   #   #:t:#",
				"  #:::#  #####   #:::#",
				"  #:::# /#:::#\\  #:::#",
				"  #:::#/##:::##\\ #:::#",
				"  #:::##########\\#:::#",
				"  #::::::::::::::::::#",
				"  #:::f::::::::::f:::#",
				"  #:::f::t::::t::f:::#",
				"  #:::f::::::::::f:::#",
				"  #:::f:::::::::f::::#",
				"  #......::::.......:#",
				"  .......:C::.........",
				" ##=================###",
				"#######################"
			}
		};

		public static readonly Blueprint Rimeheart = new Blueprint {
			FloorRow = 19,
			BlockA = TileID.IceBrick, BlockB = TileID.SnowBrick, Accent = TileID.SapphireGemspark, AccentBare = TileID.SapphireGemspark, Leaves = TileID.LeafBlock,
			WallA = WallID.IceBrick, WallB = WallID.IceBrick, Fence = WallID.IceBrick, TorchStyle = 9,
			Ground = TileID.SnowBlock,
			Rows = new[] {
				"           /\\",
				"           ##",
				"          /##\\",
				"          #gg#",
				"         /#::#\\",
				"         #:t::#",
				"        /#::::#\\",
				"        #::::::#",
				"       /#::::::#\\",
				"       #::::::::#",
				"      /#:t::::t:#\\",
				"      #::::::::::#",
				"     /#::::::::::#\\",
				"     #::::::::::::#",
				"    /#::::::::::::#\\",
				"    #..............#",
				"    #..............#",
				"   /#..............#\\",
				"  /##......C.......##\\",
				" ######################"
			}
		};

		public static readonly Blueprint Heartbloom = new Blueprint {
			FloorRow = 14,
			BlockA = TileID.RichMahogany, BlockB = TileID.RichMahogany, Accent = TileID.EmeraldGemspark, AccentBare = TileID.EmeraldGemspark, Leaves = TileID.LivingMahoganyLeaves,
			WallA = WallID.RichMaogany, WallB = WallID.RichMaogany, Fence = WallID.RichMaogany, TorchStyle = 21,
			Ground = TileID.JungleGrass,
			Rows = new[] {
				"      LLLLL     LLLLL",
				"    LLLLLLLLL LLLLLLLLL",
				"   LLLL###LLLLLLL###LLLL",
				"     LL#:#LL   LL#:#LL",
				"       #:#  LLL  #:#",
				"       #:#LLLLLLL#:#",
				"       #/LLLLLLLLL\\#",
				"       #:::::::::::#",
				"       #::t:::::t::#",
				"       #:::::::::::#",
				"       #:::::::::::#",
				"       .:::::::::::.",
				"   L   .:::::C:::::.   L",
				"  LLL================  LLL",
				" #########################"
			}
		};

		public static readonly Blueprint Herald = new Blueprint {
			FloorRow = 13,
			BlockA = TileID.Sunplate, BlockB = TileID.Sunplate, Accent = TileID.TopazGemspark, AccentBare = TileID.Cloud, Leaves = TileID.Cloud,
			WallA = WallID.DiscWall, WallB = WallID.DiscWall, Fence = WallID.DiscWall, TorchStyle = 6,
			Ground = TileID.Grass,
			Rows = new[] {
				"         GG   GG",
				"          G G G",
				"       ////ggg\\\\\\\\",
				"     /##;;;;;;;;;##\\",
				"    /#;;;;;;;;;;;;;#\\",
				"    #;;;;;;;;;;;;;;;#",
				"    #;;t;;;;;;;;;t;;#",
				"    p;;;;;;;;;;;;;;;p",
				"     #;;;;;;;;;;;;;#",
				"     #;;;;;;;;;;;;;#",
				"     .;;;;;;;;;;;;;.",
				"     #......C......#",
				"   ###################",
				"  #####################"
			}
		};

		public static readonly Blueprint Gloomcap = new Blueprint {
			FloorRow = 9,
			BlockA = TileID.MushroomBlock, BlockB = TileID.MushroomGrass, Accent = TileID.SapphireGemspark, AccentBare = TileID.SapphireGemspark, Leaves = TileID.MushroomBlock,
			WallA = WallID.Mushroom, WallB = WallID.Mushroom, Fence = WallID.Mushroom, TorchStyle = 1,
			Ground = 0,
			Rows = new[] {
				"      /#########\\",
				"    /#############\\",
				"  /#################\\",
				" ##g####g#####g####g##",
				"       #:::::::#",
				"       #:t:::t:#",
				"       #:::::::#",
				"       #:::::::#",
				"       .:::C:::.",
				"  ==================="
			}
		};
	}
}
