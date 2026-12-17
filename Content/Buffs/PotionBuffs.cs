using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Buffs
{
	public abstract class PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			Apply(player.GetModPlayer<PotionPlayer>(), player);
		}

		protected abstract void Apply(PotionPlayer potions, Player player);
	}

	public class EcholocationBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.echolocation = true;
	}

	public class QuakestepBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) {
			potions.quakestep = true;
			player.noFallDmg = true;
		}
	}

	public class SporeburstBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.sporeburst = true;
	}

	public class MirrorglassBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.mirrorglass = true;
	}

	public class EncoreBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.encore = true;
	}

	public class HarvestBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.harvest = true;
	}

	public class BlinkBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.blink = true;
	}

	public class BountyBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.bounty = true;
	}

	public class RicochetBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.ricochet = true;
	}

	public class StormlinkBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.stormlink = true;
	}

	public class SecondWindBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.secondWind = true;
	}

	public class EquilibriumBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.equilibrium = true;
	}

	public class UndertowBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.undertow = true;
	}

	public class RecoilBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.recoil = true;
	}

	public class AfterimageBuff : PotionBuff
	{
		protected override void Apply(PotionPlayer potions, Player player) => potions.afterimage = true;
	}

	/// <summary>The burst of regeneration from a Second Wind.</summary>
	public class SecondWindRegen : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.lifeRegen += 60;
		}
	}

	public class SecondWindCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}

	/// <summary>Shown after the Encore Potion saves you. It cannot save you again until this wears off.</summary>
	public class EncoreCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = false;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
