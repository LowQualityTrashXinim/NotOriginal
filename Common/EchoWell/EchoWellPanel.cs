using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Common.EchoWell
{
	/// <summary>Draws and handles the Echo Well: a tab to pull on, and one with every weapon that can come out. Drag it by the top.</summary>
	public class EchoWellPanel : UIElement
	{
		const int W = 620, H = 516, Pad = 16, CardW = 108, CardH = 118, Cols = 18, Slot = 32;

		List<ElementalArm> results = new();
		int age;
		bool collection, dragging;
		Vector2 dragOffset;

		static readonly Color Back = new(22, 28, 40, 240), Edge = new(120, 210, 205), Soft = new(170, 185, 200);

		public EchoWellPanel() {
			Width.Set(W, 0f);
			Height.Set(H, 0f);
			Left.Set(-W / 2f, 0.5f);
			Top.Set(-H / 2f, 0.5f);
		}

		public void Reset() {
			results.Clear();
			age = 0;
			collection = dragging = false;
		}

		public static Color ColorOf(int stars) => stars switch { 5 => new Color(255, 196, 84), 4 => new Color(196, 130, 255), _ => new Color(110, 170, 235) };

		static string Text(string key, params object[] args) => Language.GetTextValue("Mods.NotOriginal.EchoWell." + key, args);
		static EchoPlayer Me => Main.LocalPlayer.GetModPlayer<EchoPlayer>();

		Rectangle Box => GetDimensions().ToRectangle();
		Rectangle Close => new(Box.Right - 32, Box.Y + 10, 22, 22);
		Rectangle Tab(int i) => new(Box.X + Pad + i * 118, Box.Y + 10, 110, 26);
		Rectangle Button(int i) => new(Box.X + W / 2 - 170 + i * 176, Box.Bottom - 52, 164, 36);
		Rectangle Card(int i, int count) {
			int row = i / 5, inRow = Math.Min(5, count - row * 5), rows = (count + 4) / 5;
			int left = Box.X + W / 2 - (inRow * (CardW + 8) - 8) / 2;
			int top = Box.Y + 92 + (2 * (CardH + 8) - rows * (CardH + 8)) / 2;
			return new Rectangle(left + i % 5 * (CardW + 8), top + row * (CardH + 8), CardW, CardH);
		}

		/// <summary>How many the second button pulls.</summary>
		static int Many => Math.Clamp(Me.Gems, 2, 10);
		int Shown(int i) => age - 14 - i * 9;
		bool Revealing => results.Count > 0 && Shown(results.Count - 1) < 0;

		public override void Update(GameTime gameTime) {
			base.Update(gameTime);
			if (ContainsPoint(Main.MouseScreen)) Main.LocalPlayer.mouseInterface = true;
			if (dragging) {
				Left.Set(Main.mouseX - dragOffset.X, 0f);
				Top.Set(Main.mouseY - dragOffset.Y, 0f);
				Recalculate();
			}
			if (Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Escape)) EchoWellSystem.Hide();
			if (results.Count == 0) return;
			age++;
			for (int i = 0; i < results.Count; i++) if (Shown(i) == 0) SoundEngine.PlaySound(results[i].Stars switch { 5 => SoundID.Item29, 4 => SoundID.Item4 with { Volume = 0.6f }, _ => SoundID.MenuTick });
		}

		public override void LeftMouseDown(UIMouseEvent evt) {
			base.LeftMouseDown(evt);
			Point m = Main.MouseScreen.ToPoint();
			if (Close.Contains(m)) {
				EchoWellSystem.Hide();
				return;
			}
			for (int i = 0; i < 2; i++) {
				if (!Tab(i).Contains(m)) continue;
				collection = i == 1;
				SoundEngine.PlaySound(SoundID.MenuTick);
				return;
			}
			if (!collection) {
				// A click while cards are turning over shows them all.
				if (Revealing) {
					age = 14 + results.Count * 9;
					if (results.Any(r => r.Stars == 5)) SoundEngine.PlaySound(SoundID.Item29);
					return;
				}
				for (int i = 0; i < 2; i++) {
					if (!Button(i).Contains(m)) continue;
					Pull(i == 0 ? 1 : Many);
					return;
				}
			}
			if (m.Y >= Box.Y + 44) return;
			dragging = true;
			dragOffset = Main.MouseScreen - Box.TopLeft();
			Left.Set(Box.X, 0f);
			Top.Set(Box.Y, 0f);
		}

		public override void LeftMouseUp(UIMouseEvent evt) {
			base.LeftMouseUp(evt);
			dragging = false;
		}

		void Pull(int count) {
			if (!EchoWellSystem.Unlocked || Me.Gems < count) {
				SoundEngine.PlaySound(SoundID.MenuClose);
				return;
			}
			results = Me.Pull(count);
			age = 0;
			SoundEngine.PlaySound(SoundID.Item92 with { Volume = 0.5f });
		}

		protected override void DrawSelf(SpriteBatch sb) {
			Rectangle box = Box;
			Point m = Main.MouseScreen.ToPoint();
			Fill(sb, box, Back);
			Border(sb, box, Edge, 2);
			for (int i = 0; i < 2; i++) {
				bool active = collection == (i == 1);
				Fill(sb, Tab(i), active ? new Color(44, 84, 92) : new Color(34, 42, 58));
				Border(sb, Tab(i), active ? Edge : new Color(80, 95, 115), 1);
				Center(sb, Text(i == 0 ? "TabPull" : "TabAll"), Tab(i), Color.White, 0.85f);
			}
			Fill(sb, Close, Close.Contains(m) ? new Color(140, 60, 60) : new Color(70, 40, 50));
			Center(sb, "X", Close, Color.White, 0.9f);

			int gem = ModContent.ItemType<PrimalGem>();
			Rectangle purse = new(box.Right - 130, box.Y + 8, 28, 28);
			Icon(sb, gem, purse, Color.White);
			Terraria.Utils.DrawBorderString(sb, Me.Gems.ToString(), new Vector2(purse.Right + 4, purse.Y + 4), Color.White, 0.95f);
			if (purse.Contains(m)) Main.hoverItemName = Lang.GetItemNameValue(gem);

			if (collection) DrawAll(sb, m);
			else DrawPulls(sb, m);
		}

		void DrawPulls(SpriteBatch sb, Point m) {
			Rectangle box = Box;
			if (!EchoWellSystem.Unlocked) {
				Center(sb, Text("Locked", EchoWellSystem.BossesNeeded, EchoWellSystem.BossesBeaten), new Rectangle(box.X, box.Y + 150, W, 60), Soft, 1f);
				return;
			}
			Center(sb, Text("Odds"), new Rectangle(box.X, box.Y + 44, W, 20), Soft, 0.8f);
			Center(sb, Text("Pity", Me.UntilFour, Me.UntilFive), new Rectangle(box.X, box.Y + 64, W, 20), Edge, 0.85f);
			if (results.Count == 0) Center(sb, Text("Empty"), new Rectangle(box.X, box.Y + 190, W, 30), Soft * 0.8f, 0.9f);
			for (int i = 0; i < results.Count; i++) DrawCard(sb, i, m);
			for (int i = 0; i < 2; i++) {
				Rectangle b = Button(i);
				int count = i == 0 ? 1 : Many;
				bool can = Me.Gems >= count && !Revealing;
				Fill(sb, b, !can ? new Color(40, 44, 54) : b.Contains(m) ? new Color(60, 130, 135) : new Color(42, 92, 100));
				Border(sb, b, can ? Edge : new Color(80, 85, 95), 1);
				Center(sb, Text(count == 1 ? "PullOne" : "PullMany", count), b, can ? Color.White : new Color(140, 140, 150), 0.95f);
			}
		}

		void DrawCard(SpriteBatch sb, int i, Point m) {
			ElementalArm arm = results[i];
			Rectangle c = Card(i, results.Count);
			int t = Shown(i);
			Color star = ColorOf(arm.Stars);
			if (t < 0) {
				// Face down. The edge already hints at what is under it.
				float hint = MathHelper.Clamp((t + 14) / 14f, 0f, 1f);
				Fill(sb, c, new Color(30, 40, 56));
				Border(sb, c, Color.Lerp(new Color(70, 84, 104), star, hint), 2);
				Icon(sb, ModContent.ItemType<PrimalGem>(), c, Color.White * 0.35f);
				return;
			}
			// Turns over: grows from a thin line to its full width.
			float open = Math.Min(1f, (t + 1) / 8f);
			Rectangle face = new(c.Center.X - (int)(c.Width * open / 2f), c.Y, (int)(c.Width * open), c.Height);
			float flash = Math.Max(0f, 1f - t / 30f);
			Fill(sb, face, Color.Lerp(new Color(star.R / 4, star.G / 4, star.B / 4), Color.White, flash * 0.6f));
			for (int k = 0; k < 4; k++) Fill(sb, new Rectangle(face.X, face.Bottom - 26 - k * 12, face.Width, 12), star * (0.22f - k * 0.05f));
			Border(sb, face, arm.Stars == 5 ? star * (0.75f + 0.25f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f + i)) : star, 2);
			if (open < 1f) return;
			Icon(sb, arm.Type, new Rectangle(c.X + 8, c.Y + 8, c.Width - 16, c.Height - 52), Color.White);
			Stars(sb, new Vector2(c.Center.X, c.Bottom - 34), arm.Stars, star);
			Fit(sb, arm.DisplayName.Value, new Rectangle(c.X + 4, c.Bottom - 24, c.Width - 8, 18), Color.White, 0.75f);
			if (c.Contains(m)) Hover(arm);
		}

		void DrawAll(SpriteBatch sb, Point m) {
			Rectangle box = Box;
			int y = box.Y + 48;
			foreach (int stars in new[] { 5, 4, 3 }) {
				List<ElementalArm> pool = EchoPlayer.Pools[stars];
				Terraria.Utils.DrawBorderString(sb, Text("Group", stars, pool.Count(a => Me.found.Contains(a.Name)), pool.Count), new Vector2(box.X + Pad, y), ColorOf(stars), 0.8f);
				y += 20;
				for (int i = 0; i < pool.Count; i++) {
					ElementalArm arm = pool[i];
					bool has = Me.found.Contains(arm.Name);
					Rectangle cell = new(box.X + Pad + i % Cols * Slot, y + i / Cols * CellH, Slot - 3, CellH - 3);
					Fill(sb, cell, has ? new Color(ColorOf(stars).R / 4, ColorOf(stars).G / 4, ColorOf(stars).B / 4) : new Color(30, 34, 44));
					if (has) Border(sb, cell, ColorOf(stars) * 0.8f, 1);
					Icon(sb, arm.Type, cell, has ? Color.White : new Color(14, 16, 22));
					if (cell.Contains(m)) Hover(arm);
				}
				y += (pool.Count + Cols - 1) / Cols * CellH + 6;
			}
		}

		const int CellH = 27;

		/// <summary>The item's whole tooltip.</summary>
		static void Hover(ElementalArm arm) {
			Item item = ContentSamples.ItemsByType[arm.Type];
			Main.HoverItem = item.Clone();
			Main.hoverItemName = item.Name;
		}

		// ------------------------------------------------------------------ drawing helpers

		static void Icon(SpriteBatch sb, int type, Rectangle cell, Color tint) {
			Main.instance.LoadItem(type);
			Texture2D tex = TextureAssets.Item[type].Value;
			float scale = Math.Min(1.5f, Math.Min((cell.Width - 4f) / tex.Width, (cell.Height - 4f) / tex.Height));
			sb.Draw(tex, cell.Center.ToVector2(), null, tint, 0f, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
		}

		/// <summary>Small diamonds: the game's font has no star.</summary>
		static void Stars(SpriteBatch sb, Vector2 center, int count, Color color) {
			for (int i = 0; i < count; i++) {
				Vector2 at = center + new Vector2((i - (count - 1) / 2f) * 12f, 0f);
				sb.Draw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 1, 1), color, MathHelper.PiOver4, new Vector2(0.5f), 6f, SpriteEffects.None, 0f);
			}
		}

		static void Center(SpriteBatch sb, string text, Rectangle r, Color color, float scale) {
			Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * scale;
			if (size.X > r.Width - 8) {
				scale *= (r.Width - 8) / size.X;
				size = FontAssets.MouseText.Value.MeasureString(text) * scale;
			}
			Terraria.Utils.DrawBorderString(sb, text, new Vector2(r.Center.X - size.X / 2f, r.Center.Y - size.Y / 2f + 4f * scale), color, scale);
		}

		static void Fit(SpriteBatch sb, string text, Rectangle r, Color color, float scale) => Center(sb, text, new Rectangle(r.X - 4, r.Y, r.Width + 8, r.Height), color, scale);

		static void Fill(SpriteBatch sb, Rectangle r, Color c) => sb.Draw(TextureAssets.MagicPixel.Value, r, new Rectangle(0, 0, 1, 1), c);

		static void Border(SpriteBatch sb, Rectangle r, Color c, int w) {
			Fill(sb, new Rectangle(r.X, r.Y, r.Width, w), c);
			Fill(sb, new Rectangle(r.X, r.Bottom - w, r.Width, w), c);
			Fill(sb, new Rectangle(r.X, r.Y, w, r.Height), c);
			Fill(sb, new Rectangle(r.Right - w, r.Y, w, r.Height), c);
		}
	}
}
