using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Elements;

namespace NotOriginal.Common.Effects
{
	/// <summary>How the rings of a shot are laid out.</summary>
	public enum Rings
	{
		None,
		/// <summary>A single ring.</summary>
		One,
		/// <summary>Two of the same size, one ahead of the other.</summary>
		Two,
		/// <summary>Three that get smaller towards the target.</summary>
		Cone,
		/// <summary>Three that get larger towards the target.</summary>
		Horn,
		/// <summary>They start small and open up, the one at the back the most.</summary>
		Opening,
		/// <summary>Three from the same place, each faster than the last.</summary>
		Chase,
		/// <summary>Two tilted against each other.</summary>
		Crossed,
	}

	/// <summary>Where the streaks of a shot go.</summary>
	public enum Blast { None, Tail, Vee, Trident, Fan, Vents, Fork }

	/// <summary>
	/// Pictures drawn with dust: stars, rings and blasts. The formulas come from LowQualityTrashXinim's DustStar, Annihiliation and
	/// Sniper Rifle, with their numbers turned into parameters. <see cref="LookOf"/> gives every item its own combination, picked from
	/// its shape and name, so a weapon always looks the same and two weapons seldom do.
	/// </summary>
	public static class DustArt
	{
		/// <summary>An item's signature. curl bends the arms of its star, in radians at the tip.</summary>
		public readonly record struct Look(int Arms, float Turn, float Curl, bool Twin, Rings Rings, Blast Blast, bool Dark);

		static readonly Dictionary<int, Look> looks = new();
		static Asset<Texture2D> light, cross;
		static int alive, spent;
		static uint now;
		static readonly uint[] starred = new uint[Main.maxNPCs + 1];

		public static void Load() {
			light = ModContent.Request<Texture2D>("NotOriginal/Common/Effects/LightDust");
			cross = ModContent.Request<Texture2D>("NotOriginal/Common/Effects/CrossDust");
		}

		public static void Unload() {
			light = cross = null;
			looks.Clear();
		}

		// ------------------------------------------------------------------ who gets what

		/// <summary>Arms, turn and curl that suit a shape.</summary>
		static (int arms, float turn, float curl) StarOf(Motif m) => m switch {
			Motif.Flame => (3, -MathHelper.PiOver2, 0.5f),
			Motif.Frost => (6, MathHelper.PiOver2, 0f),
			Motif.Leaf => (5, 0f, 0.9f),
			Motif.Drop => (3, MathHelper.PiOver2, 0.4f),
			Motif.Bolt => (4, MathHelper.PiOver4, 0f),
			Motif.Star => (5, -MathHelper.PiOver2, 0f),
			Motif.Note => (2, -MathHelper.PiOver4, 0.7f),
			Motif.Ink => (3, 0.4f, 1f),
			Motif.Gear => (8, 0f, 0f),
			Motif.Bone => (4, MathHelper.PiOver4, 0f),
			Motif.Petal => (5, -MathHelper.PiOver2, 0.6f),
			Motif.Rune => (6, 0f, 0f),
			Motif.Blood => (3, MathHelper.PiOver2, 0f),
			// Never curl four arms: that turns into a symbol nobody wants to see.
			Motif.Shadow => (5, 0.3f, 1.1f),
			Motif.Coin => (8, 0.2f, 0f),
			Motif.Sand => (2, 0f, 0.5f),
			Motif.Gust => (3, 0f, 1.3f),
			Motif.Feather => (2, -0.6f, 0.9f),
			Motif.Bubble => (6, 0.3f, 0.3f),
			Motif.Thorn => (7, 0f, 0.3f),
			Motif.Moon => (2, MathHelper.PiOver2, 1.2f),
			Motif.Heart => (2, -MathHelper.PiOver2, 1f),
			_ => (4, 0f, 0f),
		};

		static bool IsDark(Motif m) => m is Motif.Shadow or Motif.Ink or Motif.Blood;

		static Look LookOf(Motif m) {
			(int arms, float turn, float curl) = StarOf(m);
			return new Look(arms, turn, curl, false, Rings.One, Blast.None, IsDark(m));
		}

