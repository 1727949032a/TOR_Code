using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory;
using TaleWorlds.TwoDimension;

namespace TOR_Core.Items
{
	// Token: 0x020000C1 RID: 193
	public class TorInventoryItemTupleWidget : InventoryItemTupleWidget
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x0002BD83 File Offset: 0x00029F83
		public TorInventoryItemTupleWidget(UIContext context)
			: base(context)
		{
			this._magicBrush = context.GetBrush("TorInventoryMagicItemTupleBrush");
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002BDA0 File Offset: 0x00029FA0
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			bool flag = !base.MainContainer.Brush.IsCloneRelated(base.CharacterCantUseBrush) && this._magicBrush != null;
			if (flag)
			{
				bool flag2 = base.ItemID != null;
				if (flag2)
				{
					bool flag3 = ExtendedItemObjectManager.HasMagicItemId(base.ItemID);
					if (flag3)
					{
						base.MainContainer.Brush = this._magicBrush;
					}
				}
			}
			base.OnRender(twoDimensionContext, drawContext);
		}

		// Token: 0x04000279 RID: 633
		private Brush _magicBrush;
	}
}
