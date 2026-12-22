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
	/// <summary>HBlood theme. It keeps the Blood Moon's horde on its feet.</summary>
	public class BloodShaman : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(24, 46); Life(280, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Blood;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => Main.bloodMoon && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool Enrages => true;
		protected override void Extra(Player player) {
			if (Every(200, 900f)) HealAllies(420f, NPC.lifeMax / 6);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Vertebrae, 2, 1, 3);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
