using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Effects
{
	/// <summary>
	/// The mod's effects: short-lived shapes made of light, drawn after enemies but before every projectile and player, so they can
	/// be large without ever hiding a hostile shot. Nothing here touches gameplay, and every call does nothing on a server or
	/// with the strength at 0.
	/// <para>Most items never call this. <see cref="FxProjectile"/>, <see cref="FxItem"/> and <see cref="FxPlayer"/> cover them by
	/// themselves, with colors and shapes from <see cref="Palette"/>.</para>
	/// </summary>
	[Autoload(Side = ModSide.Client)]
	public class Fx : ModSystem
	{
		enum Kind : byte { Glow, Ring, Wave, Circle, Flash, Streak, Motif, Icon, Buff }

		struct Particle
		{
			public Kind kind;
			public Motif motif;
			public Vector2 at, vel;
			/// <summary>Radius in pixels for glows, rings and circles, scale for the rest: at the start and at the end.</summary>
			public float from, to;
			public float rot, spin, drag, fall, alpha;
			public int time, life, id;
			/// <summary>Player it moves along with, or -1.</summary>
			public int with;
			public Color color;
		}

		const int Most = 1400;
		static readonly Particle[] all = new Particle[Most];
		static int count, bursts, impacts, iconRest;
		static uint tick;

		static Asset<Texture2D> glow, ring, wave, circle, flash, streak, line, motifs;

		public override void Load() {
			Asset<Texture2D> Get(string n) => ModContent.Request<Texture2D>("NotOriginal/Common/Effects/" + n);
			glow = Get("Glow");
			ring = Get("Ring");
			wave = Get("Wave");
			circle = Get("Circle");
			flash = Get("Flash");
			streak = Get("Streak");
			line = Get("Line");
			motifs = Get("Motifs");
			DustArt.Load();
		}

		public override void Unload() {
			glow = ring = wave = circle = flash = streak = line = motifs = null;
			count = 0;
			Palette.Clear();
			DustArt.Unload();
		}

		public override void ClearWorld() => count = 0;

		/// <summary>0 when effects are off.</summary>
		public static float Strength => Main.dedServ || Main.gameMenu || glow == null ? 0f : (VisualConfig.Instance?.Strength ?? 100) / 100f;

		static bool Seen(Vector2 at, float room = 300f) => at.X > Main.screenPosition.X - room && at.X < Main.screenPosition.X + Main.screenWidth + room && at.Y > Main.screenPosition.Y - room && at.Y < Main.screenPosition.Y + Main.screenHeight + room;

		static void Add(in Particle p) {
			if (count < Most) all[count++] = p;
		}

		// ------------------------------------------------------------------ the pieces

		static void Round(Kind kind, Vector2 at, float from, float to, int life, Color color, float alpha = 1f, float spin = 0f, int with = -1) =>
			Add(new Particle { kind = kind, at = at, from = from, to = to, life = life, color = color, alpha = alpha, rot = Main.rand.NextFloat(MathHelper.TwoPi), spin = spin, with = with });

		static void Shape(Motif motif, Vector2 at, Vector2 vel, float scale, int life, Color color, float alpha = 1f, float fall = 0f, int with = -1, float drag = 0.93f) =>
			Add(new Particle { kind = Kind.Motif, motif = motif, at = at, vel = vel, from = scale, to = scale * 0.35f, life = life, color = color, alpha = alpha, rot = Turns(motif) ? Main.rand.NextFloat(MathHelper.TwoPi) : Main.rand.NextFloat(-0.3f, 0.3f), spin = Turns(motif) ? Main.rand.NextFloat(-0.14f, 0.14f) : 0f, drag = drag, fall = fall, with = with });

		static bool Turns(Motif m) => m is not (Motif.Flame or Motif.Note or Motif.Heart or Motif.Drop or Motif.Blood or Motif.Bolt or Motif.Rune or Motif.Bubble);
		static float Falls(Motif m) => m switch { Motif.Flame or Motif.Bubble or Motif.Shadow or Motif.Heart or Motif.Rune => -0.04f, Motif.Drop or Motif.Blood or Motif.Sand or Motif.Coin or Motif.Bone or Motif.Gear or Motif.Gem or Motif.Ink => 0.14f, Motif.Leaf or Motif.Petal or Motif.Feather or Motif.Frost => 0.04f, _ => 0f };

		static void Dash(Vector2 at, Vector2 vel, float scale, int life, Color color, float alpha = 1f) =>
			Add(new Particle { kind = Kind.Streak, at = at, vel = vel, from = scale, to = scale * 0.5f, life = life, color = color, alpha = alpha, rot = vel.ToRotation(), drag = 0.88f });

		static Color Pale(Color c, float share = 0.5f) => Color.Lerp(c, Color.White, share);

		// ------------------------------------------------------------------ whole effects

		/// <summary>An area blast. The ring stops exactly at its reach, so you can see what it hits.</summary>
		public static void Burst(Vector2 at, float radius, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f || !Seen(at, radius)) return;
			// Many at once (chains, volleys) only get their rings.
			bool full = ++bursts <= 5;
			float size = MathHelper.Clamp(radius / 90f, 0.5f, 2.4f);
			int life = 16 + (int)(size * 5f);
			Round(Kind.Ring, at, radius * 0.25f, radius / 0.93f, life, color, 0.85f * s);
			Round(Kind.Glow, at, radius * 0.7f, radius * 1.15f, life - 4, color, 0.5f * s);
			if (!full) return;
			if (bursts <= 2) DustArt.Area(at, radius, color, motif);
			Round(Kind.Wave, at, radius * 0.1f, radius * 0.8f, life + 4, Pale(color, 0.3f), 0.45f * s, 0.05f);
			Add(new Particle { kind = Kind.Flash, at = at, from = 0.8f * size, to = 1.5f * size, life = 9, color = Pale(color, 0.7f), alpha = s, rot = Main.rand.NextFloat(MathHelper.TwoPi) });
			int n = (int)(MathHelper.Clamp(radius / 14f, 5f, 18f) * Math.Min(1f, s));
			for (int i = 0; i < n; i++) {
				Vector2 dir = (MathHelper.TwoPi * (i + Main.rand.NextFloat(0.6f)) / n).ToRotationVector2();
				// Drag 0.93: it comes to rest after about 14 times its speed.
				Shape(motif, at + dir * radius * 0.15f, dir * radius * Main.rand.NextFloat(0.045f, 0.07f), Main.rand.NextFloat(0.55f, 0.95f) * MathHelper.Clamp(size, 0.7f, 1.4f), Main.rand.Next(24, 40), Pale(color, Main.rand.NextFloat(0.5f)), s, Falls(motif));
			}
		}

		/// <summary>A hit. dir is where the blow was going.</summary>
		public static void Impact(Vector2 at, Vector2 dir, Color color, Motif motif, bool crit, NPC target = null, int item = 0) {
			float s = Strength;
			if (s <= 0f || !VisualConfig.Instance.Impacts || !Seen(at)) return;
			if (++impacts > 8) return;
			if (target != null) DustArt.Hit(at, dir, target, item, color, motif, crit);
			float a = dir.ToRotation(), size = crit ? 1.5f : 1f;
			Round(Kind.Glow, at, 14f * size, 34f * size, 10, color, 0.7f * s);
			Add(new Particle { kind = Kind.Flash, at = at, from = 0.45f * size, to = 0.75f * size, life = crit ? 12 : 8, color = Pale(color, 0.6f), alpha = s, rot = a });
			for (int i = 0; i < (crit ? 6 : 3); i++) Dash(at, (a + Main.rand.NextFloat(-0.7f, 0.7f)).ToRotationVector2() * Main.rand.NextFloat(5f, 10f) * size, Main.rand.NextFloat(0.25f, 0.45f), 14, Pale(color, 0.4f), s);
			for (int i = 0; i < (crit ? 4 : 2); i++) Shape(motif, at, (a + Main.rand.NextFloat(-1.2f, 1.2f)).ToRotationVector2() * Main.rand.NextFloat(2f, 5f), Main.rand.NextFloat(0.4f, 0.7f) * size, 26, color, s, Falls(motif));
			if (crit) Round(Kind.Ring, at, 6f, 46f, 14, Pale(color), 0.8f * s);
		}

		/// <summary>Something of yours ended in the air or on a wall.</summary>
		public static void Fizzle(Vector2 at, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f || !VisualConfig.Instance.Impacts || !Seen(at) || ++impacts > 8) return;
			Round(Kind.Glow, at, 10f, 26f, 10, color, 0.55f * s);
			for (int i = 0; i < 3; i++) Shape(motif, at, Main.rand.NextVector2Circular(3f, 3f), Main.rand.NextFloat(0.35f, 0.6f), 22, color, 0.9f * s, Falls(motif));
		}

		/// <summary>A shot leaves a weapon.</summary>
		public static void Muzzle(Vector2 at, Vector2 dir, Color color, Motif motif, bool magic) {
			float s = Strength;
			if (s <= 0f || !Seen(at)) return;
			float a = dir.ToRotation();
			Round(Kind.Glow, at, 12f, 30f, 8, color, 0.7f * s);
			Add(new Particle { kind = Kind.Flash, at = at, vel = dir, from = 0.5f, to = 0.8f, life = 7, color = Pale(color, 0.6f), alpha = s, rot = a, drag = 0.9f });
			if (magic) Round(Kind.Circle, at, 10f, 28f, 16, color, 0.8f * s, 0.06f);
			else for (int i = 0; i < 3; i++) Dash(at, (a + Main.rand.NextFloat(-0.35f, 0.35f)).ToRotationVector2() * Main.rand.NextFloat(5f, 9f), Main.rand.NextFloat(0.25f, 0.4f), 10, Pale(color, 0.4f), s);
			Shape(motif, at, dir * Main.rand.NextFloat(1f, 3f) + Main.rand.NextVector2Circular(1.5f, 1.5f), 0.5f, 22, color, s, Falls(motif));
		}

		/// <summary>A rune circle that opens around a player and moves along. big: bursts, spell cards and the like.</summary>
		public static void Cast(Player p, Color color, Motif motif, bool big, int item = 0) {
			float s = Strength;
			if (s <= 0f || !Seen(p.Center)) return;
			DustArt.Cast(p, item, color, motif, big);
			float r = big ? 110f : 62f;
			Round(Kind.Circle, p.Center, r * 0.4f, r, big ? 44 : 28, color, 0.9f * s, big ? 0.03f : 0.05f, p.whoAmI);
			Round(Kind.Ring, p.Center, r * 0.2f, r * (big ? 2f : 1.3f), big ? 26 : 18, Pale(color, 0.3f), 0.8f * s);
			Round(Kind.Glow, p.Center, r * 0.5f, r * 1.3f, big ? 26 : 16, color, 0.6f * s, 0f, p.whoAmI);
			int n = big ? 16 : 7;
			for (int i = 0; i < n; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / n).ToRotationVector2();
				Shape(motif, p.Center + dir * r * 0.5f, dir * (big ? 4f : 2.2f) - Vector2.UnitY * 0.6f, big ? 0.9f : 0.65f, big ? 44 : 30, Pale(color, Main.rand.NextFloat(0.4f)), s, Falls(motif));
			}
		}

		/// <summary>The same circle at a point: something was summoned here.</summary>
		public static void Arrive(Vector2 at, float radius, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f || !Seen(at)) return;
			DustArt.Portal(at, radius, color, motif);
			Round(Kind.Circle, at, radius * 0.3f, radius, 30, color, 0.9f * s, 0.05f);
			Round(Kind.Ring, at, radius * 0.2f, radius * 1.4f, 18, Pale(color, 0.3f), 0.7f * s);
			for (int i = 0; i < 6; i++) Shape(motif, at + Main.rand.NextVector2Circular(radius, radius) * 0.6f, -Vector2.UnitY * Main.rand.NextFloat(1f, 2.6f), 0.6f, 34, color, s);
		}

		/// <summary>Shapes that rise around a player: healing, mana, a potion.</summary>
		public static void Rise(Player p, Color color, Motif motif, int n) {
			float s = Strength;
			if (s <= 0f || !Seen(p.Center)) return;
			Round(Kind.Glow, p.Center, 24f, 60f, 20, color, 0.5f * s, 0f, p.whoAmI);
			for (int i = 0; i < n; i++) Shape(motif, p.Bottom + new Vector2(Main.rand.NextFloat(-22f, 22f), Main.rand.NextFloat(-30f, 0f)), -Vector2.UnitY * Main.rand.NextFloat(1f, 2.6f), Main.rand.NextFloat(0.5f, 0.8f), Main.rand.Next(30, 50), color, s, 0f, p.whoAmI, 0.98f);
		}

		/// <summary>One faint shape near a player, for what they wear.</summary>
		public static void Mote(Player p, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f) return;
			Shape(motif, p.Center + Main.rand.NextVector2Circular(26f, 30f), new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.3f, 0.9f)), Main.rand.NextFloat(0.4f, 0.6f), 46, color, 0.6f * s, 0f, p.whoAmI, 0.99f);
		}

		/// <summary>Something breaks around a player: a shield, a barrier.</summary>
		public static void Break(Player p, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f) return;
			DustArt.Break(p, color);
			Round(Kind.Ring, p.Center, 34f, 92f, 20, color, s);
			for (int i = 0; i < 12; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / 12f).ToRotationVector2();
				Shape(motif, p.Center + dir * 32f, dir * Main.rand.NextFloat(3f, 6f), 0.8f, 32, Pale(color, 0.3f), s, 0.1f);
			}
		}

		/// <summary>An elemental reaction: a ring of its own color and one of the element it used up. light: moonlit or starlit.</summary>
		public static void React(Vector2 at, Color color, Color was, Motif motif, Motif light) {
			float s = Strength;
			if (s <= 0f || !Seen(at) || ++bursts > 6) return;
			DustArt.React(at, color, was, motif, light != Motif.Spark);
			Round(Kind.Ring, at, 8f, 62f, 18, color, s);
			Round(Kind.Ring, at, 4f, 40f, 24, was, 0.8f * s);
			Round(Kind.Glow, at, 26f, 60f, 16, color, 0.6f * s);
			Add(new Particle { kind = Kind.Flash, at = at, from = 0.7f, to = 1.3f, life = 12, color = Pale(color, 0.6f), alpha = s, rot = Main.rand.NextFloat(MathHelper.TwoPi) });
			for (int i = 0; i < 6; i++) Shape(motif, at, Main.rand.NextVector2CircularEdge(5f, 5f), 0.7f, 30, i % 2 == 0 ? color : was, s, Falls(motif));
			if (light == Motif.Spark) return;
			Round(Kind.Circle, at, 20f, 74f, 36, color, 0.9f * s, 0.05f);
			for (int i = 0; i < 8; i++) Shape(light, at, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 5.5f, 0.85f, 40, Pale(color, 0.5f), s);
		}

		/// <summary>One shape left behind by something that flies.</summary>
		public static void Shed(Vector2 at, Vector2 vel, Color color, Motif motif) {
			float s = Strength;
			if (s > 0f && Seen(at, 0f)) Shape(motif, at + Main.rand.NextVector2Circular(5f, 5f), vel + Main.rand.NextVector2Circular(0.8f, 0.8f), Main.rand.NextFloat(0.35f, 0.55f), 26, color, 0.8f * s, Falls(motif) * 0.6f);
		}

		/// <summary>A line of light, for beams: what it looks like on top of its own core.</summary>
		public static void Ray(Vector2 from, Vector2 to, Color color, Motif motif) {
			float s = Strength;
			if (s <= 0f) return;
			foreach (Vector2 at in new[] { from, to }) {
				if (!Seen(at)) continue;
				Round(Kind.Glow, at, 12f, 34f, 12, color, 0.7f * s);
				Add(new Particle { kind = Kind.Flash, at = at, from = 0.4f, to = 0.75f, life = 10, color = Pale(color, 0.6f), alpha = s, rot = (to - from).ToRotation() });
			}
			int n = (int)MathHelper.Clamp(from.Distance(to) / 60f, 1f, 9f);
			for (int i = 0; i < n; i++) Shape(motif, Vector2.Lerp(from, to, Main.rand.NextFloat()), Main.rand.NextVector2Circular(1.4f, 1.4f), Main.rand.NextFloat(0.4f, 0.6f), 26, color, s, Falls(motif));
		}

		public static void Shake(Vector2 at, float power) {
			if (Strength <= 0f || !VisualConfig.Instance.Shake) return;
			Main.instance.CameraModifiers.Add(new PunchCameraModifier(at, Main.rand.NextVector2CircularEdge(1f, 1f), power, 7f, 12, 900f, "NotOriginalFx"));
		}

		// ------------------------------------------------------------------ "this item just did something"

		/// <summary>The item (or, below 0, the buff) whose effect is running right now. Shots made meanwhile are its work.</summary>
		public static int Source { get; private set; }

		/// <summary>Per item: when it last did something, and the first tick its picture may show again.</summary>
		static readonly uint[] lately = new uint[ushort.MaxValue + 1], again = new uint[ushort.MaxValue + 1];

		/// <summary>The item's picture pops up over the player, with a ring in its color. One that keeps going off shows every 3 seconds instead of each time.</summary>
		public static void Trigger(Player p, int id) {
			float s = Strength;
			if (s <= 0f || id == 0 || p.whoAmI != Main.myPlayer || !VisualConfig.Instance.Triggers) return;
			int slot = (ushort)(short)Math.Clamp(id, short.MinValue, short.MaxValue);
			bool busy = lately[slot] != 0 && tick - lately[slot] < 90;
			lately[slot] = tick;
			if (tick < again[slot] || iconRest > 24) return;
			again[slot] = tick + (busy ? 180u : 60u);
			// Several at once line up side by side.
			float side = iconRest <= 0 ? 0f : (iconRest / 8 % 2 == 0 ? 1f : -1f) * (14f + iconRest);
			iconRest += 8;
			Color c = id > 0 ? Palette.OfItem(id) : new Color(200, 220, 255);
			Vector2 at = new(side, -46f);
			Add(new Particle { kind = id > 0 ? Kind.Icon : Kind.Buff, id = Math.Abs(id), at = p.Center + at, vel = new Vector2(0f, -1.1f), from = 0.6f, to = 1f, life = 40, color = Color.White, alpha = Math.Min(1f, s), with = p.whoAmI, drag = 0.95f });
			DustArt.Trigger(p.Center + at, id, c, id > 0 ? Palette.ShapeOf(id) : Motif.Spark);
			Round(Kind.Ring, p.Center + at, 6f, 26f, 16, c, 0.8f * s, 0f, p.whoAmI);
			Round(Kind.Glow, p.Center + at, 12f, 26f, 30, c, 0.5f * s, 0f, p.whoAmI);
			Round(Kind.Ring, p.Center, 14f, 54f, 18, c, 0.45f * s, 0f, p.whoAmI);
		}

		/// <summary>Everything that happens until it is disposed counts as this item's work: <c>using (Fx.As(player, item)) ...</c></summary>
		public readonly ref struct Scope
		{
			readonly int before, id, life, mana, buffs, hurt, ails;
			readonly float barrier;
			readonly Player p;
			readonly NPC foe;

			internal Scope(Player player, int item, bool watch, NPC target) {
				before = Source;
				Source = id = item;
				p = watch && player.whoAmI == Main.myPlayer && Strength > 0f ? player : null;
				life = mana = buffs = hurt = ails = 0;
				foe = target;
				barrier = 0f;
				if (p == null) return;
				life = p.statLife;
				mana = p.statMana;
				buffs = Buffs(p);
				barrier = p.GetModPlayer<AegisPlayer>().barrier;
				if (foe == null) return;
				hurt = foe.life;
				ails = Ails(foe);
			}

			/// <summary>Which debuffs it has. Refreshing one is not news.</summary>
			static int Ails(NPC n) {
				int sum = 0;
				for (int i = 0; i < NPC.maxBuffs; i++) if (n.buffTime[i] > 0) sum += n.buffType[i] * 31 + 1;
				return sum;
			}

			static int Buffs(Player p) {
				int sum = 0;
				for (int i = 0; i < Player.MaxBuffs; i++) if (p.buffTime[i] > 0) sum += p.buffType[i] * 31 + p.buffTime[i];
				return sum;
			}

			// ref structs are disposed by "using" without the interface.
			public void Dispose() {
				Source = before;
				if (p == null) return;
				if (p.statLife > life || p.statMana > mana || p.GetModPlayer<AegisPlayer>().barrier > barrier || Buffs(p) != buffs || foe != null && (foe.life < hurt || Ails(foe) != ails)) Trigger(p, id);
			}
		}

		/// <summary>watch: also notice healing, mana, barrier and buffs, and damage or debuffs on the target, for hooks that only run when something happens.</summary>
		public static Scope As(Player p, int item, bool watch = false, NPC target = null) => new(p, item, watch, target);
		public static Scope As(Player p, object item, bool watch = false, NPC target = null) => new(p, item is ModItem m ? m.Type : item is ModBuff b ? -b.Type : 0, watch, target);

		// ------------------------------------------------------------------ running and drawing

		public override void PostUpdateEverything() {
			tick++;
			DustArt.Tick();
			bursts = impacts = 0;
			if (iconRest > 0) iconRest--;
			for (int i = 0; i < count; i++) {
				ref Particle p = ref all[i];
				if (++p.time >= p.life) {
					p = all[--count];
					i--;
					continue;
				}
				p.at += p.vel;
				if (p.with >= 0 && Main.player[p.with].active) p.at += Main.player[p.with].position - Main.player[p.with].oldPosition;
				if (p.drag > 0f) p.vel *= p.drag;
				p.vel.Y += p.fall;
				p.rot += p.spin;
			}
		}

		public override void PostDrawTiles() {
			if (Strength <= 0f) return;
			SpriteBatch sb = Main.spriteBatch;
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			foreach (Player p in Main.ActivePlayers) p.GetModPlayer<FxPlayer>().DrawBehind(sb);
			// One kind after the other: each has its own texture, and switching back and forth is what costs time.
			for (int i = 0; i < count; i++) if (all[i].kind == Kind.Motif) Halo(sb, all[i]);
			for (Kind k = Kind.Glow; k <= Kind.Buff; k++) for (int i = 0; i < count; i++) if (all[i].kind == k) Draw(sb, all[i]);
			sb.End();
			DustArt.Draw(sb);
		}

		static void Halo(SpriteBatch sb, in Particle p) {
			float t = p.time / (float)p.life;
			sb.Draw(glow.Value, p.at - Main.screenPosition, null, Light(p.color, 0.5f * p.alpha * (1f - t * t)), 0f, glow.Size() / 2f, MathHelper.Lerp(p.from, p.to, t) * 0.42f, SpriteEffects.None, 0f);
		}

		static void Draw(SpriteBatch sb, in Particle p) {
			float t = p.time / (float)p.life, ease = 1f - (1f - t) * (1f - t) * (1f - t);
			Vector2 at = p.at - Main.screenPosition;
			Color c = Light(p.color, p.alpha * (1f - t * t));
			switch (p.kind) {
				case Kind.Icon:
				case Kind.Buff: {
					Texture2D tex;
					if (p.kind == Kind.Icon) {
						Main.instance.LoadItem(p.id);
						tex = TextureAssets.Item[p.id].Value;
					}
					else tex = TextureAssets.Buff[p.id].Value;
					Rectangle frame = p.kind == Kind.Icon && Main.itemAnimations[p.id] != null ? Main.itemAnimations[p.id].GetFrame(tex) : tex.Bounds;
					// Pops in a little too large, settles, fades.
					float scale = Math.Min(1f, 26f / Math.Max(frame.Width, frame.Height)) * (t < 0.15f ? MathHelper.Lerp(0.4f, 1.35f, t / 0.15f) : t < 0.3f ? MathHelper.Lerp(1.35f, 1f, (t - 0.15f) / 0.15f) : 1f);
					sb.Draw(tex, at, frame, Color.White * (p.alpha * Math.Min(1f, (1f - t) * 3f)), 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
					return;
				}
				case Kind.Motif: {
					Rectangle frame = new((int)p.motif * 24, 0, 24, 24);
					float scale = MathHelper.Lerp(p.from, p.to, t);
					sb.Draw(motifs.Value, at, frame, c, p.rot, new Vector2(12f), scale, SpriteEffects.None, 0f);
					return;
				}
				case Kind.Streak:
					sb.Draw(streak.Value, at, null, c, p.rot, new Vector2(streak.Width() * 0.85f, streak.Height() / 2f), new Vector2(MathHelper.Lerp(p.from, p.to, t), p.from * 0.7f), SpriteEffects.None, 0f);
					return;
				case Kind.Flash:
					sb.Draw(flash.Value, at, null, c, p.rot, flash.Size() / 2f, MathHelper.Lerp(p.from, p.to, ease), SpriteEffects.None, 0f);
					return;
			}
			Texture2D round = (p.kind switch { Kind.Glow => glow, Kind.Ring => ring, Kind.Wave => wave, _ => circle }).Value;
			sb.Draw(round, at, null, c, p.rot, round.Size() / 2f, MathHelper.Lerp(p.from, p.to, ease) * 2f / round.Width, SpriteEffects.None, 0f);
		}

		// ------------------------------------------------------------------ for things that draw every frame

		/// <summary>
		/// Alpha 0 only adds light, which turns everything white against a bright sky; full alpha looks like paint. This is in between:
		/// it glows at night and keeps its color by day.
		/// </summary>
		public static Color Light(Color color, float alpha) {
			Color c = color * MathHelper.Clamp(alpha, 0f, 1f);
			c.A = (byte)(c.A * 0.55f);
			return c;
		}

		public static void DrawGlow(SpriteBatch sb, Vector2 at, float radius, Color color, float alpha) {
			Color c = Light(color, alpha * Strength);
			sb.Draw(glow.Value, at - Main.screenPosition, null, c, 0f, glow.Size() / 2f, radius * 2f / glow.Width(), SpriteEffects.None, 0f);
		}

		public static void DrawRing(SpriteBatch sb, Vector2 at, float radius, Color color, float alpha, float rotation = 0f) {
			Color c = Light(color, alpha * Strength);
			sb.Draw(wave.Value, at - Main.screenPosition, null, c, rotation, wave.Size() / 2f, radius * 2f / wave.Width(), SpriteEffects.None, 0f);
		}

		/// <summary>A ribbon of light through these points, the newest first. Zero ends it.</summary>
		public static void DrawTrail(Vector2 head, Vector2[] past, float width, Color color, float alpha) {
			alpha *= Strength;
			Vector2 a = head;
			for (int i = 0; i < past.Length; i++) {
				Vector2 b = past[i];
				if (b == Vector2.Zero) break;
				Vector2 d = a - b;
				float len = d.Length();
				// A jump, not a movement.
				if (len > 200f) break;
				if (len > 0.5f) {
					float left = 1f - i / (float)past.Length;
					Color c = Light(color, alpha * left * left), core = Light(Color.White, alpha * 0.5f * left * left);
					Vector2 size = new((len + 1.5f) / line.Width(), 0);
					Main.EntitySpriteDraw(line.Value, b - Main.screenPosition, null, c, d.ToRotation(), new Vector2(0f, line.Height() / 2f), size with { Y = width * left / line.Height() * 2f }, SpriteEffects.None);
					Main.EntitySpriteDraw(line.Value, b - Main.screenPosition, null, core, d.ToRotation(), new Vector2(0f, line.Height() / 2f), size with { Y = width * left / line.Height() * 0.6f }, SpriteEffects.None);
				}
				a = b;
			}
		}
	}
}
