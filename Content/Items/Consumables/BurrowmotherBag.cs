using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.NPCs.Burrowmother;

namespace NotOriginal.Content.Items.Consumables
{
	public class BurrowmotherBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<Burrowmother>();
		protected override int MaterialType => ModContent.ItemType<Loamhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Clawpick>(), ModContent.ItemType<PebbleShotsling>(),
			ModContent.ItemType<GeodeWand>(), ModContent.ItemType<BurrowlingStaff>() };
		protected override int ExpertItem => ModContent.ItemType<LoamHeart>();
	}
}
