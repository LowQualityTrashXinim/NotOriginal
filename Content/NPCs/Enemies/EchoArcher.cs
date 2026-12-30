using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Ranged;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Teleports away and fires volleys of arrows.</summary>
	public class EchoArcher : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(24, 44); Life(420, 22, 45, 0.4f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Steel, Flat(44), 80, 10f, 3, 0.25f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<HollowLongbow>(), 20);
	}
}
