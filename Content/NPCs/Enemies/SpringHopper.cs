using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Clockwork theme. A coiled spring that jumps far higher than it should.</summary>
	public class SpringHopper : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 26); Life(720, 32, 74, 0.5f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; }
		protected override int HitDust => DustID.Copper;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Clockwork);
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (NPC.velocity.Y < -2f && NPC.localAI[2] == 0f) {
				NPC.velocity.Y *= 1.6f;
				NPC.localAI[2] = 1f;
			}
			else if (NPC.velocity.Y == 0f) NPC.localAI[2] = 0f;
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<CogAlloy>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
