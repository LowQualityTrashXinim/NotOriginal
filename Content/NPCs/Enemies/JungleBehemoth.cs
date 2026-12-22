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
	/// <summary>Miniboss, HJungle theme. A beast the size of a house, covered in moss and hornet nests.</summary>
	public class JungleBehemoth : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(48, 40); Life(11700, 32, 74, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Lunge(p, 12f, 4f),
			p => { for (int i = -1; i <= 1; i++) Zone(p.Center + new Vector2(i * 120f, 0f), NPC.damage, HColor.Leaf, 60f, 50); },
			p => Summon<Stinglet>(5),
		};
		protected override Action<Player> Phase2 => p => Waves(NPC.damage * 3 / 4, HColor.Leaf, 8f);
		protected override int Rate => 150;
		protected override int Material => ItemID.JungleSpores;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
