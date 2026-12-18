using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Frozen Tear: frozen solid. You can't move, but nothing can hurt you.</summary>
	public class Encased : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.frozen = true;
			player.velocity = Vector2.Zero;
			player.GetModPlayer<Wave5Player>().encased = true;
		}
	}
}
