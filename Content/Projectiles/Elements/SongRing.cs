using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Chorister's Score: notes around you. They heal now and then, and with every normal hit.</summary>
	public class SongRing : Familiar
	{
		protected override int Life => 900;
		protected override Way Way => Way.Self;
		protected override int Every => 90;
		protected override float Tiles => 5f;
		protected override float Mult => 0.35f;
		protected override float See => 5f;
		protected override int Size => 70;

		protected override void Act(Player p, NPC n) => Blast(Tiles, Mult, 2f);

		protected override void Tick(Player p, int t) {
			if (t % 120 == 0) Holder.Heal(p.statLifeMax2 * 0.015f);
		}

		public override void Struck(NPC n, ElementShot s) {
			if (s.kind != Attack.Normal || !Answers(s, 30)) return;
			Holder.Heal(Owner.statLifeMax2 * 0.006f);
		}
	}
}
