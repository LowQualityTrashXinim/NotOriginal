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
	/// <summary>Heartbloom theme. A spark of Heartbloom's pollen that throws petals.</summary>
	public class PetalSprite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(20, 20); Life(670, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.PinkFairy;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Heartbloom);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Petal, NPC.damage * 3 / 4, 100, 6f, 1, 0f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<BloomCore>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
