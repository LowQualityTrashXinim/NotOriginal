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
	/// <summary>Sovereign theme. Its bolts stop, take aim, and fly at you again.</summary>
	public class CurseBearer : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(765, 40, 92, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.GoldCoin;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Sovereign);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.Darkness;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Eclipse, NPC.damage * 3 / 4, 140, 6f, 3, 0.5f, 4, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<PharaohsGilt>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
