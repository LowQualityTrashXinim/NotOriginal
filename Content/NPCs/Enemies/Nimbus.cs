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
	/// <summary>Sky2 theme. A little cloud that rains on you, sharply.</summary>
	public class Nimbus : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 24); Life(40, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Cloud;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(200, 500f)) Fall(player.Center.X, player.Center.Y, NPC.damage, HColor.Ice, 50);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Feather, 2, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
