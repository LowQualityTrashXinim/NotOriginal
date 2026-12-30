using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace NotOriginal.Common.Edge
{
	/// <summary>
	/// "Living On Edge", a harder world option picked at world creation. Everything it does checks <see cref="Active"/>:
	///   EdgePlayer: the split life bar, and debuffs that behave differently
	///   EdgeHazardPlayer: cold, heat, darkness, spores, blight, lightning, cave-ins, falling stars and undertow
	///   EdgeNPC: exclusive AI for ordinary enemies; EdgeBosses: one extra attack for every boss
	/// It can be combined with a Roguelike Run, where the world hazards stay off.
	/// </summary>
	public class EdgeSystem : ModSystem
	{
		public static bool Active;
		/// <summary>Set by the world creation screen: the next world made has the mode on.</summary>
		public static bool CreateNext;

		/// <summary>World hazards are on (never in roguelike dungeons or dimensions).</summary>
		public static bool Hazards => Active && !Roguelike.RunSystem.Active && !Dimensions.Dimension.AnyActive;

		bool wasDay;

		public override void ClearWorld() => Active = false;

		public override void PostWorldGen() {
			Active = CreateNext;
			CreateNext = false;
		}

		public override void SaveWorldData(TagCompound tag) {
			if (Active) tag["livingOnEdge"] = true;
		}

		public override void LoadWorldData(TagCompound tag) => Active = tag.GetBool("livingOnEdge");
		public override void NetSend(BinaryWriter writer) => writer.Write(Active);
		public override void NetReceive(BinaryReader reader) => Active = reader.ReadBoolean();

		/// <summary>Blood Moons on about 1 night in 5, on top of the vanilla chance.</summary>
		public override void PostUpdateWorld() {
			bool nightfall = wasDay && !Main.dayTime;
			wasDay = Main.dayTime;
			if (!Hazards || !nightfall || Main.bloodMoon || Main.pumpkinMoon || Main.snowMoon || Main.moonPhase == 4 || !Main.rand.NextBool(5)) return;
			bool ready = false;
			foreach (Player p in Main.ActivePlayers) ready |= p.statLifeMax >= 120;
			if (!ready) return;
			Main.bloodMoon = true;
			string key = "Mods.NotOriginal.Edge.BloodMoon";
			if (Main.netMode == NetmodeID.Server) {
				Terraria.Chat.ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), new Color(50, 255, 130));
				NetMessage.SendData(MessageID.WorldData);
			}
			else Main.NewText(Language.GetTextValue(key), new Color(50, 255, 130));
		}
	}
}
