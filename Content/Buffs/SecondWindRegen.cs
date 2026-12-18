using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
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
}
