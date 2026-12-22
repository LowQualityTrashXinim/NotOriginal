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
	/// <summary>Miniboss, HHallow theme. Three crystal heads that fire beams in a fan.</summary>
	public class CrystalHydra : MiniBoss
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(44, 50); Life(6860, 24, 58, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Pixie;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => { for (int i = 0; i < 3; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 1.0f) * 0.5f, NPC.damage, HColor.Petal); },
			p => Aim(p, 8, 1.6f, 8f, NPC.damage, HColor.Petal, 0, true),
			p => Summon<PixieMote>(6),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Petal, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.SoulofLight;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
