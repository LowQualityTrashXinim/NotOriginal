using Microsoft.Xna.Framework;
using Terraria.Localization;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Elements
{
	/// <summary>None is a plain (physical) hit. Wind and Stone never stay on an enemy; Fire, Water, Ice, Lightning and Grass do.</summary>
	public enum Element { None, Fire, Water, Ice, Lightning, Wind, Stone, Grass, Count }

	/// <summary>What kind of attack a hit of an elemental weapon is. Artifacts strengthen them separately.</summary>
	public enum Attack { None, Normal, Charged, Plunge, Skill, Burst, Reaction }

	public enum Reaction { None, Vaporize, Melt, Overload, Superconduct, Electrocharge, Freeze, Shatter, Swirl, Crystallize, Burning, Bloom, Hyperbloom, Burgeon, Quicken, Aggravate, Spread, Count }

	/// <summary>
	/// Some 5 star weapons change the reactions you cause while you hold them and for 15 seconds after:
	///   Moon: Electrocharge also strikes, Bloom also gives Dew, Crystallize on Water also bursts. All of them hit harder
	///   Star: Superconduct leaves a star field, Swirl on Ice comes twice. Both hit harder
	/// </summary>
	public enum Light { None, Moon, Star }

	public static class ElementInfo
	{
		public static readonly Color[] Colors = {
			new(225, 225, 235), new(255, 125, 60), new(80, 160, 255), new(150, 230, 255), new(195, 125, 255), new(110, 240, 190), new(240, 190, 70), new(150, 225, 70),
		};

		static readonly Color[] ReactionColors = {
			Color.White, new(255, 200, 110), new(255, 205, 120), new(255, 110, 130), new(190, 190, 255), new(215, 145, 255), new(150, 230, 255), new(230, 245, 255), new(110, 240, 190), new(240, 190, 70),
			new(255, 150, 60), new(150, 225, 70), new(215, 170, 255), new(255, 190, 90), new(170, 240, 90), new(200, 140, 255), new(150, 225, 70),
		};

		public static Color ColorOf(Element e) => Colors[(int)e];
		public static Color ColorOf(Reaction r) => ReactionColors[(int)r];

		public static W5Style StyleOf(Element e) => e switch {
			Element.Fire => W5Style.Fire, Element.Water => W5Style.Water, Element.Ice => W5Style.Ice, Element.Lightning => W5Style.Volt,
			Element.Wind => W5Style.Wind, Element.Stone => W5Style.Stone, Element.Grass => W5Style.Leaf, _ => W5Style.Steel,
		};

		public static string Name(Element e) => Language.GetTextValue("Mods.NotOriginal.Elements." + e);
		public static string Name(Reaction r) => Language.GetTextValue("Mods.NotOriginal.Elements." + r);

		/// <summary>The reaction when an element hits an enemy that already has another one on it.</summary>
		public static Reaction React(Element aura, Element hit) {
			if (aura == Element.None || hit == Element.None || aura == hit) return Reaction.None;
			// Wind and Stone can't take Grass along, and Ice does nothing to it.
			if (aura == Element.Grass && (hit is Element.Wind or Element.Stone or Element.Ice) || aura == Element.Ice && hit == Element.Grass) return Reaction.None;
			if (hit == Element.Wind) return Reaction.Swirl;
			if (hit == Element.Stone) return Reaction.Crystallize;
			bool Pair(Element a, Element b) => aura == a && hit == b || aura == b && hit == a;
			if (Pair(Element.Fire, Element.Water)) return Reaction.Vaporize;
			if (Pair(Element.Fire, Element.Ice)) return Reaction.Melt;
			if (Pair(Element.Fire, Element.Lightning)) return Reaction.Overload;
			if (Pair(Element.Ice, Element.Lightning)) return Reaction.Superconduct;
			if (Pair(Element.Water, Element.Lightning)) return Reaction.Electrocharge;
			if (Pair(Element.Grass, Element.Fire)) return Reaction.Burning;
			if (Pair(Element.Grass, Element.Water)) return Reaction.Bloom;
			if (Pair(Element.Grass, Element.Lightning)) return Reaction.Quicken;
			return Reaction.Freeze;
		}

		/// <summary>Water on Fire and Fire on Ice are the strong way round.</summary>
		public static bool Strong(Element hit, Reaction r) => r == Reaction.Vaporize && hit == Element.Water || r == Reaction.Melt && hit == Element.Fire;

		// Elemental Mastery, with diminishing returns.
		public static float Amplify(float mastery) => 2.78f * mastery / (mastery + 1400f);
		public static float Transform(float mastery) => 16f * mastery / (mastery + 2000f);
		public static float Sharpen(float mastery) => 5f * mastery / (mastery + 1200f);
		public static float Harden(float mastery) => 4.44f * mastery / (mastery + 1400f);
	}
}
