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
	/// <summary>WallOfFlesh theme. It latches on and heals itself while touching you.</summary>
	public class FleshLeech : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 18); Life(290, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Blood;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight;
		protected override float Chance => 0.025f;
		protected override int DashRate => 120;
		protected override float FlySpeed => 5f;
		protected override void Extra(Player player) {
			if (NPC.Hitbox.Intersects(player.Hitbox) && Timer % 30 == 0 && NPC.life < NPC.lifeMax) {
				NPC.life = System.Math.Min(NPC.lifeMax, NPC.life + NPC.lifeMax / 10);
				NPC.HealEffect(NPC.lifeMax / 10);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.SoulofNight, 4, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
