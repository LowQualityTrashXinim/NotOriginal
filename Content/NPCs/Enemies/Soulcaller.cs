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
	/// <summary>HDungeon theme. It pulls spirits out of the walls and sends them after you.</summary>
	public class Soulcaller : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 40); Life(1150, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.DungeonSpirit;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(400, 600f)) HealAllies(300f, 150);
		}
		protected override EnemyShot? Shot => new EnemyShot(HColor.Wisp, NPC.damage * 3 / 4, 120, 7f, 3, 0.4f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Ectoplasm, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
