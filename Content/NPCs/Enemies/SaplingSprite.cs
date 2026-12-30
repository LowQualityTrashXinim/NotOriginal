using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Magic;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	public class SaplingSprite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(24, 24); Life(30, 2, 10); NPC.HitSound = SoundID.NPCHit7; }
		protected override int HitDust => DustID.Grass;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, Flat(10), 110, 6f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<TwigsnapWand>(), 25);
	}
}
