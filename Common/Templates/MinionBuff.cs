using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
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
}
