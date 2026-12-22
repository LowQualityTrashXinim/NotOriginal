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
	/// <summary>Miniboss, Beach2 theme. A giant crab that has never lost a fight on its beach.</summary>
	public class ReefTyrant : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(48, 34); Life(900, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Lunge(p, 11f, 4f),
			p => Aim(p, 4, 0.8f, 7f, NPC.damage, HColor.Ice, 3, false),
			p => Waves(NPC.damage * 3 / 4, HColor.Ice, 8f),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Ice, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.Seashell;
		protected override int MaterialMin => 3;
		protected override int MaterialMax => 6;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
