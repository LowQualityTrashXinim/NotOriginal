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
	/// <summary>Refractor theme. A floating lens that focuses light into a beam.</summary>
	public class LensSprite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 22); Life(250, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Pixie;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => DownedBossSystem.downedRefractor;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(240, 600f)) Beam((player.Center - NPC.Center).ToRotation(), NPC.damage, HColor.Holy);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<PrismShard>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
