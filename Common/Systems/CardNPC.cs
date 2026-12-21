using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Spell card statuses on enemies (rooted, feared, heavy, enfeebled, doom, agony, plague, sunder, pickpocketed),
	/// and Time Stop, which freezes every non-boss enemy and every enemy projectile.
	/// Bosses ignore root, fear and heavy.
	/// </summary>
	public class CardNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public static int TimeStop;

		public int root, fear, heavy, enfeeble, doom, agony, plague, sunder, sunderTime;
		public int doomOwner = -1, doomStored, agonyDps, plagueDps, plagueOwner = -1;
		public bool pickpocketed;
		Vector2 fearFrom;

		public void Fear(Vector2 from, int ticks) {
			fear = ticks;
			fearFrom = from;
		}

		public void AddSunder(NPC npc) {
			sunder = Math.Min(20, sunder + 1);
			sunderTime = 600;
		}

		bool Frozen(NPC npc) => TimeStop > 0 && !npc.boss && !npc.townNPC && !npc.friendly;

		public override bool PreAI(NPC npc) {
			if (Frozen(npc)) {
				npc.velocity = Vector2.Zero;
				return false;
			}
			return true;
		}

		public override void PostAI(NPC npc) {
			if (root > 0) {
				root--;
				if (!npc.boss) {
					npc.velocity = Vector2.Zero;
				}
			}
			if (fear > 0) {
				fear--;
				if (!npc.boss) {
					Vector2 away = (npc.Center - fearFrom).SafeNormalize(Vector2.UnitX);
					npc.velocity.X = away.X * 5f;
					if (npc.noGravity) {
						npc.velocity.Y = away.Y * 5f;
					}
					npc.direction = npc.spriteDirection = Math.Sign(away.X);
				}
			}
			if (heavy > 0) {
				heavy--;
				if (!npc.boss) {
					npc.velocity.Y += 0.8f;
				}
			}
			if (enfeeble > 0) enfeeble--;
			if (sunderTime > 0 && --sunderTime == 0) sunder = 0;
			if (doom > 0 && --doom == 0 && doomOwner >= 0 && doomStored > 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				Player owner = Main.player[doomOwner];
				if (owner.active) {
					owner.ApplyDamageToNPC(npc, Math.Max(1, doomStored * 3 / 10), 0f, 0, false);
				}
				doomStored = 0;
			}
			if (agony > 0) agony--;
			if (plague > 0) plague--;
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage) {
			int dps = (agony > 0 ? agonyDps : 0) + (plague > 0 ? plagueDps : 0);
			if (dps > 0) {
				if (npc.lifeRegen > 0) {
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= dps * 2;
				damage = Math.Max(damage, dps / 4 + 1);
			}
		}

		public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
			if (sunder > 0) {
				modifiers.Defense.Flat -= sunder;
			}
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Store(damageDone);

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) => Store(damageDone);

		void Store(int damage) {
			if (doom > 0) {
				doomStored += damage;
			}
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
			if (enfeeble > 0) {
				modifiers.FinalDamage *= 0.75f;
			}
		}

		// Plague: when an infected enemy dies, the infection jumps to the 3 nearest enemies within 20 tiles.
		public override void OnKill(NPC npc) {
			if (plague <= 0 || Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			for (int j = 0; j < 3; j++) {
				NPC next = null;
				float best = 320f;
				foreach (NPC n in Main.ActiveNPCs) {
					CardNPC c = n.GetGlobalNPC<CardNPC>();
					if (n.whoAmI != npc.whoAmI && n.CanBeChasedBy() && c.plague <= 0 && n.Distance(npc.Center) < best) {
						best = n.Distance(npc.Center);
						next = n;
					}
				}
				if (next == null) {
					break;
				}
				CardNPC cn = next.GetGlobalNPC<CardNPC>();
				cn.plague = 480;
				cn.plagueDps = plagueDps;
				for (int i = 0; i < 12; i++) {
					Dust.NewDustPerfect(Vector2.Lerp(npc.Center, next.Center, i / 12f), DustID.CursedTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
				}
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (Frozen(npc)) drawColor = Color.Lerp(drawColor, new Color(150, 170, 255), 0.6f);
			if (root > 0 && Main.rand.NextBool(6)) Dust.NewDust(npc.BottomLeft - new Vector2(0f, 6f), npc.width, 6, DustID.Grass);
			if (fear > 0 && Main.rand.NextBool(6)) Dust.NewDust(npc.position, npc.width, 8, DustID.Shadowflame);
			if (doom > 0 && Main.rand.NextBool(4)) Dust.NewDustPerfect(npc.Top - new Vector2(0f, 8f), DustID.RedTorch, new Vector2(0f, -1f), 100, default, 1.2f).noGravity = true;
			if ((agony > 0 || plague > 0) && Main.rand.NextBool(5)) Dust.NewDust(npc.position, npc.width, npc.height, plague > 0 ? DustID.CursedTorch : DustID.Blood);
			if (enfeeble > 0 && Main.rand.NextBool(8)) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Smoke);
		}
	}

	/// <summary>Time Stop for enemy projectiles, and its countdown.</summary>
	public class CardTimeStop : GlobalProjectile
	{
		public override bool PreAI(Projectile projectile) {
			if (CardNPC.TimeStop > 0 && projectile.hostile) {
				projectile.timeLeft++;
				return false;
			}
			return true;
		}

		public override bool ShouldUpdatePosition(Projectile projectile) => !(CardNPC.TimeStop > 0 && projectile.hostile);
	}

	public class CardTimeStopSystem : ModSystem
	{
		public override void PostUpdateEverything() {
			if (CardNPC.TimeStop > 0) {
				CardNPC.TimeStop--;
			}
		}

		public override void OnWorldUnload() => CardNPC.TimeStop = 0;
	}
}

