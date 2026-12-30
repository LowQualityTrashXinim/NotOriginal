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
using NotOriginal.Common.Roguelike;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.NPCs.Matriarch;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Dimensions
{
	/// <summary>What happens in the Mirage Hall: halls that wake up when you come in, things to use, the fight and the reward.</summary>
	public class MirageHallSystem : ModSystem
	{
		static readonly Color Sand = new(255, 215, 120);

		static Asset<Texture2D> door, chest, pedestal;
		enum Fight { Waiting, On, Won }
		static Fight fight;
		static int fightTicks, reroll;
		public static bool Killed;

		public static bool Active => SubworldSystem.IsActive<MirageHall>();
		static string Text(string key) => Language.GetTextValue("Mods.NotOriginal.MirageHall." + key);

		public override void Load() {
			if (Main.dedServ) return;
			door = ModContent.Request<Texture2D>("NotOriginal/Common/Dimensions/HallDoor");
			chest = ModContent.Request<Texture2D>("NotOriginal/Common/Dimensions/HallChest");
			pedestal = ModContent.Request<Texture2D>("NotOriginal/Common/Dimensions/HallPedestal");
		}

		public override void Unload() => door = chest = pedestal = null;

		public override void ClearWorld() {
			fight = Fight.Waiting;
			fightTicks = reroll = 0;
			Killed = false;
		}

		static bool Alive(int npc) => npc >= 0 && npc < Main.maxNPCs && Main.npc[npc].active && Main.npc[npc].TryGetGlobalNPC(out HallNPC h) && h.leads;

		public override void PostUpdatePlayers() {
			if (!Active || Main.netMode != NetmodeID.SinglePlayer) return;
			Player p = Main.LocalPlayer;
			if (p.dead) {
				if (fight == Fight.On) EndFight();
				return;
			}
			Hall here = MirageHall.Halls.Find(h => h.Area.Contains(p.Center.ToTileCoordinates()));
			if (here == null) return;
			if (!here.Entered) Enter(here);
			if (here.Kind == "Pack" && !here.Solved && !here.Leaders.Any(Alive)) Solve(here);
			if (here.Kind == "Arena") Arena(here, p);
			Use(p);
		}

		static void Enter(Hall hall) {
			hall.Entered = true;
			// Dying sets you back to the hall you were in, not to the start.
			Main.spawnTileX = hall.Enter.X;
			Main.spawnTileY = hall.Enter.Y;
			foreach (Point at in hall.Packs) Pack(hall, at.ToWorldCoordinates(8f, 0f));
		}

		static void Solve(Hall hall) {
			hall.Solved = true;
			MirageHall.Gate(hall, false);
			Vector2 gate = new((hall.Area.Right - 2) * 16, (hall.Enter.Y - 2.5f) * 16);
			SoundEngine.PlaySound(SoundID.Item37, gate);
			Fx.Burst(gate, 70f, Sand, Motif.Sand);
			CombatText.NewText(Main.LocalPlayer.getRect(), Sand, Text("GateOpen"));
		}

		// ------------------------------------------------------------------ enemies

		static int[] Kinds => Main.hardMode
			? new[] { ModContent.NPCType<VeilAssassin>(), ModContent.NPCType<MirageDancer>(), ModContent.NPCType<Fossilhound>() }
			: new[] { ModContent.NPCType<Scorpling>(), ModContent.NPCType<Sunbleached>(), ModContent.NPCType<Fossilhound>() };

		/// <summary>One real enemy and two copies of it, in any order.</summary>
		static void Pack(Hall hall, Vector2 at) {
			int type = Main.rand.Next(Kinds), real = Main.rand.Next(3);
			int[] ids = new int[3];
			for (int i = 0; i < 3; i++) {
				// This source never becomes an elite: a special look would give the real one away.
				ids[i] = NPC.NewNPC(new EntitySource_WorldEvent("EliteGhost"), (int)at.X + (i - 1) * 40, (int)at.Y, type);
				if (ids[i] >= Main.maxNPCs) return;
			}
			for (int i = 0; i < 3; i++) Main.npc[ids[i]].GetGlobalNPC<HallNPC>().Make(i == real, ids[real], type);
			hall.Leaders.Add(ids[real]);
			Fx.Burst(at - new Vector2(0f, 24f), 60f, Sand, Motif.Sand);
		}

		// ------------------------------------------------------------------ the fight

		static void Arena(Hall hall, Player p) {
			int type = ModContent.NPCType<MirageMatriarch>();
			switch (fight) {
				case Fight.Waiting:
					if (p.Center.X < (hall.Area.X + 24) * 16f) return;
					fight = Fight.On;
					fightTicks = 0;
					reroll = 0;
					Killed = false;
					NPC.NewNPC(new EntitySource_WorldEvent("MirageHall"), (int)p.Center.X + 400, (int)p.Center.Y - 260, type);
					SoundEngine.PlaySound(SoundID.Roar, p.Center);
					Main.NewText(Language.GetTextValue("Announcement.HasAwoken", ContentSamples.NpcsByNetId[type].TypeName), 175, 75, 255);
					break;
				case Fight.On:
					fightTicks++;
					if (Killed) Win(hall, p);
					else if (fightTicks > 60 && !NPC.AnyNPCs(type)) EndFight();
					else Platforms(hall, p);
					break;
			}
		}

		static void EndFight() {
			fight = Fight.Waiting;
			foreach (Stretch s in MirageHall.Stretches.Where(s => s.Tiles.Height == 1 && !s.Real && MirageHall.Halls[^1].Area.Contains(s.Tiles))) s.Set(true);
		}

		/// <summary>Every 8 seconds half of the platforms trade places with mirages. The ones about to change shimmer for a second.</summary>
		static void Platforms(Hall hall, Player p) {
			const int Every = 480;
			reroll++;
			if (reroll == Every - 60) foreach (Stretch s in hall.Stretches) s.Next = Main.rand.NextBool();
			if (reroll > Every - 60 && reroll % 4 == 0) {
				foreach (Stretch s in hall.Stretches) {
					if (s.Next == s.Real) continue;
					Dust d = Dust.NewDustPerfect(Main.rand.NextVector2FromRectangle(s.World), DustID.Sand, new Vector2(0f, -0.6f), 80);
					d.noGravity = true;
				}
			}
			if (reroll < Every) return;
			reroll = 0;
			foreach (Stretch s in hall.Stretches) {
				// Not while you are inside it.
				if (s.Next == s.Real || s.Next && s.World.Intersects(p.Hitbox)) continue;
				s.Set(s.Next);
			}
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.4f, Pitch = 0.4f }, p.Center);
		}

		static void Win(Hall hall, Player p) {
			fight = Fight.Won;
			hall.Solved = true;
			foreach (Stretch s in hall.Stretches) if (!s.Real && !s.World.Intersects(p.Hitbox)) s.Set(true);
			int[] picks = DimensionReward.Roll(p, Main.rand);
			int n = 0;
			foreach (Thing t in MirageHall.Things.Where(t => t.Hall == hall)) {
				if (t.Kind == ThingKind.Pedestal) {
					if (n >= picks.Length || picks[n] <= 0) { n++; continue; }
					t.Item = picks[n++];
				}
				t.Hidden = false;
				Fx.Arrive(t.Feet - new Vector2(0f, 24f), 40f, Sand, Motif.Sand);
			}
			Main.NewText(Text("Cleared"), Sand);
		}

		// ------------------------------------------------------------------ using things

		static bool held;
		static Thing near;

		static void Use(Player p) {
			near = null;
			float best = 34f;
			foreach (Thing t in MirageHall.Things) {
				if (t.Hidden || t.Used) continue;
				float dx = Math.Abs(p.Center.X - t.Feet.X), dy = Math.Abs(p.Bottom.Y - t.Feet.Y);
				if (dx < best && dy < 20f) (near, best) = (t, dx);
			}
			bool press = p.controlDown && !held;
			held = p.controlDown;
			if (near == null || !press) return;
			switch (near.Kind) {
				case ThingKind.Door: Door(near, p); break;
				case ThingKind.Chest: Chest(near, p); break;
				case ThingKind.Pedestal: Take(near, p); break;
			}
		}

		static void Vanish(Thing t) {
			t.Used = true;
			Vector2 at = t.Feet - new Vector2(0f, 24f);
			SoundEngine.PlaySound(SoundID.Item45 with { Pitch = 0.3f }, at);
			Fx.Burst(at, 80f, Sand, Motif.Sand);
			for (int i = 0; i < 40; i++) Dust.NewDust(t.Feet - new Vector2(20f, 48f), 40, 48, DustID.Sand, Main.rand.NextFloat(-2f, 2f), -1f);
		}

		static void Move(Player p, Point floor) {
			Fx.Burst(p.Center, 50f, Sand, Motif.Sand);
			p.Teleport(new Vector2(floor.X * 16 + 8 - p.width / 2, floor.Y * 16 - p.height), TeleportationStyleID.DebugTeleport);
			p.velocity = Vector2.Zero;
			p.fallStart = (int)(p.position.Y / 16f);
			SoundEngine.PlaySound(SoundID.Item8, p.Center);
		}

		static void Door(Thing t, Player p) {
			if (t.Real) {
				if (t.Leaves) {
					SubworldSystem.Exit();
					return;
				}
				if (!t.Hall.Solved) Solve(t.Hall);
				int next = MirageHall.Halls.IndexOf(t.Hall) + 1;
				if (next < MirageHall.Halls.Count) Move(p, MirageHall.Halls[next].Enter);
				return;
			}
			CombatText.NewText(p.getRect(), Color.White, Text("FalseDoor"));
			if (t.Hall.Kind == "Entrance") {
				Vanish(t);
				return;
			}
			// Back to the start of the hall with a pack at your heels, and the doors trade places.
			List<Thing> doors = MirageHall.Things.FindAll(d => d.Hall == t.Hall && d.Kind == ThingKind.Door);
			Thing real = Main.rand.Next(doors);
			foreach (Thing d in doors) d.Real = d == real;
			Fx.Burst(t.Feet - new Vector2(0f, 24f), 80f, Sand, Motif.Sand);
			Move(p, t.Hall.Enter);
			if (t.Hall.Leaders.Count(Alive) < 2) Pack(t.Hall, new Vector2(t.Hall.Area.Center.X * 16, t.Hall.Enter.Y * 16));
		}

		static void Chest(Thing t, Player p) {
			if (!t.Real) {
				CombatText.NewText(p.getRect(), Color.White, Text("FalseChest"));
				Vanish(t);
				for (int i = 0; i < 3; i++) {
					// Hostile projectiles deal double: 10 here is 20 in Normal mode, as in her fight.
					Projectile.NewProjectile(new EntitySource_WorldEvent("MirageHall"), t.Feet - new Vector2(0f, 24f), new Vector2(4f, 0f).RotatedBy(-0.6f - i), ModContent.ProjectileType<HomingScarab>(), 10, 0f, Main.myPlayer, 0f, p.whoAmI);
				}
				return;
			}
			t.Used = true;
			SoundEngine.PlaySound(SoundID.Unlock, t.Feet);
			Fx.Burst(t.Feet - new Vector2(0f, 20f), 60f, Sand, Motif.Coin);
			IEntitySource source = new EntitySource_WorldEvent("MirageHall");
			int tier = DimensionReward.Tier;
			p.QuickSpawnItem(source, RunLoot.HealPotion(tier, Main.rand), 5);
			for (int i = 0; i < 2; i++) p.QuickSpawnItem(source, RunLoot.BuffPotion(tier, Main.rand), 2);
			p.QuickSpawnItem(source, ItemID.GoldCoin, 2 + tier);
			foreach (Thing other in MirageHall.Things.Where(c => c.Hall == t.Hall && c.Kind == ThingKind.Chest && !c.Used)) Vanish(other);
			Solve(t.Hall);
		}

		static void Take(Thing t, Player p) {
			p.QuickSpawnItem(new EntitySource_WorldEvent("MirageHall"), t.Item);
			SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.6f }, t.Feet);
			Fx.Cast(p, Palette.OfItem(t.Item), Palette.ShapeOf(t.Item), true, t.Item);
			t.Used = true;
			foreach (Thing other in MirageHall.Things.Where(c => c.Hall == t.Hall && c.Kind == ThingKind.Pedestal && !c.Used && !c.Hidden)) Vanish(other);
		}

		// ------------------------------------------------------------------ drawing: behind projectiles and players, in front of enemies

		/// <summary>The same shadow the real Matriarch has.</summary>
		public static void DrawShadow(SpriteBatch sb, Vector2 bottom, float width) =>
			sb.Draw(TextureAssets.MagicPixel.Value, bottom - Main.screenPosition, new Rectangle(0, 0, 1, 1), Color.Black * 0.4f, 0f, new Vector2(0.5f, 0.5f), new Vector2(width, 6f), SpriteEffects.None, 0f);

		public override void PostDrawTiles() {
			if (!Active || Main.gameMenu) return;
			SpriteBatch sb = Main.spriteBatch;
			sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
			Rectangle view = new((int)Main.screenPosition.X - 100, (int)Main.screenPosition.Y - 100, Main.screenWidth + 200, Main.screenHeight + 200);
			foreach (Stretch s in MirageHall.Stretches) {
				Rectangle w = s.World;
				if (!s.Real || !view.Intersects(w)) continue;
				// Floors throw it down, plugs in a tunnel to the side you come from.
				if (s.Tiles.Width >= s.Tiles.Height) DrawShadow(sb, new Vector2(w.Center.X, w.Bottom + 5), w.Width - 6);
				else DrawShadow(sb, new Vector2(w.Left - 26, w.Bottom - 2), 48f);
			}
			foreach (Thing t in MirageHall.Things) {
				if (t.Hidden || !view.Contains(t.Feet.ToPoint()) || t.Used && !(t.Kind == ThingKind.Chest && t.Real)) continue;
				Draw(sb, t);
			}
			Hall first = MirageHall.Halls.Count > 0 ? MirageHall.Halls[0] : null;
			if (first != null && Main.LocalPlayer.Distance(first.Enter.ToWorldCoordinates()) < 420f) Say(sb, Text("Inscription"), first.Enter.ToWorldCoordinates(8f, -150f), Sand);
			sb.End();
		}

		static void Say(SpriteBatch sb, string text, Vector2 at, Color color, float scale = 1f) {
			Vector2 size = FontAssets.MouseText.Value.MeasureString(text) * scale;
			Terraria.Utils.DrawBorderString(sb, text, at - Main.screenPosition - new Vector2(size.X / 2f, 0f), color, scale);
		}

		static void Draw(SpriteBatch sb, Thing t) {
			Color light = Lighting.GetColor((t.Feet - new Vector2(0f, 20f)).ToTileCoordinates());
			if (t.Real) DrawShadow(sb, t.Feet + new Vector2(0f, 3f), t.Kind == ThingKind.Door ? 52f : 40f);
			Texture2D tex = (t.Kind switch { ThingKind.Door => door, ThingKind.Chest => chest, _ => pedestal }).Value;
			// The chest has a second frame: open.
			Rectangle frame = t.Kind == ThingKind.Chest ? new Rectangle(0, t.Used ? tex.Height / 2 : 0, tex.Width, tex.Height / 2) : tex.Bounds;
			sb.Draw(tex, t.Feet - Main.screenPosition, frame, light, 0f, new Vector2(frame.Width / 2, frame.Height), 1f, SpriteEffects.None, 0f);
			float top = frame.Height;
			if (t.Kind == ThingKind.Pedestal) {
				Main.instance.LoadItem(t.Item);
				Texture2D icon = TextureAssets.Item[t.Item].Value;
				Rectangle f = Main.itemAnimations[t.Item]?.GetFrame(icon) ?? icon.Bounds;
				Vector2 at = t.Feet - new Vector2(0f, frame.Height + 24f + 4f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f + t.Feet.X));
				Fx.DrawGlow(sb, at, 30f, Palette.OfItem(t.Item), 0.5f);
				sb.Draw(icon, at - Main.screenPosition, f, Color.White, 0f, f.Size() / 2f, Math.Min(1f, 40f / Math.Max(f.Width, f.Height)), SpriteEffects.None, 0f);
				top += 50f;
			}
			if (t != near || t.Used) return;
			string what = t.Kind switch {
				ThingKind.Pedestal => Lang.GetItemNameValue(t.Item),
				ThingKind.Door when t.Leaves && t.Real && t.Hall.Kind == "Arena" => Text("Leave"),
				_ => "",
			};
			if (what != "") Say(sb, what, t.Feet - new Vector2(0f, top + 48f), Color.White, 0.9f);
			Say(sb, Text("Use"), t.Feet - new Vector2(0f, top + 26f), Sand, 0.8f);
		}
	}

	/// <summary>Enemies of the Mirage Hall. Copies can't be hurt, their touch does nothing, and they fade with the real one.</summary>
	public class HallNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		/// <summary>The real one of its pack.</summary>
		public bool leads;
		bool copy;
		int leader, kind;

		public void Make(bool real, int leaderId, int type) {
			leads = real;
			copy = !real;
			leader = leaderId;
			kind = type;
		}

		public override bool PreAI(NPC npc) {
			if (!copy) return true;
			NPC real = Main.npc[leader];
			if (!real.active || real.type != kind || !real.GetGlobalNPC<HallNPC>().leads) {
				Fx.Burst(npc.Center, 40f, new Color(255, 215, 120), Motif.Sand);
				for (int i = 0; i < 20; i++) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Sand);
				npc.active = false;
				return false;
			}
			npc.dontTakeDamage = true;
			npc.value = 0f;
			return true;
		}

		public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot) => !copy;

		public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (leads) MirageHallSystem.DrawShadow(spriteBatch, npc.Bottom + new Vector2(0f, 3f), npc.width + 10f);
			return true;
		}

		public override void OnKill(NPC npc) {
			if (MirageHallSystem.Active && npc.type == ModContent.NPCType<MirageMatriarch>()) MirageHallSystem.Killed = true;
		}
	}

	public class MirageHallScene : ModSceneEffect
	{
		public override int Music => MusicID.UndergroundDesert;
		public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
		public override bool IsSceneEffectActive(Player player) => MirageHallSystem.Active;
	}
}
