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
	/// <summary>+3.5% weapon damage for each different affliction on the enemy.</summary>
	public class Diagnosis : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Debuffer;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.15f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.035f * Kit.Different(target);
		}
	}
}
