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
	/// <summary>Miniboss, Desert2 theme. A huge antlion that buries the desert in falling sand.</summary>
	public class SandTyrant : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(44, 36); Life(900, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => (s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert) && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Sand, 8f),
			p => FallRow(p, 3, 80f, NPC.damage, HColor.Sand),
			p => Summon<Sandling>(4),
		};
		protected override Action<Player> Phase2 => p => Lunge(p, 12f, 4f);
		protected override int Rate => 150;
		protected override int Material => ItemID.AntlionMandible;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
