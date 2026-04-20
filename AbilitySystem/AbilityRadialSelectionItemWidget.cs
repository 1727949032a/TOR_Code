using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TOR_Core.AbilitySystem
{
	// Token: 0x020002D9 RID: 729
	public class AbilityRadialSelectionItemWidget : ButtonWidget
	{
		// Token: 0x06001867 RID: 6247 RVA: 0x000D3900 File Offset: 0x000D1B00
		public AbilityRadialSelectionItemWidget(UIContext context)
			: base(context)
		{
			bool flag = !base.ContainsState("Selected");
			if (flag)
			{
				base.AddState("Selected");
			}
			bool flag2 = !base.ContainsState("Default");
			if (flag2)
			{
				base.AddState("Default");
			}
			bool flag3 = !base.ContainsState("Pressed");
			if (flag3)
			{
				base.AddState("Pressed");
			}
			bool flag4 = !base.ContainsState("Hovered");
			if (flag4)
			{
				base.AddState("Hovered");
			}
			bool flag5 = !base.ContainsState("Disabled");
			if (flag5)
			{
				base.AddState("Disabled");
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x000D39AE File Offset: 0x000D1BAE
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			base.boolPropertyChanged += this.AbilityRadialSelectionItemWidget_boolPropertyChanged;
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x000D39CB File Offset: 0x000D1BCB
		protected override void OnDisconnectedFromRoot()
		{
			base.OnDisconnectedFromRoot();
			base.boolPropertyChanged -= this.AbilityRadialSelectionItemWidget_boolPropertyChanged;
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000D39E8 File Offset: 0x000D1BE8
		private void AbilityRadialSelectionItemWidget_boolPropertyChanged(PropertyOwnerObject widget, string propertyName, bool value)
		{
			bool flag = propertyName == "IsSelected";
			if (flag)
			{
				if (value)
				{
					this.SetState("Selected");
					base.EventFired("OnSelected", Array.Empty<object>());
				}
				else
				{
					this.SetState("Default");
				}
			}
		}
	}
}
