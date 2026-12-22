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
	/// <summary>Miniboss, HOcean theme. A young sea serpent that has learned to swim through the air.</summary>
	public class LeviathanCalf : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(56, 30); Life(4365, 24, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Dash(p, 14f),
			p => Ring(NPC.damage, HColor.Ice, 5f, 340f),
			p => Aim(p, 5, 0.8f, 8f, NPC.damage, HColor.Ice, 0, false),
		};
		protected override Action<Player> Phase2 => p => FallRow(p, 5, 70f, NPC.damage, HColor.Ice);
		protected override int Rate => 150;
		protected override int Material => ItemID.SharkFin;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
