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
	/// <summary>Miniboss, Marble theme. Her gaze lights a beam; her touch turns you to stone.</summary>
	public class MarbleMedusa : MiniBoss
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 56); Life(1185, 12, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Marble;
		protected override IBestiaryInfoElement Biome => Biomes.Marble;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneMarble;
		protected override int ContactDebuff => BuffID.Stoned;
		protected override int ContactTicks => 60;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Aim(p, 5, 0.8f, 8f, NPC.damage, HColor.Leaf, 0, false),
			p => { for (int i = 0; i < 1; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 0.0f) * 0f, NPC.damage, HColor.Leaf); },
			p => { Blink(p); Aim(p, 3, 0.6f, 8f, NPC.damage, HColor.Leaf, 0, false); },
		};
		protected override Action<Player> Phase2 => p => Burst(12, 7f, NPC.damage, HColor.Leaf, true);
		protected override int Rate => 150;
		protected override int Material => ItemID.Ruby;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
