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
	/// <summary>Miniboss, Night2 theme. A bad dream that stays after you wake up.</summary>
	public class NightTerror : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 40); Life(575, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight && !Main.hardMode;
		protected override bool Phased => Timer % 400 < 120;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Dash(p, 13f),
			p => Aim(p, 3, 0.5f, 7f, NPC.damage, HColor.Eclipse, 1, false),
			p => Blink(p),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Eclipse, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.FallenStar;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
