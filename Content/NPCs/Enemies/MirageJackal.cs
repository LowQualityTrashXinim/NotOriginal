using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Weapons.Ranged;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Fast, and shimmers in and out of sight.</summary>
	public class MirageJackal : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 26); Life(110, 10, 24); NPC.HitSound = SoundID.NPCHit6; NPC.DeathSound = SoundID.NPCDeath4; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert && s.Player.ZoneOverworldHeight;
		protected override void Extra(Player player) {
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X * 1.04f, -4f, 4f);
			NPC.alpha = (int)(90 + 80 * System.Math.Sin(Timer * 0.05f));
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<JackalFangs>(), 25);
			Drop(npcLoot, ModContent.ItemType<MirageMirrorShard>(), 40);
		}
	}
}
