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
	/// <summary>HTemple theme. It stands like a statue until you pass, then walks after you.</summary>
	public class TrapGolem : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(32, 48); Life(2720, 50, 92, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple;
		protected override float Chance => 0.018f;
		protected override float AmbushRange => 140f;
		protected override bool FrontArmor => true;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.LunarTabletFragment, 4, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
