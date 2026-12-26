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
	/// <summary>+0.5% weapon damage for each affliction stack on the enemy, up to +12%.</summary>
	public class Opportunist : StyleEmpowerment
	{
		public override int Cost => 1;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.12f, 0.005f * Kit.Stacks(target));
		}
	}
}
