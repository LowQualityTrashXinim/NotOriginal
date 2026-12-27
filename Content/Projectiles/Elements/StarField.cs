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
	/// <summary>What a starlit Superconduct leaves for 6 seconds: your Ice and Lightning grow inside it.</summary>
	public class StarField : ArmEntity
	{
		public const float Radius = 9f;
		protected override int Life => 360;

		/// <summary>Opens one, or moves the one that is already there.</summary>
		public static void Open(Player p, Vector2 at, ElementShot by) {
			int type = ModContent.ProjectileType<StarField>();
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.type != type || o.owner != p.whoAmI) continue;
				o.Center = at;
				o.timeLeft = 360;
				return;
			}
			Projectile s = Projectile.NewProjectileDirect(p.GetSource_Misc("Element"), at, Vector2.Zero, type, 0, 0f, p.whoAmI);
			s.GetGlobalProjectile<ElementShot>().Set(Element.Ice, Attack.Reaction, by.power, by.arm, applies: false);
		}

		protected override void Step(Player p, int t) {
			Projectile.rotation += 0.02f;
			Edge(Radius, 3);
		}

		public override void Support(Player p, ElementPlayer e) {
			if (!Inside(p, Radius)) return;
			e.element[(int)Element.Ice] += 0.2f;
			e.element[(int)Element.Lightning] += 0.2f;
		}
	}
}
