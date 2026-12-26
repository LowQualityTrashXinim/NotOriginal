using Microsoft.Xna.Framework;
using Terraria.Localization;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Elements
{
	/// <summary>None is a plain (physical) hit. Wind and Stone never stay on an enemy; the other four do.</summary>
	public enum Element { None, Fire, Water, Ice, Lightning, Wind, Stone, Count }

	/// <summary>What kind of attack a hit of an elemental weapon is. Artifacts strengthen them separately.</summary>
	public enum Attack { None, Normal, Charged, Plunge, Skill, Burst, Reaction }

	public enum Reaction { None, Vaporize, Melt, Overload, Superconduct, Electrocharge, Freeze, Shatter, Swirl, Crystallize, Count }

	public static class ElementInfo
	{
		public static readonly Color[] Colors = {
			new(225, 225, 235), new(255, 125, 60), new(80, 160, 255), new(150, 230, 255), new(195, 125, 255), new(110, 240, 190), new(240, 190, 70),
		};

		static readonly Color[] ReactionColors = {
			Color.White, new(255, 200, 110), new(255, 205, 120), new(255, 110, 130), new(190, 190, 255), new(215, 145, 255), new(150, 230, 255), new(230, 245, 255), new(110, 240, 190), new(240, 190, 70),
		};

		public static Color ColorOf(Element e) => Colors[(int)e];
		public static Color ColorOf(Reaction r) => ReactionColors[(int)r];

		public static W5Style StyleOf(Element e) => e switch {
			Element.Fire => W5Style.Fire, Element.Water => W5Style.Water, Element.Ice => W5Style.Ice, Element.Lightning => W5Style.Volt,
			Element.Wind => W5Style.Wind, Element.Stone => W5Style.Stone, _ => W5Style.Steel,
		};

		public static string Name(Element e) => Language.GetTextValue("Mods.NotOriginal.Elements." + e);
		public static string Name(Reaction r) => Language.GetTextValue("Mods.NotOriginal.Elements." + r);

		/// <summary>The reaction when an element hits an enemy that already has another one on it.</summary>
		public static Reaction React(Element aura, Element hit) {
			if (aura == Element.None || hit == Element.None || aura == hit) return Reaction.None;
			if (hit == Element.Wind) return Reaction.Swirl;
			if (hit == Element.Stone) return Reaction.Crystallize;
			bool Pair(Element a, Element b) => aura == a && hit == b || aura == b && hit == a;
			if (Pair(Element.Fire, Element.Water)) return Reaction.Vaporize;
			if (Pair(Element.Fire, Element.Ice)) return Reaction.Melt;
			if (Pair(Element.Fire, Element.Lightning)) return Reaction.Overload;
			if (Pair(Element.Ice, Element.Lightning)) return Reaction.Superconduct;
			if (Pair(Element.Water, Element.Lightning)) return Reaction.Electrocharge;
			return Reaction.Freeze;
		}

		/// <summary>Water on Fire and Fire on Ice are the strong way round.</summary>
		public static bool Strong(Element hit, Reaction r) => r == Reaction.Vaporize && hit == Element.Water || r == Reaction.Melt && hit == Element.Fire;

		// Elemental Mastery, with diminishing returns.
		public static float Amplify(float mastery) => 2.78f * mastery / (mastery + 1400f);
		public static float Transform(float mastery) => 16f * mastery / (mastery + 2000f);
		public static float Harden(float mastery) => 4.44f * mastery / (mastery + 1400f);
	}
}
