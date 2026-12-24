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
	/// <summary>PostGolem theme. A beetle that wore down Golem's halls with its horn.</summary>
	public class Beetlelord : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(36, 30); Life(3840, 60, 108, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple || s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override bool Enrages => true;
		protected override void Extra(Player player) {
			if (Every(260, 500f)) Dash(player, 12f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BeetleHusk, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
