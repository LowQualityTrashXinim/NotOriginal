using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Magic relic. Left-click writes a glyph at the cursor (up to 3) that fires homing bolts for 6s; right-click Recites:
	/// every glyph fires a beam at the cursor and fades. Every effect below is switched on by its trophy.
	/// </summary>
	public class FirstCodex : RelicWeapon
	{
		int written, healThisSecond;
		readonly Dictionary<int, int> exposed = new Dictionary<int, int>();

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 34;
			Item.damage = 14;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 8;
			Item.knockBack = 2f;
			Item.useTime = Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<CodexGlyph>();
			Item.shootSpeed = 1f;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
			Item.UseSound = SoundID.Item8;
		}

		public int MaxGlyphs => Has(Trophy.Skeletron) ? 4 : 3;

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.mana = player.altFunctionUse == 2 ? 20 : 8;
			return player.altFunctionUse != 2 || player.ownedProjectileCounts[ModContent.ProjectileType<CodexGlyph>()] > 0;
		}

		public override void ModifyManaCost(Player player, ref float reduce, ref float mult) {
			if (Has(Trophy.Original)) mult *= Math.Max(0.5f, 1f - 0.01f * Count);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				Recite(player, damage);
				return false;
			}
			written++;
			bool grand = Has(Trophy.Archivist) && written % 8 == 0;
			Write(source, player, Main.MouseWorld, damage, knockback, grand ? 2 : 0);
			if (Has(Trophy.Matriarch)) Write(source, player, player.Center * 2f - Main.MouseWorld, damage, knockback, 1);
			if (Has(Trophy.LunaticCultist) && Main.rand.NextBool(4)) Write(source, player, Main.MouseWorld + Main.rand.NextVector2CircularEdge(70f, 70f), damage, knockback, 3);
			// Keep only the newest normal glyphs.
			List<Projectile> mine = new List<Projectile>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.type == type && p.ai[0] != 1 && p.ai[0] != 3) mine.Add(p);
			}
			mine.Sort((a, b) => a.timeLeft.CompareTo(b.timeLeft));
			for (int i = 0; i < mine.Count - MaxGlyphs; i++) mine[i].Kill();
			return false;
		}

		void Write(IEntitySource src, Player p, Vector2 at, int damage, float kb, int kind) {
			Projectile g = Projectile.NewProjectileDirect(src, at, Vector2.Zero, ModContent.ProjectileType<CodexGlyph>(), damage, kb, p.whoAmI, kind);
			if (kind == 1) g.timeLeft /= 2;
			for (int i = 0; i < 16; i++) Dust.NewDustPerfect(at, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(4f, 4f), 0, default, 1.3f).noGravity = true;
		}

		void Recite(Player player, int damage) {
			List<Projectile> glyphs = new List<Projectile>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.type == ModContent.ProjectileType<CodexGlyph>()) glyphs.Add(p);
			}
			Vector2 cursor = Main.MouseWorld;
			SoundEngine.PlaySound(SoundID.Item72, player.Center);
			Shake(player, 4f + glyphs.Count);
			foreach (Projectile g in glyphs) {
				Vector2 dir = (cursor - g.Center).SafeNormalize(Vector2.UnitY);
				Vector2 end = g.Center + dir * 900f;
				Beam(player, g.Center, end, damage * 2, W5Style.Light, 20);
				if (Has(Trophy.EaterOfWorlds)) {
					Beam(player, g.Center, g.Center + dir.RotatedBy(0.3f) * 700f, damage, W5Style.Spore, 18);
					Beam(player, g.Center, g.Center + dir.RotatedBy(-0.3f) * 700f, damage, W5Style.Spore, 18);
				}
				if (Has(Trophy.EmpressOfLight)) {
					Vector2 from = g.Center;
					for (int i = 1; i <= 6; i++) {
						float a = dir.ToRotation() - 0.8f + i * 0.27f;
						Later(player, i * 4, () => Beam(player, from, from + a.ToRotationVector2() * 800f, damage / 2, W5Style.Petal, 12));
					}
				}
				if (Has(Trophy.Cinderbell)) Burst(player, g.Center, 6f, damage, W5Style.Brass);
				if (Has(Trophy.Golem)) {
					Projectile fist = Bolt(player, g.Center, cursor, damage * 3 / 2, W5Style.Brass, 0, 14f, 2f);
					fist.scale = 1.5f;
				}
				for (int i = 0; i < 24; i++) Dust.NewDustPerfect(g.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(8f, 8f), 0, default, 1.8f).noGravity = true;
				g.ai[2] = 1f; // recited: no expiry effects
				g.Kill();
			}
			int n = glyphs.Count;
			if (Has(Trophy.Deerclops)) {
				List<NPC> near = Near(cursor, 30f);
				for (int i = 0; i < Math.Min(5, near.Count); i++) Beam(player, near[i].Bottom + new Vector2(0f, 60f), near[i].Center - new Vector2(0f, 70f), damage, W5Style.Void);
			}
			if (Has(Trophy.Retinazer)) {
				foreach (NPC t in Near(cursor, 20f)) exposed[t.whoAmI] = 300;
			}
			if (Has(Trophy.Rimeheart)) {
				foreach (NPC t in Near(cursor, 15f)) {
					if (t.boss) continue;
					t.GetGlobalNPC<CardNPC>().root = Math.Max(t.GetGlobalNPC<CardNPC>().root, 60);
					t.AddBuff(ModContent.BuffType<Chilled>(), 120);
				}
			}
			if (Has(Trophy.Heartbloom)) player.Heal(Math.Max(1, player.statLifeMax2 * 2 * n / 100));
			if (Has(Trophy.DukeFishron)) {
				Projectile t = Projectile.NewProjectileDirect(Fx(player), cursor, Vector2.Zero, ModContent.ProjectileType<CardTornado>(), damage / 2, 0f, player.whoAmI, (int)W5Style.Water);
				t.timeLeft = 180;
				t.DamageType = Item.DamageType;
			}
			if (Has(Trophy.MoonLord) && n >= 3) {
				Beam(player, cursor - new Vector2(0f, 900f), cursor + new Vector2(0f, 200f), damage * 5, W5Style.Lunar, 40);
				Shake(player, 10f);
			}
			if (Has(Trophy.Mimesis)) {
				CardPlayer c = player.GetModPlayer<CardPlayer>();
				if (c.lastCard >= 0 && c.lastCard < SpellCardLoader.Cards.Count) {
					CardDef card = SpellCardLoader.Cards[c.lastCard];
					if (!card.Types.HasFlag(CardType.Utility) && card.Name is not ("Overload" or "BloodPact" or "FinalGambit")) player.GetModPlayer<SpellGearPlayer>().FreeCast(card, 0.3f);
				}
			}
			if (Has(Trophy.Unwritten)) {
				int mana = player.statManaMax2 * n / 10;
				player.statMana = Math.Min(player.statManaMax2, player.statMana + mana);
				player.ManaEffect(mana);
			}
		}

		static void Shake(Player p, float s) {
			if (p.whoAmI == Main.myPlayer) Main.instance.CameraModifiers.Add(new PunchCameraModifier(p.Center, Main.rand.NextVector2Unit(), s, 8f, 12, 900f, "Relic"));
		}

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (exposed.TryGetValue(target.whoAmI, out int t) && t > 0) m.FinalDamage *= 1.15f;
			if (Has(Trophy.Cantor) && target.HasBuff(BuffID.Wet)) m.FinalDamage *= 1.1f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			bool bolt = proj != null && proj.type == ModContent.ProjectileType<GlyphBolt>();
			if (!bolt) return;
			if (Has(Trophy.Rootwarden) && !target.boss) target.GetGlobalNPC<CardNPC>().root = Math.Max(target.GetGlobalNPC<CardNPC>().root, 18);
			if (Has(Trophy.Gloomcap)) target.AddBuff(BuffID.Poisoned, 240);
			if (Has(Trophy.BrainOfCthulhu) && !target.boss && Main.rand.NextBool(3)) target.AddBuff(BuffID.Confused, 90);
			if (Has(Trophy.WallOfFlesh) && healThisSecond < 3) {
				healThisSecond++;
				player.Heal(1);
			}
			if (Has(Trophy.Cantor)) target.AddBuff(BuffID.Wet, 240);
			if (proj.ai[1] == 1f) target.AddBuff(ModContent.BuffType<Chilled>(), 120);
			if (Has(Trophy.Refractor) && proj.localAI[1] == 0f) {
				List<NPC> other = Near(target.Center, 18f, target.whoAmI);
				if (other.Count > 0) {
					Projectile r = Projectile.NewProjectileDirect(proj.GetSource_FromThis(), target.Center, (other[0].Center - target.Center).SafeNormalize(Vector2.UnitX) * 12f, proj.type, hit.Damage / 2, 0f, player.whoAmI, 0, proj.ai[1]);
					r.localAI[1] = 1f;
				}
			}
		}

		public override void RelicUpdate(Player player, bool held) {
			if (Main.GameUpdateCount % 60 == 0) healThisSecond = 0;
			if (exposed.Count > 0) {
				foreach (int k in new List<int>(exposed.Keys)) {
					if (--exposed[k] <= 0) exposed.Remove(k);
				}
			}
		}
	}

	/// <summary>
	/// A written glyph. ai[0]: 0 normal, 1 mirage (Matriarch), 2 grand (Archivist), 3 ice (Cultist). ai[2] = 1 once recited.
	/// It hovers, fires GlyphBolts at the nearest enemy, and has its trophy effects while alive.
	/// </summary>
	public class CodexGlyph : ModProjectile
	{
		int fire, riposte, star, sun, quake, link;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 36;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 360;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		FirstCodex Codex => Main.player[Projectile.owner].GetModPlayer<RelicPlayer>().Find(ModContent.ItemType<FirstCodex>()) as FirstCodex;
		bool Grand => Projectile.ai[0] == 2;
		bool Ice => Projectile.ai[0] == 3;
		Color C => Ice ? new Color(140, 210, 255) : Projectile.ai[0] == 1 ? new Color(240, 210, 150) : new Color(255, 205, 110);

		public override bool? CanDamage() => Codex is FirstCodex c && c.Has(Trophy.SkeletronPrime) ? null : false;

		public override void AI() {
			FirstCodex c = Codex;
			Player p = Main.player[Projectile.owner];
			if (c == null) {
				Projectile.Kill();
				return;
			}
			Projectile.friendly = c.Has(Trophy.SkeletronPrime);
			Projectile.scale = Grand ? 1.5f : 1f;
			Projectile.rotation += 0.03f;
			Lighting.AddLight(Projectile.Center, C.ToVector3() * 0.6f);
			if (Main.rand.NextBool(3)) {
				Vector2 off = (Projectile.rotation * 3f + Main.rand.NextFloat(MathHelper.TwoPi)).ToRotationVector2() * 20f * Projectile.scale;
				Dust.NewDustPerfect(Projectile.Center + off, Ice ? DustID.IceTorch : DustID.GoldFlame, off.RotatedBy(MathHelper.PiOver2) * 0.05f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) return;
			List<NPC> near = SpellGearPlayer.Near(Projectile.Center, 28f);
			NPC target = near.Count > 0 ? near[0] : null;
			if (c.Has(Trophy.KingSlime) && target != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 1.2f, 0.05f);
			else Projectile.velocity *= 0.9f;
			int rate = c.Has(Trophy.Clockwork) ? 30 : 40;
			if (target != null && ++fire >= rate) {
				fire = 0;
				int count = (c.Has(Trophy.EyeOfCthulhu) ? 2 : 1) * (Grand ? 2 : 1);
				float mult = 1f;
				if (c.Has(Trophy.Penumbra) && Lighting.Brightness((int)(Projectile.Center.X / 16), (int)(Projectile.Center.Y / 16)) < 0.3f) mult = 1.2f;
				for (int i = 0; i < count; i++) {
					Vector2 v = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy((i - (count - 1) / 2f) * 0.25f) * (c.Has(Trophy.Destroyer) ? 15f : 10f);
					Projectile b = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<GlyphBolt>(), (int)(Projectile.damage * mult), Projectile.knockBack, Projectile.owner, 0, Ice ? 1 : 0);
					if (c.Has(Trophy.Destroyer)) {
						b.penetrate = 3;
						b.usesLocalNPCImmunity = true;
						b.localNPCHitCooldown = -1;
					}
				}
				SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			}
			IEntitySource fx = p.GetSource_Misc("Relic");
			if (c.Has(Trophy.Lanternkeeper) && Main.GameUpdateCount % 30 == 0) {
				foreach (NPC n in SpellGearPlayer.Near(Projectile.Center, 5f)) n.AddBuff(BuffID.OnFire, 120);
			}
			if (c.Has(Trophy.Spazmatism) && Main.GameUpdateCount % 30 == 0) {
				foreach (NPC n in SpellGearPlayer.Near(Projectile.Center, 4f)) n.AddBuff(BuffID.CursedInferno, 120);
			}
			if (c.Has(Trophy.Burrowmother) && ++quake >= 120) {
				quake = 0;
				if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Center.Y, out float ground) && ground - Projectile.Center.Y < 160f) {
					W5.Burst(fx, new Vector2(Projectile.Center.X, ground), 64f, Projectile.damage, 4f, Projectile.owner, W5Style.Sand, DamageClass.Magic);
				}
			}
			if (c.Has(Trophy.Sovereign) && ++sun >= 180) {
				sun = 0;
				foreach (NPC n in near) {
					if (Math.Abs(n.Center.X - Projectile.Center.X) < 160f && n.Center.Y > Projectile.Center.Y) {
						W5.Beam(fx, Projectile.Center, n.Center + new Vector2(0f, 60f), Projectile.damage * 2, Projectile.owner, W5Style.Sand, DamageClass.Magic, 18);
						break;
					}
				}
			}
			if (c.Has(Trophy.Herald) && target != null && ++star >= 180) {
				star = 0;
				Projectile s = Projectile.NewProjectileDirect(fx, target.Center - new Vector2(Main.rand.NextFloat(-80f, 80f), 600f), new Vector2(0f, 13f), ModContent.ProjectileType<CardBolt>(), Projectile.damage * 2, 2f, Projectile.owner, (int)W5Style.Star, 3, 40f);
				s.tileCollide = false;
				s.DamageType = DamageClass.Magic;
			}
			if (c.Has(Trophy.Mirrin) && riposte > 0) riposte--;
			if (c.Has(Trophy.Mirrin) && riposte == 0) {
				foreach (NPC n in SpellGearPlayer.Near(Projectile.Center, 2.5f)) {
					riposte = 60;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (n.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f, ModContent.ProjectileType<GlyphBolt>(), Projectile.damage * 2, 4f, Projectile.owner);
					break;
				}
			}
			if (c.Has(Trophy.Colossus)) {
				foreach (Projectile h in Main.ActiveProjectiles) {
					if (h.hostile && h.damage > 0 && h.Hitbox.Intersects(Projectile.Hitbox)) {
						h.Kill();
						Projectile.timeLeft = Math.Max(1, Projectile.timeLeft - 60);
						for (int i = 0; i < 10; i++) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(5f, 5f)).noGravity = true;
						break;
					}
				}
			}
			// Vines (Plantera) and the triangle (Cartographer) between glyphs.
			if ((c.Has(Trophy.Plantera) || c.Has(Trophy.Cartographer)) && ++link >= 30) {
				link = 0;
				List<Projectile> glyphs = new List<Projectile>();
				foreach (Projectile g in Main.ActiveProjectiles) {
					if (g.owner == Projectile.owner && g.type == Type) glyphs.Add(g);
				}
				if (glyphs.Count > 0 && glyphs[0].whoAmI == Projectile.whoAmI) Links(c, p, glyphs, fx);
			}
		}

		void Links(FirstCodex c, Player p, List<Projectile> g, IEntitySource fx) {
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy()) continue;
				bool hurt = false;
				if (c.Has(Trophy.Plantera)) {
					for (int i = 0; i < g.Count && !hurt; i++) {
						for (int j = i + 1; j < g.Count && !hurt; j++) {
							float point = 0f;
							hurt = Collision.CheckAABBvLineCollision(n.position, n.Size, g[i].Center, g[j].Center, 10f, ref point);
						}
					}
				}
				if (!hurt && c.Has(Trophy.Cartographer) && g.Count >= 3) hurt = Inside(n.Center, g[0].Center, g[1].Center, g[2].Center);
				if (hurt) p.ApplyDamageToNPC(n, Math.Max(1, Projectile.damage * 3 / 10), 0f, 0, false, DamageClass.Magic);
			}
			for (int i = 0; i < g.Count; i++) {
				for (int j = i + 1; j < g.Count; j++) {
					for (float t = 0f; t < 1f; t += 0.1f) Dust.NewDustPerfect(Vector2.Lerp(g[i].Center, g[j].Center, t), c.Has(Trophy.Plantera) ? DustID.JungleGrass : DustID.BlueTorch, Vector2.Zero).noGravity = true;
				}
			}
		}

		static bool Inside(Vector2 p, Vector2 a, Vector2 b, Vector2 c) {
			float d1 = (p.X - b.X) * (a.Y - b.Y) - (a.X - b.X) * (p.Y - b.Y);
			float d2 = (p.X - c.X) * (b.Y - c.Y) - (b.X - c.X) * (p.Y - c.Y);
			float d3 = (p.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (p.Y - a.Y);
			bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
			return !(neg && pos);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer || Projectile.ai[2] == 1f) return;
			FirstCodex c = Codex;
			if (c == null || timeLeft > 0) return;
			IEntitySource fx = Main.player[Projectile.owner].GetSource_Misc("Relic");
			if (c.Has(Trophy.QueenBee)) {
				for (int i = 0; i < 3; i++) {
					int b = Projectile.NewProjectile(fx, Projectile.Center, Main.rand.NextVector2Circular(4f, 4f), ProjectileID.Bee, Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
					Main.projectile[b].DamageType = DamageClass.Magic;
				}
			}
			if (c.Has(Trophy.QueenSlime)) {
				for (int i = 0; i < 6; i++) {
					Projectile s = Projectile.NewProjectileDirect(fx, Projectile.Center, (MathHelper.TwoPi * i / 6).ToRotationVector2() * 9f, ModContent.ProjectileType<CardBolt>(), Projectile.damage, 2f, Projectile.owner, (int)W5Style.Petal, 0, 0f);
					s.DamageType = DamageClass.Magic;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 at = Projectile.Center - Main.screenPosition;
			float fade = Math.Min(1f, Projectile.timeLeft / 30f) * (Projectile.ai[0] == 1 ? 0.6f : 1f);
			float pulse = 1f + 0.08f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 6f + Projectile.whoAmI);
			Color glow = C with { A = 0 };
			Main.EntitySpriteDraw(tex, at, null, glow * 0.5f * fade, -Projectile.rotation * 1.5f, tex.Size() / 2f, Projectile.scale * 1.35f * pulse, SpriteEffects.None);
			Main.EntitySpriteDraw(tex, at, null, Color.White * fade, Projectile.rotation, tex.Size() / 2f, Projectile.scale * pulse, SpriteEffects.None);
			return false;
		}
	}

	/// <summary>A glyph's bolt: homes gently. ai[1] = 1 for ice bolts (chill).</summary>
	public class GlyphBolt : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			NPC t = null;
			float best = 500f;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < best) {
					best = n.Distance(Projectile.Center);
					t = n;
				}
			}
			if (t != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Projectile.velocity.Length(), 0.06f);
			Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.25f);
			Dust.NewDustPerfect(Projectile.Center, Projectile.ai[1] == 1 ? DustID.IceTorch : DustID.GoldFlame, -Projectile.velocity * 0.2f, 0, default, 1.1f).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(3f, 3f)).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, Projectile.ai[1] == 1 ? new Color(140, 210, 255) : new Color(255, 205, 110));
			return false;
		}
	}
}
