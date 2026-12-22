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
	/// <summary>Burrowmother theme. A stone mouth in the tunnel wall that spits gravel in arcs.</summary>
	public class PebbleSpitter : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(28, 24); Life(80, 6, 20, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Dirt;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Burrowmother);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.018f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Earth, NPC.damage * 3 / 4, 100, 8f, 3, 0.35f, 3, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<Loamhide>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
