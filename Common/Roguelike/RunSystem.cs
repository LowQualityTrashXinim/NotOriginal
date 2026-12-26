using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using Terraria.WorldBuilding;
using Terraria.GameContent.Generation;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Roguelike;
using NotOriginal.Content.NPCs.Roguelike;
using NotOriginal.Content.Tiles.Roguelike;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>One item for sale at the Wandering Peddler.</summary>
	public class ShopEntry
	{
		public int Type;
		public int Price;
		/// <summary>Gone once bought (everything except ammo).</summary>
		public bool Once = true;
	}

	/// <summary>
	/// The roguelike run. A world made with "Roguelike Run" on is a dungeon (see <see cref="DungeonGenerator"/>), one depth
	/// per boss (see the database in docs/roguelike). Walking into the boss room seals it and wakes the boss; beating it
	/// gives a Descent Sigil that rebuilds the world one depth deeper. Dying wipes the character and rebuilds depth 0.
	/// Single player only: the in-place rebuild doesn't send the new world to multiplayer clients.
	/// </summary>
	public class RunSystem : ModSystem
	{
		/// <summary>This world is a roguelike run.</summary>
		public static bool Active;
		/// <summary>Set by the world creation screen: the next world made is a roguelike run.</summary>
		public static bool CreateNext;
		public static int Depth;
		public enum BossState : byte { Waiting, Fighting, Defeated }
		public static BossState State;
		public static DungeonLayout Layout = new DungeonLayout();
		public static readonly List<ShopEntry> Shop = new();
		/// <summary>The run was won: the final boss is down.</summary>
		public static bool Won;

		static readonly HashSet<int> killed = new();
		/// <summary>Set by LoadWorldData: open a seal left over from a fight that was saved and quit.</summary>
		static bool openSealOnLoad;
		static int fightTicks;
		static bool resetPending;

		public static BossDef Boss => RunDatabase.BossAt(Depth);

		public override void Load() {
			On_WorldGen.StartHardmode += (orig) => {
				if (Active) {
					Main.hardMode = true; // no Hardmode stripes in the dungeon
					return;
				}
				orig();
			};
			On_WorldGen.TriggerLunarApocalypse += (orig) => {
				if (!Active) orig(); // no Celestial Pillars after the Cultist
			};
		}

		public override void ClearWorld() {
			openSealOnLoad = false;
			Active = false;
			Depth = 0;
			State = BossState.Waiting;
			Layout = new DungeonLayout();
			Shop.Clear();
			killed.Clear();
			resetPending = false;
			Won = false;
		}

		// ------------------------------------------------------------------ world creation

		public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
			if (!CreateNext) return;
			tasks.ForEach(t => t.Disable());
			tasks.Add(new PassLegacy("Land of Original: Roguelike Dungeon", (progress, config) => {
				progress.Message = Language.GetTextValue("Mods.NotOriginal.Roguelike.Generating");
				WorldGen.crimson = WorldGen.WorldGenParam_Evil switch { 0 => false, 1 => true, _ => WorldGen.genRand.NextBool() };
				Active = true;
				Depth = 0;
				Build(WorldGen.genRand);
			}, 100));
		}

		public override void PostWorldGen() {
			CreateNext = false;
		}

		/// <summary>Generates the current depth into the world, fills the chests and rolls the shop.</summary>
		static void Build(UnifiedRandom rand) {
			State = BossState.Waiting;
			killed.Clear();
			Main.hardMode = Boss.Hardmode;
			for (int i = 0; i < Main.maxChests; i++) Main.chest[i] = null;
			Layout = DungeonGenerator.Generate(Depth, rand);
			ThemeDef theme = Boss.ThemeDef;
			foreach (Point c in Layout.Chests) {
				int index = WorldGen.PlaceChest(c.X, c.Y, TileID.Containers, false, theme.ChestStyle);
				if (index < 0) index = WorldGen.PlaceChest(c.X + 1, c.Y, TileID.Containers, false, theme.ChestStyle);
				if (index >= 0) RunLoot.FillChest(Main.chest[index], Boss.Tier, rand);
			}
			Shop.Clear();
			Shop.AddRange(RunLoot.RollShop(Boss.Tier, rand));
			WorldGen.EveryTileFrame();
		}

		// ------------------------------------------------------------------ in-place rebuild

		/// <summary>Rebuilds the world for <paramref name="depth"/> and moves everyone to the new spawn. Server / single player.</summary>
		public static void Rebuild(int depth) {
			Depth = System.Math.Clamp(depth, 0, RunDatabase.LastDepth);
			foreach (NPC n in Main.npc) n.active = false;
			foreach (Item i in Main.item) i.active = false;
			foreach (Projectile p in Main.projectile) p.active = false;
			WorldGen._genRand ??= new UnifiedRandom();
			UnifiedRandom rand = new UnifiedRandom(Main.rand.Next());
			Build(rand);
			Liquid.QuickWater(3);
			if (!Main.dedServ) {
				Main.Map.Clear();
				Main.refreshMap = true;
				Lighting.Clear();
			}
			Vector2 spawn = new Vector2(Layout.Spawn.X * 16 + 8, Layout.Spawn.Y * 16);
			foreach (Player p in Main.ActivePlayers) {
				p.position = spawn - new Vector2(p.width / 2f, p.height);
				p.oldPosition = p.position;
				p.velocity = Vector2.Zero;
				p.fallStart = (int)(p.position.Y / 16f);
				p.SpawnX = -1;
				p.SpawnY = -1;
			}
			SpawnPeddler();
			Announce();
		}

		static void Announce() {
			string boss = Lang.GetNPCNameValue(Boss.Npc.Type);
			string text = Language.GetTextValue("Mods.NotOriginal.Roguelike.DepthStart", Depth, RunDatabase.LastDepth, boss);
			if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), new Color(220, 180, 255));
			else Main.NewText(text, 220, 180, 255);
		}

		/// <summary>Descent Sigil: one depth deeper, or a fresh run (keeping your gear) after the last boss.</summary>
		public static void Descend() {
			if (State != BossState.Defeated) return;
			if (Depth >= RunDatabase.LastDepth) {
				ClearProgress();
				Won = false;
				Rebuild(0);
				return;
			}
			Rebuild(Depth + 1);
		}

		/// <summary>Death: back to depth 0 with every boss forgotten (the player wipe is in <see cref="RunPlayer"/>).</summary>
		public static void ResetRun() {
			resetPending = false;
			ClearProgress();
			Rebuild(0);
		}

		public static void RequestReset() => resetPending = true;
		public static bool ResetPending => resetPending;

		/// <summary>Forgets every boss kill: vanilla flags, Hardmode, and this mod's per-world progress.</summary>
		static void ClearProgress() {
			NPC.downedSlimeKing = NPC.downedBoss1 = NPC.downedBoss2 = NPC.downedBoss3 = NPC.downedQueenBee = NPC.downedDeerclops = false;
			NPC.downedQueenSlime = NPC.downedMechBoss1 = NPC.downedMechBoss2 = NPC.downedMechBoss3 = NPC.downedMechBossAny = false;
			NPC.downedPlantBoss = NPC.downedGolemBoss = NPC.downedFishron = NPC.downedEmpressOfLight = NPC.downedAncientCultist = NPC.downedMoonlord = false;
			Main.hardMode = false;
			foreach (ModSystem system in ModContent.GetContent<ModSystem>()) {
				if (system.Mod == ModContent.GetInstance<RunSystem>().Mod && system is not RunSystem && system is not Edge.EdgeSystem) system.ClearWorld();
			}
		}

		// ------------------------------------------------------------------ the boss room

		public static bool InArena(Player p) {
			Rectangle a = Layout.Arena;
			if (a.Width == 0) return false;
			Rectangle inner = new Rectangle(a.X + 3, a.Y + 3, a.Width - 6, a.Height - 6);
			return inner.Contains((int)(p.Center.X / 16f), (int)(p.Center.Y / 16f));
		}

		public static bool InSafeRoom(Player p) {
			Point t = p.Center.ToTileCoordinates();
			foreach (Rectangle r in Layout.SafeRooms) {
				if (r.Contains(t)) return true;
			}
			return false;
		}

		/// <summary>The depth's boss (or one of its parts) may exist right now.</summary>
		public static bool AllowedBoss(int type) => State == BossState.Fighting && Boss.AllTypes().Contains(type);

		static void StartFight(Player player) {
			State = BossState.Fighting;
			fightTicks = 0;
			killed.Clear();
			Seal(true);
			BossDef b = Boss;
			int type = b.Npc.Type;
			if (type <= 0) return;
			switch (b.Spawn) {
				case "wof":
					NPC.SpawnWOF(player.position);
					break;
				case "center":
					NPC.NewNPC(NPC.GetBossSpawnSource(player.whoAmI), Layout.Arena.Center.X * 16, (Layout.Arena.Top + 12) * 16, type, 0, 0f, 0f, 0f, 0f, player.whoAmI);
					SoundEngine.PlaySound(SoundID.Roar, player.Center);
					break;
				default:
					NPC.SpawnOnPlayer(player.whoAmI, type);
					if (b.Key == "Twins") NPC.SpawnOnPlayer(player.whoAmI, NPCID.Spazmatism);
					PullIntoArena(player);
					break;
			}
		}

		/// <summary>
		/// SpawnOnPlayer picks a spot off screen, which in a solid dungeon can be inside the rock. Anything of the fight that
		/// spawned outside the boss room is moved to the far side of the room, up high.
		/// </summary>
		static void PullIntoArena(Player player) {
			Rectangle a = Layout.Arena;
			HashSet<int> types = Boss.AllTypes().ToHashSet();
			bool playerLeft = player.Center.X / 16f < a.Center.X;
			Vector2 to = new Vector2((playerLeft ? a.Right - 24 : a.Left + 24) * 16f, (a.Top + 10) * 16f);
			foreach (NPC n in Main.ActiveNPCs) {
				if (!types.Contains(n.type)) continue;
				if (a.Contains(n.Center.ToTileCoordinates())) continue;
				n.Center = to;
				n.velocity = Vector2.Zero;
				n.netUpdate = true;
			}
		}

		static void Seal(bool on) {
			Rectangle s = Layout.Seal;
			int seal = ModContent.TileType<BossSeal>();
			for (int x = s.Left; x < s.Right; x++) {
				for (int y = s.Top; y < s.Bottom; y++) {
					if (!WorldGen.InWorld(x, y, 2)) continue;
					Tile t = Main.tile[x, y];
					if (on) {
						if (t.HasTile && t.TileType != TileID.Platforms) continue;
						t.HasTile = true;
						t.TileType = (ushort)seal;
					}
					else if (t.HasTile && t.TileType == seal) {
						t.HasTile = false;
					}
					WorldGen.SquareTileFrame(x, y);
				}
			}
			if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, s.X, s.Y, s.Width, s.Height);
			for (int i = 0; i < 30; i++) {
				Dust d = Dust.NewDustDirect(new Vector2(s.X, s.Y) * 16f, s.Width * 16, s.Height * 16, DustID.PurpleTorch, 0f, 0f, 100, default, 1.5f);
				d.noGravity = true;
			}
		}

		/// <summary>Called from <see cref="RunNPC.OnKill"/> for every NPC of the fight.</summary>
		public static void NoteKill(int type) {
			if (State == BossState.Fighting) killed.Add(type);
		}

		static void Victory() {
			State = BossState.Defeated;
			Seal(false);
			if (Depth >= RunDatabase.LastDepth) Won = true;
			foreach (Player p in Main.ActivePlayers) {
				var source = p.GetSource_Misc("Roguelike");
				p.QuickSpawnItem(source, ModContent.ItemType<DescentSigil>());
				if (RunDatabase.RewardLifeCrystals > 0 && !Main.hardMode && p.statLifeMax < 400) p.QuickSpawnItem(source, ItemID.LifeCrystal, RunDatabase.RewardLifeCrystals);
				if (RunDatabase.RewardLifeFruit > 0 && NPC.downedMechBossAny && p.statLifeMax >= 400 && p.statLifeMax < RunDatabase.RewardMaxLife) p.QuickSpawnItem(source, ItemID.LifeFruit, RunDatabase.RewardLifeFruit);
				if (RunDatabase.RewardManaCrystals > 0 && p.statManaMax < RunDatabase.RewardMaxMana) p.QuickSpawnItem(source, ItemID.ManaCrystal, RunDatabase.RewardManaCrystals);
			}
			string key = Won ? "Mods.NotOriginal.Roguelike.RunWon" : "Mods.NotOriginal.Roguelike.BossDown";
			if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), new Color(255, 220, 120));
			else Main.NewText(Language.GetTextValue(key), 255, 220, 120);
		}

		// ------------------------------------------------------------------ every tick

		public override void PreUpdateWorld() {
			if (!Active) return;
			// No events, invasions or meteors in the dungeon.
			Main.invasionType = 0;
			Main.invasionSize = 0;
			Main.bloodMoon = false;
			Main.eclipse = false;
			Main.pumpkinMoon = false;
			Main.snowMoon = false;
			if (Main.slimeRain) Main.StopSlimeRain(false);
			WorldGen.spawnMeteor = false;
			if (Main.netMode == NetmodeID.MultiplayerClient) return;

			if (openSealOnLoad) {
				openSealOnLoad = false;
				Seal(false);
			}
			SpawnPeddler();
			switch (State) {
				case BossState.Waiting:
					foreach (Player p in Main.ActivePlayers) {
						if (!p.dead && InArena(p)) {
							StartFight(p);
							break;
						}
					}
					break;
				case BossState.Fighting:
					fightTicks++;
					if (fightTicks < 120) break;
					bool alive = false;
					foreach (int t in Boss.AllTypes()) {
						if (NPC.AnyNPCs(t)) {
							alive = true;
							break;
						}
					}
					if (alive) break;
					if (killed.Contains(Boss.Npc.Type)) Victory();
					else {
						// The boss left (everyone died or ran): open up and let the next attempt wake it again.
						State = BossState.Waiting;
						Seal(false);
					}
					break;
			}
		}

		public override void PostUpdateTime() {
			if (!Active) return;
			// Time stands still in the dungeon; night bosses get their night.
			Main.dayTime = Boss.Time != "night";
			Main.time = Main.dayTime ? 27000 : 16200;
		}

		static void SpawnPeddler() {
			if (Layout.Shop == Point.Zero) return;
			int type = ModContent.NPCType<WanderingPeddler>();
			if (NPC.AnyNPCs(type)) return;
			NPC.NewNPC(new Terraria.DataStructures.EntitySource_WorldEvent(), Layout.Shop.X * 16 + 8, Layout.Shop.Y * 16, type);
		}

		// ------------------------------------------------------------------ no crafting

		public override void PostAddRecipes() {
			Condition notInRun = new Condition(Language.GetText("Mods.NotOriginal.Roguelike.NoCrafting"), () => !Active);
			for (int i = 0; i < Recipe.numRecipes; i++) {
				Main.recipe[i].AddCondition(notInRun);
			}
		}

		// ------------------------------------------------------------------ save

		public override void SaveWorldData(TagCompound tag) {
			if (!Active) return;
			tag["active"] = true;
			tag["depth"] = Depth;
			tag["defeated"] = State == BossState.Defeated;
			tag["won"] = Won;
			tag["arena"] = Layout.Arena;
			tag["seal"] = Layout.Seal;
			tag["spawn"] = Layout.Spawn.ToVector2();
			tag["shop"] = Layout.Shop.ToVector2();
			tag["safe"] = Layout.SafeRooms.Select(r => new TagCompound { ["r"] = r }).ToList();
			tag["stock"] = Shop.Select(e => new TagCompound { ["t"] = e.Type, ["p"] = e.Price, ["o"] = e.Once }).ToList();
		}

		public override void LoadWorldData(TagCompound tag) {
			Active = tag.GetBool("active");
			if (!Active) return;
			Depth = tag.GetInt("depth");
			State = tag.GetBool("defeated") ? BossState.Defeated : BossState.Waiting;
			Won = tag.GetBool("won");
			Layout = new DungeonLayout {
				Arena = tag.Get<Rectangle>("arena"),
				Seal = tag.Get<Rectangle>("seal"),
				Spawn = tag.Get<Vector2>("spawn").ToPoint(),
				Shop = tag.Get<Vector2>("shop").ToPoint(),
			};
			foreach (TagCompound r in tag.GetList<TagCompound>("safe")) Layout.SafeRooms.Add(r.Get<Rectangle>("r"));
			Shop.Clear();
			foreach (TagCompound e in tag.GetList<TagCompound>("stock")) {
				Shop.Add(new ShopEntry { Type = e.GetInt("t"), Price = e.GetInt("p"), Once = e.GetBool("o") });
			}
			openSealOnLoad = State != BossState.Defeated;
		}

	}
}
