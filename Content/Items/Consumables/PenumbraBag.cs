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
using NotOriginal.Content.NPCs.Penumbra;

namespace NotOriginal.Content.Items.Consumables
{
	public class PenumbraBag : W6Bag
	{
		protected override int BossType => ModContent.NPCType<Penumbra>();
		protected override int MaterialType => ModContent.ItemType<PenumbralSilk>();
		protected override int[] Weapons => new[] { ModContent.ItemType<UmbraEdge>(), ModContent.ItemType<CoronaRifle>(),
			ModContent.ItemType<DuskflareTome>(), ModContent.ItemType<MothlightStaff>() };
		protected override int ExpertItem => ModContent.ItemType<EclipseScale>();
	}
}
