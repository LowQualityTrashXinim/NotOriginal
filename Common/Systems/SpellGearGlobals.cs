using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Items.SpellCards.Gear;

namespace NotOriginal.Common.Systems
{
	/// <summary>
	/// Marks spell card projectiles (spawned with the "SpellCard" source, or by one), so spell card accessories can
	/// change their hits. proc: made by an accessory, so its hits don't set off more on-hit attacks.
	/// </summary>
	public class SpellGearShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool card, proc, paper, slowed;
		public int rarity = -1;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse use && use.Context == "SpellCard") {
				card = true;
				if (use.Item?.ModItem is SpellCard sc) {
					rarity = sc.Def.Rarity;
				}
			}
			else if (source is EntitySource_Parent parent && parent.Entity is Projectile from && from.TryGetGlobalProjectile(out SpellGearShot s) && s.card) {
				card = true;
				proc = s.proc;
				rarity = s.rarity;
			}
			else if (source?.Context == "SpellCard") {
				card = true;
			}
			if (card && SpellGearPlayer.procDepth > 0) {
				proc = true;
			}
		}

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
			if (card && projectile.owner >= 0 && projectile.owner < Main.maxPlayers) {
				Main.player[projectile.owner].GetModPlayer<SpellGearPlayer>().ModifyCardHit(target, ref modifiers, rarity);
			}
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
			if (card && projectile.owner >= 0 && projectile.owner < Main.maxPlayers) {
				SpellGearPlayer g = Main.player[projectile.owner].GetModPlayer<SpellGearPlayer>();
				if (proc) {
					SpellGearPlayer.procDepth++;
				}
				try {
					g.OnCardHit(target, damageDone, hit.Crit, target.life <= 0 || !target.active, proc, paper);
				}
				finally {
					if (proc) {
						SpellGearPlayer.procDepth--;
					}
				}
			}
		}
	}

	/// <summary>Enemy state for spell card accessories: chill, freeze, mark, exposed, stuck paper cards and more.</summary>
	public class SpellGearNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int chill, freezeHits, frozen, mark, markOwner = -1, exposed, wyrm, stuck, cinderCd, colors;

		public override void PostAI(NPC npc) {
			if (chill > 0) {
				chill--;
				if (!npc.boss && npc.knockBackResist > 0f) {
					npc.velocity *= 0.96f;
				}
				if (Main.rand.NextBool(6)) {
					Dust.NewDustDirect(npc.position, npc.width, npc.height, Terraria.ID.DustID.IceTorch).noGravity = true;
				}
			}
			if (frozen > 0) frozen--;
			if (mark > 0) {
				mark--;
				if (Main.rand.NextBool(10)) {
					Dust.NewDustPerfect(npc.Top, Terraria.ID.DustID.RedTorch, new Microsoft.Xna.Framework.Vector2(0f, -1f)).noGravity = true;
				}
			}
			if (exposed > 0) exposed--;
			if (wyrm > 0) wyrm--;
			if (cinderCd > 0) cinderCd--;
		}

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) {
			if (exposed > 0) modifiers.FinalDamage *= 1.1f;
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (exposed > 0) modifiers.FinalDamage *= 1.1f;
		}

		public override void OnKill(NPC npc) {
			// Empowerment: remember the bosses each player helped defeat (raises their power limit).
			if ((npc.boss || Terraria.ID.NPCID.Sets.ShouldBeCountedAsBoss[npc.type]) && Main.netMode != Terraria.ID.NetmodeID.Server) {
				Player me = Main.LocalPlayer;
				if (me.active && (Main.netMode == Terraria.ID.NetmodeID.SinglePlayer || npc.playerInteraction[me.whoAmI])) {
					EmpowermentPlayer e = me.GetModPlayer<EmpowermentPlayer>();
					if (e.bossesBeaten.Add(EmpowermentPlayer.BossKey(npc)) && e.power < e.PowerLimit) {
						CombatText.NewText(me.Hitbox, new Microsoft.Xna.Framework.Color(210, 150, 255), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Empowerment.LimitUp", e.PowerLimit));
					}
				}
			}
			int who = npc.lastInteraction;
			if (who >= 0 && who < Main.maxPlayers && who == Main.myPlayer && Main.player[who].active) {
				Main.player[who].GetModPlayer<SpellGearPlayer>().OnAnyKill(npc);
			}
		}
	}

	/// <summary>Drop condition: the player who got the kill wears a spell card accessory (and, if set, it's an ordinary enemy or a boss).</summary>
	public class GearDropCondition : IItemDropRuleCondition
	{
		readonly Gear gear;
		readonly bool boss;

		public GearDropCondition(Gear gear, bool boss) {
			this.gear = gear;
			this.boss = boss;
		}

		public bool CanDrop(DropAttemptInfo info) {
			if (info.player == null || !info.player.GetModPlayer<SpellGearPlayer>().On(gear)) {
				return false;
			}
			return boss ? info.npc.boss : new SpellCardLoot.EnemyCondition().CanDrop(info);
		}

		public bool CanShowItemDropInUI() => false;
		public string GetConditionDescription() => null;
	}
}
