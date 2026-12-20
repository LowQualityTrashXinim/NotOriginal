using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Shows how long an accessory effect is recharging. It does nothing by itself and can't be removed.</summary>
	public abstract class AccessoryCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}

	/// <summary>Crystal Heart Locket is recharging.</summary>
	public class CrystalHeartCooldown : AccessoryCooldown { }

	/// <summary>Wisp Ward is recharging.</summary>
	public class WispWardCooldown : AccessoryCooldown { }

	/// <summary>Polymath's Spark burst is recharging.</summary>
	public class PolymathCooldown : AccessoryCooldown { }

	/// <summary>Polymath's Spark: +15% damage after switching damage class.</summary>
	public class PolymathFocus : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.GetDamage(DamageClass.Generic) += 0.15f;
		}
	}
}
