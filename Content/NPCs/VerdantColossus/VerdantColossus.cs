using System.IO;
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

namespace NotOriginal.Content.NPCs.VerdantColossus
{
	/// <summary>Verdant Colossus: a walking mountain of moss and bark in the Jungle, after Skeletron.</summary>
	[AutoloadBossHead]
	public class VerdantColossus : W6GroundBoss
	{
		private enum Attack { Walk, VineWhip, SeedMortar, Leap, ThornWall }

		protected override W6Boss BossId => W6Boss.Colossus;
		protected override int MaterialType => ModContent.ItemType<Thornhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Mossmaul>(), ModContent.ItemType<Thornspitter>(), ModContent.ItemType<WildgrowthTome>(), ModContent.ItemType<MosslingStaff>() };
		protected override int BagType => ModContent.ItemType<ColossusBag>();
		protected override int TrophyType => ModContent.ItemType<ColossusTrophyItem>();
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool airborneStomp;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 96;
			NPC.height = 110;
			BossDefaults(8500, 16, 34, MusicID.Boss5, 4);
			NPC.noGravity = false;
			NPC.noTileCollide = false;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			airborneStomp = false;
			Attack next = Current switch {
				Attack.Walk => NPC.localAI[1] % 2 == 0 ? Attack.VineWhip : Attack.SeedMortar,
				Attack.SeedMortar => PhaseTwo ? Attack.Leap : Attack.Walk,
				Attack.Leap => PhaseTwo ? Attack.ThornWall : Attack.Walk,
				_ => Attack.Walk,
			};
			if (Current == Attack.Walk) {
				NPC.localAI[1]++;
			}
			SetState((int)next);
		}

		private void Stomp() {
			SoundEngine.PlaySound(SoundID.Item14, NPC.Bottom);
			float speed = PhaseTwo ? 10f : 7f;
			GroundWave(NPC.Bottom + new Vector2(-40, -20), -speed, 24, HColor.Leaf);
			GroundWave(NPC.Bottom + new Vector2(40, -20), speed, 24, HColor.Leaf);
			if (Main.masterMode) {
				// Master Mode: every stomp also flings 6 seeds into the air.
				for (int i = 0; i < 6; i++) {
					Shoot(NPC.Top, new Vector2((i - 2.5f) * 1.6f, -7f - Main.rand.NextFloat(2f)), ModContent.ProjectileType<HOrb>(), 22, HColor.Leaf, 3);
				}
			}
			if (Main.netMode != NetmodeID.Server) {
				Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(NPC.Center, Vector2.UnitY, 6f, 6f, 18, 1200f));
			}
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				NPC.noTileCollide = true;
				NPC.noGravity = true;
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
			}
			if (HandleStuck(player)) {
				return;
			}
			Timer++;
			switch (Current) {
				case Attack.Walk:
					if (Timer < 100) {
						Walk(player, PhaseTwo ? 4f : 3f);
					}
					else if (!airborneStomp && Grounded) {
						NPC.velocity = new Vector2(NPC.velocity.X * 0.5f, -9f);
						airborneStomp = true;
					}
					else if (airborneStomp && Grounded && Timer > 110) {
						Stomp();
						Next();
					}
					break;

				case Attack.VineWhip:
					NPC.velocity.X *= 0.85f;
					if (Timer == 20) {
						float baseAngle = (player.Center - NPC.Top).ToRotation();
						int count = PhaseTwo ? 5 : 3;
						for (int i = 0; i < count; i++) {
							Beam(NPC.Top + new Vector2(0, 20), baseAngle + (i - (count - 1) / 2f) * 0.3f, 28, HColor.Leaf, 0f, false, 760f);
						}
					}
					if (Timer > 20 + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;

				case Attack.SeedMortar: {
					NPC.velocity.X *= 0.85f;
					int count = Main.masterMode ? 11 : PhaseTwo ? 8 : 5;
					if (Timer % 12 == 0 && Timer <= 12 * count) {
						Vector2 target = player.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), 0);
						float t = 50f;
						Vector2 d = target - NPC.Top;
						Shoot(NPC.Top, new Vector2(d.X / t, d.Y / t - 0.5f * 0.2f * t), ModContent.ProjectileType<HOrb>(), 20, HColor.Leaf, 3);
						SoundEngine.PlaySound(SoundID.Item61, NPC.Top);
					}
					if (Timer > 12 * count + 50) {
						Next();
					}
					break;
				}

				case Attack.Leap:
					if (Timer == 15 && Grounded) {
						LeapTo(player.Bottom, 50f);
						airborneStomp = true;
					}
					else if (airborneStomp && Grounded && Timer > 25) {
						Stomp();
						ShockRing(NPC.Bottom, 7f, 400f, 22, HColor.Leaf);
						Next();
					}
					else if (Timer > 160) {
						Next();
					}
					break;
				case Attack.ThornWall: {
					// Phase 2: a wall of thorns bursts from the ground, marching from his feet toward the player.
					NPC.velocity.X *= 0.85f;
					int spikes = Main.masterMode ? 14 : 10;
					if (Timer == 1) {
						NPC.localAI[3] = player.Center.X < NPC.Center.X ? -1f : 1f;
					}
					if (Timer % 8 == 0 && Timer <= 8 * spikes) {
						int i = (int)(Timer / 8);
						Zone(NPC.Bottom + new Vector2(NPC.localAI[3] * (60f + i * 64f), -24f), 40f, 30, 26, HColor.Leaf);
					}
					if (Timer > 8 * spikes + 50) {
						Next();
					}
					break;
				}
			}
			NPC.spriteDirection = NPC.direction = player.Center.X < NPC.Center.X ? -1 : 1;
			if ((Current == Attack.VineWhip || Current == Attack.SeedMortar) && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) {
				// Bark Shell telegraph: bark flakes on his guarded front.
				Vector2 at = NPC.Center + new Vector2(NPC.direction * NPC.width * 0.5f, Main.rand.NextFloat(-NPC.height * 0.4f, NPC.height * 0.4f));
				Dust.NewDustPerfect(at, DustID.WoodFurniture, new Vector2(NPC.direction * 1.5f, 0f), 0, default, 1.3f).noGravity = true;
			}
		}

		// Bark Shell: while rooted (Vine Whip, Seed Mortar) he takes 50% less damage from the front and x1.25 from behind.
		private void BarkShell(Vector2 from, ref NPC.HitModifiers modifiers) {
			if (Current != Attack.VineWhip && Current != Attack.SeedMortar) {
				return;
			}
			bool front = System.Math.Sign(from.X - NPC.Center.X) == NPC.direction;
			modifiers.FinalDamage *= front ? 0.5f : 1.25f;
		}

		public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers) => BarkShell(player.Center, ref modifiers);

		public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) => BarkShell(projectile.Center, ref modifiers);

		public override void FindFrame(int frameHeight) {
			if (System.Math.Abs(NPC.velocity.X) > 0.5f && NPC.velocity.Y == 0f) {
				base.FindFrame(frameHeight);
			}
			else {
				NPC.frame.Y = 0;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.JungleGrass : DustID.WoodFurniture, hit.HitDirection * 2f, -1f);
			}
		}
	}
}
