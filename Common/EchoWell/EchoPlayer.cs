using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Common.EchoWell
{
	/// <summary>
	/// Pulls from the Echo Well. 1% for 5 stars, 9% for 4, 90% for 3. A 4 star or better comes at least every 10 pulls and a 5 star
	/// at least every 80. Every weapon of a tier is equally likely. The counts are kept per character.
	/// </summary>
	public class EchoPlayer : ModPlayer
	{
		public const float FiveStar = 0.01f, FourStar = 0.09f;
		public const int FiveEvery = 80, FourEvery = 10;

		/// <summary>Pulls since the last 4 star or better, and since the last 5 star.</summary>
		public int sinceFour, sinceFive, total;
		/// <summary>Names of every weapon this character has pulled.</summary>
		public readonly HashSet<string> found = new();

		public int UntilFour => FourEvery - sinceFour;
		public int UntilFive => FiveEvery - sinceFive;

		static Dictionary<int, List<ElementalArm>> pools;
		/// <summary>Every elemental weapon by stars.</summary>
		public static Dictionary<int, List<ElementalArm>> Pools => pools ??= ModContent.GetContent<ElementalArm>().GroupBy(a => a.Stars).ToDictionary(g => g.Key, g => g.OrderBy(a => a.Grip).ThenBy(a => a.Element).ToList());

		public override void Unload() => pools = null;

		int RollStars() {
			sinceFour++;
			sinceFive++;
			total++;
			float roll = Main.rand.NextFloat();
			int stars = sinceFive >= FiveEvery || roll < FiveStar ? 5 : sinceFour >= FourEvery || roll < FiveStar + FourStar ? 4 : 3;
			if (stars >= 4) sinceFour = 0;
			if (stars == 5) sinceFive = 0;
			return stars;
		}

		IEnumerable<Item> Carried() {
			int gem = ModContent.ItemType<PrimalGem>();
			IEnumerable<Item> all = Player.inventory;
			if (Player.useVoidBag()) all = all.Concat(Player.bank4.item);
			return all.Where(i => i.type == gem && i.stack > 0);
		}

		public int Gems => Carried().Sum(i => i.stack);

		/// <summary>Spends one gem per pull and hands the weapons over. Returns what came out, in order.</summary>
		public List<ElementalArm> Pull(int count) {
			List<ElementalArm> got = new();
			if (Gems < count) return got;
			int left = count;
			foreach (Item i in Carried().ToList()) {
				int take = System.Math.Min(left, i.stack);
				i.stack -= take;
				if (i.stack <= 0) i.TurnToAir();
				if ((left -= take) <= 0) break;
			}
			for (int i = 0; i < count; i++) {
				ElementalArm arm = Main.rand.Next(Pools[RollStars()]);
				got.Add(arm);
				found.Add(arm.Name);
				Player.QuickSpawnItem(Player.GetSource_Misc("EchoWell"), arm.Type);
			}
			return got;
		}

		public override void SaveData(TagCompound tag) {
			if (total == 0) return;
			tag["echoFour"] = sinceFour;
			tag["echoFive"] = sinceFive;
			tag["echoTotal"] = total;
			tag["echoFound"] = found.ToList();
		}

		public override void LoadData(TagCompound tag) {
			sinceFour = tag.GetInt("echoFour");
			sinceFive = tag.GetInt("echoFive");
			total = tag.GetInt("echoTotal");
			found.Clear();
			found.UnionWith(tag.GetList<string>("echoFound"));
		}
	}
}
