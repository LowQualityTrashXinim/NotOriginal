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
using NotOriginal.Content.NPCs.Clockwork;

namespace NotOriginal.Content.Items.Consumables
{
	public class ClockworkBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<ClockworkTock>();
		protected override int MaterialType => ModContent.ItemType<CogAlloy>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Gearsaw>(), ModContent.ItemType<Escapement>(),
			ModContent.ItemType<ChronoSpark>(), ModContent.ItemType<ClockworkSentryRod>() };
		protected override int ExpertItem => ModContent.ItemType<Mainspring>();
	}
}
