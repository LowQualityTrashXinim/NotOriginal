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
	/// <summary>Fishron theme. A stormborn fish that spins up whirlpool rings.</summary>
	public class TyphoonSpawn : W6Enemy
	{
		protected override Archetype Kind => Archetype.Swimmer;
		protected override int Frames => 2;
		protected override void Stats() { Size(36, 22); Life(2110, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => NPC.downedFishron;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		protected override float Chance => 0.025f;
		protected override int DeathBolts => 0;
		protected override void Extra(Player player) {
			if (Every(240, 500f)) Ring(NPC.damage, HColor.Ice, 5f, 260f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.TruffleWorm, 25);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
