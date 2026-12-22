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
	/// <summary>Night2 theme. A little bird that steals shiny things. Your coins count.</summary>
	public class Starsnatcher : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 20); Life(30, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override int StealCoins => 100;
		protected override float FlySpeed => 5f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.FallenStar, 5);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
