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
	/// <summary>Channelled tether to the enemy nearest the cursor (20 tiles from you). Damage ramps 50% → 200% over 3 s; heals 1 every 30 ticks.</summary>
	public class SiphonRod : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Defaults(20, 6, 15, ModContent.ProjectileType<SiphonTether>(), 1f, ItemRarityID.Blue, Item.sellPrice(gold: 1), SoundID.Item15);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 10).AddIngredient(ItemID.ShadowScale, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 10).AddIngredient(ItemID.TissueSample, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class SiphonTether : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		private NPC Target {
			get {
				Player owner = Main.player[Projectile.owner];
				NPC best = null;
				float bestD = 160f;
				Vector2 cursor = W7.Cursor(Projectile);
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && n.Distance(owner.Center) < 320f && n.Distance(cursor) < bestD) {
						best = n;
						bestD = n.Distance(cursor);
					}
				}
				return best;
			}
		}

		public override void AI() {
			if (!W7.Channel(Projectile, 15)) {
				return;
			}
			NPC t = Target;
			Player owner = Main.player[Projectile.owner];
			if (t == null) {
				Projectile.localAI[0] = 0;
				Projectile.Center = owner.Center;
				return;
			}
			Projectile.localAI[0]++;
			Projectile.Center = t.Center;
			if (Projectile.localAI[0] % 30 == 0 && Projectile.owner == Main.myPlayer) {
				owner.Heal(1);
			}
			Vector2 d = t.Center - owner.Center;
			for (int i = 0; i < 2; i++) {
				Dust.NewDustPerfect(owner.Center + d * Main.rand.NextFloat(), DustID.LifeDrain, -d.SafeNormalize(Vector2.Zero) * 2f, 100, default, 1f).noGravity = true;
			}
		}

		public override bool? CanDamage() => Projectile.localAI[0] > 0 ? null : false;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.SourceDamage *= MathHelper.Lerp(0.5f, 2f, Math.Min(1f, Projectile.localAI[0] / 180f));

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
