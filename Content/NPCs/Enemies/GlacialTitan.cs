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
	/// <summary>Miniboss, HSnow theme. A giant made of an entire glacier.</summary>
	public class GlacialTitan : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(44, 62); Life(6760, 30, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Ice, 8f),
			p => FallRow(p, 5, 64f, NPC.damage, HColor.Ice),
			p => Aim(p, 5, 0.8f, 8f, NPC.damage, HColor.Ice, 0, true),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Ice, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.FrostCore;
		protected override int MaterialMin => 2;
		protected override int MaterialMax => 3;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
