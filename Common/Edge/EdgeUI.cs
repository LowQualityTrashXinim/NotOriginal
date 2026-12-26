using System;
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

namespace NotOriginal.Common.Edge
{
	/// <summary>The "Living On Edge" switch on the world creation screen, and the life and hazard bars during play.</summary>
	public class EdgeUI : ModSystem
	{
		UITextPanel<string> toggle;

		public override void Load() {
			if (!Main.dedServ) On_UIWorldCreation.BuildPage += AddToggle;
		}

		void AddToggle(On_UIWorldCreation.orig_BuildPage orig, UIWorldCreation self) {
			orig(self);
			EdgeSystem.CreateNext = false;
			toggle = new UITextPanel<string>(Label(), 0.85f) {
				HAlign = 0.5f,
				VAlign = 0.02f,
			};
			toggle.Width.Set(260f, 0f);
			toggle.Height.Set(36f, 0f);
			toggle.Left.Set(270f, 0f); // right of the Roguelike Run switch
			toggle.OnLeftClick += (evt, el) => {
				EdgeSystem.CreateNext = !EdgeSystem.CreateNext;
				toggle.SetText(Label());
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.MenuTick);
			};
			toggle.OnUpdate += el => {
				toggle.BackgroundColor = EdgeSystem.CreateNext ? new Color(170, 45, 45) * 0.9f : new Color(63, 82, 151) * 0.7f;
				if (el.IsMouseHovering) UICommon.TooltipMouseText(Language.GetTextValue("Mods.NotOriginal.Edge.ToggleTooltip"));
			};
			self.Append(toggle);
		}

		static string Label() => Language.GetTextValue(EdgeSystem.CreateNext ? "Mods.NotOriginal.Edge.ToggleOn" : "Mods.NotOriginal.Edge.ToggleOff");

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int i = layers.FindIndex(l => l.Name == "Vanilla: Resource Bars");
			if (i < 0) return;
			layers.Insert(i, new LegacyGameInterfaceLayer("NotOriginal: Living On Edge", () => {
				if (EdgeSystem.Active && !Main.gameMenu && !Main.LocalPlayer.dead) Draw(Main.LocalPlayer);
				return true;
			}, InterfaceScaleType.UI));
		}

		static void Draw(Player p) {
			EdgePlayer e = p.GetModPlayer<EdgePlayer>();
			float y = 32f; // under the roguelike depth line
			float life = MathHelper.Clamp(p.statLife / (float)Math.Max(1, p.statLifeMax2), 0f, 1f);
			Bar(y, 180, 8, life, e.Above ? new Color(110, 210, 120) : new Color(235, 60, 55));
			Rect(Main.screenWidth / 2 - 1, (int)y - 3, 2, 14, Color.White); // the Edge
			y += 14f;
			EdgeHazardPlayer h = p.GetModPlayer<EdgeHazardPlayer>();
			for (int i = 0; i < h.meter.Length; i++) {
				if (h.meter[i] < 0.05f) continue;
				Hazard hazard = (Hazard)i;
				Color c = hazard switch {
					Hazard.Cold => new Color(140, 210, 255), Hazard.Heat => new Color(255, 150, 60), Hazard.Dark => new Color(150, 110, 210),
					Hazard.Spores => new Color(130, 210, 100), _ => new Color(190, 90, 170),
				};
				string name = Language.GetTextValue("Mods.NotOriginal.Edge.Hazard." + hazard);
				Vector2 size = FontAssets.MouseText.Value.MeasureString(name) * 0.75f;
				Terraria.Utils.DrawBorderString(Main.spriteBatch, name, new Vector2(Main.screenWidth / 2f - 72f - size.X, y - 5f), c, 0.75f);
				Bar(y, 130, 6, h.meter[i], c);
				y += 16f;
			}
		}

		static void Bar(float y, int width, int height, float fill, Color color) {
			int x = Main.screenWidth / 2 - width / 2;
			Rect(x - 2, (int)y - 2, width + 4, height + 4, Color.Black * 0.6f);
			Rect(x, (int)y, (int)(width * fill), height, color);
		}

		static void Rect(int x, int y, int w, int h, Color c) => Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(x, y, w, h), new Rectangle(0, 0, 1, 1), c);
	}
}
