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
	/// <summary>Miniboss, HHell theme. A knight who keeps a funeral pyre burning inside its armor.</summary>
	public class PyreKnight : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 58); Life(6240, 30, 58, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Brass, 8f),
			p => FallRow(p, 4, 70f, NPC.damage, HColor.Brass),
			p => Lunge(p, 11f, 4f),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Brass, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.SoulofNight;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
