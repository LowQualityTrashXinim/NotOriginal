using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.ItemDropRules;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;

namespace NotOriginal.Common.Templates
{
	/// <summary>Tick and Tock share this: loot and the defeated flag come from whichever dies last, and the survivor overwinds.</summary>
	public abstract class ClockworkBase : W6BossBase
	{
		protected abstract int PartnerType { get; }
		protected override W6Boss BossId => W6Boss.Clockwork;
		protected override int MaterialType => ModContent.ItemType<CogAlloy>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Gearsaw>(), ModContent.ItemType<Escapement>(), ModContent.ItemType<ChronoSpark>(), ModContent.ItemType<ClockworkSentryRod>() };
		protected override int BagType => ModContent.ItemType<ClockworkBag>();
		protected override int TrophyType => ModContent.ItemType<ClockworkTrophyItem>();
		protected override int HealPotion => ItemID.GreaterHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;

		protected bool Overwound => !NPC.AnyNPCs(PartnerType);
		/// <summary>Ticks per beat. Both halves fire on the same game-clock beat.</summary>
		protected int Beat => Main.masterMode ? (Overwound ? 24 : 45) : Main.expertMode ? (Overwound ? 26 : 50) : (Overwound ? 30 : 60);
		protected bool OnBeat => !WindingDown && Main.GameUpdateCount % Beat == 0;
		/// <summary>Every 4th beat (every 3rd in Master Mode) both halves strike together.</summary>
		protected bool OnDownbeat => OnBeat && Main.GameUpdateCount / Beat % (Main.masterMode ? 3 : 4) == 0;

		// Wind-down: localAI[3] counts up once the survivor drops below 25% life. 1-120: the beat stops and gears rain;
		// 121-160: three rapid beats; 999: done.
		protected bool WindingDown => NPC.localAI[3] > 0f && NPC.localAI[3] < 999f;

		/// <summary>Runs the wind-down; returns true while it replaces the normal AI.</summary>
		protected bool WindDown(Player player) {
			if (NPC.localAI[3] == 0f && Overwound && NPC.life < NPC.lifeMax / 4) {
				NPC.localAI[3] = 1f;
				SoundEngine.PlaySound(SoundID.Item37 with { Pitch = -0.8f }, NPC.Center);
			}
			if (!WindingDown) {
				return false;
			}
			float t = NPC.localAI[3]++;
			if (t <= 120f) {
				NPC.velocity *= 0.9f;
				if (t % (Main.masterMode ? 7 : 10) == 0) {
					Falling(new Vector2(player.Center.X + Main.rand.NextFloat(-520f, 520f), player.Center.Y - 460f), 40, 44, HColor.Brass);
				}
			}
			else if (t == 121f || t == 136f || t == 151f) {
				ShockRing(NPC.Center, 9f, 1000f, 46, HColor.Brass);
				Ring(NPC.Center, 12, 7f, 44, HColor.Brass, t * 0.2f);
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.2f }, NPC.Center);
			}
			else if (t > 160f) {
				NPC.localAI[3] = 999f;
			}
			NPC.rotation += 0.05f;
			return true;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			LastOfPairCondition last = new LastOfPairCondition(PartnerType);
			npcLoot.Add(ItemDropRule.ByCondition(last, TrophyType, 10));
			npcLoot.Add(ItemDropRule.BossBagByCondition(last, BagType));
			LeadingConditionRule rule = new LeadingConditionRule(last);
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(MaterialType, 1, MaterialMin, MaterialMax));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, Weapons));
			rule.OnSuccess(notExpert);
			npcLoot.Add(rule);
		}

		public override void OnKill() {
			if (!NPC.AnyNPCs(PartnerType)) {
				Wave6Downed.Mark(BossId);
			}
		}

		public override void BossLoot(ref int potionType) {
			potionType = HealPotion;
		}
	}
}
