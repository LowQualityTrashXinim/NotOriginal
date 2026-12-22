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
	/// <summary>Miniboss, Dungeon2 theme. The dungeon's jailer. Skulls follow its command and its shield faces forward.</summary>
	public class BoneWarden : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 58); Life(2160, 15, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Bone;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon && !NPC.downedPlantBoss;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Aim(p, 3, 0.6f, 6f, NPC.damage, HColor.Steel, 1, false),
			p => Waves(NPC.damage * 3 / 4, HColor.Steel, 8f),
			p => Summon<RestlessCorpse>(4),
		};
		protected override Action<Player> Phase2 => p => Blink(p);
		protected override int Rate => 150;
		protected override int Material => ItemID.GoldenKey;
		protected override int MaterialMin => 1;
		protected override int MaterialMax => 1;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
