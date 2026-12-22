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
	/// <summary>Miniboss, HDungeon theme. It ruled the dungeon before the Cultists came and never stopped.</summary>
	public class LichLord : MiniBoss
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(36, 58); Life(11520, 40, 92, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.DungeonSpirit;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Summon<RestlessCorpse>(5),
			p => { for (int i = 0; i < 3; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 1.0f) * 0.4f, NPC.damage, HColor.Eclipse); },
			p => Aim(p, 5, 0.8f, 7f, NPC.damage, HColor.Eclipse, 1, false),
		};
		protected override Action<Player> Phase2 => p => FallRow(p, 5, 70f, NPC.damage, HColor.Eclipse);
		protected override int Rate => 150;
		protected override int Material => ItemID.Ectoplasm;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
