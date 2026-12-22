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
	/// <summary>Archivist theme. It writes a glyph under your feet. Step off before the ink dries.</summary>
	public class InkScribe : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(765, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => DownedBossSystem.downedArchivist;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(150, 700f)) Zone(player.Center, NPC.damage, HColor.Ink, 60f, 55);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<ArchiveFragment>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
