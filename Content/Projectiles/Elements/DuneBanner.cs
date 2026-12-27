using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Dune Warden's Bulwark: normal attacks hit harder, and switching weapons sends out a wave.</summary>
	public class DuneBanner : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 0;

		int held;

		protected override void Tick(Player p, int t) {
			int now = p.HeldItem.ModItem is ElementalArm ? p.HeldItem.type : held;
			if (held > 0 && now != held) BlastAt(p.Center, 6f, 1.2f, 4f);
			held = now;
		}

		public override void Support(Player p, ElementPlayer e) {
			e.attack[(int)Attack.Normal] += 0.2f;
		}
	}
}