		public static Look LookOf(int type, Motif m) {
			// Below 0 it is a buff.
			ModItem item = type > 0 ? ItemLoader.GetItem(type) : null;
			if (item == null) return LookOf(m);
			if (looks.TryGetValue(type, out Look known)) return known;
			// Its own shape, not the one of whatever it shot.
			m = item is ElementalArm { Element: not Element.None } arm ? Palette.Of(arm.Element) : Palette.ShapeOf(type);
			// By name, because item numbers change when mods do.
			uint h = 17;
			foreach (char c in item.Name) h = h * 31 + c;
			h ^= h >> 13;
			(int arms, float turn, float curl) = StarOf(m);
			if (h % 2 == 0) curl = -curl;
			Item i = ContentSamples.ItemsByType[type];
			bool heavy = i.useTime >= 38;
			Blast[] fits = i.useAmmo == AmmoID.Arrow ? new[] { Blast.None, Blast.Vents, Blast.Vee }
				: i.CountsAsClass(DamageClass.Magic) ? new[] { Blast.None, Blast.Fork, Blast.Vents, Blast.Trident }
				: heavy ? new[] { Blast.Fan, Blast.Trident, Blast.Vee, Blast.Vents }
				: new[] { Blast.None, Blast.Tail, Blast.Fork, Blast.Vee };
			return looks[type] = new Look(arms, turn, curl, h / 2 % 3 == 0, (Rings)(1 + h / 6 % 7), fits[h / 42 % (uint)fits.Length], IsDark(m));
		}

		// ------------------------------------------------------------------ limits

		static bool On => Fx.Strength > 0f && (VisualConfig.Instance?.Dust ?? true);

		/// <summary>
		/// How many of these there is room for. Terraria starts dropping dust at 3000, everyone's together, so this mod's stays well below:
		/// fewer from 900 on, none from 1800, and at most 700 in one tick.
		/// </summary>
		static int Room(float wanted) {
			float share = Math.Min(1f, Fx.Strength) * MathHelper.Clamp((1800 - alive) / 900f, 0f, 1f);
			int n = Math.Min((int)(wanted * share + 0.5f), 700 - spent);
			if (n <= 0) return 0;
			spent += n;
			alive += n;
			return n;
		}

		public static void Tick() {
			now++;
			spent = 0;
		}

		// ------------------------------------------------------------------ the pieces

		static float Rand(float a, float b) => Main.rand.NextFloat(a, b);

		static void Light(Vector2 at, Vector2 vel, Color color, float scale, float grow = 0f) {
			Dust d = Dust.NewDustPerfect(at, ModContent.DustType<LightDust>(), vel, 0, Color.Lerp(color, Color.White, Main.rand.NextFloat(0.3f)), scale);
			d.velocity = vel;
			d.noGravity = true;
			d.fadeIn = grow;
		}

		static void Cross(Vector2 at, Vector2 vel, Color color, float scale, int shrink) {
			Dust d = Dust.NewDustPerfect(at, ModContent.DustType<CrossDust>(), vel, shrink, Main.rand.NextBool(3) ? Color.Black : color, scale);
			d.velocity = vel;
			d.noGravity = true;
			d.fadeIn = 0f;
			d.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
		}

		/// <summary>A star. Dust near its middle is large and slow, at the tips small and fast. each: dust per arm.</summary>
		static void Star(Vector2 at, float reach, int each, float size, Color color, int arms, float turn, float curl) {
			int n = Room(arms * each) / arms;
			// Drag stops dust after about 12.5 times its speed, and it is gone a little before that.
			float speed = reach / 8.5f;
			for (int a = 0; a < arms; a++) {
				float dir = turn + MathHelper.TwoPi * a / arms;
				for (int i = 0; i < n; i++) {
					// Evenly spaced: with this little dust, random gaps would tear the arms apart.
					float tip = (i + Main.rand.NextFloat(0.5f)) / n, scale = MathHelper.Lerp(1.05f, 0.45f, tip) * size;
					Light(at, (dir + curl * tip).ToRotationVector2() * speed * tip * Rand(0.95f, 1.05f), color, scale, scale + 0.15f);
				}
			}
		}

		static void Star(Vector2 at, float reach, int each, float size, Color color, in Look look, float turn = 0f) {
			Star(at, reach, each, size, color, look.Arms, look.Turn + turn, look.Curl);
			// A smaller one between the arms.
			if (look.Twin) Star(at, reach * 0.55f, Math.Max(2, each / 2), size * 0.85f, color, look.Arms, look.Turn + turn + MathHelper.Pi / look.Arms, look.Curl);
		}

