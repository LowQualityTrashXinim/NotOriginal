using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Thunder: normal and charged hits call lightning down.</summary>
	public class GuardianThunder : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Self;
		protected override int Every => 0;
		protected override int Size => 60;

		int calls;

		public override void Struck(NPC n, ElementShot s) {
			if (s.kind is not (Attack.Normal or Attack.Charged) || !Answers(s, 30)) return;
			calls++;
			BlastAt(n.Center, 3f, Star(6) && calls % 3 == 0 ? 1.3f : 0.65f, 2f);
			if (Star(2)) Weaken(n, Element.Lightning, 480);
			Owner.statMana = Math.Min(Owner.statManaMax2, Owner.statMana + (Star(4) && Owner.statMana < Owner.statManaMax2 * 0.35f ? 12 : 4));
		}
	}
}
