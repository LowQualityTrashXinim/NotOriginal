using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
using NotOriginal.Content.NPCs.DuneSovereign;

namespace NotOriginal.Content.Items.Consumables
{
	public class SovereignBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<DuneSovereign>();
		protected override int MaterialType => ModContent.ItemType<PharaohsGilt>();
		protected override int[] Weapons => new[] { ModContent.ItemType<KhopeshOfKings>(), ModContent.ItemType<SunbargeBow>(),
			ModContent.ItemType<BookOfTheDead>(), ModContent.ItemType<CanopicStaff>() };
		protected override int ExpertItem => ModContent.ItemType<SovereignsCartouche>();
	}
}
