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
	/// <summary>UGJungle theme. A jungle bulb that spits thorns.</summary>
	public class Barbspitter : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 28); Life(175, 12, 34, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => NPC.downedQueenBee || NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight && !Main.hardMode;
		protected override float Chance => 0.018f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, NPC.damage * 3 / 4, 100, 9f, 2, 0.15f, 0, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Stinger, 2, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
