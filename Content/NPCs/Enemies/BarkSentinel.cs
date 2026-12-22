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
	/// <summary>Rootwarden theme. A young tree that took up the Rootwarden's duty. Its bark front shrugs off half of every blow, and it stamps roots through the soil.</summary>
	public class BarkSentinel : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 44); Life(105, 7, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.WoodFurniture;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => DownedBossSystem.downedRootwarden;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && Main.dayTime;
		protected override float Chance => 0.025f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(240, 500f)) Waves(NPC.damage * 2 / 3, HColor.Leaf, 5f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<Heartwood>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
