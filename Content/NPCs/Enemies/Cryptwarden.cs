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
	/// <summary>Dungeon2 theme. A dungeon guard still on duty. Its shield blocks from the front.</summary>
	public class Cryptwarden : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 42); Life(230, 15, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Bone;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon && !NPC.downedPlantBoss;
		protected override float Chance => 0.025f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(300, 400f)) Lunge(player, 8f, 2f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.GoldenKey, 40);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
