using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Galaxy (3 s, cap 1): pulls non-bosses within 20 tiles, hits every 10 ticks, then a 250% collapse burst.</summary>
	public class NebulaCradle : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(150, 20, 30, ModContent.ProjectileType<CradleGalaxy>(), 1f, ItemRarityID.Red, Item.sellPrice(gold: 12), SoundID.Item117);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			R2.Cap(player.whoAmI, type, 1);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentNebula, 18).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class CradleGalaxy : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Magic/BlackHole";

		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 10;
		}

		public override void AI() {
			Projectile.rotation += 0.12f;
			W5Pull.PullNonBosses(Projectile.Center, 320f, 0.6f);
			for (int i = 0; i < 3; i++) {
				Vector2 at = Projectile.Center + Main.rand.NextVector2CircularEdge(140f, 140f);
				Dust.NewDustPerfect(at, DustID.PinkTorch, (Projectile.Center - at) * 0.06f, 100, default, 1f).noGravity = true;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.2f, 0.6f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.4f;

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 160f, Projectile.damage * 5 / 2, 8f, Projectile.owner, W5Style.Void, DamageClass.Magic);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 160, 255, 160);
	}
}
