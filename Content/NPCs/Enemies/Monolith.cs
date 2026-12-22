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
	/// <summary>Granite theme. It aims a line of light at you, then fires along it.</summary>
	public class Monolith : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 40); Life(235, 12, 34, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Granite;
		protected override IBestiaryInfoElement Biome => Biomes.Granite;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGranite;
		protected override float Chance => 0.018f;
		protected override void Extra(Player player) {
			if (Every(200, 900f)) Snipe(player, NPC.damage, HColor.Ice);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Sapphire, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
