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
	/// <summary>QueenSlime theme. Hitting it may chip off crystal shards that fly back at you.</summary>
	public class PrismaticSlime : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(28, 24); Life(415, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.PinkFairy;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => NPC.downedQueenSlime;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (NPC.justHit && Main.rand.NextBool(3) && Main.netMode != NetmodeID.MultiplayerClient) Burst(4, 6f, NPC.damage, HColor.Petal, true);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Gel, 1, 3, 8);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
