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
	/// <summary>Miniboss, HNight theme. The night itself, given a shape and a temper.</summary>
	public class NightSovereign : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(44, 44); Life(7560, 32, 74, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override bool Phased => Timer % 400 < 120;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Dash(p, 14f),
			p => { for (int i = 0; i < 1; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 0.0f) * 0f, NPC.damage, HColor.Eclipse); },
			p => Aim(p, 5, 0.8f, 7f, NPC.damage, HColor.Eclipse, 1, false),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Eclipse, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.SoulofNight;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
