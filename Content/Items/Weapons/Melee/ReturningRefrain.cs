using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class ReturningRefrain : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.damage = 60;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<RefrainBoomerang>();
			Item.shootSpeed = 15f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Returning Refrain boomerang. ai[2] = 1 for the echo, which flies the same throw again.</summary>
	public class RefrainBoomerang : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.CloneDefaults(ProjectileID.WoodenBoomerang);
			AIType = ProjectileID.WoodenBoomerang;
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.DamageType = DamageClass.Melee;
		}

		private float throwAngle;

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			throwAngle = Projectile.velocity.ToRotation();
		}

		public override void PostAI() {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[2] == 0f && Projectile.owner == Main.myPlayer) {
				Player owner = Main.player[Projectile.owner];
				Vector2 v = throwAngle.ToRotationVector2() * 15f;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.Center, v, Type, (int)(Projectile.damage * 0.7f), Projectile.knockBack, Projectile.owner, 0f, 0f, 1f);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Projectile.ai[2] == 1f ? new Color(190, 170, 255, 120) : null;
	}
}
