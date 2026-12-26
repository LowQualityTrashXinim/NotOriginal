using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Frostlotus's skill: a flower of ice that chills the ground around it for 6 seconds, then blooms.</summary>
	public class IceLotus : ArmEntity
	{
		protected override int Life => 360;
		protected override bool Bob => false;

		protected override void Step(Player p, int t) {
			if (t % 60 == 0) Blast(5f, 0.3f, 0f);
		}

		public override void OnKill(int timeLeft) => Blast(7f, 1.5f, 6f);
	}
}
