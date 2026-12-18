using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.NPCs.Heartbloom;

namespace NotOriginal.Content.Items.Consumables
{
	public class HeartbloomBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<Heartbloom>();
		protected override int MaterialType => ModContent.ItemType<BloomCore>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Petalstorm>(), ModContent.ItemType<PollenCannon>(),
			ModContent.ItemType<BloomheartStaff>(), ModContent.ItemType<PodStaff>() };
		protected override int ExpertItem => ModContent.ItemType<BloomSeed>();
	}
}
