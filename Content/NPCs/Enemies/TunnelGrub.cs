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
	/// <summary>Burrowmother theme. One of the Burrowmother's larvae. It bursts into stone chips when it dies.</summary>
	public class TunnelGrub : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 2;
		protected override void Stats() { Size(32, 18); Life(65, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Dirt;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Burrowmother);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override int DeathBolts => 5;
		protected override int BoltColor => HColor.Earth;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<Loamhide>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
