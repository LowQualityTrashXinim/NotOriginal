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
	/// <summary>HIceCaves theme. A walking glacier. Each stomp sends ice along the floor.</summary>
	public class Glacierback : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 30); Life(830, 30, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundSnow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(280, 500f)) Waves(NPC.damage * 2 / 3, HColor.Ice, 7f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.FrostCore, 20);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
