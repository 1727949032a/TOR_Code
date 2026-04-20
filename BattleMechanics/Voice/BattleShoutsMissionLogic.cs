using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.BattleMechanics.Voice
{
	// Token: 0x02000287 RID: 647
	public class BattleShoutsMissionLogic : MissionLogic
	{
		// Token: 0x060015A2 RID: 5538 RVA: 0x000BF018 File Offset: 0x000BD218
		public override void OnTeamDeployed(Team team)
		{
			bool flag = team.IsPlayerTeam && team.IsPlayerGeneral;
			if (flag)
			{
				this._playerOrderController = team.PlayerOrderController;
				this._playerOrderController.OnOrderIssued += this.OnOrderIssued;
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x000BF061 File Offset: 0x000BD261
		public override void OnDeploymentFinished()
		{
			this._deploymentFinished = true;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x000BF06C File Offset: 0x000BD26C
		public override void OnBattleEnded()
		{
			bool flag = this._playerOrderController != null;
			if (flag)
			{
				this._playerOrderController.OnOrderIssued -= this.OnOrderIssued;
			}
			this._battleEnded = true;
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x000BF0A8 File Offset: 0x000BD2A8
		private void OnOrderIssued(OrderType orderType, MBReadOnlyList<Formation> appliedFormations, OrderController orderController, params object[] delegateParams)
		{
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x000BF0AC File Offset: 0x000BD2AC
		private SkinVoiceManager.SkinVoiceType GetVoiceType(OrderType orderType)
		{
			if (!true)
			{
			}
			SkinVoiceManager.SkinVoiceType skinVoiceType;
			switch (orderType)
			{
			case OrderType.None:
				skinVoiceType = SkinVoiceManager.VoiceType.Idle;
				break;
			case OrderType.Move:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.MoveToLineSegment:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.MoveToLineSegmentWithHorizontalLayout:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.Charge:
				skinVoiceType = SkinVoiceManager.VoiceType.Charge;
				break;
			case OrderType.ChargeWithTarget:
				skinVoiceType = SkinVoiceManager.VoiceType.Charge;
				break;
			case OrderType.StandYourGround:
				skinVoiceType = SkinVoiceManager.VoiceType.Focus;
				break;
			case OrderType.FollowMe:
				skinVoiceType = SkinVoiceManager.VoiceType.Follow;
				break;
			case OrderType.FollowEntity:
				skinVoiceType = SkinVoiceManager.VoiceType.Follow;
				break;
			case OrderType.Retreat:
				skinVoiceType = SkinVoiceManager.VoiceType.Retreat;
				break;
			case OrderType.AdvanceTenPaces:
				skinVoiceType = SkinVoiceManager.VoiceType.Advance;
				break;
			case OrderType.FallBackTenPaces:
				skinVoiceType = SkinVoiceManager.VoiceType.FallBack;
				break;
			case OrderType.Advance:
				skinVoiceType = SkinVoiceManager.VoiceType.Advance;
				break;
			case OrderType.FallBack:
				skinVoiceType = SkinVoiceManager.VoiceType.FallBack;
				break;
			case OrderType.LookAtEnemy:
				skinVoiceType = SkinVoiceManager.VoiceType.FaceEnemy;
				break;
			case OrderType.LookAtDirection:
				skinVoiceType = SkinVoiceManager.VoiceType.FaceDirection;
				break;
			case OrderType.ArrangementLine:
				skinVoiceType = SkinVoiceManager.VoiceType.FormLine;
				break;
			case OrderType.ArrangementCloseOrder:
				skinVoiceType = SkinVoiceManager.VoiceType.FormShieldWall;
				break;
			case OrderType.ArrangementLoose:
				skinVoiceType = SkinVoiceManager.VoiceType.FormLoose;
				break;
			case OrderType.ArrangementCircular:
				skinVoiceType = SkinVoiceManager.VoiceType.FormCircle;
				break;
			case OrderType.ArrangementSchiltron:
				skinVoiceType = SkinVoiceManager.VoiceType.FormSkein;
				break;
			case OrderType.ArrangementVee:
				skinVoiceType = SkinVoiceManager.VoiceType.FormSkein;
				break;
			case OrderType.ArrangementColumn:
				skinVoiceType = SkinVoiceManager.VoiceType.FormColumn;
				break;
			case OrderType.ArrangementScatter:
				skinVoiceType = SkinVoiceManager.VoiceType.FormScatter;
				break;
			case OrderType.FormCustom:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.FormDeep:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.FormWide:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.FormWider:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.CohesionHigh:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.CohesionMedium:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.CohesionLow:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.HoldFire:
				skinVoiceType = SkinVoiceManager.VoiceType.HoldFire;
				break;
			case OrderType.FireAtWill:
				skinVoiceType = SkinVoiceManager.VoiceType.FireAtWill;
				break;
			case OrderType.RideFree:
				skinVoiceType = SkinVoiceManager.VoiceType.Charge;
				break;
			case OrderType.Mount:
				skinVoiceType = SkinVoiceManager.VoiceType.Mount;
				break;
			case OrderType.Dismount:
				skinVoiceType = SkinVoiceManager.VoiceType.Dismount;
				break;
			case OrderType.AIControlOn:
				skinVoiceType = SkinVoiceManager.VoiceType.Follow;
				break;
			case OrderType.AIControlOff:
				skinVoiceType = SkinVoiceManager.VoiceType.Stop;
				break;
			case OrderType.Transfer:
				skinVoiceType = SkinVoiceManager.VoiceType.Move;
				break;
			case OrderType.Use:
				skinVoiceType = SkinVoiceManager.VoiceType.Advance;
				break;
			case OrderType.AttackEntity:
				skinVoiceType = SkinVoiceManager.VoiceType.AttackGate;
				break;
			case OrderType.PointDefence:
				skinVoiceType = SkinVoiceManager.VoiceType.FormLine;
				break;
			case OrderType.Count:
				skinVoiceType = SkinVoiceManager.VoiceType.Idle;
				break;
			default:
				skinVoiceType = SkinVoiceManager.VoiceType.Idle;
				break;
			}
			if (!true)
			{
			}
			return skinVoiceType;
		}

		// Token: 0x04000B92 RID: 2962
		private OrderController _playerOrderController;

		// Token: 0x04000B93 RID: 2963
		private bool _battleEnded;

		// Token: 0x04000B94 RID: 2964
		private bool _deploymentFinished;
	}
}
