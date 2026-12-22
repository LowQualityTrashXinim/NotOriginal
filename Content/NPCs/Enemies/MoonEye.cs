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
	/// <summary>MoonLord theme. One of the Moon Lord's true eyes, still watching. It fires a deathray.</summary>
	public class MoonEye : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 30); Life(3230, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool PhaseThrough => true;
		protected override float FlySpeed => 3.5f;
		protected override void Extra(Player player) {
			if (Every(240, 900f)) Beam((player.Center - NPC.Center).ToRotation(), NPC.damage, HColor.Wisp);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.LunarOre, 2, 3, 8);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
