using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Elements
{
	/// <summary>Attacks shared by elemental weapons, the things they summon, and reactions.</summary>
	public static class Arms
	{
		/// <summary>A blast made by something that already carries an element. Uses the "Element" source, so it sets off no other on-hit effects.</summary>
		public static Projectile Blast(Player p, Vector2 at, float tiles, int power, int arm, float mult, Element element, Attack kind, float knockback = 3f, bool strong = true, bool applies = true) {
			Projectile b = W5.Burst(p.GetSource_Misc("Element"), at, tiles * 16f, Math.Max(1, (int)(power * mult)), knockback, p.whoAmI, ElementInfo.StyleOf(element), DamageOf(arm));
			b.GetGlobalProjectile<ElementShot>().Set(element, kind, power, arm, strong, applies);
			return b;
		}

		public static Projectile Blast(Player p, Vector2 at, float tiles, ElementShot from, float mult, Element element, Attack kind, float knockback = 3f, bool strong = true, bool applies = true) =>
			Blast(p, at, tiles, from.power, from.arm, mult, element, kind, knockback, strong, applies);

		/// <summary>The same blast, with the element and kind of what makes it.</summary>
		public static Projectile Blast(Projectile from, Vector2 at, float tiles, float mult, float knockback = 3f, bool strong = true) {
			ElementShot s = from.GetGlobalProjectile<ElementShot>();
			return Blast(Main.player[from.owner], at, tiles, s, mult, s.element, s.kind, knockback, strong);
		}

		public static Projectile Beam(Projectile from, Vector2 start, Vector2 end, float mult, bool strong = false) {
			ElementShot s = from.GetGlobalProjectile<ElementShot>();
			Projectile b = W5.Beam(Main.player[from.owner].GetSource_Misc("Element"), start, end, Math.Max(1, (int)(s.power * mult)), from.owner, ElementInfo.StyleOf(s.element), DamageOf(s.arm), 14);
			b.GetGlobalProjectile<ElementShot>().Copy(s).strong = strong;
			return b;
		}

		public static void Zap(Player p, NPC n, int damage, int arm) {
			Projectile b = W5.Beam(p.GetSource_Misc("Element"), n.Center - new Vector2(0f, 60f), n.Center, damage, p.whoAmI, W5Style.Volt, DamageOf(arm), 10);
			b.GetGlobalProjectile<ElementShot>().Set(Element.Lightning, Attack.Reaction, damage, arm, applies: false);
		}

		static DamageClass DamageOf(int arm) => ContentSamples.ItemsByType.TryGetValue(arm, out Item i) ? i.DamageType : DamageClass.Generic;

		public static void Later(Player p, int ticks, Action act) => p.GetModPlayer<CardPlayer>().Delay(ticks, act);
	}
}
