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
	/// <summary>Miniboss, Granite theme. The core of the granite caves, glowing blue with stored lightning.</summary>
	public class GraniteColossus : MiniBoss
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(44, 60); Life(2340, 15, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Granite;
		protected override IBestiaryInfoElement Biome => Biomes.Granite;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGranite;
		protected override bool FrontArmor => true;
		protected override Action<Player>[] Pattern => new Action<Player>[] {
			p => Waves(NPC.damage * 3 / 4, HColor.Ice, 8f),
			p => Lunge(p, 11f, 4f),
			p => Aim(p, 6, 1.2f, 8f, NPC.damage, HColor.Ice, 0, true),
		};
		protected override Action<Player> Phase2 => p => Ring(NPC.damage, HColor.Ice, 5f, 340f);
		protected override int Rate => 150;
		protected override int Material => ItemID.Sapphire;
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