namespace NotOriginal.Common.Systems
{
	/// <summary>Penetrator and Velocity spell cards: the owner's new projectiles pierce one more enemy, or fly 50% faster.</summary>
	public class CardShotEffects : GlobalProjectile
	{
		public override void OnSpawn(Projectile projectile, Terraria.DataStructures.IEntitySource source) {
			if (!projectile.friendly || projectile.hostile || projectile.owner < 0 || projectile.owner >= Main.maxPlayers || projectile.minion || projectile.sentry) {
				return;
			}
			if (source is not Terraria.DataStructures.EntitySource_ItemUse) {
				return;
			}
			Players.CardPlayer c = Main.player[projectile.owner].GetModPlayer<Players.CardPlayer>();
			if (c.Has(Players.CardFx.Pierce) && projectile.penetrate > 0) {
				projectile.penetrate++;
				if (!projectile.usesLocalNPCImmunity && !projectile.usesIDStaticNPCImmunity) {
					projectile.usesLocalNPCImmunity = true;
					projectile.localNPCHitCooldown = 10;
				}
			}
			if (c.Has(Players.CardFx.Velocity)) {
				projectile.velocity *= 1.5f;
			}
		}
	}
}

namespace NotOriginal.Common.Systems
{
	/// <summary>Workshop spell card: while it lasts, every block near you also counts as the basic crafting stations.</summary>
	public class CardWorkshopTiles : GlobalTile
	{
		static readonly int[] Stations = { TileID.WorkBenches, TileID.Anvils, TileID.Furnaces, TileID.Tables, TileID.Chairs, TileID.Bottles, TileID.Sawmill, TileID.Loom };

		public override int[] AdjTiles(int type) {
			if (Main.netMode != NetmodeID.Server && Main.LocalPlayer.active && Main.LocalPlayer.GetModPlayer<Players.CardPlayer>().Has(Players.CardFx.Workshop)) {
				return Stations;
			}
			return System.Array.Empty<int>();
		}
	}
}
