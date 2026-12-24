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
	/// <summary>UGJungle theme. She grows thorns under your feet.</summary>
	public class Thornmaiden : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 38); Life(95, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => NPC.downedQueenBee || NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(220, 500f)) Zone(player.Bottom, NPC.damage, HColor.Leaf, 40f, 40);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Stinger, 2, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
