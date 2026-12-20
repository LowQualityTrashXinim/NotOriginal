using Terraria;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Accessories;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>
	/// Flat stat bonuses on top of an accessory's own effect (v0.9.1 buff pass for the one-line accessories), kept in
	/// one table so they're easy to compare and tune.
	/// </summary>
	public class AccessoryBonuses : GlobalItem
	{
		public override void UpdateAccessory(Item item, Player player, bool hideVisual) {
			int t = item.type;
			if (t == ModContent.ItemType<AcornLocket>()) {
				player.statLifeMax2 += 10;
			}
			else if (t == ModContent.ItemType<ArcanePrism>()) {
				player.GetDamage(DamageClass.Magic) += 0.08f;
			}
			else if (t == ModContent.ItemType<Bandolier>()) {
				player.GetDamage(DamageClass.Ranged) += 0.05f;
			}
			else if (t == ModContent.ItemType<CactusShell>() || t == ModContent.ItemType<CrackedBell>() || t == ModContent.ItemType<GraniteCore>()
				|| t == ModContent.ItemType<LoamHeart>() || t == ModContent.ItemType<MarbleLaurel>() || t == ModContent.ItemType<Thornheart>()) {
				player.statDefense += 4;
			}
			else if (t == ModContent.ItemType<ColossusBark>()) {
				player.statDefense += 6;
			}
			else if (t == ModContent.ItemType<EventHorizon>()) {
				player.statDefense += 8;
			}
			else if (t == ModContent.ItemType<MushroomCharm>()) {
				player.statDefense += 2;
			}
			else if (t == ModContent.ItemType<ErrantQuill>() || t == ModContent.ItemType<MothDustPouch>()) {
				player.GetCritChance(DamageClass.Generic) += 5;
			}
			else if (t == ModContent.ItemType<FireflyLocket>()) {
				player.GetCritChance(DamageClass.Generic) += 3;
			}
			else if (t == ModContent.ItemType<PlumeQuill>()) {
				player.GetCritChance(DamageClass.Magic) += 5;
			}
			else if (t == ModContent.ItemType<ErrataSlip>()) {
				player.GetDamage(DamageClass.Generic) += 0.05f;
			}
			else if (t == ModContent.ItemType<HuntersWhistle>() || t == ModContent.ItemType<PollinatorsWreath>()) {
				player.GetDamage(DamageClass.Summon) += 0.05f;
			}
			else if (t == ModContent.ItemType<VenomGland>()) {
				player.GetDamage(DamageClass.Melee) += 0.05f;
			}
			else if (t == ModContent.ItemType<FrostbiteSpurs>() || t == ModContent.ItemType<Gyroscope>() || t == ModContent.ItemType<MirageCloak>()) {
				player.moveSpeed += 0.08f;
			}
			else if (t == ModContent.ItemType<PixieCharm>()) {
				player.moveSpeed += 0.05f;
			}
			else if (t == ModContent.ItemType<ManaThimble>()) {
				player.statManaMax2 += 20;
			}
		}
	}
}
