using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class W5SpearItem : ModItem
	{
		protected void Spear(int damage, int useAnimation, int shoot, int rare, int value) {
			Item.width = 48;
			Item.height = 48;
			Item.rare = rare;
			Item.value = value;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = useAnimation;
			Item.useTime = useAnimation + 2;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = damage;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 4f;
			Item.shoot = shoot;
		}

		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}
	}
}
