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
	/// <summary>Cinderbell theme. It runs on molten paws and leaves burning prints.</summary>
	public class SlagHound : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 26); Life(180, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => DownedBossSystem.downedCinderbell;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.OnFire;
		protected override void Extra(Player player) {
			if (Main.netMode != NetmodeID.MultiplayerClient && Timer % 40 == 0 && System.Math.Abs(NPC.velocity.X) > 1f) Zone(NPC.Bottom - new Vector2(0f, 6f), NPC.damage / 2, HColor.Brass, 22f, 60);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<EmberBronze>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
