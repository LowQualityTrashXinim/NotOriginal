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
	/// <summary>Hell2 theme. A drip of molten rock that hops toward heat.</summary>
	public class Magmite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 20); Life(100, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.OnFire;
		protected override int ContactTicks => 180;
		protected override int DeathBolts => 4;
		protected override int BoltColor => HColor.Brass;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Hellstone, 1, 2, 5);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
