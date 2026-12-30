using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SubworldLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>Runs whichever <see cref="HallDimension"/> you are in: halls that wake up, things to use, the fight and the reward.</summary>
	public class HallSystem : ModSystem
	{
		enum Stage { Waiting, On, Won }
		static Stage stage;
		static int ticks, boss;
		static bool held, wasDead;
		static Thing near;
		public static bool Killed;

		static readonly Dictionary<string, Asset<Texture2D>> art = new();

		/// <summary>A picture from Common/Dimensions/Art.</summary>
		public static Texture2D Art(string name) {
			if (!art.TryGetValue(name, out Asset<Texture2D> a)) art[name] = a = ModContent.Request<Texture2D>("NotOriginal/Common/Dimensions/Art/" + name, AssetRequestMode.ImmediateLoad);
			return a.Value;
		}

		public override void Unload() => art.Clear();

		public override void ClearWorld() {
			stage = Stage.Waiting;
			ticks = 0;
			Killed = wasDead = false;
			near = null;
		}

		public static bool Fighting => stage == Stage.On;

		public override void PostUpdatePlayers() {
			HallDimension d = HallDimension.Here;
			if (d == null || Main.netMode != NetmodeID.SinglePlayer) return;
			Player p = Main.LocalPlayer;
			if (p.dead) {
				wasDead = true;
				if (stage == Stage.On) EndFight(d, p, Stage.Waiting);
				return;
			}
			if (wasDead) {
				wasDead = false;
				d.Moved(p);
			}
			Hall here = HallDimension.Halls.Find(h => h.Area.Contains(p.Center.ToTileCoordinates()));
			if (here == null) return;
			if (!here.Entered) {
				here.Entered = true;
				// Dying sets you back to the hall you were in, not to the start.
				(Main.spawnTileX, Main.spawnTileY) = (here.Enter.X, here.Enter.Y);
				d.Enter(here, p);
			}
			here.Clock++;
			d.Update(here, p);
			if (here.Kind == "Arena") Arena(d, here, p);
			Use(d, here, p);
		}

		// ------------------------------------------------------------------ the fight

		static void Arena(HallDimension d, Hall hall, Player p) {
			switch (stage) {
				case Stage.Waiting:
					// A few steps to look around first.
					if (Math.Abs(p.Center.X - hall.Enter.X * 16f) < 320f) return;
					stage = Stage.On;
					// If you died, the last one may not have left yet.
					foreach (NPC old in Main.ActiveNPCs) if (old.type == d.Boss) old.active = false;
					ticks = 0;
					Killed = false;
					int side = p.Center.X < hall.Area.Center.X * 16 ? 1 : -1;
					boss = NPC.NewNPC(new EntitySource_WorldEvent("Dimension"), (int)p.Center.X + side * 400, (int)p.Center.Y - 260, d.Boss);
					SoundEngine.PlaySound(SoundID.Roar, p.Center);
					Main.NewText(Language.GetTextValue("Announcement.HasAwoken", Lang.GetNPCNameValue(d.Boss)), 175, 75, 255);
					break;
				case Stage.On:
					ticks++;
					if (Killed) {
						EndFight(d, p, Stage.Won);
						Win(d, hall, p);
					}
					else if (ticks > 60 && !NPC.AnyNPCs(d.Boss)) EndFight(d, p, Stage.Waiting);
					else if (boss < Main.maxNPCs && Main.npc[boss].active && Main.npc[boss].type == d.Boss) d.Fight(hall, p, Main.npc[boss], ticks);
					break;
			}
		}

		static void EndFight(HallDimension d, Player p, Stage next) {
			stage = next;
			d.FightEnds(HallDimension.Halls[^1], p);
		}

		static void Win(HallDimension d, Hall hall, Player p) {
			hall.Solved = true;
			int[] picks = DimensionReward.Roll(p, Main.rand);
			int n = 0;
			foreach (Thing t in HallDimension.Things.Where(t => t.Hall == hall && t.Hidden)) {
				if (t.Kind == ThingKind.Pedestal) {
					t.Item = n < picks.Length ? picks[n] : 0;
					n++;
					if (t.Item <= 0) continue;
				}
				t.Hidden = false;
				Fx.Arrive(t.Feet - new Vector2(0f, 24f), 40f, d.Tint, d.Shape);
			}
			Main.NewText(HallDimension.Common("Cleared"), d.Tint);
		}

		// ------------------------------------------------------------------ using things

		static void Use(HallDimension d, Hall here, Player p) {
			near = null;
			float best = 34f;
			foreach (Thing t in HallDimension.Things) {
				if (t.Hidden || t.Used || !d.Usable(t)) continue;
				float dx = Math.Abs(p.Center.X - t.Feet.X), dy = Math.Abs(p.Bottom.Y - t.Feet.Y);
				if (dx < best && dy < 24f) (near, best) = (t, dx);
			}
			bool press = p.controlDown && !held;
			held = p.controlDown;
			if (press && near == null) d.Press(here, p);
			if (near == null || !press || d.Use(near, p)) return;
			if (near.Kind == ThingKind.Door) Door(d, near, p);
			else if (near.Kind == ThingKind.Pedestal) Take(d, near, p);
		}

		static void Door(HallDimension d, Thing t, Player p) {
			if (t.Leaves) {
				SubworldSystem.Exit();
				return;
			}
			if (d.Locks(t.Hall) && !t.Hall.Solved) {
				CombatText.NewText(p.getRect(), Color.White, HallDimension.Common("Locked"));
				return;
			}
			int next = HallDimension.Halls.IndexOf(t.Hall) + 1;
			if (next < HallDimension.Halls.Count) Move(d, p, HallDimension.Halls[next].Enter);
		}

		public static void Move(HallDimension d, Player p, Point floor) {
			Fx.Burst(p.Center, 50f, d.Tint, d.Shape);
			p.Teleport(new Vector2(floor.X * 16 + 8 - p.width / 2, floor.Y * 16 - p.height), TeleportationStyleID.DebugTeleport);
			p.velocity = Vector2.Zero;
			p.fallStart = (int)(p.position.Y / 16f);
			SoundEngine.PlaySound(SoundID.Item8, p.Center);
			d.Moved(p);
		}

		/// <summary>It was never there, or its time is over.</summary>
		public static void Vanish(HallDimension d, Thing t) {
			t.Used = true;
			Vector2 at = t.Feet - new Vector2(0f, 24f);
			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = 0.3f }, at);
			Fx.Burst(at, 80f, d.Tint, d.Shape);
		}

		static void Take(HallDimension d, Thing t, Player p) {
			p.QuickSpawnItem(new EntitySource_WorldEvent("Dimension"), t.Item);
			SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.6f }, t.Feet);
			Fx.Cast(p, Palette.OfItem(t.Item), Palette.ShapeOf(t.Item), true, t.Item);
			t.Used = true;
			foreach (Thing other in HallDimension.Things.Where(c => c.Hall == t.Hall && c.Kind == ThingKind.Pedestal && !c.Used && !c.Hidden)) Vanish(d, other);
		}

		// ------------------------------------------------------------------ drawing: behind projectiles and players, in front of enemies

		public override void PostDrawTiles() {
			HallDimension d = HallDimension.Here;
			if (d == null || Main.gameMenu) return;
			SpriteBatch sb = Main.spriteBatch;
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			Rectangle view = new((int)Main.screenPosition.X - 100, (int)Main.screenPosition.Y - 100, Main.screenWidth + 200, Main.screenHeight + 200);
			d.Draw(sb, view);
			foreach (Thing t in HallDimension.Things) {
				if (t.Hidden || !view.Contains(t.Feet.ToPoint()) || t.Used && t.Kind is ThingKind.Door or ThingKind.Pedestal) continue;
				Draw(sb, d, t);
			}
			Hall first = HallDimension.Halls.Count > 0 ? HallDimension.Halls[0] : null;
			if (first != null && Main.LocalPlayer.Distance(first.Enter.ToWorldCoordinates()) < 420f) Say(sb, d.Text("Inscription"), first.Enter.ToWorldCoordinates(8f, -150f), d.Tint);
			sb.End();
		}

		public static void Say(SpriteBatch sb, string text, Vector2 at, Color color, float scale = 1f) {
			Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * scale;
			Terraria.Utils.DrawBorderString(sb, text, at - Main.screenPosition - new Vector2(size.X / 2f, 0f), color, scale);
		}

		/// <summary>A picture that stands on a point.</summary>
		public static void Stand(SpriteBatch sb, Texture2D tex, Vector2 feet, Color light, Rectangle? part = null, float scale = 1f) {
			Rectangle f = part ?? tex.Bounds;
			sb.Draw(tex, feet - Main.screenPosition, f, light, 0f, new Vector2(f.Width / 2, f.Height), scale, SpriteEffects.None, 0f);
		}

		static void Draw(SpriteBatch sb, HallDimension d, Thing t) {
			// Never quite dark: you have to be able to find a door.
			Color light = Color.Lerp(Lighting.GetColor((t.Feet - new Vector2(0f, 20f)).ToTileCoordinates()), Color.White, 0.35f);
			bool locked = t.Kind == ThingKind.Door && !t.Leaves && d.Locks(t.Hall) && !t.Hall.Solved;
			float top = 60f;
			switch (t.Kind) {
				case ThingKind.Door:
					Stand(sb, Art(d.Name + "Door"), t.Feet, locked ? light.MultiplyRGB(new Color(110, 110, 110)) : light);
					if (!locked && d.Locks(t.Hall)) Fx.DrawGlow(sb, t.Feet - new Vector2(0f, 30f), 44f, d.Tint, 0.35f);
					break;
				case ThingKind.Pedestal:
					Stand(sb, Art(d.Name + "Pedestal"), t.Feet, light);
					Main.instance.LoadItem(t.Item);
					Texture2D icon = TextureAssets.Item[t.Item].Value;
					Rectangle f = Main.itemAnimations[t.Item]?.GetFrame(icon) ?? icon.Bounds;
					Vector2 at = t.Feet - new Vector2(0f, 54f + 4f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + t.Feet.X));
					Fx.DrawGlow(sb, at, 30f, Palette.OfItem(t.Item), 0.5f);
					sb.Draw(icon, at - Main.screenPosition, f, Color.White, 0f, f.Size() / 2f, Math.Min(1f, 40f / Math.Max(f.Width, f.Height)), SpriteEffects.None, 0f);
					top = 80f;
					break;
				default:
					d.DrawThing(sb, t, light);
					break;
			}
			if (t != near || t.Used) return;
			string what = t.Kind == ThingKind.Pedestal ? Lang.GetItemNameValue(t.Item) : t.Leaves && t.Hall.Kind == "Arena" ? HallDimension.Common("Leave") : locked ? HallDimension.Common("Locked") : d.Prompt(t);
			if (what != "") Say(sb, what, t.Feet - new Vector2(0f, top + 48f), Color.White, 0.9f);
			Say(sb, HallDimension.Common("Use"), t.Feet - new Vector2(0f, top + 26f), d.Tint, 0.8f);
		}
	}

	/// <summary>Enemies and bosses inside a dimension.</summary>
	public class HallNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		/// <summary>Put here by a hall, and counts as one of its enemies.</summary>
		public bool mine;
		/// <summary>Of a pack in the Mirage Hall: the real one, or a copy that can't be hurt and fades with it.</summary>
		public bool leads, copy;
		public int leader, kind;
		/// <summary>Ticks it stands still.</summary>
		public int stunned;
		/// <summary>On the Blank Page: can't be hurt until someone has drawn a triangle around it.</summary>
		public bool unmapped;

		public override bool PreAI(NPC npc) {
			if (copy) {
				NPC real = Main.npc[leader];
				if (!real.active || real.type != kind || !real.GetGlobalNPC<HallNPC>().leads) {
					Fx.Burst(npc.Center, 40f, new Color(255, 215, 120), Motif.Sand);
					for (int i = 0; i < 20; i++) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Sand);
					npc.active = false;
					return false;
				}
				npc.dontTakeDamage = true;
				npc.value = 0f;
			}
			if (unmapped) npc.dontTakeDamage = true;
			if (stunned > 0) {
				stunned--;
				npc.velocity *= 0.85f;
				return false;
			}
			return true;
		}

		public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !copy && stunned == 0;

		public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (leads) MirageHall.Shadow(spriteBatch, npc.Bottom + new Vector2(0f, 3f), npc.width + 10f);
			return true;
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (unmapped) drawColor *= 0.35f;
		}

		public override void OnKill(NPC npc) {
			if (HallDimension.Here is { } d && npc.type == d.Boss) HallSystem.Killed = true;
		}
	}

	public class HallScene : ModSceneEffect
	{
		public override int Music => HallDimension.Here?.Music ?? -1;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
		public override bool IsSceneEffectActive(Player player) => HallDimension.Here != null;
	}
}