		/// <summary>A ring seen from the side, around a line in direction "face". flat: 0 is a line, 1 a circle. open: how fast it grows.</summary>
		static void Ring(Vector2 at, float face, float radius, float flat, Vector2 drift, float open, int n, float size, Color color, bool dark, bool hold = false) {
			n = Room(n);
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < n; i++) {
				float a = start + MathHelper.TwoPi * i / n;
				Vector2 edge = new Vector2((float)Math.Cos(a) * flat, (float)Math.Sin(a)).RotatedBy(face);
				if (dark) Cross(at + edge * radius, drift + edge * open, color, Rand(0.95f, 1.15f) * size, hold ? 14 : 34);
				else Light(at + edge * radius, drift + edge * open, color, size * Rand(0.8f, 1f), size * (hold ? 1.35f : 1.12f));
			}
		}

		/// <summary>A streak of dust that shoots away from a point.</summary>
		static void Arm(Vector2 at, float dir, float speed, int n, float size, Color color) {
			n = Room(n);
			Vector2 to = dir.ToRotationVector2(), side = to.RotatedBy(MathHelper.PiOver2);
			for (int i = 0; i < n; i++) {
				Vector2 off = new(speed * 0.7f * ((i + Main.rand.NextFloat()) / n * 2f - 1f), Rand(-0.9f, 0.9f));
				Light(at, to * (speed + off.X) + side * off.Y, color, Rand(0.7f, 1.05f) * size, 1.2f * size);
			}
		}

		// ------------------------------------------------------------------ shots

		static void Shape(Rings kind, Vector2 at, Vector2 dir, float r, int n, float size, Color color, bool dark, bool hold) {
			float f = dir.ToRotation();
			switch (kind) {
				case Rings.One:
					Ring(at, f, r * 0.7f, 0.3f, dir * 1.6f, r * 0.03f, n, size, color, dark, hold);
					break;
				case Rings.Two:
					Ring(at - dir * r * 0.3f, f, r * 0.75f, 0.25f, dir * 1.2f, 0f, n, size, color, dark, hold);
					Ring(at + dir * r * 0.5f, f, r * 0.75f, 0.25f, dir * 2.4f, 0f, n, size, color, dark, hold);
					break;
				case Rings.Cone:
				case Rings.Horn:
					for (int i = 0; i < 3; i++) {
						float w = kind == Rings.Cone ? 1f - 0.32f * i : 0.36f + 0.32f * i;
						Ring(at + dir * r * (i * 0.6f - 0.5f), f, r * w, 0.15f, dir * (0.5f + i * 0.7f), 0f, (int)(n * (0.4f + 0.6f * w)), size, color, dark, hold);
					}
					break;
				case Rings.Opening:
					for (int i = 0; i < 3; i++) Ring(at + dir * r * 0.3f * i, f, r * 0.15f, 0.35f, dir * (0.6f + i * 1.5f), r * (0.1f - 0.032f * i), (int)(n * (1f - 0.25f * i)), size, color, dark, hold);
					break;
				case Rings.Chase:
					for (int i = 0; i < 3; i++) Ring(at, f, r * (0.7f - 0.15f * i), 0.28f, dir * r * (0.02f + 0.055f * i), 0f, (int)(n * (0.9f - 0.15f * i)), size, color, dark, hold);
					break;
				case Rings.Crossed:
					Ring(at, f + 0.5f, r * 0.8f, 0.22f, dir * 1.6f, r * 0.02f, n, size, color, dark, hold);
					Ring(at, f - 0.5f, r * 0.8f, 0.22f, dir * 1.6f, r * 0.02f, n, size, color, dark, hold);
					break;
			}
		}

		static void Shape(Blast kind, Vector2 at, Vector2 dir, float speed, int n, float size, Color color) {
			float f = dir.ToRotation(), back = f + MathHelper.Pi;
			void Pair(float degrees, float s, int each) {
				float a = MathHelper.ToRadians(degrees);
				Arm(at, back + a, s, each, size, color);
				Arm(at, back - a, s, each, size, color);
			}
			switch (kind) {
				case Blast.Tail:
					Arm(at, back, speed, n, size, color);
					break;
				case Blast.Vee:
					Pair(20f, speed, n);
					break;
				case Blast.Trident:
					Arm(at, back, speed * 1.1f, n, size, color);
					Pair(26f, speed * 0.75f, n * 2 / 3);
					break;
				case Blast.Fan:
					Pair(20f, speed, n);
					Pair(10f, speed * 0.72f, n * 2 / 3);
					Pair(30f, speed * 0.52f, n / 3);
					break;
				case Blast.Vents:
					Pair(80f, speed * 0.55f, n * 2 / 3);
					break;
				case Blast.Fork:
					Pair(166f, speed * 0.6f, n * 2 / 3);
					break;
			}
		}

