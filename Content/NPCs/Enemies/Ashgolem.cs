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
	/// <summary>Hell2 theme. Slow and heavy. Each stamp sends fire along the ground.</summary>
	public class Ashgolem : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 44); Life(285, 15, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight && !Main.hardMode;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(260, 400f)) Waves(NPC.damage * 2 / 3, HColor.Brass, 6f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Hellstone, 1, 2, 5);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
