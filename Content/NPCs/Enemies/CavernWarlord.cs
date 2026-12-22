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
	/// <summary>Miniboss, Cavern2 theme. A miner king who leads fuse miners into battle.</summary>
	public class CavernWarlord : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 56); Life(900, 6, 20, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.Caverns;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight && !Main.hardMode;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Lunge(p, 11f, 4f),
			p => Waves(NPC.damage * 3 / 4, HColor.Earth, 8f),
			p => Aim(p, 5, 0.8f, 7f, NPC.damage, HColor.Earth, 3, false),
		};
		protected override Action<Player> Phase2 => p => Summon<FuseMiner>(3);
		protected override int Rate => 150;
		protected override int Material => ItemID.Topaz;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