		/// <summary>
		/// A weapon of the mod fires. Fast ones get one small ring on every third shot, slow ones the whole picture, and a right-click
		/// counts as slow.
		/// </summary>
		public static void Shot(Vector2 at, Vector2 dir, Item held, bool alt, int shots, Color color, Motif motif) {
			if (!On) return;
			Look look = LookOf(held.type, motif);
			float use = Math.Max(held.useTime, held.useAnimation * 0.6f), grow = 0.9f + 0.03f * Math.Clamp(held.rare, 0, 10);
			if (use < 16f && !alt) {
				if (shots % 3 == 0) Ring(at, dir.ToRotation(), 9f * grow, 0.35f, dir * 2f, 0.5f, 12, 0.55f, color, look.Dark);
				return;
			}
			if (use < 38f && !alt) {
				Shape(look.Rings is Rings.Cone or Rings.Horn or Rings.Opening or Rings.Chase && shots % 2 == 1 ? Rings.One : look.Rings, at, dir, 20f * grow, 15, 0.65f, color, look.Dark, false);
				if (shots % 2 == 0) Shape(look.Blast, at, dir, 10f * grow, 12, 0.7f, color);
				return;
			}
			Shape(look.Rings, at, dir, 42f * grow, 34, 0.95f, color, look.Dark, true);
			Shape(look.Blast == Blast.None ? Blast.Tail : look.Blast, at, dir, 19f * grow, 46, 0.95f, color);
			Star(at, 40f, 7, 0.8f, color, look, dir.ToRotation());
		}

		/// <summary>A ring that a heavy shot leaves behind in the air.</summary>
		public static void Wake(Vector2 at, Vector2 dir, int step, Color color, Motif motif) {
			if (On) Ring(at, dir.ToRotation(), 20f - 4f * step, 0.3f, dir, 0.8f, 18 - 3 * step, 0.7f, color, IsDark(motif));
		}

		// ------------------------------------------------------------------ hits

		/// <summary>A small star, a larger one for a critical hit, and a ring on top for a kill. One enemy shows at most eight a second.</summary>
		public static void Hit(Vector2 at, Vector2 dir, NPC target, int item, Color color, Motif motif, bool crit) {
			if (!On) return;
			bool kill = target.life <= 0, heavy = item > 0 && ContentSamples.ItemsByType[item] is { damage: > 0 } i && Math.Max(i.useTime, i.useAnimation) >= 36;
			ref uint last = ref starred[Math.Clamp(target.whoAmI, 0, Main.maxNPCs)];
			if (!kill && last != 0 && now - last < (crit ? 4u : 8u)) return;
			last = Math.Max(1u, now);
			Look look = LookOf(item, motif);
			float face = dir.ToRotation();
			if (kill) {
				float r = MathHelper.Clamp(Math.Max(target.width, target.height) * 0.8f, 34f, 110f);
				Star(target.Center, r * 1.5f, 9, 0.95f, color, look);
				Ring(target.Center, 0f, r * 0.3f, 1f, Vector2.Zero, r * 0.07f, 26, 0.75f, color, look.Dark);
			}
			else if (crit || heavy) {
				Star(at, crit && heavy ? 66f : 52f, 8, 0.85f, color, look, face);
				Ring(at, face, 8f, 0.35f, dir * 2f, 1.8f, 16, 0.6f, color, look.Dark);
			}
			else Star(at, 30f, 4, 0.75f, color, look.Arms, face + look.Turn, look.Curl);
		}

		/// <summary>Two stars for a reaction, one for each element. blessed: moonlit or starlit.</summary>
		public static void React(Vector2 at, Color color, Color was, Motif from, bool blessed) {
			if (!On) return;
			Look look = LookOf(from);
			Star(at, 62f, 8, 0.9f, was, look.Arms, look.Turn, look.Curl);
			Star(at, 40f, 6, 0.8f, color, look.Arms, look.Turn + MathHelper.Pi / look.Arms, -look.Curl);
			if (blessed) Ring(at, 0f, 14f, 1f, Vector2.Zero, 4.5f, 34, 0.8f, color, false);
		}

		/// <summary>The arms of a large area blast end where its damage does.</summary>
		public static void Area(Vector2 at, float radius, Color color, Motif motif) {
			if (!On || radius < 90f) return;
			Look look = LookOf(motif);
			Star(at, radius, 10, 1.1f, color, look.Arms, look.Turn + Main.rand.NextFloat(0.4f), look.Curl);
		}

		// ------------------------------------------------------------------ around the player

