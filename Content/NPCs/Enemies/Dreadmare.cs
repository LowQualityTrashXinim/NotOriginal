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
	/// <summary>HNight theme. A bad dream with teeth. Its touch drains your mana.</summary>
	public class Dreadmare : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 30); Life(630, 32, 74, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool Phased => Timer % 360 < 120;
		protected override int ManaBurn => 20;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Eclipse, NPC.damage * 3 / 4, 140, 6f, 2, 0.3f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.SoulofNight, 4);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
