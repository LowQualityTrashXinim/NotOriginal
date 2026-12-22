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
	/// <summary>HCrimson theme. A mass of clots that splits into Clotspawn, which split again.</summary>
	public class BloodClotMass : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(34, 28); Life(540, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.IchorTorch;
		protected override IBestiaryInfoElement Biome => Biomes.TheCrimson;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneCrimson;
		protected override float Chance => 0.025f;
		protected override int SplitType => ModContent.NPCType<Clotspawn>();
		protected override int SplitCount => 2;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Ichor, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
