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
	/// <summary>Cartographer theme. It circles you like a compass needle, firing as it turns.</summary>
	public class CompassDrone : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 26); Life(2645, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.BlueTorch;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Cartographer);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override bool PhaseThrough => true;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, NPC.damage * 3 / 4, 90, 8f, 1, 0f, 0, true);
		protected override void Extra(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 goal = player.Center + (Timer * 0.03f).ToRotationVector2() * 220f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.08f, 0.2f);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<StarchartVellum>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
