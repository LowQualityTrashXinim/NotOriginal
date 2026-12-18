using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class SimpleMagicWeapon : ModItem
	{
		protected void Defaults(int damage, int mana, int useTime, int shoot, float speed, int rare, int value, Terraria.Audio.SoundStyle sound, bool staff = true) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.DamageType = DamageClass.Magic;
			Item.mana = mana;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = sound;
			Item.autoReuse = true;
			Item.shoot = shoot;
			Item.shootSpeed = speed;
		}
	}
}
