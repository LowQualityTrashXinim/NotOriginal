using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Each cast calls 3 or 4 spectral copies of the tomes and staves that came after it. A copy appears near you, aims at the
	/// cursor, casts its own spell twice, then hurls itself at the cursor and breaks into a ring of that spell.
	/// (After the "Nature Selection" bow template in the author's Everlasting mod.)
	/// </summary>
	public class CodexOfFirsts : SimpleMagicWeapon
	{
		/// <summary>Spells that fly straight from where they're cast, so any copy can cast them.</summary>
		public static int[] Copies => new[] {
			ModContent.ItemType<ResonanceTome>(), ModContent.ItemType<ParadoxLens>(), ModContent.ItemType<TidalHymn>(), ModContent.ItemType<ShatterglassWand>(),
			ModContent.ItemType<VerdantWand>(), ModContent.ItemType<ChainCodex>(), ModContent.ItemType<RefractionStaff>(), ModContent.ItemType<Aria>(),
			ModContent.ItemType<ChronoSpark>(), ModContent.ItemType<KindlingTome>(), ModContent.ItemType<Inkwell>(), ModContent.ItemType<NovaTome>(),
			ModContent.ItemType<PhantomQuill>(), ModContent.ItemType<GeodeWand>(), ModContent.ItemType<TwigsnapWand>(), ModContent.ItemType<MorningDewWand>(),
			ModContent.ItemType<BubblePrison>(), ModContent.ItemType<Tinderwand>(), ModContent.ItemType<GlassWand>(), ModContent.ItemType<NecromancersPrimer>(),
			ModContent.ItemType<SpectralLattice>(), ModContent.ItemType<SeanceTome>(), ModContent.ItemType<AbyssalConch>(), ModContent.ItemType<DandelionWand>(),
		};

		public override void SetDefaults() {
			Defaults(240, 30, 36, ModContent.ProjectileType<CodexCopy>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item117, false);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int[] copies = Copies;
			int count = Main.rand.NextBool() ? 4 : 3;
			int last = -1;
			for (int i = 0; i < count; i++) {
				int pick;
				do {
					pick = Main.rand.Next(copies.Length);
				} while (pick == last);
				last = pick;
				Vector2 at = player.Center + Main.rand.NextVector2CircularEdge(150f, 150f) * Main.rand.NextFloat(0.5f, 1f);
				Projectile.NewProjectile(source, at, Vector2.Zero, type, damage, knockback, player.whoAmI, (Main.MouseWorld - at).ToRotation(), i * 4, copies[pick]);
			}
			return false;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}

	/// <summary>
	/// A spectral copy of another magic weapon. ai[2] = the item it copies (its sprite and its spell come from that item),
	/// ai[1] = a small start delay so a cast's copies fire in sequence. Casts at 35% damage twice, then flings itself at the
	/// cursor and breaks into four of its spell at 20%.
	/// </summary>
	public class CodexCopy : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		private int CopyType => (int)Projectile.ai[2];

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			Projectile.alpha = 255;
		}

		public override bool? CanDamage() => Projectile.localAI[0] > 46 ? null : false;

		public override void AI() {
			float t = ++Projectile.localAI[0] - Projectile.ai[1];
			Projectile.alpha = Math.Max(60, Projectile.alpha - 25);
			Item sample = ContentSamples.ItemsByType[CopyType];
			if (Projectile.owner == Main.myPlayer && t <= 46) {
				// The aim lives in ai[0] so other players see the copy point where it fires.
				Projectile.ai[0] = (Main.MouseWorld - Projectile.Center).ToRotation();
				if (Projectile.localAI[0] % 10 == 0) {
					Projectile.netUpdate = true;
				}
			}
			Vector2 aim = Projectile.ai[0].ToRotationVector2();
			if (t < 46) {
				Projectile.rotation = aim.ToRotation() + (Item.staff[CopyType] ? MathHelper.PiOver4 : 0f);
				Projectile.velocity *= 0.85f;
			}
			if ((t == 18 || t == 32) && Projectile.owner == Main.myPlayer && sample.shoot > ProjectileID.None) {
				float speed = Math.Max(6f, sample.shootSpeed);
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, aim * speed, sample.shoot,
					(int)(Projectile.damage * 0.35f), Projectile.knockBack, Projectile.owner);
				p.DamageType = DamageClass.Magic;
				SoundEngine.PlaySound((sample.UseSound ?? SoundID.Item8) with { Volume = 0.5f }, Projectile.Center);
			}
			if (t == 46) {
				Projectile.velocity = aim * 18f;
				Projectile.netUpdate = true;
			}
			if (t > 46) {
				Projectile.rotation += 0.45f;
			}
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.RainbowMk2, 0, 0, 100, Main.hslToRgb(Main.rand.NextFloat(), 0.6f, 0.8f), 0.9f).noGravity = true;
			}
		}

		public override void OnKill(int timeLeft) {
			Item sample = ContentSamples.ItemsByType[CopyType];
			for (int i = 0; i < 12; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(5f, 5f), 100, Main.hslToRgb(Main.rand.NextFloat(), 0.7f, 0.8f), 1.2f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer || sample.shoot <= ProjectileID.None) {
				return;
			}
			float speed = Math.Max(6f, sample.shootSpeed);
			for (int i = 0; i < 4; i++) {
				Vector2 v = (MathHelper.TwoPi * i / 4f + Projectile.rotation).ToRotationVector2() * speed;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, sample.shoot, (int)(Projectile.damage * 0.2f), Projectile.knockBack * 0.5f, Projectile.owner);
				p.DamageType = DamageClass.Magic;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Main.instance.LoadItem(CopyType);
			Texture2D tex = TextureAssets.Item[CopyType].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float o = Projectile.Opacity;
			Color halo = Main.hslToRgb((Main.GlobalTimeWrappedHourly * 0.4f + Projectile.whoAmI * 0.1f) % 1f, 0.6f, 0.75f) * 0.6f * o;
			halo.A = 0;
			for (int i = 0; i < 4; i++) {
				Vector2 off = (MathHelper.PiOver2 * i).ToRotationVector2() * 3f;
				Main.EntitySpriteDraw(tex, pos + off, null, halo, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			}
			Main.EntitySpriteDraw(tex, pos, null, new Color(230, 235, 255) * 0.85f * o, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
