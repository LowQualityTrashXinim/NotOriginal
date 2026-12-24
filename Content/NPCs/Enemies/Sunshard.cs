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
	/// <summary>PostGolem theme. A piece of the temple's sun stone that came loose and kept burning.</summary>
	public class Sunshard : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 24); Life(1510, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple || s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Brass, NPC.damage * 3 / 4, 100, 9f, 3, 0.25f, 0, false);
		protected override int DeathBolts => 6;
		protected override int BoltColor => HColor.Brass;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BeetleHusk, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
