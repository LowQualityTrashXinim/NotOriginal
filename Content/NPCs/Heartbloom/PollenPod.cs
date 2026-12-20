using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Heartbloom
{
	/// <summary>A pollen pod that orbits the Heartbloom (ai[0] = heart, ai[1] = slot) and spits petals.</summary>
	public class PollenPod : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2;
			NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
		}

		public override void SetDefaults() {
			NPC.width = 34;
			NPC.height = 34;
			NPC.lifeMax = 2500;
			NPC.defense = 20;
			NPC.damage = 60;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.aiStyle = -1;
		}

		public override void AI() {
			int heart = (int)NPC.ai[0];
			if (heart < 0 || heart >= Main.maxNPCs || !Main.npc[heart].active || Main.npc[heart].type != ModContent.NPCType<Heartbloom>()) {
				NPC.active = false;
				return;
			}
			NPC parent = Main.npc[heart];
			float angle = Main.GameUpdateCount * 0.02f + NPC.ai[1] * MathHelper.PiOver2;
			NPC.Center = parent.Center + angle.ToRotationVector2() * 150f;
			NPC.velocity = Vector2.Zero;
			NPC.ai[2]++;
			if (NPC.ai[2] % (Main.masterMode ? 50 : 100) == NPC.ai[1] * 10 && Main.netMode != NetmodeID.MultiplayerClient) {
				Player target = Main.player[parent.target];
				Vector2 v = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 7f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<HOrb>(), 30, 0f, Main.myPlayer, HColor.Petal);
			}
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment) {
			if (Main.masterMode) {
				NPC.lifeMax = (int)(NPC.lifeMax * 1.5f);
			}
		}

		public override void FindFrame(int frameHeight) {
			NPC.frame.Y = (int)(Main.GameUpdateCount / 10 % 2) * frameHeight;
		}

		public override bool CheckActive() => false;

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server && NPC.life <= 0) {
				for (int i = 0; i < 25; i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PinkFairy, 0, 0, 100, default, 1.3f);
				}
			}
		}
	}
}
