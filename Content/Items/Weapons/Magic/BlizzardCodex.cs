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
	/// <summary>Channelled storm following the cursor; radius 60 → 200 over 3 s; hits every 12 ticks; chills.</summary>
	public class BlizzardCodex : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(40, 6, 12, ModContent.ProjectileType<HeldBlizzard>(), 1f, ItemRarityID.LightPurple, Item.sellPrice(gold: 5), SoundID.Item120, false);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}

	public class HeldBlizzard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		private float Radius => MathHelper.Lerp(60f, 200f, Math.Min(1f, Projectile.localAI[0] / 180f));

		public override void AI() {
			if (!W7.Channel(Projectile, 20)) {
				return;
			}
			Projectile.localAI[0]++;
			Projectile.Center = Vector2.Lerp(Projectile.Center, W7.Cursor(Projectile), Projectile.localAI[0] < 2 ? 1f : 0.15f);
			for (int i = 0; i < 5; i++) {
				Vector2 at = Projectile.Center + Main.rand.NextVector2Circular(Radius, Radius);
				Dust.NewDustPerfect(at, DustID.Snow, new Vector2(4f, 1.5f), 100, default, 1.1f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Radius, targetHitbox);

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, W5Style.Ice);

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
