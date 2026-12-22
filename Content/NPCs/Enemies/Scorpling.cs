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
	/// <summary>Desert2 theme. A young scorpion that jumps to sting.</summary>
	public class Scorpling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 22); Life(60, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => (s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert) && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.Poisoned;
		protected override void Extra(Player player) {
			if (Every(200, 300f)) Lunge(player, 8f, 3f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.AntlionMandible, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
