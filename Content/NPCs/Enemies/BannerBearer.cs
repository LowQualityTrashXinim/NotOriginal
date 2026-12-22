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
	/// <summary>Mirrin theme. Its banner rallies nearby enemies and mends their wounds. Take it down first.</summary>
	public class BannerBearer : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(520, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Caverns;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Mirrin);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(150, 900f)) HealAllies(400f, NPC.lifeMax / 10);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<ValorShard>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
