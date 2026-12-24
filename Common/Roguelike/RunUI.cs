using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace NotOriginal.Common.Roguelike
{
	/// <summary>The "Roguelike Run" switch on the world creation screen, and the depth line shown during a run.</summary>
	public class RunUI : ModSystem
	{
		UITextPanel<string> toggle;

		public override void Load() {
			if (!Main.dedServ) On_UIWorldCreation.BuildPage += AddToggle;
		}

		void AddToggle(On_UIWorldCreation.orig_BuildPage orig, UIWorldCreation self) {
			orig(self);
			RunSystem.CreateNext = false;
			toggle = new UITextPanel<string>(Label(), 0.85f) {
				HAlign = 0.5f,
				VAlign = 0.02f,
			};
			toggle.Width.Set(260f, 0f);
			toggle.Height.Set(36f, 0f);
			toggle.OnLeftClick += (evt, el) => {
				RunSystem.CreateNext = !RunSystem.CreateNext;
				toggle.SetText(Label());
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.MenuTick);
			};
			toggle.OnUpdate += el => {
				toggle.BackgroundColor = RunSystem.CreateNext ? new Color(110, 60, 150) * 0.9f : new Color(63, 82, 151) * 0.7f;
				if (el.IsMouseHovering) UICommon.TooltipMouseText(Language.GetTextValue("Mods.NotOriginal.Roguelike.ToggleTooltip"));
			};
			self.Append(toggle);
		}

		static string Label() => Language.GetTextValue(RunSystem.CreateNext ? "Mods.NotOriginal.Roguelike.ToggleOn" : "Mods.NotOriginal.Roguelike.ToggleOff");

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int i = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
			if (i < 0) return;
			layers.Insert(i, new LegacyGameInterfaceLayer("NotOriginal: Run Depth", () => {
				if (!RunSystem.Active || Main.gameMenu) return true;
				string boss = Lang.GetNPCNameValue(RunSystem.Boss.Npc.Type);
				string state = Language.GetTextValue("Mods.NotOriginal.Roguelike.State." + RunSystem.State);
				string text = Language.GetTextValue("Mods.NotOriginal.Roguelike.Hud", RunSystem.Depth, RunDatabase.LastDepth, boss, state);
				Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * 0.85f;
				Terraria.Utils.DrawBorderString(Main.spriteBatch, text, new Vector2(Main.screenWidth / 2f - size.X / 2f, 6f), new Color(220, 190, 255), 0.85f);
				return true;
			}, InterfaceScaleType.UI));
		}
	}
}
