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
	/// <summary>Marble theme. A statue that throws marble spears.</summary>
	public class MarbleSentinel : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(24, 42); Life(230, 15, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Marble;
		protected override IBestiaryInfoElement Biome => Biomes.Marble;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneMarble;
		protected override float Chance => 0.025f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(300, 500f)) Aim(player, 3, 0.3f, 9f, NPC.damage * 2 / 3, HColor.Holy);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Ruby, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
