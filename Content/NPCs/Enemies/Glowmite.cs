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
	/// <summary>Gloomcap theme. A tiny glowing mite that darts in straight lines.</summary>
	public class Glowmite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(18, 16); Life(30, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.GlowingMushroom;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundMushroom;
		protected override bool Gate => DownedBossSystem.downedGloomcap;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGlowshroom;
		protected override float Chance => 0.025f;
		protected override int DashRate => 120;
		protected override float FlySpeed => 5f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<GlowcapFiber>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
