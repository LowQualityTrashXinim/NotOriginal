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
	/// <summary>Refractor theme. It splits the light it walks through into shards.</summary>
	public class PrismCrawler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(32, 24); Life(520, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Pixie;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => DownedBossSystem.downedRefractor;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override float Chance => 0.025f;
		protected override int DeathBolts => 6;
		protected override int BoltColor => HColor.Holy;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, NPC.damage * 3 / 4, 200, 7f, 4, 1.6f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<PrismShard>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
