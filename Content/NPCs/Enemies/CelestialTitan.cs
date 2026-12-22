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
	/// <summary>Miniboss, PostML theme. Made from what was left of the Moon Lord's power.</summary>
	public class CelestialTitan : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(48, 66); Life(54600, 75, 135, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneOverworldHeight || s.Player.ZoneSkyHeight;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Star, 10f),
			p => FallRow(p, 5, 70f, NPC.damage, HColor.Star),
			p => { for (int i = 0; i < 1; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 0.0f) * 0f, NPC.damage, HColor.Star); },
		};
		protected override Action<Player> Phase2 => p => Aim(p, 6, 1.0f, 8f, NPC.damage, HColor.Star, 1, false);
		protected override int Rate => 150;
		protected override int Material => ItemID.LunarOre;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
