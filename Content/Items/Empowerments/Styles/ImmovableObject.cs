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
	/// <summary>Immune to knockback.</summary>
	public class ImmovableObject : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Tank;

		protected override void Update(Player p) {
			p.noKnockback = true;
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			m.ModifyHurtInfo += (ref Player.HurtInfo h) => h.Damage = Math.Min(h.Damage, (int)(p.statLifeMax2 * 0.35f));
		}
	}
}
