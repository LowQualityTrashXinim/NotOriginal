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

namespace NotOriginal.Content.NPCs.Lanternkeeper
{
	/// <summary>The Lanternkeeper: a lantern-bearing ghost that hunts at night, after the evil boss.</summary>
	[AutoloadBossHead]
	public class Lanternkeeper : W6BossBase
	{
		private enum Attack { WispVolley, Pendulum, Blackout }

		protected override W6Boss BossId => W6Boss.Lanternkeeper;
		protected override int MaterialType => ModContent.ItemType<WispWax>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Wickblade>(), ModContent.ItemType<WispfireBow>(), ModContent.ItemType<WispLantern>(), ModContent.ItemType<KeepersCenser>() };
		protected override int BagType => ModContent.ItemType<LanternkeeperBag>();
		protected override int TrophyType => ModContent.ItemType<LanternkeeperTrophyItem>();
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;
		protected override Color? DialogueColor => new Color(150, 255, 220);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 54;
			NPC.height = 74;
			BossDefaults(5200, 10, 26, MusicID.Boss2, 3);
			NPC.HitSound = SoundID.NPCHit36;
			NPC.DeathSound = SoundID.NPCDeath39;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			if (PhaseTwo && IsServer) {
				Ring(NPC.Center, 10, 5f, 16, HColor.Wisp, Main.rand.NextFloat(MathHelper.TwoPi));
			}
			SetState(((int)Current + 1) % 3);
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
				case Attack.WispVolley:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.04f) * 240f, -240f), 7f, 0.06f);
					if (Timer % (PhaseTwo ? 14 : 20) == 0 && Timer < 130) {
						Fan(NPC.Center, player.Center, 3, 0.8f, 5f, 16, HColor.Wisp, 1, false);
					}
					if (Timer > 170) {
						Next();
					}
					break;

				case Attack.Pendulum: {
					float swing = (float)System.Math.Sin(Timer * 0.045f);
					HoverTo(player.Center + new Vector2(swing * 320f, -200f + System.Math.Abs(swing) * -60f), 14f, 0.12f);
					if (Timer % (PhaseTwo ? 10 : 15) == 0) {
						Shoot(NPC.Bottom, new Vector2(0, 2f), ModContent.ProjectileType<HOrb>(), 18, HColor.Wisp, 3);
					}
					if (Timer > 200) {
						Next();
					}
					break;
				}

				case Attack.Blackout:
					NPC.velocity *= 0.9f;
					if (Timer == 5) {
						player.AddBuff(BuffID.Darkness, 260);
					}
					if (Timer % 55 == 20 && Timer < 200) {
						// Blink to a new spot and plant three lantern flames.
						if (IsServer) {
							NPC.Center = player.Center + Main.rand.NextVector2CircularEdge(300f, 220f);
							NPC.netUpdate = true;
							for (int i = 0; i < (PhaseTwo ? 4 : 3); i++) {
								Zone(player.Center + Main.rand.NextVector2Circular(220f, 140f), 80f, 55, 22, HColor.Wisp);
							}
						}
						for (int i = 0; i < 20; i++) {
							Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.4f).noGravity = true;
						}
					}
					if (Timer > 240) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
			Lighting.AddLight(NPC.Center + new Vector2(0, 20), 0.3f, 0.9f, 0.7f);
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.5f) * 0.92f;

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 50 : 4); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.IceTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
			}
		}
	}
}
