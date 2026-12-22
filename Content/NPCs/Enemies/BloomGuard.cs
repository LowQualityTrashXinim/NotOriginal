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
	/// <summary>Heartbloom theme. It slowly regrows what you cut away.</summary>
	public class BloomGuard : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(28, 46); Life(2080, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.PinkFairy;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Heartbloom);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient && Timer % 240 == 0 && NPC.life < NPC.lifeMax) {
				int heal = NPC.lifeMax / 20;
				NPC.life = System.Math.Min(NPC.lifeMax, NPC.life + heal);
				NPC.HealEffect(heal);
				NPC.netUpdate = true;
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<BloomCore>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
