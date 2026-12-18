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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Channelled spin. Speed ramps over 2 s; at full speed, two petals fly out every 20 ticks.</summary>
	public class ThornbloomScythe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 50;
			Item.damage = 80;
			Item.DamageType = DamageClass.Melee;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.channel = true;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<ThornbloomSpin>();
			Item.shootSpeed = 1f;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 7);
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ThornbloomSpin : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/ThornbloomScythe";

		public override void SetDefaults() {
			Projectile.width = 160;
			Projectile.height = 160;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ownerHitCheck = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.channel || owner.dead || owner.noItems || owner.CCed) {
				Projectile.Kill();
				return;
			}
			owner.heldProj = Projectile.whoAmI;
			owner.itemTime = owner.itemAnimation = 2;
			Projectile.timeLeft = 2;
			Projectile.Center = owner.MountedCenter;
			float t = Math.Min(1f, Projectile.localAI[0]++ / 120f);
			float speed = MathHelper.Lerp(0.15f, 0.45f, t);
			Projectile.rotation += speed * owner.direction;
			Projectile.localNPCHitCooldown = t >= 1f ? 8 : 15;
			if (Projectile.localAI[0] % 24 == 0) {
				SoundEngine.PlaySound(SoundID.Item7 with { Pitch = t * 0.6f }, Projectile.Center);
			}
			if (t >= 1f && Projectile.localAI[0] % 20 == 0 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 2; i++) {
					Vector2 v = (Projectile.rotation + MathHelper.Pi * i).ToRotationVector2() * 10f;
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center + v * 6f, v, ModContent.ProjectileType<StormPetal>(), Projectile.damage / 2, 1f, Projectile.owner);
					p.DamageType = DamageClass.Melee;
				}
			}
			Vector2 tip = Projectile.Center + Projectile.rotation.ToRotationVector2() * 70f;
			Dust.NewDustPerfect(tip, DustID.PinkFairy, Vector2.Zero, 100, default, 1f).noGravity = true;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, 80f, targetHitbox);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			for (int i = 0; i < 2; i++) {
				float r = Projectile.rotation + MathHelper.Pi * i;
				Main.EntitySpriteDraw(tex, pos, null, lightColor, r + MathHelper.PiOver4, new Vector2(0, tex.Height), 1.2f, SpriteEffects.None, 0);
			}
			return false;
		}
	}
}
