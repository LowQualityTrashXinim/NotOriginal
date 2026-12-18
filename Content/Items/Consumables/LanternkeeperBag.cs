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
using NotOriginal.Content.NPCs.Lanternkeeper;

namespace NotOriginal.Content.Items.Consumables
{
	public class LanternkeeperBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<Lanternkeeper>();
		protected override int MaterialType => ModContent.ItemType<WispWax>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Wickblade>(), ModContent.ItemType<WispfireBow>(),
			ModContent.ItemType<WispLantern>(), ModContent.ItemType<KeepersCenser>() };
		protected override int ExpertItem => ModContent.ItemType<KeepersWick>();
	}
}
