using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Cartographer
{
	/// <summary>
	/// The Cartographer: the mapmaker of the world, fought after the Celestial Pillars. Marks a checkerboard grid around you
	/// (only the unmarked squares are safe), draws meridian lines across the map, and sweeps compass needles.
	/// </summary>
	[AutoloadBossHead]
	public class Cartographer : W6BossBase
	{
		private enum Attack { Grid, Meridians, Compass, Triangulation }

		public const float Cell = 150f;

		protected override W6Boss BossId => W6Boss.Cartographer;
		protected override int MaterialType => ModContent.ItemType<StarchartVellum>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Meridian>(), ModContent.ItemType<SextantGun>(), ModContent.ItemType<AtlasOfElsewhere>(), ModContent.ItemType<CompassRoseStaff>() };
		protected override int BagType => ModContent.ItemType<CartographerBag>();
		protected override int TrophyType => ModContent.ItemType<CartographerTrophyItem>();
		protected override int HealPotion => ItemID.SuperHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Sky;
		protected override Color? DialogueColor => new Color(150, 210, 255);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 80;
			NPC.height = 96;
			BossDefaults(160000, 60, 130, MusicID.Boss5, 30);
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				Say("Phase");
			}
			Timer++;
			switch (Current) {
				case Attack.Grid:
					HoverTo(player.Center + new Vector2(0, -360f), 7f, 0.05f);
					if (Timer % 60 == 20 && Timer < 200) {
						int parity = (int)(Timer / 60) % 2;
						Vector2 origin = new Vector2((float)System.Math.Round(player.Center.X / Cell) * Cell, (float)System.Math.Round(player.Center.Y / Cell) * Cell);
						for (int x = -3; x <= 3; x++) {
							for (int y = -2; y <= 2; y++) {
								if (((x + y) & 1) == parity) {
									Zone(origin + new Vector2(x, y) * Cell, Cell * 0.5f, 60, 130, HColor.Star);
								}
							}
						}
						SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f }, player.Center);
					}
					if (Timer > 260) {
						SetState((int)Attack.Meridians);
					}
					break;

				case Attack.Meridians:
					HoverTo(player.Center + new Vector2(380f, -200f), 8f, 0.05f);
					if (Timer == 15 || Timer == 75 || (Main.expertMode && Timer == 135)) {
						Vector2 at = player.Center;
						Beam(at - new Vector2(1300f, 0), 0f, 140, HColor.Star, 0f, false, 2600f);
						Beam(at - new Vector2(0, 1300f), MathHelper.PiOver2, 140, HColor.Star, 0f, false, 2600f);
						if (PhaseTwo) {
							Beam(at - new Vector2(1000f, 1000f), MathHelper.PiOver4, 140, HColor.Star, 0f, false, 2800f);
							Beam(at + new Vector2(1000f, -1000f), MathHelper.Pi - MathHelper.PiOver4, 140, HColor.Star, 0f, false, 2800f);
						}
					}
					if (Timer > (Main.expertMode ? 135 : 75) + HBeam.Warning + HBeam.Active + 20) {
						SetState((int)Attack.Compass);
					}
					break;

				case Attack.Compass:
					HoverTo(player.Center + new Vector2(0, -220f), 4f, 0.04f);
					if (Timer == 15) {
						float start = (player.Center - NPC.Center).ToRotation() + MathHelper.PiOver4;
						for (int i = 0; i < 4; i++) {
							// Phase 2: two needles turn one way, two the other.
							float turn = PhaseTwo ? (i % 2 == 0 ? 0.018f : -0.018f) : 0.013f;
							Beam(NPC.Center, start + MathHelper.PiOver2 * i, 140, HColor.Star, turn, true, 1300f);
						}
					}
					if (Timer % 30 == 0 && Timer > 30 && Timer < 120) {
						Ring(NPC.Center, PhaseTwo ? 14 : 10, 5f, 120, HColor.Star, Timer * 0.05f);
					}
					if (Timer > 15 + HBeam.Warning + HBeam.Active + 40) {
						SetState((int)(PhaseTwo ? Attack.Triangulation : Attack.Grid));
					}
					break;
				case Attack.Triangulation:
					// Phase 2: three survey points around the player are joined by lines, then the inside of the triangle detonates.
					HoverTo(player.Center + new Vector2(0, -380f), 6f, 0.05f);
					if (Timer == 20 || (Main.masterMode && Timer == 80)) {
						float rot = Main.rand.NextFloat(MathHelper.TwoPi);
						Vector2[] pts = new Vector2[3];
						for (int i = 0; i < 3; i++) {
							pts[i] = player.Center + (rot + MathHelper.TwoPi * i / 3f).ToRotationVector2() * 320f;
						}
						for (int i = 0; i < 3; i++) {
							Vector2 a = pts[i], b = pts[(i + 1) % 3];
							Beam(a, (b - a).ToRotation(), 140, HColor.Star, 0f, false, Vector2.Distance(a, b));
						}
						Zone(player.Center, 150f, HBeam.Warning + 20, 150, HColor.Star);
					}
					if (Timer > (Main.masterMode ? 80 : 20) + HBeam.Warning + HBeam.Active + 40) {
						SetState((int)Attack.Grid);
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.4f, 0.6f, 0.9f);
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.BlueTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
				}
			}
		}
	}
}
