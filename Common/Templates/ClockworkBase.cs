using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.ItemDropRules;
using NotOriginal.Common.Systems;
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
		protected int Beat => Overwound ? 30 : 60;
		protected bool OnBeat => Main.GameUpdateCount % Beat == 0;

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
