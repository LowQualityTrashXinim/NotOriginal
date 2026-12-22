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
	/// <summary>Miniboss, Forest2 theme. The oldest tree in the forest, walking at last. It calls seedlings to defend it.</summary>
	public class Thornmother : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 56); Life(900, 7, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Grass;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && Main.dayTime;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Leaf, 8f),
			p => Aim(p, 5, 0.8f, 8f, NPC.damage, HColor.Leaf, 0, true),
			p => Summon<AcornSlinger>(3),
		};
		protected override int Rate => 150;
		protected override int Material => ItemID.Daybloom;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
