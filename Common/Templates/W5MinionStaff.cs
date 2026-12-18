using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class W5MinionStaff : MinionStaff
	{
		protected void Staff(int damage, int buff, int minion, int rare, int value) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = buff;
			Item.shoot = minion;
		}
	}
}
