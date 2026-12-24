using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Relics;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Common.UI
{
	/// <summary>
	/// The relic panel: tabs for the relics you carry and a grid of all 40 trophy slots (lit when installed). Hovering a
	/// slot shows its effect. Near a Relic Altar, clicking an empty slot while holding that trophy installs it.
	/// Opened by right-clicking a relic in the inventory or a Relic Altar; closed with the X, Escape, or the inventory.
	/// </summary>
	public class RelicPanelSystem : ModSystem
	{
		internal static UserInterface ui;
		internal static RelicPanelState state;

		public static bool Open => ui?.CurrentState != null;

		public override void Load() {
			if (Main.dedServ) return;
			ui = new UserInterface();
			state = new RelicPanelState();
			state.Activate();
		}

		public override void Unload() {
			ui = null;
			state = null;
		}

		/// <summary>Opens the panel on this relic type (or the first carried relic if 0); toggles if already showing it.</summary>
		public static void Show(int relicType) {
			if (ui == null) return;
			if (Open && (relicType == 0 || state.relic == relicType)) {
				Hide();
				return;
			}
			state.relic = relicType != 0 ? relicType : state.FirstCarried();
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
			layers.Insert(i, new LegacyGameInterfaceLayer("NotOriginal: Relic Panel", () => {
				if (Open) ui.Draw(Main.spriteBatch, new GameTime());
				return true;
			}, InterfaceScaleType.UI));
		}
	}

	public class RelicPanelState : UIState
	{
		internal int relic;
		RelicPanelElement panel;

		public override void OnInitialize() {
			panel = new RelicPanelElement(this);
			Append(panel);
		}

		public static int[] Relics => new[] {
			ModContent.ItemType<OathboundBlade>(), ModContent.ItemType<HorizonBow>(), ModContent.ItemType<FirstCodex>(), ModContent.ItemType<ShrineBell>(),
			ModContent.ItemType<SkyrendHalberd>(), ModContent.ItemType<ThunderclapRevolver>(), ModContent.ItemType<AuroraScepter>(), ModContent.ItemType<VerdictLash>(),
		};

		public int FirstCarried() {
			RelicPlayer rp = Main.LocalPlayer.GetModPlayer<RelicPlayer>();
			foreach (int t in Relics) {
				if (rp.Find(t) != null) return t;
			}
			return Relics[0];
		}
	}

	/// <summary>Draws and handles the whole panel (tabs, header, grid, close button). Drag it by the header.</summary>
	public class RelicPanelElement : UIElement
	{
		const int Cols = 8, Rows = 5, Slot = 48, Pad = 14, Header = 128;
		readonly RelicPanelState owner;
		bool dragging;
		Vector2 dragOffset;

		static readonly Color Back = new Color(30, 24, 40, 235), Edge = new Color(255, 205, 110), Lit = new Color(255, 215, 130), Dim = new Color(70, 64, 80);

		public RelicPanelElement(RelicPanelState owner) {
			this.owner = owner;
			Width.Set(Cols * Slot + Pad * 2, 0f);
			Height.Set(Header + Rows * Slot + Pad * 2, 0f);
			Left.Set(-(Cols * Slot + Pad * 2) / 2f, 0.5f);
			Top.Set(-(Header + Rows * Slot + Pad * 2) / 2f, 0.45f);
		}

		Rectangle Box => GetDimensions().ToRectangle();
		Rectangle Close => new Rectangle(Box.Right - 30, Box.Y + 8, 22, 22);
		Rectangle Tab(int i) => new Rectangle(Box.X + Pad + i * 44, Box.Y + 8, 38, 38);
		Rectangle Cell(int i) => new Rectangle(Box.X + Pad + i % Cols * Slot, Box.Y + Header + Pad + i / Cols * Slot, Slot - 4, Slot - 4);

		RelicWeapon Current => Main.LocalPlayer.GetModPlayer<RelicPlayer>().Find(owner.relic);

		static bool NearAltar => Main.LocalPlayer.adjTile[ModContent.TileType<RelicAltar>()];

		public override void Update(GameTime gameTime) {
			base.Update(gameTime);
			if (ContainsPoint(Main.MouseScreen)) Main.LocalPlayer.mouseInterface = true;
			if (dragging) {
				Left.Set(Main.mouseX - dragOffset.X, 0f);
				Top.Set(Main.mouseY - dragOffset.Y, 0f);
				Recalculate();
			}
			if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape)) RelicPanelSystem.Hide();
		}

		public override void LeftMouseDown(UIMouseEvent evt) {
			base.LeftMouseDown(evt);
			Point m = Main.MouseScreen.ToPoint();
			if (Close.Contains(m)) {
				RelicPanelSystem.Hide();
				return;
			}
			for (int i = 0; i < RelicPanelState.Relics.Length; i++) {
				if (Tab(i).Contains(m)) {
					owner.relic = RelicPanelState.Relics[i];
					SoundEngine.PlaySound(SoundID.MenuTick);
					return;
				}
			}
			for (int i = 0; i < (int)Trophy.Count; i++) {
				if (Cell(i).Contains(m)) {
					TryInstall((Trophy)i);
					return;
				}
			}
			if (m.Y < Box.Y + Header) {
				dragging = true;
				dragOffset = Main.MouseScreen - Box.TopLeft();
				// Switch to absolute positioning for dragging.
				Left.Set(Box.X, 0f);
				Top.Set(Box.Y, 0f);
				HAlign = VAlign = 0f;
			}
		}

		public override void LeftMouseUp(UIMouseEvent evt) {
			base.LeftMouseUp(evt);
			dragging = false;
		}

		void TryInstall(Trophy t) {
			RelicWeapon r = Current;
			Item held = Main.mouseItem;
			if (r == null || r.Has(t) || held.IsAir || held.type != RelicTrophies.Item(t)) return;
			if (!NearAltar) {
				CombatText.NewText(Main.LocalPlayer.Hitbox, new Color(255, 140, 120), Language.GetTextValue("Mods.NotOriginal.Relic.NeedAltar"));
				return;
			}
			r.Install(t);
			if (--held.stack <= 0) held.TurnToAir();
			SoundEngine.PlaySound(SoundID.Item37, Main.LocalPlayer.Center);
			SoundEngine.PlaySound(SoundID.Item4 with { Pitch = 0.3f }, Main.LocalPlayer.Center);
			for (int i = 0; i < 30; i++) Dust.NewDustPerfect(Main.LocalPlayer.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(6f, 6f), 0, default, 1.6f).noGravity = true;
		}

		protected override void DrawSelf(SpriteBatch sb) {
			Rectangle box = Box;
			Point m = Main.MouseScreen.ToPoint();
			RelicWeapon r = Current;
			Fill(sb, box, Back);
			Border(sb, box, Edge, 2);

			// Tabs: the eight relics (dim if you don't carry it).
			RelicPlayer rp = Main.LocalPlayer.GetModPlayer<RelicPlayer>();
			for (int i = 0; i < RelicPanelState.Relics.Length; i++) {
				int type = RelicPanelState.Relics[i];
				bool carried = rp.Find(type) != null, active = type == owner.relic;
				Rectangle tab = Tab(i);
				Fill(sb, tab, active ? new Color(90, 70, 40) : new Color(45, 38, 56));
				Border(sb, tab, active ? Edge : new Color(110, 100, 120), 1);
				Icon(sb, type, tab, carried ? Color.White : new Color(80, 80, 80));
				if (tab.Contains(m)) Main.hoverItemName = Lang.GetItemNameValue(type) + (carried ? "" : "\n" + Language.GetTextValue("Mods.NotOriginal.Relic.NotCarried"));
			}
			// Close button.
			Rectangle x = Close;
			Fill(sb, x, x.Contains(m) ? new Color(140, 60, 60) : new Color(70, 40, 50));
			Terraria.Utils.DrawBorderString(sb, "X", new Vector2(x.X + 6, x.Y + 2), Color.White, 0.9f);

			// Header text: one line per row (name, trophies installed, bonus, hint), each shrunk to fit the panel.
			float width = box.Width - Pad * 2;
			Vector2 at = new Vector2(box.X + Pad, box.Y + 52);
			if (r == null) {
				DrawFit(sb, Language.GetTextValue("Mods.NotOriginal.Relic.NotCarried"), at, new Color(200, 160, 160), 0.85f, width);
			}
			else {
				DrawFit(sb, Lang.GetItemNameValue(owner.relic), at, Lit, 1f, width);
				string stats = Language.GetTextValue("Mods.NotOriginal.Relic.Upgrades", r.Count, (int)Trophy.Count, r.BonusDamage, r.Count);
				int split = stats.IndexOf(" (");
				string count = split > 0 ? stats[..split] : stats;
				string bonus = split > 0 ? stats[(split + 2)..].TrimEnd(')') : "";
				DrawFit(sb, count, at + new Vector2(0f, 24f), new Color(220, 210, 190), 0.8f, width);
				if (bonus.Length > 0) DrawFit(sb, bonus, at + new Vector2(0f, 44f), new Color(200, 190, 170), 0.75f, width);
			}
			string hint = Language.GetTextValue(NearAltar ? "Mods.NotOriginal.Relic.HintAltar" : "Mods.NotOriginal.Relic.HintFar");
			DrawFit(sb, hint, new Vector2(box.X + Pad, box.Y + Header - 8), new Color(160, 150, 170), 0.7f, width);

			// Trophy grid.
			for (int i = 0; i < (int)Trophy.Count; i++) {
				Trophy t = (Trophy)i;
				Rectangle cell = Cell(i);
				bool has = r != null && r.Has(t), hover = cell.Contains(m);
				bool canInstall = r != null && !has && Main.mouseItem.type == RelicTrophies.Item(t);
				Fill(sb, cell, has ? new Color(80, 62, 30) : new Color(40, 34, 50));
				if (has) {
					float pulse = 0.6f + 0.4f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 3f + i * 0.4f);
					Border(sb, cell, Lit * pulse, 2);
				}
				else Border(sb, cell, canInstall ? new Color(140, 255, 150) : Dim, 1);
				Icon(sb, RelicTrophies.Item(t), cell, has ? Color.White : new Color(90, 90, 100));
				if (hover && r != null) Hover(r, t, has, canInstall);
			}
		}

		void Hover(RelicWeapon r, Trophy t, bool has, bool canInstall) {
			string name = Lang.GetItemNameValue(RelicTrophies.Item(t));
			string effect = Language.GetTextValue("Mods.NotOriginal.Relic." + r.Name + "." + t);
			string state = has ? Language.GetTextValue("Mods.NotOriginal.Relic.Installed")
				: canInstall ? Language.GetTextValue(NearAltar ? "Mods.NotOriginal.Relic.ClickInstall" : "Mods.NotOriginal.Relic.NeedAltar")
				: Language.GetTextValue("Mods.NotOriginal.Relic.Missing", RelicTrophies.Power(t));
			Main.hoverItemName = name + "\n" + effect + "\n" + state;
		}

		static void Icon(SpriteBatch sb, int type, Rectangle cell, Color tint) {
			Main.instance.LoadItem(type);
			Texture2D tex = TextureAssets.Item[type].Value;
			Rectangle frame = Main.itemAnimations[type] != null ? Main.itemAnimations[type].GetFrame(tex) : tex.Frame();
			float scale = System.Math.Min(1f, (cell.Width - 8f) / System.Math.Max(frame.Width, frame.Height));
			sb.Draw(tex, cell.Center.ToVector2(), frame, tint, 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
		}

		/// <summary>Draws one line of text, shrinking it if it would be wider than <paramref name="maxWidth"/>.</summary>
		static void DrawFit(SpriteBatch sb, string text, Vector2 at, Color color, float scale, float maxWidth) {
			float w = FontAssets.MouseText.Value.MeasureString(text).X * scale;
			if (w > maxWidth) scale *= maxWidth / w;
			Terraria.Utils.DrawBorderString(sb, text, at, color, scale);
		}

		static void Fill(SpriteBatch sb, Rectangle r, Color c) => sb.Draw(TextureAssets.MagicPixel.Value, r, new Rectangle(0, 0, 1, 1), c);

		static void Border(SpriteBatch sb, Rectangle r, Color c, int w) {
			Fill(sb, new Rectangle(r.X, r.Y, r.Width, w), c);
			Fill(sb, new Rectangle(r.X, r.Bottom - w, r.Width, w), c);
			Fill(sb, new Rectangle(r.X, r.Y, w, r.Height), c);
			Fill(sb, new Rectangle(r.Right - w, r.Y, w, r.Height), c);
		}
	}
}
