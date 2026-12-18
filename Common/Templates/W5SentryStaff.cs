using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class W5SentryStaff : SentryStaff
	{
		protected void Sentry(int damage, int sentry, int rare, int value) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item83;
			Item.shoot = sentry;
		}
	}
}
