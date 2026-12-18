using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class ReverberatingChakram : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 30;
			Item.damage = 58;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ReverbChakram>();
			Item.shootSpeed = 16f;
		}

		// Right-click while the chakram is out to make it reverberate: a ring of sound bursts from it (once per throw).
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == Item.shoot && p.owner == player.whoAmI && p.ai[2] == 0) {
						return true;
					}
				}
				return false;
			}
			return player.ownedProjectileCounts[Item.shoot] < 1;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[2] == 0) {
					p.ai[2] = 1;
					p.netUpdate = true;
					W5.Burst(source, p.Center, 130f, (int)(damage * 1.5f), 4f, player.whoAmI, W5Style.Music, DamageClass.Melee);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f }, p.Center);
				}
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Reverberating Chakram: bounces between up to 4 enemies, then flies back to its owner.</summary>
	public class ReverbChakram : ModProjectile
	{
		private const int MaxHits = 4;
		private readonly HashSet<int> hitList = new HashSet<int>();
		private bool Returning {
			get => Projectile.ai[0] == 1f;
			set => Projectile.ai[0] = value ? 1f : 0f;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.4f;
			Projectile.ai[1]++;
			if (!Returning && Projectile.ai[1] > 40) {
				Returning = true;
			}
			if (Returning) {
				Vector2 toOwner = owner.Center - Projectile.Center;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, toOwner.SafeNormalize(Vector2.Zero) * 18f, 0.15f);
				if (toOwner.Length() < 30f) {
					Projectile.Kill();
				}
			}
			Lighting.AddLight(Projectile.Center, 0.35f, 0.25f, 0.55f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			hitList.Add(target.whoAmI);
			SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.3f, Pitch = 0.2f + hitList.Count * 0.1f }, target.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			NPC next = null;
			if (hitList.Count < MaxHits) {
				float best = 450f;
				foreach (NPC npc in Main.ActiveNPCs) {
					float d = Vector2.Distance(npc.Center, target.Center);
					if (!hitList.Contains(npc.whoAmI) && npc.CanBeChasedBy() && d < best) {
						best = d;
						next = npc;
					}
				}
			}
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 18f;
				Projectile.ai[1] = 0;
			}
			else {
				Returning = true;
			}
			Projectile.netUpdate = true;
		}
	}
}
