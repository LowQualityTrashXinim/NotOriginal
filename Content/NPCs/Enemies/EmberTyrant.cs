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
	/// <summary>Miniboss, Hell2 theme. A lord of the ash plains who rains embers and shakes the ground.</summary>
	public class EmberTyrant : MiniBoss
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(36, 56); Life(1185, 12, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Ring(NPC.damage, HColor.Brass, 5f, 340f),
			p => FallRow(p, 3, 80f, NPC.damage, HColor.Brass),
			p => Aim(p, 6, 1.2f, 8f, NPC.damage, HColor.Brass, 0, false),
		};
		protected override Action<Player> Phase2 => p => Waves(NPC.damage * 3 / 4, HColor.Brass, 8f);
		protected override int Rate => 150;
		protected override int Material => ItemID.Hellstone;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
