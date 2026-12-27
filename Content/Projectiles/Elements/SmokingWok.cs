using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Chili-Oil Halberd: a clay stove that spits fire, and leaves something spicy when it is done.</summary>
	public class SmokingWok : Familiar
	{
		protected override int Life => 480;
		protected override Way Way => Way.Stay;
		protected override int Every => 90;
		protected override float Tiles => 5f;
		protected override float Mult => 0.8f;
		protected override float See => 16f;

		protected override void Tick(Player p, int t) {
			if (t == 479 && Inside(p, 60f)) Holder.Rally(0.12f, 10f);
		}
	}
}
