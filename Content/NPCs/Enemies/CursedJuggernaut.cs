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
	/// <summary>Miniboss, HCorrupt theme. Corruption grown into armor and given legs.</summary>
	public class CursedJuggernaut : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(44, 56); Life(6240, 30, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.CursedTorch;
		protected override IBestiaryInfoElement Biome => Biomes.TheCorruption;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneCorrupt;
		protected override bool FrontArmor => true;
		protected override int ContactDebuff => BuffID.CursedInferno;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Lunge(p, 12f, 4f),
			p => Zone(p.Center, NPC.damage, HColor.Leaf, 80f, 50),
			p => Waves(NPC.damage * 3 / 4, HColor.Leaf, 8f),
		};
		protected override Action<Player> Phase2 => p => Aim(p, 6, 1.0f, 7f, NPC.damage, HColor.Leaf, 1, false);
		protected override int Rate => 150;
		protected override int Material => ItemID.CursedFlame;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
