using System;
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
	/// <summary>Miniboss, Jungle2 theme. A hive's guard captain. It sends stinglets ahead and dives after them.</summary>
	public class HiveOverseer : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 36); Life(1385, 12, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && !Main.hardMode;
		protected override int ContactDebuff => BuffID.Poisoned;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Summon<Stinglet>(4),
			p => Aim(p, 3, 0.4f, 8f, NPC.damage, HColor.Leaf, 0, false),
			p => Dash(p, 13f),
		};
		protected override Action<Player> Phase2 => p => Zone(p.Center, NPC.damage, HColor.Leaf, 90f, 50);
		protected override int Rate => 150;
		protected override int Material => ItemID.JungleSpores;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
