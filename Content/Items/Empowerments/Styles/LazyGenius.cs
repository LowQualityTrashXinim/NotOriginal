using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Empowerments.Styles
{
	/// <summary>While you haven't attacked for 1s: +20% Might, +10% Tempo.</summary>
	public class LazyGenius : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.LivingWeapon;

		protected override void Update(Player p) {
			if (Kit.Idle(p)) { Kit.Give(p, Stat.Might, 0.2f); Kit.Give(p, Stat.Tempo, 0.1f); }
		}
	}
}
