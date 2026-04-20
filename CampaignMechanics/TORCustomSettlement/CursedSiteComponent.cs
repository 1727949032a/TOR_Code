using System;
using SandBox;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;

namespace TOR_Core.CampaignMechanics.TORCustomSettlement
{
	// Token: 0x020001BE RID: 446
	public class CursedSiteComponent : TORBaseSettlementComponent, IDisposable
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0007EA3C File Offset: 0x0007CC3C
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0007EA54 File Offset: 0x0007CC54
		public int WardHours
		{
			get
			{
				return this._wardHours;
			}
			set
			{
				this._wardHours = value;
				bool flag = this._wardHours == 0;
				if (flag)
				{
					base.IsActive = true;
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0007EA7E File Offset: 0x0007CC7E
		public override IFaction MapFaction
		{
			get
			{
				return base.Settlement.Owner.Clan;
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0007EA90 File Offset: 0x0007CC90
		public void HourlyTick()
		{
			this.WardHours = Math.Max(0, this.WardHours - 1);
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0007EAA7 File Offset: 0x0007CCA7
		public override void OnInit()
		{
			base.OnInit();
			InformationManager.OnShowTooltip += this.OnShowTooltip;
			InformationManager.OnHideTooltip += this.OnHideTooltip;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0007EAD8 File Offset: 0x0007CCD8
		private void OnShowTooltip(Type type, object[] args)
		{
			bool flag = type == typeof(Settlement) && ScreenManager.TopScreen is MapScreen;
			if (flag)
			{
				Settlement settlement = args[0] as Settlement;
				bool flag2 = settlement == base.Settlement;
				if (flag2)
				{
					this.ShowAreaMarker(true);
				}
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0007EB30 File Offset: 0x0007CD30
		private void OnHideTooltip()
		{
			bool isMarkerShown = this._isMarkerShown;
			if (isMarkerShown)
			{
				this.ShowAreaMarker(false);
			}
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0007EB50 File Offset: 0x0007CD50
		private void ShowAreaMarker(bool shouldShow)
		{
			bool flag = this._markerEntity == null;
			if (flag)
			{
				this.CreateVisuals();
			}
			bool flag2 = this._markerEntity != null;
			if (flag2)
			{
				Vec3 positionAsVec = base.Settlement.GetPositionAsVec3();
				positionAsVec.z -= 10f;
				Mat3 identity = Mat3.Identity;
				MatrixFrame matrixFrame = new MatrixFrame(in identity, in positionAsVec);
				Vec3 vec = new Vec3(32f, 32f, 15f, -1f);
				matrixFrame.Scale(in vec);
				this._markerEntity.SetGlobalFrame(in matrixFrame, true);
				this._markerDecal.SetFactor1Linear(4281663744U);
				this._markerEntity.SetVisibilityExcludeParents(shouldShow);
			}
			this._isMarkerShown = shouldShow;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0007EC10 File Offset: 0x0007CE10
		private void CreateVisuals()
		{
			MapScene mapScene = Campaign.Current.MapSceneWrapper as MapScene;
			this._markerEntity = GameEntity.CreateEmpty(mapScene.Scene, true, true, true);
			this._markerEntity.Name = "CursedSiteMarker";
			this._markerDecal = Decal.CreateDecal(null);
			bool flag = this._markerDecal != null && this._markerEntity != null;
			if (flag)
			{
				Material fromResource = Material.GetFromResource("decal_city_circle_a");
				this._markerDecal.SetMaterial(fromResource);
				mapScene.Scene.AddDecalInstance(this._markerDecal, "editor_set", false);
				this._markerEntity.AddComponent(this._markerDecal);
			}
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0007ECC4 File Offset: 0x0007CEC4
		public void Dispose()
		{
			InformationManager.OnShowTooltip -= this.OnShowTooltip;
			InformationManager.OnHideTooltip -= this.OnHideTooltip;
			this._markerDecal = null;
			this._markerEntity = null;
		}

		// Token: 0x040008E4 RID: 2276
		private int _wardHours = 0;

		// Token: 0x040008E5 RID: 2277
		private bool _isMarkerShown = false;

		// Token: 0x040008E6 RID: 2278
		private GameEntity _markerEntity;

		// Token: 0x040008E7 RID: 2279
		private Decal _markerDecal;
	}
}
