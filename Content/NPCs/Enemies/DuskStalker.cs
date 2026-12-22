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
	/// <summary>Penumbra theme. Darkness hides it until it is right beside you.</summary>
	public class DuskStalker : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(28, 46); Life(2640, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Shadowflame;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Penumbra);
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override float StealthRange => 200f;
		protected override void Extra(Player player) {
			if (Every(200, 240f)) Lunge(player, 10f, 2f);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<PenumbralSilk>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
