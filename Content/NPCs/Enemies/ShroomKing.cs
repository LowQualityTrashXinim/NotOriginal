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
	/// <summary>Miniboss, Mushroom2 theme. The biggest cap in the cave. Its spores fill the air.</summary>
	public class ShroomKing : MiniBoss
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(44, 40); Life(720, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.GlowingMushroom;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundMushroom;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGlowshroom && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Summon<Capling>(4),
			p => Zone(p.Center, NPC.damage, HColor.Wisp, 80f, 50),
			p => Aim(p, 5, 1.0f, 6f, NPC.damage, HColor.Wisp, 0, false),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Wisp, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.GlowingMushroom;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
