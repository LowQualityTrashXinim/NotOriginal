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

	public class QuillLine : ModProjectile
	{
		private readonly List<Vector2> points = new();

		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 600;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (!owner.channel || owner.dead) {
				for (int i = 0; i + 1 < points.Count; i++) {
					W5.Beam(Projectile.GetSource_FromThis(), points[i], points[i + 1], Projectile.damage * 3 / 2, Projectile.owner, W5Style.Electric, DamageClass.Magic, 18);
				}
				if (points.Count > 1) {
					SoundEngine.PlaySound(SoundID.Item122, owner.Center);
				}
				Projectile.Kill();
				return;
			}
			owner.itemTime = owner.itemAnimation = 2;
			if (++Projectile.localAI[0] % 6 == 0 && points.Count < 30) {
				if (points.Count % 5 == 4 && !owner.CheckMana(owner.HeldItem, -1, true)) {
					Projectile.Kill();
					return;
				}
				points.Add(Main.MouseWorld);
			}
			foreach (Vector2 v in points) {
				if (Main.rand.NextBool(6)) {
					Dust.NewDustPerfect(v, DustID.BlueTorch, Vector2.Zero, 100, default, 1f).noGravity = true;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			for (int i = 0; i + 1 < points.Count; i++) {
				W5.DrawLine(points[i], points[i + 1], new Color(120, 180, 255, 0) * 0.7f, 3f);
			}
			return false;
		}
	}
}
