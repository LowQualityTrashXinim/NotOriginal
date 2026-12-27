using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Outlander's Bedrock: a boulder from the sky. It stands around, and falls apart with a crash.</summary>
	public class MeteorBoulder : Familiar
	{
		protected override int Life => 1200;
		protected override Way Way => Way.Stay;
		protected override int Every => 0;
		protected override int Size => 44;

		protected override bool Bob => false;

		protected override void Tick(Player p, int t) {
			if (t == 1) Projectile.timeLeft = Star(6) ? 1800 : 1200;
			if (Projectile.timeLeft == 2 && Star(2)) Blast(6f, 2.4f, 8f);
		}
	}
}
