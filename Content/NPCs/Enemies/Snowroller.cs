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
	/// <summary>Snow2 theme. A snowball that grows faster as it gets smaller.</summary>
	public class Snowroller : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 2;
		protected override void Stats() { Size(28, 28); Life(75, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override bool Enrages => true;
		protected override int ContactDebuff => BuffID.Chilled;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.IceBlock, 1, 3, 8);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
