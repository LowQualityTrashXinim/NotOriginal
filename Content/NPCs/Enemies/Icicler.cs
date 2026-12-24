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
	/// <summary>IceCaves theme. Hangs from the cave roof and drops icicles on whoever walks below.</summary>
	public class Icicler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 24); Life(70, 6, 20, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundSnow;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow && s.Player.ZoneRockLayerHeight && !Main.hardMode;
		protected override float Chance => 0.018f;
		protected override void Extra(Player player) {
			if (Every(140, 500f)) Fall(player.Center.X, player.Center.Y, NPC.damage, HColor.Ice, 40);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.FlinxFur, 4);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
