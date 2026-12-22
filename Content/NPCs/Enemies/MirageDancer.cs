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
	/// <summary>Matriarch theme. It flickers between dunes and throws sand blades from wherever it lands.</summary>
	public class MirageDancer : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 44); Life(85, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => DownedBossSystem.downedMatriarch;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Sand, NPC.damage * 3 / 4, 150, 7f, 3, 0.4f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<MirageSilk>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
