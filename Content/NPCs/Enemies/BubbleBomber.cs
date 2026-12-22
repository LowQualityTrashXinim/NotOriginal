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
	/// <summary>Fishron theme. It drops heavy bubbles that burst when they land.</summary>
	public class BubbleBomber : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(28, 24); Life(1510, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => NPC.downedFishron;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(150, 700f)) Fall(player.Center.X + Main.rand.NextFloat(-60f, 60f), player.Center.Y, NPC.damage, HColor.Ice, 40);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.TruffleWorm, 25);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
