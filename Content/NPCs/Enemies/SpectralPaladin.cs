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
	/// <summary>HDungeon theme. A dead paladin with a shield that still throws projectiles back.</summary>
	public class SpectralPaladin : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 48); Life(2560, 50, 92, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.DungeonSpirit;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override bool Reflecting => Timer % 360 < 140;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Ectoplasm, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