		/// <summary>An accessory, rune, empowerment or buff goes off: its star behind its picture.</summary>
		public static void Trigger(Vector2 at, int item, Color color, Motif motif) {
			if (!On) return;
			Star(at, 40f, 5, 0.75f, color, LookOf(item, motif));
		}

		/// <summary>A skill, a held item or a spell card. big adds the full star and a second ring.</summary>
		public static void Cast(Player p, int item, Color color, Motif motif, bool big) {
			if (!On) return;
			Look look = LookOf(item, motif);
			Vector2 c = p.Center;
			if (!big) {
				// Three ways, so skills don't all look alike.
				if (look.Rings is Rings.One or Rings.Two or Rings.Opening) Ring(p.Bottom, MathHelper.PiOver2, 14f, 0.3f, Vector2.Zero, 4.5f, 30, 0.8f, color, look.Dark);
				else if (look.Rings is Rings.Cone or Rings.Horn) Rise(p, color, motif, 2);
				else {
					Ring(c, 0.5f, 34f, 0.25f, Vector2.Zero, 1.5f, 26, 0.75f, color, look.Dark);
					Ring(c, -0.5f, 34f, 0.25f, Vector2.Zero, 1.5f, 26, 0.75f, color, look.Dark);
				}
				return;
			}
			Star(c, 130f, 26, 1.15f, color, look);
			Ring(p.Bottom, MathHelper.PiOver2, 20f, 0.28f, Vector2.Zero, 8.5f, 54, 1f, color, look.Dark, true);
			Ring(c, 0f, 20f, 1f, Vector2.Zero, 6f, 44, 0.8f, color, false);
		}

		/// <summary>Flat rings that climb from the feet up: a drink, a finished armor set, something summoned.</summary>
		public static void Rise(Player p, Color color, Motif motif, int rings) {
			if (On) Climb(p.Bottom, 26f, rings, color, motif);
		}

		/// <summary>The same at a point, where something was summoned.</summary>
		public static void Portal(Vector2 at, float radius, Color color, Motif motif) {
			if (On) Climb(at + new Vector2(0f, radius * 0.5f), radius * 0.8f, 2, color, motif);
		}

		static void Climb(Vector2 at, float radius, int rings, Color color, Motif motif) {
			for (int i = 0; i < rings; i++) Ring(at, MathHelper.PiOver2, radius * (1f - 0.18f * i), 0.3f, new Vector2(0f, -1.2f - 2f * i), 0f, 24, 0.75f, color, IsDark(motif));
		}

		/// <summary>A shield or barrier breaks: its pieces fly out in eight directions.</summary>
		public static void Break(Player p, Color color) {
			if (!On) return;
			for (int i = 0; i < 8; i++) Arm(p.Center + (MathHelper.PiOver4 * i).ToRotationVector2() * 26f, MathHelper.PiOver4 * i, 5f, 7, 0.75f, color);
		}

		// ------------------------------------------------------------------ drawing

		/// <summary>Draws this mod's dust. Called with no SpriteBatch open, from <see cref="Fx.PostDrawTiles"/>.</summary>
		public static void Draw(SpriteBatch sb) {
			int dot = ModContent.DustType<LightDust>(), plus = ModContent.DustType<CrossDust>(), n = 0;
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			for (int i = 0; i < Main.maxDust; i++) {
				Dust d = Main.dust[i];
				if (!d.active || d.type != plus) continue;
				n++;
				bool black = d.color == Color.Black;
				Vector2 at = d.position - Main.screenPosition, step = d.velocity;
				int past = Math.Min(5, (int)d.fadeIn);
				// It slows by a tenth each tick, so where it was follows from its speed.
				for (int k = 0; k <= past; k++) {
					float left = 1f - k / 6f;
					sb.Draw(cross.Value, at, null, black ? Color.Black * (0.3f * left) : Fx.Light(d.color, 0.7f * left), d.rotation, new Vector2(5f), d.scale * left, SpriteEffects.None, 0f);
					at -= step;
					step /= 0.9f;
				}
			}
			for (int i = 0; i < Main.maxDust; i++) {
				Dust d = Main.dust[i];
				if (!d.active || d.type != dot) continue;
				n++;
				// Almost solid, or it would fade into a bright sky.
				Color c = d.color;
				c.A = 215;
				sb.Draw(light.Value, d.position - Main.screenPosition, new Rectangle(0, i % 3 * 10, 8, 8), c, d.rotation, new Vector2(4f), d.scale, SpriteEffects.None, 0f);
			}
			sb.End();
			alive = n;
		}
	}
}
