using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.EchoWell
{
	/// <summary>
	/// The Echo Well: spends Primal Gems on elemental weapons. Opened by right-clicking a gem or with its own key, once 5 different
	/// bosses are beaten in the world.
	/// </summary>
	public class EchoWellSystem : ModSystem
	{
		public const int BossesNeeded = 5;

		internal static UserInterface ui;
		internal static UIState state;
		internal static EchoWellPanel panel;
		public static ModKeybind Key;

		public static bool Open => ui?.CurrentState != null;

		/// <summary>Different bosses beaten in this world, vanilla and from this mod.</summary>
		public static int BossesBeaten => new[] {
			NPC.downedSlimeKing, NPC.downedBoss1, NPC.downedBoss2, NPC.downedQueenBee, NPC.downedBoss3, NPC.downedDeerclops, Main.hardMode, NPC.downedQueenSlime,
			NPC.downedMechBoss1, NPC.downedMechBoss2, NPC.downedMechBoss3, NPC.downedPlantBoss, NPC.downedGolemBoss, NPC.downedFishron, NPC.downedEmpressOfLight, NPC.downedAncientCultist, NPC.downedMoonlord,
			DownedBossSystem.downedRootwarden, DownedBossSystem.downedMimesis, DownedBossSystem.downedGloomcap, DownedBossSystem.downedCantor, DownedBossSystem.downedArchivist, DownedBossSystem.downedCinderbell,
			DownedBossSystem.downedRimeheart, DownedBossSystem.downedHerald, DownedBossSystem.downedMatriarch, DownedBossSystem.downedRefractor, DownedBossSystem.downedOriginal,
		}.Count(b => b) + Wave6Downed.downed.Count(b => b);

		public static bool Unlocked => BossesBeaten >= BossesNeeded;

		public override void Load() {
			Key = KeybindLoader.RegisterKeybind(Mod, "EchoWell", "K");
			if (Main.dedServ) return;
			ui = new UserInterface();
			state = new UIState();
			panel = new EchoWellPanel();
			state.Append(panel);
			state.Activate();
		}

		public override void Unload() {
			ui = null;
			state = null;
			panel = null;
			Key = null;
		}

		public static void Toggle() {
			if (ui == null) return;
			if (Open) {
				Hide();
				return;
			}
			panel.Reset();
			ui.SetState(state);
			Main.playerInventory = true;
			SoundEngine.PlaySound(SoundID.MenuOpen);
		}

		public static void Hide() {
			if (!Open) return;
			ui.SetState(null);
			SoundEngine.PlaySound(SoundID.MenuClose);
		}

		public override void UpdateUI(GameTime gameTime) {
			if (!Open) return;
			if (!Main.playerInventory || Main.LocalPlayer.dead) {
				Hide();
				return;
			}
			ui.Update(gameTime);
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int i = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
			if (i < 0) return;
			layers.Insert(i, new LegacyGameInterfaceLayer("NotOriginal: Echo Well", () => {
				if (Open) ui.Draw(Main.spriteBatch, new GameTime());
				return true;
			}, InterfaceScaleType.UI));
		}

		// Says so once, at the moment the fifth boss falls (not every time the world loads).
		int counted = -1;

		public override void OnWorldLoad() => counted = -1;

		public override void PostUpdateEverything() {
			if (Main.GameUpdateCount % 60 != 0 || Main.netMode == NetmodeID.Server) return;
			int now = BossesBeaten;
			if (counted >= 0 && counted < BossesNeeded && now >= BossesNeeded) Main.NewText(Language.GetTextValue("Mods.NotOriginal.EchoWell.Opened"), new Color(150, 230, 220));
			counted = now;
		}
	}

	public class EchoWellKey : ModPlayer
	{
		public override void ProcessTriggers(Terraria.GameInput.TriggersSet triggersSet) {
			if (EchoWellSystem.Key.JustPressed) EchoWellSystem.Toggle();
		}
	}
}
