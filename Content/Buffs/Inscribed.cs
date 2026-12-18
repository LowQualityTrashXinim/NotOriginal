using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Scrivener set tag, applied by minion hits: minions deal +10 damage to the enemy.</summary>
	public class Inscribed : ModBuff
	{
		public const int TagDamage = 10;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}
}
