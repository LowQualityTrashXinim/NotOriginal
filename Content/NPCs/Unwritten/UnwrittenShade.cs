using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Unwritten
{
	/// <summary>A shade the Unwritten leaves behind when it abandons the fight. ai[0] = the god.</summary>
	public class UnwrittenShade : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
		}

		public override void SetDefaults() {
			NPC.width = 50;
			NPC.height = 70;
			NPC.lifeMax = 60000;
			NPC.defense = 80;
			NPC.damage = 200;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.aiStyle = -1;
			NPC.HitSound = SoundID.NPCHit54;
			NPC.DeathSound = SoundID.NPCDeath52;
		}

		public override void AI() {
			NPC.TargetClosest(false);
			Player player = Main.player[NPC.target];
			if (!player.active || player.dead) {
				NPC.velocity.Y -= 0.3f;
				NPC.EncourageDespawn(10);
				return;
			}
			NPC.ai[1]++;
			int cycle = (int)NPC.ai[1] % 120;
			if (cycle < 70) {
				Vector2 goal = player.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitY) * 300f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.05f, 0.1f);
			}
			else if (cycle == 70) {
				NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 16f;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					for (int i = 0; i < 12; i++) {
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (MathHelper.TwoPi * i / 12f).ToRotationVector2() * 6f,
							ModContent.ProjectileType<HShard>(), 85, 0f, Main.myPlayer, HColor.Holy);
					}
				}
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
		}

		public override void FindFrame(int frameHeight) {
			NPC.frame.Y = (int)(Main.GameUpdateCount / 6 % 4) * frameHeight;
		}

		public override bool CheckActive() => false;

		public override Color? GetAlpha(Color drawColor) => new Color(120, 110, 160, 160);
	}
}
