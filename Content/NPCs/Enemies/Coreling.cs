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
	/// <summary>PostMLDeep theme. A hopping lump of the world's molten core.</summary>
	public class Coreling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 22); Life(3360, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Caverns;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight || s.Player.ZoneUnderworldHeight;
		protected override float Chance => 0.025f;
		protected override int DeathBolts => 6;
		protected override int BoltColor => HColor.Brass;
		protected override int ContactDebuff => BuffID.OnFire3;
		protected override int ContactTicks => 180;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.LunarOre, 1, 2, 6);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
