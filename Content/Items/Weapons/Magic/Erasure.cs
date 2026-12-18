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
	/// <summary>Channelled 40-tile beam; each hit erases 2 defense (max 30, fades after 2 s), applied as armor penetration for all your hits.</summary>
	public class Erasure : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Defaults(55, 4, 10, ModContent.ProjectileType<ErasureBeam>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 6), SoundID.Item13);
			Item.channel = true;
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ErasureBeam : ModProjectile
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
			Projectile.localNPCHitCooldown = 10;
		}

		private Vector2 End {
			get {
				Vector2 c = Main.player[Projectile.owner].Center;
				Vector2 d = (W7.Cursor(Projectile) - c).SafeNormalize(Vector2.UnitX);
				return c + d * Math.Min(640f, Vector2.Distance(c, W7.Cursor(Projectile)) + 40f);
			}
		}

		public override void AI() {
			if (!W7.Channel(Projectile, 10)) {
				return;
			}
			Vector2 c = Main.player[Projectile.owner].Center;
			Projectile.Center = c;
			Vector2 e = End;
			for (int i = 0; i < 3; i++) {
				Dust.NewDustPerfect(Vector2.Lerp(c, e, Main.rand.NextFloat()), DustID.Smoke, Vector2.Zero, 120, new Color(230, 225, 255), 1f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Main.player[Projectile.owner].Center, End, 18f, ref point);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			m.erased = Math.Min(30, m.erased + 2);
			m.erasedTime = 120;
		}

		public override bool PreDraw(ref Color lightColor) {
			W5.DrawLine(Main.player[Projectile.owner].Center, End, new Color(240, 235, 255, 0) * 0.6f, 6f);
			return false;
		}
	}
}
