using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Splits in two the first time it drops below half life.</summary>
	public class ShatteredEcho : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(6000, 70, 170, 0.3f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.Shatter; }
		protected override int HitDust => DustID.Silver;
		protected override int DashRate => 110;
		protected override float FlySpeed => 6f;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override void Extra(Player player) {
			if (NPC.ai[3] == 0 && NPC.life < NPC.lifeMax / 2 && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.ai[3] = 1;
				NPC.netUpdate = true;
				int copy = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, Type, 0, 0, 0, 0, 1);
				if (copy < Main.maxNPCs) {
					Main.npc[copy].life = NPC.life;
					Main.npc[copy].netUpdate = true;
				}
			}
		}
	}
}
