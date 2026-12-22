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
	/// <summary>Golem theme. A temple guard that shoots fireballs from behind its stone face.</summary>
	public class SunstoneSentry : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 30); Life(2285, 50, 92, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple || s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Brass, NPC.damage * 3 / 4, 110, 8f, 3, 0.4f, 0, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BeetleHusk, 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
