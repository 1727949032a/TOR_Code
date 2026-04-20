using System;
using psai.net;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001A1 RID: 417
	public class TORCampaignMusicHandler : IMusicHandler
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00072FD8 File Offset: 0x000711D8
		public bool IsPausable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00072FDB File Offset: 0x000711DB
		private TORCampaignMusicHandler()
		{
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00072FE8 File Offset: 0x000711E8
		public static void Create()
		{
			TORCampaignMusicHandler torcampaignMusicHandler = new TORCampaignMusicHandler();
			MBMusicManager.Current.OnCampaignMusicHandlerInit(torcampaignMusicHandler);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00073008 File Offset: 0x00071208
		public void OnUpdated(float dt)
		{
			this.CheckMusicMode();
			this.TickCampaignMusic(dt);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0007301C File Offset: 0x0007121C
		private void TickCampaignMusic(float dt)
		{
			bool flag = PsaiCore.Instance.GetPsaiInfo().psaiState == PsaiState.playing;
			bool flag2 = this._restTimer <= 0f;
			if (flag2)
			{
				this._restTimer += dt;
				bool flag3 = this._restTimer > 0f;
				if (flag3)
				{
					this.StartTheme(this.GetThemeId());
				}
			}
			else
			{
				bool flag4 = !flag;
				if (flag4)
				{
					MBMusicManager.Current.ForceStopThemeWithFadeOut();
					this._restTimer = -(30f + MBRandom.RandomFloat * 60f);
				}
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000730B6 File Offset: 0x000712B6
		private void StartTheme(int themeId)
		{
			PsaiCore.Instance.HoldCurrentIntensity(true);
			PsaiCore.Instance.TriggerMusicTheme(themeId, 0f);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000730D8 File Offset: 0x000712D8
		private int GetThemeId()
		{
			CultureObject nearbyCulture = this.GetNearbyCulture();
			string stringId = nearbyCulture.StringId;
			if (!true)
			{
			}
			int num;
			if (!(stringId == "battania"))
			{
				if (!(stringId == "eonir"))
				{
					if (!(stringId == "khuzait"))
					{
						if (!(stringId == "vlandia"))
						{
							if (!(stringId == "empire"))
							{
								num = 505;
							}
							else
							{
								num = 505;
							}
						}
						else
						{
							num = 504;
						}
					}
					else
					{
						num = 503;
					}
				}
				else
				{
					num = 502;
				}
			}
			else
			{
				num = 502;
			}
			if (!true)
			{
			}
			return num;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00073174 File Offset: 0x00071374
		private void CheckMusicMode()
		{
			bool flag = MBMusicManager.Current.CurrentMode != MusicMode.Campaign;
			if (flag)
			{
				MBMusicManager.Current.ActivateCampaignMode();
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x000731A4 File Offset: 0x000713A4
		private CultureObject GetNearbyCulture()
		{
			CultureObject cultureObject = null;
			float num = float.MaxValue;
			foreach (Settlement settlement in Campaign.Current.Settlements)
			{
				bool flag = settlement.IsTown || settlement.IsVillage;
				if (flag)
				{
					float num2 = settlement.Position.DistanceSquared(MobileParty.MainParty.Position);
					bool isVillage = settlement.IsVillage;
					if (isVillage)
					{
						num2 *= 1.05f;
					}
					bool flag2 = num > num2;
					if (flag2)
					{
						cultureObject = settlement.Culture;
						num = num2;
					}
				}
			}
			return cultureObject;
		}

		// Token: 0x04000870 RID: 2160
		private const float MinRestDurationInSeconds = 30f;

		// Token: 0x04000871 RID: 2161
		private const float MaxRestDurationInSeconds = 60f;

		// Token: 0x04000872 RID: 2162
		private float _restTimer;

		// Token: 0x04000873 RID: 2163
		private const int ElvesThemeId = 502;

		// Token: 0x04000874 RID: 2164
		private const int VampireThemeId = 503;

		// Token: 0x04000875 RID: 2165
		private const int BretonniaThemeId = 504;

		// Token: 0x04000876 RID: 2166
		private const int EmpireThemeId = 505;
	}
}
