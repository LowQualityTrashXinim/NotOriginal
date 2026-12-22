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
	/// <summary>Eclipse theme. It's only solid when it swings.</summary>
	public class ShadowReaper : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(28, 40); Life(1230, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => Main.eclipse && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool Phased => Timer % 300 < 100;
		protected override int DashRate => 100;
		protected override float FlySpeed => 6f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BrokenHeroSword, 40);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
