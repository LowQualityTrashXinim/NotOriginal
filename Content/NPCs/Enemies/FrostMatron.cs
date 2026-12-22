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
	/// <summary>Miniboss, Snow2 theme. Queen of the snow birds. Ice falls wherever she looks.</summary>
	public class FrostMatron : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 40); Life(575, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Aim(p, 5, 0.9f, 7f, NPC.damage, HColor.Ice, 0, true),
			p => FallRow(p, 4, 70f, NPC.damage, HColor.Ice),
			p => Ring(NPC.damage, HColor.Ice, 5f, 340f),
		};
		protected override Action<Player> Phase2 => p => Summon<Frostkite>(3);
		protected override int Rate => 150;
		protected override int Material => ItemID.IceBlock;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
