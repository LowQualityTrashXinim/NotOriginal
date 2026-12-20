using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Clockwork
{
	/// <summary>Tock: the slow half. Hangs above you and sends out a shockwave every beat, with sweeping hands every third.</summary>
	[AutoloadBossHead]
	public class ClockworkTock : ClockworkBase
	{
		protected override int PartnerType => ModContent.NPCType<ClockworkTick>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 84;
			NPC.height = 84;
			BossDefaults(22000, 34, 55, MusicID.Boss3, 10);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI() {
			if (!UpdateTarget(out Player player) || WindDown(player)) {
				return;
			}
			HoverTo(player.Center + new Vector2((float)System.Math.Sin(Main.GameUpdateCount * 0.01f) * 160f, -280f), 6f, 0.04f);
			if (OnBeat) {
				Counter++;
				ShockRing(NPC.Center, 6f, 900f, 45, HColor.Brass);
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f }, NPC.Center);
				if (Counter % 3 == 0) {
					float a = (player.Center - NPC.Center).ToRotation();
					Beam(NPC.Center, a - 0.8f, 50, HColor.Brass, 0.012f, true, 1200f);
					Beam(NPC.Center, a + 0.8f, 50, HColor.Brass, -0.012f, true, 1200f);
				}
				if (Overwound) {
					Ring(NPC.Center, 8, 6f, 44, HColor.Brass, Counter * 0.3f);
				}
				if (OnDownbeat) {
					// Downbeat: a ring of 24 bolts with a 3-bolt gap, aimed at a random side of the player.
					float gap = (player.Center - NPC.Center).ToRotation() + Main.rand.NextFloat(-0.8f, 0.8f);
					for (int i = 0; i < 24; i++) {
						float a = MathHelper.TwoPi * i / 24f;
						if (System.Math.Abs(MathHelper.WrapAngle(a - gap)) < MathHelper.TwoPi * 1.6f / 24f) {
							continue;
						}
						Shoot(NPC.Center, a.ToRotationVector2() * 6.5f, ModContent.ProjectileType<HOrb>(), 44, HColor.Brass, 0);
					}
				}
			}
			NPC.rotation = 0f;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 40 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}
}
