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
	/// <summary>QueenBee theme. A guard bee that patrols the jungle in fast dives.</summary>
	public class HiveDrone : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(20, 18); Life(75, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Honey;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedQueenBee;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override float Chance => 0.025f;
		protected override int DashRate => 80;
		protected override float FlySpeed => 6f;
		protected override int ContactDebuff => BuffID.Poisoned;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BeeWax, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
