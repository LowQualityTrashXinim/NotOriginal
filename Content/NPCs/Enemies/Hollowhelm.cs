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
	/// <summary>Dungeon2 theme. An empty helmet that hops after intruders.</summary>
	public class Hollowhelm : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 22); Life(115, 15, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Bone;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon && !NPC.downedPlantBoss;
		protected override float Chance => 0.025f;
		protected override bool FrontArmor => true;
		protected override int DeathBolts => 4;
		protected override int BoltColor => HColor.Steel;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.GoldenKey, 40);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
