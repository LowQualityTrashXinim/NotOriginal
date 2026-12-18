using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class W5Sword : ModItem
	{
		protected void Sword(int damage, int useTime, float knockback, int rare, int value, int size = 44) {
			Item.width = size;
			Item.height = size;
			Item.damage = damage;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = knockback;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}
	}
}
