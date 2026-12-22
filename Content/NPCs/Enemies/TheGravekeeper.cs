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
	/// <summary>Miniboss, Graveyard theme. It tends the graves, and the graves answer it.</summary>
	public class TheGravekeeper : MiniBoss
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 56); Life(495, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Bone;
		protected override IBestiaryInfoElement Biome => Biomes.Graveyard;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGraveyard;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Summon<RestlessCorpse>(4),
			p => Aim(p, 3, 0.4f, 7f, NPC.damage, HColor.Eclipse, 1, false),
			p => Zone(p.Center, NPC.damage, HColor.Eclipse, 70f, 50),
		};
		protected override Action<Player> Phase2 => p => FallRow(p, 3, 80f, NPC.damage, HColor.Eclipse);
		protected override int Rate => 150;
		protected override int Material => ItemID.Bone;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
