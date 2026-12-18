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
	/// <summary>Channel: records the cursor path (a point every 6 ticks, max 30). Release: beams along every segment (150%).</summary>
	public class CartographersQuill : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(130, 12, 20, ModContent.ProjectileType<QuillLine>(), 1f, ItemRarityID.Red, Item.sellPrice(gold: 12), SoundID.Item8, false);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Cartographer's Quill line. While the button is held it records the cursor path (owner only, synced by the owner's hits).
	/// On release it burns for 20 ticks: the line itself hits every enemy along it once (150%).
	/// </summary>
	public class QuillLine : ModProjectile
	{
		private readonly List<Vector2> points = new();

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		private bool Burning => Projectile.ai[0] == 1f;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 900;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Burning && points.Count > 1 ? null : false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.Center = owner.Center;
			if (Burning) {
				foreach (Vector2 v in points) {
					if (Main.rand.NextBool(3)) {
						Dust.NewDustPerfect(v, DustID.BlueTorch, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1.4f).noGravity = true;
					}
				}
				return;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (!owner.channel || owner.dead || points.Count >= 30) {
				if (points.Count < 2) {
					Projectile.Kill();
					return;
				}
				Projectile.ai[0] = 1f;
				Projectile.timeLeft = 20;
				Projectile.damage = Projectile.damage * 3 / 2;
				SoundEngine.PlaySound(SoundID.Item122, owner.Center);
				return;
			}
			owner.itemTime = owner.itemAnimation = 2;
			if (++Projectile.localAI[0] % 6 == 0) {
				if (points.Count % 5 == 4 && !owner.CheckMana(owner.HeldItem, -1, true)) {
					Projectile.ai[0] = 1f;
					Projectile.timeLeft = 20;
					Projectile.damage = Projectile.damage * 3 / 2;
					return;
				}
				Vector2 m = Main.MouseWorld;
				if (points.Count == 0 || Vector2.Distance(points[^1], m) > 6f) {
					points.Add(m);
				}
			}
			foreach (Vector2 v in points) {
				if (Main.rand.NextBool(8)) {
					Dust.NewDustPerfect(v, DustID.BlueTorch, Vector2.Zero, 100, default, 0.9f).noGravity = true;
				}
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			for (int i = 0; i + 1 < points.Count; i++) {
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), points[i], points[i + 1], 20f, ref point)) {
					return true;
				}
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Electrified, 120);

		public override bool PreDraw(ref Color lightColor) {
			float t = Burning ? Projectile.timeLeft / 20f : 1f;
			Color c = Burning ? new Color(150, 210, 255, 0) * t : new Color(120, 180, 255, 0) * 0.7f;
			float w = Burning ? 4f + 10f * t : 3f;
			for (int i = 0; i + 1 < points.Count; i++) {
				W5.DrawLine(points[i], points[i + 1], c, w);
				if (Burning) {
					W5.DrawLine(points[i], points[i + 1], new Color(255, 255, 255, 0) * t, w * 0.35f);
				}
			}
			return false;
		}
	}
}
