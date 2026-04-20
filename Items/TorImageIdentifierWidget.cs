using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets;
using TaleWorlds.ObjectSystem;
using TaleWorlds.TwoDimension;
using TOR_Core.Extensions;

namespace TOR_Core.Items
{
	// Token: 0x020000C0 RID: 192
	public class TorImageIdentifierWidget : ImageIdentifierWidget
	{
		// Token: 0x0600056C RID: 1388 RVA: 0x0002BBE8 File Offset: 0x00029DE8
		public TorImageIdentifierWidget(UIContext context)
			: base(context)
		{
			base.PropertyChanged += this.TorImageIdentifierWidget_PropertyChanged;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002BC48 File Offset: 0x00029E48
		private void TorImageIdentifierWidget_PropertyChanged(PropertyOwnerObject widget, string propertyName, object identifier)
		{
			bool flag = propertyName == "ImageId";
			if (flag)
			{
				bool flag2 = identifier != null;
				if (flag2)
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>((string)identifier);
					bool flag3 = @object != null;
					if (flag3)
					{
						this._isMagicItem = @object.IsMagicalItem();
					}
				}
				else
				{
					this._isMagicItem = false;
				}
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002BCA4 File Offset: 0x00029EA4
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			BrushWidget brushWidget = null;
			bool flag = base.ParentWidget != null;
			if (flag)
			{
				bool flag2 = base.ParentWidget is BrushWidget && this._relevantWidgetIds.Contains(base.ParentWidget.Id);
				if (flag2)
				{
					brushWidget = base.ParentWidget as BrushWidget;
				}
				else
				{
					brushWidget = (BrushWidget)base.ParentWidget.Children.FirstOrDefault((Widget x) => x is BrushWidget && this._relevantWidgetIds.Contains(x.Id));
				}
			}
			bool flag3 = brushWidget != null;
			if (flag3)
			{
				bool isMagicItem = this._isMagicItem;
				if (isMagicItem)
				{
					brushWidget.Brush.Color = Color.ConvertStringToColor("#FF39FFEB");
				}
				else
				{
					brushWidget.Brush.Color = Color.White;
				}
			}
			base.OnRender(twoDimensionContext, drawContext);
		}

		// Token: 0x04000277 RID: 631
		private bool _isMagicItem = false;

		// Token: 0x04000278 RID: 632
		private List<string> _relevantWidgetIds = new List<string> { "ColorableEquipmentSlot", "ColorableTooltip", "ColorableCompareTooltip" };
	}
}
