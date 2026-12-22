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
	/// <summary>Miniboss, HCrimson theme. A heart full of ichor that rains it down.</summary>
	public class IchorSovereign : MiniBoss
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(40, 40); Life(4000, 24, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.IchorTorch;
		protected override IBestiaryInfoElement Biome => Biomes.TheCrimson;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneCrimson;
		protected override int ContactDebuff => BuffID.Ichor;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Aim(p, 7, 1.4f, 8f, NPC.damage, HColor.Brass, 3, false),
			p => Summon<Clotspawn>(3),
			p => Dash(p, 13f),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Brass, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.Ichor;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
