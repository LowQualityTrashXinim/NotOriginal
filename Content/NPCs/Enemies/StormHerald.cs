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
	/// <summary>Miniboss, Rain theme. It rides in on the rain and brings lightning with it.</summary>
	public class StormHerald : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 40); Life(575, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => Main.raining && s.Player.ZoneOverworldHeight;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Snipe(p, NPC.damage, HColor.Star),
			p => FallRow(p, 3, 90f, NPC.damage, HColor.Star),
			p => Ring(NPC.damage, HColor.Star, 5f, 340f),
		};
		protected override Action<Player> Phase2 => p => Aim(p, 8, 2.0f, 7f, NPC.damage, HColor.Star, 0, false);
		protected override int Rate => 150;
		protected override int Material => ItemID.RainCloud;
		protected override int MaterialMin => 8;
		protected override int MaterialMax => 14;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
