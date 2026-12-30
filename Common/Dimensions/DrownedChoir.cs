using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Effects;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.NPCs.Cantor;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>
	/// The Cantor's dimension. Its one rule: the sea sings a few notes on its shells, and you sing them back. In the fight he sings too,
	/// and answering him leaves him speechless.
	/// </summary>
	public class DrownedChoir : HallDimension
	{
		protected override string[] Kinds => new[] { "Verse", "Round", "Undertow", "Pack" };
		public override int Boss => ModContent.NPCType<CantorOfTheDeep>();
		public override Color Tint => new(90, 215, 225);
		public override Motif Shape => Motif.Note;
		public override int Music => MusicID.OceanNight;
		public override ushort Brick => TileID.Coralstone;
		protected override ushort Wall => WallID.BlueStainedGlass;
		protected override Vector3 Light => new(0.4f, 0.56f, 0.66f);
		protected override int[] Foes => new[] { ModContent.NPCType<TideAcolyte>(), ModContent.NPCType<Sirenling>(), ModContent.NPCType<TidalWraith>() };

		static readonly Color[] Colors = { new(255, 110, 120), new(255, 205, 90), new(130, 235, 130), new(110, 190, 255), new(215, 130, 255) };
		static readonly float[] Pitches = { -0.4f, -0.23f, -0.07f, 0.18f, 0.35f };

		enum Turn { Silent, Sings, Listens }
		static Turn turn;
		static int clock, at, round, limit;
		static readonly List<int> song = new();
		/// <summary>How long the last notes still shine, for each shell.</summary>
		static readonly int[] shine = new int[5];

		protected override void Clear() => Stop();

		static void Stop() {
			(turn, clock, at, round, limit) = (Turn.Silent, 0, 0, 0, 0);
			song.Clear();
			Array.Clear(shine);
		}

		public override bool Locks(Hall hall) => base.Locks(hall) && (hall.Kind == "Pack" || Own(hall).Count > 1);

		protected override void Arrange(Hall hall, UnifiedRandom rand) {
			int n = 0;
			foreach (Vector2 at in hall.Spots.OrderBy(s => s.X).Take(Colors.Length)) AddThing(hall, at, n++);
		}

		/// <summary>How many notes each song of a hall has.</summary>
		static int[] Songs(Hall hall) => hall.Kind switch {
			"Verse" => new[] { 3, 4 },
			"Round" => new[] { 2, 3, 4, 5 },
			"Undertow" => new[] { 4 },
			_ => Array.Empty<int>()
		};

		public override void Enter(Hall hall, Player p) {
			base.Enter(hall, p);
			Stop();
		}

		public override void Update(Hall hall, Player p) {
			for (int i = 0; i < shine.Length; i++) if (shine[i] > 0) shine[i]--;
			// A song needs two shells.
			int[] songs = Own(hall).Count > 1 ? Songs(hall) : Array.Empty<int>();
			if (songs.Length == 0) {
				base.Update(hall, p);
				return;
			}
			if (hall.Solved) return;
			if (song.Count == 0) {
				// In a round the song only gets longer. Elsewhere it is a new one.
				if (hall.Kind != "Round" || round == 0) last.Clear();
				Begin(hall, songs[round]);
			}
			if (hall.Kind == "Undertow") {
				// The current turns every 5 seconds.
				float pull = (hall.Clock / 300 % 2 == 0 ? 1f : -1f) * 0.16f;
				if (Math.Abs(p.velocity.X + pull) < 9f) p.velocity.X += pull;
				if (Main.rand.NextBool(2)) Dust.NewDustPerfect(p.Center + Main.rand.NextVector2Circular(500f, 260f), DustID.Water, new Vector2(pull * 50f, 0f), 60).noGravity = true;
			}
			Sing(hall);
		}

		static readonly List<int> last = new();

		void Begin(Hall hall, int notes) {
			int shells = Own(hall).Count;
			while (last.Count < notes) {
				int next = Main.rand.Next(shells);
				// Never three times the same.
				if (last.Count < 2 || last[^1] != next || last[^2] != next) last.Add(next);
			}
			song.Clear();
			song.AddRange(last);
			(turn, clock, at) = (Turn.Silent, 0, 0);
		}

		void Sing(Hall hall) {
			clock++;
			if (turn == Turn.Silent && clock > 60) (turn, clock) = (Turn.Sings, 0);
			else if (turn == Turn.Sings) {
				if (clock % 36 == 1 && clock / 36 < song.Count) Note(hall, song[clock / 36]);
				if (clock > song.Count * 36) (turn, clock, at) = (Turn.Listens, 0, 0);
			}
			// Forgotten it? It starts over by itself.
			else if (turn == Turn.Listens && clock > 600) (turn, clock) = (Turn.Silent, 0);
		}

		static void Note(Hall hall, int i) {
			Thing shell = Own(hall)[i];
			shine[i] = 30;
			SoundEngine.PlaySound(SoundID.Item26 with { Pitch = Pitches[i], Volume = 0.9f }, Main.LocalPlayer.Center);
			Fx.Burst(shell.Feet - new Vector2(0f, 20f), 60f, Colors[i], Motif.Note);
		}

		public override bool Use(Thing t, Player p) {
			if (t.Kind != ThingKind.Own) return false;
			if (shine[t.Item] > 24) return true;
			Note(t.Hall, t.Item);
			if (turn != Turn.Listens || song.Count == 0) return true;
			clock = 0;
			if (song[at] != t.Item) {
				Sting(p, 0.12f);
				CombatText.NewText(p.getRect(), new Color(255, 110, 110), Text("Wrong"));
				(turn, clock) = (Turn.Silent, 0);
				return true;
			}
			if (++at < song.Count) return true;
			// Sung back.
			song.Clear();
			turn = Turn.Silent;
			round++;
			if (t.Hall.Kind == "Arena") answered = true;
			else if (round >= Songs(t.Hall).Length) Solve(t.Hall);
			else CombatText.NewText(p.getRect(), Tint, Text("Again"));
			return true;
		}

		static bool answered;

		/// <summary>Every 20 seconds he starts a song. You have 15 to sing it back: he is struck dumb, or everyone else is.</summary>
		public override void Fight(Hall arena, Player p, NPC boss, int ticks) {
			if (ticks == 1) Stop();
			if (Own(arena).Count < 2) return;
			if (answered) {
				answered = false;
				limit = 0;
				Stagger(boss, 0.05f, 240);
				CombatText.NewText(boss.getRect(), Tint, Text("Dumb"));
				return;
			}
			if (song.Count == 0) {
				if (++clock < 1200) return;
				last.Clear();
				Begin(arena, Math.Min(5, 3 + round));
				limit = 900 + song.Count * 36;
				CombatText.NewText(p.getRect(), Tint, Text("Sings"));
				return;
			}
			Sing(arena);
			if (--limit > 0) return;
			song.Clear();
			clock = 0;
			Sting(p, 0.3f);
			Fx.Burst(p.Center, 120f, Tint, Motif.Drop);
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.6f }, p.Center);
		}

		public override void FightEnds(Hall arena, Player p) {
			Stop();
			answered = false;
		}

		public override void DrawThing(SpriteBatch sb, Thing t, Color light) {
			Color c = Colors[t.Item];
			bool yours = turn == Turn.Listens && song.Count > 0 && Main.LocalPlayer.Distance(t.Feet) < 2000f;
			Fx.DrawGlow(sb, t.Feet - new Vector2(0f, 18f), shine[t.Item] > 0 ? 90f : 44f, c, shine[t.Item] > 0 ? 1f : yours ? 0.5f : 0.15f);
			HallSystem.Stand(sb, HallSystem.Art("DrownedChoirShell"), t.Feet, Color.Lerp(light.MultiplyRGB(c), Color.White, shine[t.Item] / 30f), null, 1f + shine[t.Item] / 100f);
			if (t.Item == 0 && song.Count > 0 && t.Hall.Area.Contains(Main.LocalPlayer.Center.ToTileCoordinates())) {
				string text = turn == Turn.Listens ? $"{Text("YourTurn")} {at}/{song.Count}" : Text("Listen");
				if (limit > 0) text += $" ({limit / 60 + 1})";
				HallSystem.Say(sb, text, Main.LocalPlayer.Top - new Vector2(0f, 44f), Tint, 0.9f);
			}
		}
	}
}
