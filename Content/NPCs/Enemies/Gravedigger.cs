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
	/// <summary>Graveyard theme. It digs up company: restless corpses that follow it.</summary>
	public class Gravedigger : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 44); Life(80, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Bone;
		protected override IBestiaryInfoElement Biome => Biomes.Graveyard;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGraveyard;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(300, 600f)) Summon<RestlessCorpse>(4);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Bone, 2, 1, 3);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
