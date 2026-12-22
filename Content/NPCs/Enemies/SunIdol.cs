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
	/// <summary>Miniboss, HTemple theme. A temple idol that fires beams in four directions.</summary>
	public class SunIdol : MiniBoss
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 50); Life(22880, 40, 92, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => { for (int i = 0; i < 4; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 1.5f) * 1.57f, NPC.damage, HColor.Brass); },
			p => Ring(NPC.damage, HColor.Brass, 5f, 340f),
			p => Aim(p, 8, 2.0f, 8f, NPC.damage, HColor.Brass, 0, false),
		};
		protected override Action<Player> Phase2 => p => FallRow(p, 4, 80f, NPC.damage, HColor.Brass);
		protected override int Rate => 150;
		protected override int Material => ItemID.LunarTabletFragment;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
