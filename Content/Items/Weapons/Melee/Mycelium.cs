using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Mycelium : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 10;
			ItemID.Sets.GamepadSmartQuickReach[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 25;
			Item.useAnimation = 25;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.UseSound = SoundID.Item1;
			Item.damage = 20;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.knockBack = 3f;
			Item.channel = true;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
			Item.shoot = ModContent.ProjectileType<MyceliumYoyo>();
			Item.shootSpeed = 16f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Mycelium yoyo. Leaves spore puffs while out.</summary>
	public class MyceliumYoyo : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 6f;
			ProjectileID.Sets.YoyosMaximumRange[Type] = 220f;
			ProjectileID.Sets.YoyosTopSpeed[Type] = 11f;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.aiStyle = ProjAIStyleID.Yoyo;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.penetrate = -1;
		}

		public override void PostAI() {
			Projectile.localAI[1]++;
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] % 24 == 0) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
					ModContent.ProjectileType<FriendlySporeCloud>(), (int)(Projectile.damage * 0.4f), 0f, Projectile.owner, 0.6f);
				p.DamageType = DamageClass.MeleeNoSpeed;
				p.timeLeft = 60;
			}
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}
	}
}
