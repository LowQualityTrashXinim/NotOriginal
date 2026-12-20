using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Lanternkeeper
{
	/// <summary>
	/// A lantern the Lanternkeeper hangs during Blackout (ai[0] = the Lanternkeeper). While any is lit she takes 50% less
	/// damage. In Master Mode each lantern also spits a wisp every 2s.
	/// </summary>
	public class HangingLantern : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2;
			NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
		}

		public override void SetDefaults() {
			NPC.width = 20;
			NPC.height = 30;
			NPC.lifeMax = 150;
			NPC.defense = 4;
			NPC.damage = 0;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.HitSound = SoundID.Shatter;
			NPC.DeathSound = SoundID.Shatter;
			NPC.aiStyle = -1;
		}

		public override void AI() {
			int keeper = (int)NPC.ai[0];
			if (keeper < 0 || keeper >= Main.maxNPCs || !Main.npc[keeper].active || Main.npc[keeper].type != ModContent.NPCType<Lanternkeeper>()) {
				NPC.active = false;
				return;
			}
			NPC.ai[1]++;
			NPC.velocity = new Vector2(0f, (float)System.Math.Sin(NPC.ai[1] * 0.05f) * 0.4f);
			Lighting.AddLight(NPC.Center, 0.3f, 0.9f, 0.7f);
			if (Main.masterMode && NPC.ai[1] % 120 == 60 && Main.netMode != NetmodeID.MultiplayerClient) {
				Player target = Main.player[Main.npc[keeper].target];
				Vector2 v = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 5f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<HOrb>(), 16, 0f, Main.myPlayer, HColor.Wisp, 1);
			}
		}

		public override void FindFrame(int frameHeight) {
			NPC.frame.Y = (int)(Main.GameUpdateCount / 8 % 2) * frameHeight;
		}

		public override bool CheckActive() => false;

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server && NPC.life <= 0) {
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.4f).noGravity = true;
				}
			}
		}
	}
}
