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
	/// <summary>Miniboss, HSky theme. The eldest of the sky's beasts. It calls its young when hurt.</summary>
	public class SkyTyrant : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(48, 36); Life(4365, 24, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Cloud;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Dash(p, 14f),
			p => Snipe(p, NPC.damage, HColor.Star),
			p => Aim(p, 6, 1.0f, 8f, NPC.damage, HColor.Star, 0, false),
		};
		protected override Action<Player> Phase2 => p => Summon<WyvernHatchling>(3);
		protected override int Rate => 150;
		protected override int Material => ItemID.SoulofFlight;
		protected override int MaterialMin => 8;
		protected override int MaterialMax => 14;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
