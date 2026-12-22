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
	/// <summary>Miniboss, Eclipse theme. Death's own scythe, swinging by itself under the black sun.</summary>
	public class EclipseReaper : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 52); Life(13440, 40, 92, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => Main.eclipse && s.Player.ZoneOverworldHeight;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Dash(p, 14f),
			p => Aim(p, 6, 1.0f, 8f, NPC.damage, HColor.Eclipse, 0, false),
			p => Ring(NPC.damage, HColor.Eclipse, 5f, 340f),
		};
		protected override Action<Player> Phase2 => p => { for (int i = 0; i < 3; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 1.0f) * 0.5f, NPC.damage, HColor.Eclipse); };
		protected override int Rate => 150;
		protected override int Material => ItemID.BrokenHeroSword;
		protected override int MaterialMin => 1;
		protected override int MaterialMax => 1;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
