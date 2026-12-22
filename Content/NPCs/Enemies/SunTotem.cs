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
	/// <summary>HTemple theme. It burns what stands close and beams what stands far.</summary>
	public class SunTotem : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 44); Life(2460, 40, 92, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.TheTemple;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneLihzhardTemple;
		protected override float Chance => 0.018f;
		protected override float AuraRange => 150f;
		protected override int AuraDebuff => BuffID.OnFire;
		protected override void Extra(Player player) {
			if (Every(200, 800f)) Beam((player.Center - NPC.Center).ToRotation(), NPC.damage, HColor.Brass);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.LunarTabletFragment, 4, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
