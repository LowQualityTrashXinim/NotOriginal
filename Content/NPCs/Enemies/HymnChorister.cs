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
	/// <summary>Unwritten theme. It sings hymns that wound you and mend its kin.</summary>
	public class HymnChorister : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 34); Life(2940, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.GoldFlame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Unwritten);
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(200, 700f)) {
				Ring(NPC.damage, HColor.Holy, 4f, 300f);
				HealAllies(400f, NPC.lifeMax / 12);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<EldritchSigil>(), 6, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
