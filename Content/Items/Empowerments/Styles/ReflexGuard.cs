using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Empowerments.Styles
{
	/// <summary>Blocks a hit completely and strikes the attacker or the nearest enemy for (X + 375% of your defense) damage (CD: 20s, shared by everything that blocks).</summary>
	public class ReflexGuard : StyleEmpowerment
	{
		public override int Cost => 2;
		protected override Playstyle Style => Playstyle.Tank;
		protected override float[] Shares => new[] { 1.25f };

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 20f)) { if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, Kit.WorldTier(), 2.5f, W5Style.Steel)); return true; }
			return false;
		}
	}
}
