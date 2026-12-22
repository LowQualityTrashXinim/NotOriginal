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
	/// <summary>HCavern theme. It sleeps in crystal and shatters into shards when it dies.</summary>
	public class CrystalBurrower : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(32, 24); Life(520, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.Caverns;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override float AmbushRange => 130f;
		protected override int DeathBolts => 6;
		protected override int BoltColor => HColor.Petal;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.SoulofNight, 5);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
