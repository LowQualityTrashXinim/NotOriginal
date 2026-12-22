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
	/// <summary>Herald theme. A star that never stopped falling. It streaks at you.</summary>
	public class CometRunner : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 22); Life(1340, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.YellowStarDust;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => DownedBossSystem.downedHerald;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override int DashRate => 90;
		protected override float FlySpeed => 6f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<StarlitPlume>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
