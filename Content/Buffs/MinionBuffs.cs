using Terraria;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Buffs
{
	public abstract class MinionBuff : ModBuff
	{
		protected abstract int MinionType { get; }

		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[MinionType] > 0) {
				player.buffTime[buffIndex] = 18000;
			}
			else {
				player.DelBuff(buffIndex);
				buffIndex--;
			}
		}
	}

	public class SproutlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<SproutlingMinion>();
	}

	public class MirrorShardBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MirrorShardMinion>();
	}

	public class GlowcapBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<GlowcapMinion>();
	}

	public class ChoristerBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ChoristerMinion>();
	}

	public class LanternMothBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<LanternMoth>();
	}

	public class FrostlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<Frostling>();
	}

	/// <summary>Shown while the Mimetic armor's Mirror Ward is recharging.</summary>
	public class MirrorWardCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
