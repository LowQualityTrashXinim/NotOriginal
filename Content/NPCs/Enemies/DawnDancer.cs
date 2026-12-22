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
	/// <summary>Empress theme. It spins and scatters a ring of rainbow bolts wherever it appears.</summary>
	public class DawnDancer : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(1295, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Pixie;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => NPC.downedEmpressOfLight;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow && !Main.dayTime;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(200, 700f)) Burst(12, 5f, NPC.damage, HColor.Petal);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.SoulofLight, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
