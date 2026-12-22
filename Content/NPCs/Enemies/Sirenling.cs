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
	/// <summary>Cantor theme. A young siren. Its notes chase you.</summary>
	public class Sirenling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 26); Life(250, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => DownedBossSystem.downedCantor;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ice, NPC.damage * 3 / 4, 130, 6f, 1, 0f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<SirenScale>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
