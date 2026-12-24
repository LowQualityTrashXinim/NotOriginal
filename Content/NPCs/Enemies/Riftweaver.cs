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
	/// <summary>PostML theme. It tears small rifts in the air and steps through them.</summary>
	public class Riftweaver : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 42); Life(3275, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneOverworldHeight || s.Player.ZoneSkyHeight;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(240, 600f)) { Zone(player.Center, NPC.damage, HColor.Eclipse, 60f, 45); Blink(player, 240f); }
		}
		protected override EnemyShot? Shot => new EnemyShot(HColor.Eclipse, NPC.damage * 3 / 4, 120, 8f, 3, 0.4f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.LunarOre, 1, 2, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
