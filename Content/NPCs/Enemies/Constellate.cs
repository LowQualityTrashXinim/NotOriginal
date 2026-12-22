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
	/// <summary>Herald theme. A cluster of stars holding a shape. It scatters when broken.</summary>
	public class Constellate : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 30); Life(1680, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.YellowStarDust;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => DownedBossSystem.downedHerald;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool PhaseThrough => true;
		protected override int DeathBolts => 8;
		protected override int BoltColor => HColor.Star;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, NPC.damage * 3 / 4, 160, 4f, 3, 0.8f, 2, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<StarlitPlume>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
