using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;
using TOR_Core.Utilities;

namespace TOR_Core.Items.InventoryUseScripts
{
	// Token: 0x020000E5 RID: 229
	public class BaseInventoryUseScript : IInventoryUseScript, IEquatable<BaseInventoryUseScript>
	{
		// Token: 0x060005E1 RID: 1505 RVA: 0x0002F1CA File Offset: 0x0002D3CA
		public BaseInventoryUseScript(string[] arguments)
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0002F1DA File Offset: 0x0002D3DA
		public virtual void OnUse(MobileParty userParty, ItemObject item)
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0002F1DD File Offset: 0x0002D3DD
		public void UseScript(MobileParty userParty, ItemObject item)
		{
			this.OnUse(userParty, item);
			TORCampaignEvents.Instance.OnUseInventoryUseScriptObject(item, base.GetType().FullName, userParty, this._arguments);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0002F207 File Offset: 0x0002D407
		public virtual void OnHourlyTick(MobileParty party)
		{
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0002F20A File Offset: 0x0002D40A
		public virtual void OnDailyTick(MobileParty party)
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0002F210 File Offset: 0x0002D410
		public bool Equals(BaseInventoryUseScript other)
		{
			bool flag = other == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = this._arguments == null && other._arguments == null && base.GetType() == other.GetType();
				if (flag3)
				{
					flag2 = true;
				}
				else
				{
					bool flag4 = this._arguments == null && other._arguments != null;
					if (flag4)
					{
						flag2 = false;
					}
					else
					{
						bool flag5 = this._arguments != null && other._arguments == null;
						flag2 = !flag5 && (base.GetType() == other.GetType() && this._arguments.Length == other._arguments.Length) && this._arguments.SequenceEqual(other._arguments);
					}
				}
			}
			return flag2;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0002F2D4 File Offset: 0x0002D4D4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as BaseInventoryUseScript);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0002F2F4 File Offset: 0x0002D4F4
		public override int GetHashCode()
		{
			return base.GetType().ToString().GetHashCode() + ((this._arguments != null) ? string.Join(",", this._arguments) : 0.ToString()).GetHashCode();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0002F340 File Offset: 0x0002D540
		public static bool operator ==(BaseInventoryUseScript left, BaseInventoryUseScript right)
		{
			bool flag = left == right;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = left == null || right == null;
				flag2 = !flag3 && left.Equals(right);
			}
			return flag2;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0002F378 File Offset: 0x0002D578
		public static bool operator !=(BaseInventoryUseScript left, BaseInventoryUseScript right)
		{
			return !(left == right);
		}

		// Token: 0x04000291 RID: 657
		[SaveableField(99)]
		protected string[] _arguments = arguments;
	}
}
