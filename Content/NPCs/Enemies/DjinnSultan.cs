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
	/// <summary>Miniboss, HDesert theme. The ruler of the sandstorm. It never stays in one place.</summary>
	public class DjinnSultan : MiniBoss
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(36, 56); Life(3430, 24, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => FallRow(p, 4, 80f, NPC.damage, HColor.Sand),
			p => { for (int i = 0; i < 1; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 0.0f) * 0f, NPC.damage, HColor.Sand); },
			p => { Blink(p); Aim(p, 5, 0.6f, 8f, NPC.damage, HColor.Sand, 0, false); },
		};
		protected override Action<Player> Phase2 => p => Summon<Sandling>(5);
		protected override int Rate => 150;
		protected override int Material => ItemID.AncientBattleArmorMaterial;
		protected override int MaterialMin => 2;
		protected override int MaterialMax => 3;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
