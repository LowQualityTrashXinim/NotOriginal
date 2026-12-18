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
using NotOriginal.Content.Items.Weapons.Summon;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	public class MirrorShade : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(22, 44); Life(9000, 80, 180, 0.1f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.Shatter; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override void Extra(Player player) {
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X * 1.05f, -5f, 5f);
		}
		public override Color? GetAlpha(Color drawColor) => new Color(200, 210, 255, 180);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<ShadeWhip>(), 20);
			Drop(npcLoot, ModContent.ItemType<MirrorEssence>(), 5);
		}
	}
}
