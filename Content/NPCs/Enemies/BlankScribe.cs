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
	/// <summary>Unwritten theme. It writes prayers to a god the residents made up, and the prayers are sharp.</summary>
	public class BlankScribe : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(2265, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.GoldFlame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Unwritten);
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, NPC.damage * 3 / 4, 140, 7f, 5, 1.0f, 0, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<EldritchSigil>(), 6, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
