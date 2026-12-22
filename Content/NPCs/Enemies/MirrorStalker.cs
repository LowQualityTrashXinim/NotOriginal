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
	/// <summary>Mimesis theme. It steps through you to your other side and strikes from there.</summary>
	public class MirrorStalker : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 44); Life(2940, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && (s.Player.ZoneOverworldHeight || s.Player.ZoneRockLayerHeight);
		protected override float Chance => 0.025f;
		protected override bool PhaseThrough => true;
		protected override void Extra(Player player) {
			if (Every(220, 700f)) {
				NPC.Center = new Vector2(2f * player.Center.X - NPC.Center.X, NPC.Center.Y);
				NPC.netUpdate = true;
				Aim(player, 3, 0.3f, 9f, NPC.damage * 3 / 4, HColor.Steel, 0, true);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<MirrorEssence>(), 6, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
