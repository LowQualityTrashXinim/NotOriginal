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
	/// <summary>Original theme. A splinter of the first world. Its sparks seek you out.</summary>
	public class PrimalShard : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 26); Life(2645, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => DownedBossSystem.downedOriginal;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool PhaseThrough => true;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Brass, NPC.damage * 3 / 4, 150, 6f, 4, 1.2f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<OriginFragment>(), 6, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
