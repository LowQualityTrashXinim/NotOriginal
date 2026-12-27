using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>Haggler's Hammer: a lamp on a cord of sparks. It gives life and mana to whoever holds the other end.</summary>
	public class WishLamp : Familiar
	{
		protected override int Life => 720;
		protected override Way Way => Way.Follow;
		protected override int Every => 60;
		protected override float Tiles => 3.5f;
		protected override float Mult => 0.35f;

		protected override void Tick(Player p, int t) {
			if (t % 120 != 0) return;
			Holder.Heal(p.statLifeMax2 * 0.025f);
			p.statMana = Math.Min(p.statManaMax2, p.statMana + 6);
		}
	}
}
