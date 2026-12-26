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
	/// <summary>Every 1.5s, inflicts 2 Bleed and 2 Hex on every enemy within 15 tiles.</summary>
	public class AuraOfRuin : StyleEmpowerment
	{
		public override int Cost => 3;
		protected override Playstyle Style => Playstyle.Debuffer;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Miasma(p, 15f, Affliction.Bleed, 2, Kit.WorldTier()) | Kit.Miasma(p, 15f, Affliction.Hex, 2, Kit.WorldTier()));
		}
	}
}
