using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Players
{
	/// <summary>Holds the worn glyph and splitter for this tick and applies their damage change.</summary>
	public class GlyphPlayer : ModPlayer
	{
		public Glyph glyph;
		public Splitter splitter;

		public override void ResetEffects() {
			glyph = null;
			splitter = null;
		}

		/// <summary>A weapon that fires ordinary shots: not a spell card, summon, whip or channelled weapon.</summary>
		public static bool Eligible(Item item) =>
			item != null && item.damage > 0 && item.shoot > ProjectileID.None && !item.channel && item.ammo == AmmoID.None
			&& item.ModItem is not SpellCard && !item.DamageType.CountsAsClass(DamageClass.Summon)
			&& !ProjectileID.Sets.IsAWhip[item.shoot];

		public override void PostUpdateEquips() {
			if (splitter != null && Eligible(Player.HeldItem)) {
				splitter.Request(Player.ModPlayerStats());
			}
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage) {
			if (!Eligible(item)) return;
			if (glyph != null) damage *= glyph.DamageMult;
			if (splitter != null) damage *= splitter.DamageMult;
		}
	}
}
