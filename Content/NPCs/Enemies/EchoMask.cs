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
	/// <summary>Mimesis theme. Hitting it makes it throw shards back at you.</summary>
	public class EchoMask : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 24); Life(2350, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && (s.Player.ZoneOverworldHeight || s.Player.ZoneRockLayerHeight);
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (NPC.justHit && NPC.localAI[2] <= 0f && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.localAI[2] = 60f;
				Burst(6, 7f, NPC.damage, HColor.Steel, true);
			}
			if (NPC.localAI[2] > 0f) NPC.localAI[2]--;
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<MirrorEssence>(), 6, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
