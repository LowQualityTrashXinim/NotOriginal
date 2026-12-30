using Microsoft.Xna.Framework;
using SubworldLibrary;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using NotOriginal.Common.Edge;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// A small world of its own for one optional boss (through Subworld Library). It is built again on every visit and never saved.
	/// Single player only for now: what happens inside isn't sent over the network.
	/// </summary>
	public abstract class Dimension : Subworld
	{
		public static bool AnyActive => SubworldSystem.Current is Dimension;

		/// <summary>There is no sun: everything is lit this much.</summary>
		protected virtual Vector3 Light => new(0.55f, 0.47f, 0.34f);

		public override bool GetLight(Tile tile, int x, int y, ref FastRandom rand, ref Vector3 color) {
			color = Light;
			return true;
		}
	}

	/// <summary>
	/// Takes this mod's world data along. A dimension starts as an empty world, so without this no boss would count as beaten in there,
	/// the closed biomes would hurt again and the relic shrines would be built a second time.
	/// </summary>
	public class DimensionData : ModSystem, ICopyWorldData
	{
		/// <summary>Progress: goes in, and what was beaten in there comes back out.</summary>
		static ModSystem[] Progress => new ModSystem[] {
			ModContent.GetInstance<DownedBossSystem>(), ModContent.GetInstance<Wave6Downed>(), ModContent.GetInstance<LineAnnouncements>(), ModContent.GetInstance<BossAnnouncements>(),
		};

		/// <summary>Settings of the world: only go in.</summary>
		static ModSystem[] Fixed => new ModSystem[] {
			ModContent.GetInstance<EdgeSystem>(), ModContent.GetInstance<BiomeGateSystem>(), ModContent.GetInstance<RelicShrines>(),
		};

		// Subworld Library never overwrites a key that starts with '!'.
		static string Key(ModSystem s, bool stays) => (stays ? "!" : "") + s.FullName;

		static void Copy(ModSystem[] systems, bool stays) {
			foreach (ModSystem s in systems) {
				TagCompound tag = new();
				s.SaveWorldData(tag);
				SubworldSystem.CopyWorldData(Key(s, stays), tag);
			}
		}

		static void Read(ModSystem[] systems, bool stays) {
			foreach (ModSystem s in systems) s.LoadWorldData(SubworldSystem.ReadCopiedWorldData<TagCompound>(Key(s, stays)));
		}

		public void CopyMainWorldData() {
			Copy(Progress, false);
			Copy(Fixed, true);
		}

		public void ReadCopiedMainWorldData() {
			Read(Progress, false);
			// On the way back the real world has just loaded its own.
			if (SubworldSystem.AnyActive()) Read(Fixed, true);
		}
	}

	/// <summary>Remembers where the door stood, so you come back out there and not at your bed.</summary>
	public class DimensionPlayer : ModPlayer
	{
		static Vector2 door;
		static System.Guid world;
		static string who;

		public static void Remember(Player player) {
			door = player.position;
			world = Main.ActiveWorldFileData.UniqueId;
			who = player.name;
		}

		public override void OnEnterWorld() {
			if (SubworldSystem.AnyActive() || door == Vector2.Zero) return;
			if (Main.ActiveWorldFileData.UniqueId == world && Player.name == who) {
				Player.Teleport(door, TeleportationStyleID.DebugTeleport);
				Player.velocity = Vector2.Zero;
			}
			door = Vector2.Zero;
		}
	}

	/// <summary>Dimensions can't be dug, built on or blown up. Torches are fine.</summary>
	public class DimensionTiles : GlobalTile
	{
		static bool Loose(int type) => type == TileID.Torches || Main.tileCut[type];

		public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged) => !Dimension.AnyActive || Loose(type);
		public override bool CanExplode(int i, int j, int type) => !Dimension.AnyActive || Loose(type);
		public override bool CanPlace(int i, int j, int type) => !Dimension.AnyActive || type == TileID.Torches;
		public override bool Slope(int i, int j, int type) => !Dimension.AnyActive;
		public override bool CanReplace(int i, int j, int type, int tileTypeBeingPlaced) => !Dimension.AnyActive;
	}

	public class DimensionWalls : GlobalWall
	{
		public override bool CanExplode(int i, int j, int type) => !Dimension.AnyActive;
		public override void KillWall(int i, int j, int type, ref bool fail) {
			if (Dimension.AnyActive) fail = true;
		}
		public override bool CanPlace(int i, int j, int type) => !Dimension.AnyActive;
	}

	public class DimensionSpawns : GlobalNPC
	{
		/// <summary>Only what the dimension puts there itself.</summary>
		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
			if (Dimension.AnyActive) maxSpawns = 0;
		}
	}
}
