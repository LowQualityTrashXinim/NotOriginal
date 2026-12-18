using System.IO;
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
using NotOriginal.Content.NPCs.VerdantColossus;

namespace NotOriginal.Content.Items.Consumables
{
	public class ColossusBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<VerdantColossus>();
		protected override int MaterialType => ModContent.ItemType<Thornhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Mossmaul>(), ModContent.ItemType<Thornspitter>(),
			ModContent.ItemType<WildgrowthTome>(), ModContent.ItemType<MosslingStaff>() };
		protected override int ExpertItem => ModContent.ItemType<ColossusBark>();
	}
}
