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
	/// <summary>Eclipse theme. Half the time, it throws your projectiles back at you.</summary>
	public class UmbralMirror : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(2080, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => Main.eclipse && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool Reflecting => Timer % 300 < 150;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BrokenHeroSword, 40);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
