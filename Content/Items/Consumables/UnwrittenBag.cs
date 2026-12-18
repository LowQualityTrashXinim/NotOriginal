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
using NotOriginal.Content.NPCs.Unwritten;

namespace NotOriginal.Content.Items.Consumables
{
	public class UnwrittenBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<TheUnwritten>();
		protected override int MaterialType => ModContent.ItemType<Godspark>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Apotheosis>(), ModContent.ItemType<LastRites>(),
			ModContent.ItemType<ScriptureOfSilence>(), ModContent.ItemType<ChoirOfTheForsaken>() };
		protected override int ExpertItem => ModContent.ItemType<HaloOfTheForsaken>();
	}
}
