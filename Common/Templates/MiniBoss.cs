using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Empowerments;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// A rare, tougher enemy with an attack cycle. Every `Rate` ticks it uses the next attack in `Pattern`. Below half
	/// life it enters phase 2 once: it bursts, attacks 30% faster and adds `Phase2` to the cycle. Only one of each can be
	/// alive at a time. Drops: its material (8 to 14 unless changed), a Spell Card Packet, and 1 in 3 a random tier 1 Empowerment.
	/// It isn't a boss: no Empowerment Orb, and it doesn't count toward the empowerment power limit.
	/// </summary>
	public abstract class MiniBoss : W6Enemy
	{
		/// <summary>The attacks, used in order.</summary>
		protected abstract Action<Player>[] Pattern { get; }
		/// <summary>An extra attack added in phase 2 (null = none).</summary>
		protected virtual Action<Player> Phase2 => null;
		protected virtual int Rate => 150;
		/// <summary>The material it drops (8 to 14).</summary>
		protected abstract int Material { get; }
		protected virtual int MaterialMin => 8;
		protected virtual int MaterialMax => 14;

		protected override float Chance => 0.004f;
		protected override int DeathBolts => 12;
		protected override float ShotShare => 0.8f;

		int step;
		bool phase2;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			NPCID.Sets.BossBestiaryPriority.Add(Type);
		}

		public override void SetDefaults() {
			base.SetDefaults();
			NPC.knockBackResist = 0f;
			NPC.lavaImmune = true;
			NPC.npcSlots = 4f;
			NPC.value = Item.buyPrice(gold: 1 + NPC.lifeMax / 2000);
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) => NPC.AnyNPCs(Type) ? 0f : base.SpawnChance(spawnInfo);

		protected override void Extra(Player player) {
			if (!phase2 && NPC.life < NPC.lifeMax / 2) {
				phase2 = true;
				if (Main.netMode != NetmodeID.MultiplayerClient) Burst(16, 7f, NPC.damage, BoltColor, true);
				if (Main.netMode != NetmodeID.Server) CombatText.NewText(NPC.Hitbox, Color.OrangeRed, "Enraged!", true);
			}
			int rate = phase2 ? Rate * 7 / 10 : Rate;
			if (!Every(rate, 1200f)) return;
			Action<Player>[] pattern = Pattern;
			int count = pattern.Length + (phase2 && Phase2 != null ? 1 : 0);
			int i = step++ % count;
			(i < pattern.Length ? pattern[i] : Phase2)(player);
			NPC.netUpdate = true;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(Material, 1, MaterialMin, MaterialMax));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpellCardPacket>()));
			List<int> tier1 = new List<int>();
			foreach (Empowerment e in ModContent.GetContent<Empowerment>()) {
				if (e.Cost == 1) tier1.Add(e.Type);
			}
			if (tier1.Count > 0) npcLoot.Add(ItemDropRule.OneFromOptions(3, tier1.ToArray()));
		}
	}
}
