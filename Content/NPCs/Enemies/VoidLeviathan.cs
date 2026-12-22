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
	/// <summary>Miniboss, PostMLDeep theme. Something that swims between the stars, deep below the world.</summary>
	public class VoidLeviathan : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(60, 34); Life(38220, 60, 135, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Caverns;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight || s.Player.ZoneUnderworldHeight;
		protected override bool PhaseThrough => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => { for (int i = 0; i < 5; i++) Beam((p.Center - NPC.Center).ToRotation() + (i - 2.0f) * 0.35f, NPC.damage, HColor.Wisp); },
			p => Ring(NPC.damage, HColor.Wisp, 5f, 340f),
			p => Summon<StardustMote>(6),
		};
		protected override Action<Player> Phase2 => p => Burst(16, 7f, NPC.damage, HColor.Wisp, true);
		protected override int Rate => 150;
		protected override int Material => ItemID.LunarOre;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
