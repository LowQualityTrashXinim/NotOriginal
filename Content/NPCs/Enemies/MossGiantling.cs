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
	/// <summary>Colossus theme. A small piece of the Verdant Colossus that walked off on its own.</summary>
	public class MossGiantling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(36, 50); Life(285, 15, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Colossus);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.018f;
		protected override bool FrontArmor => true;
		protected override void Extra(Player player) {
			if (Every(260, 600f)) Waves(NPC.damage * 2 / 3, HColor.Leaf, 6f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<Thornhide>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
