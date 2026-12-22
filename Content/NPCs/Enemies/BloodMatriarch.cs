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
	/// <summary>Miniboss, BloodMoon theme. The Blood Moon's mother. It births clots and dives at you.</summary>
	public class BloodMatriarch : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(44, 40); Life(1385, 12, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Blood;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => Main.bloodMoon && s.Player.ZoneOverworldHeight && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Summon<Clotspawn>(3),
			p => Aim(p, 4, 0.8f, 7f, NPC.damage, HColor.Blood, 1, false),
			p => Dash(p, 13f),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Blood, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.Vertebrae;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
