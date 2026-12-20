using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.NPCs.Clockwork
{
	/// <summary>Tick: the fast half. Dashes, then circles you and fires on the beat.</summary>
	[AutoloadBossHead]
	public class ClockworkTick : ClockworkBase
	{
		protected override int PartnerType => ModContent.NPCType<ClockworkTock>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 44;
			NPC.height = 44;
			BossDefaults(22000, 30, 55, MusicID.Boss3, 10);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				if (IsServer && !NPC.AnyNPCs(PartnerType)) {
					NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 200, PartnerType, 0, 0, 0, 0, 0, NPC.target);
				}
			}
			if (!UpdateTarget(out Player player) || WindDown(player)) {
				return;
			}
			Timer++;
			if (OnDownbeat) {
				// Downbeat: dash at the player together with Tock's ring.
				NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 19f;
				SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.1f }, NPC.Center);
			}
			if (StateRaw == 0) {
				// Three dashes.
				int windup = Overwound ? 16 : 24;
				int cycle = windup + 28;
				int phase = (int)Timer % cycle;
				if (phase < windup) {
					HoverTo(player.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitX) * 320f, 12f, 0.12f);
				}
				else if (phase == windup) {
					NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 17f;
					SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.4f }, NPC.Center);
				}
				if (Timer >= cycle * 3) {
					SetState(1);
				}
			}
			else {
				// Circle and fire on the beat.
				float angle = Timer * 0.03f;
				HoverTo(player.Center + angle.ToRotationVector2() * 320f, 16f, 0.15f);
				if (OnBeat) {
					Fan(NPC.Center, player.Center, Overwound ? 5 : 3, 0.5f, 10f, 46, HColor.Brass);
					SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.6f }, NPC.Center);
				}
				if (Timer > 240) {
					SetState(0);
				}
			}
			NPC.rotation += 0.2f + NPC.velocity.Length() * 0.02f;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 30 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}
}
