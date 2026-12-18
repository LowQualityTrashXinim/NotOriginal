using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class W5Gun : ModItem
	{
		protected void Gun(int damage, int useTime, int ammo, float speed, int rare, int value, Terraria.Audio.SoundStyle sound, int width = 50, int height = 24) {
			Item.width = width;
			Item.height = height;
			Item.damage = damage;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = sound;
			Item.autoReuse = true;
			Item.useAmmo = ammo;
			Item.shoot = ammo == AmmoID.Arrow ? ProjectileID.WoodenArrowFriendly : ammo == AmmoID.Bullet ? ProjectileID.Bullet : ProjectileID.PurificationPowder;
			Item.shootSpeed = speed;
		}
	}
}
