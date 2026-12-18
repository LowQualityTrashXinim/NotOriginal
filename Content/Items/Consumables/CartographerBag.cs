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
using NotOriginal.Content.NPCs.Cartographer;

namespace NotOriginal.Content.Items.Consumables
{
	public class CartographerBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<Cartographer>();
		protected override int MaterialType => ModContent.ItemType<StarchartVellum>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Meridian>(), ModContent.ItemType<SextantGun>(),
			ModContent.ItemType<AtlasOfElsewhere>(), ModContent.ItemType<CompassRoseStaff>() };
		protected override int ExpertItem => ModContent.ItemType<CartographersCompass>();
	}
}
