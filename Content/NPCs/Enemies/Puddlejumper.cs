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
	/// <summary>Rain theme. A frog that splashes out ripples every time it lands.</summary>
	public class Puddlejumper : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 20); Life(45, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => Main.raining && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.Wet;
		protected override void Extra(Player player) {
			if (NPC.velocity.Y == 0f && NPC.oldVelocity.Y > 4f && Main.netMode != NetmodeID.MultiplayerClient) Waves(NPC.damage / 2, HColor.Ice, 5f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BottledWater, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
