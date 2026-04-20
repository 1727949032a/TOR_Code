using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ObjectSystem;
using TOR_Core.Extensions;

namespace TOR_Core.CampaignMechanics
{
	// Token: 0x020001AA RID: 426
	public class TORRecruitmentHelpers
	{
		// Token: 0x06000C97 RID: 3223 RVA: 0x0007721C File Offset: 0x0007541C
		public static CharacterObject GetMousillonEquivalent(CharacterObject bretonnianTroop)
		{
			bool isHero = bretonnianTroop.IsHero;
			CharacterObject characterObject;
			if (isHero)
			{
				characterObject = null;
			}
			else
			{
				bool flag = !bretonnianTroop.IsEliteTroop();
				if (flag)
				{
					bool flag2 = bretonnianTroop.StringId.Contains("warden") || bretonnianTroop.StringId.Contains("foot_squire");
					if (flag2)
					{
						characterObject = null;
					}
					else
					{
						string text = bretonnianTroop.StringId.Substring(7);
						string text2 = "tor_m_" + text;
						CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(text2);
						characterObject = @object;
					}
				}
				else
				{
					string text3 = "";
					string stringId = bretonnianTroop.StringId;
					string text4 = stringId;
					if (!(text4 == "tor_br_noble"))
					{
						if (!(text4 == "tor_br_knight_errant"))
						{
							if (!(text4 == "tor_br_realm_knight"))
							{
								if (!(text4 == "tor_br_quest_knight"))
								{
									if (text4 == "tor_br_grail_knight")
									{
										text3 = "tor_m_knight_of_the_black_grail";
									}
								}
								else
								{
									text3 = "tor_m_doomed_questing_knight";
								}
							}
							else
							{
								text3 = "tor_m_knight_of_misfortune";
							}
						}
						else
						{
							text3 = "tor_m_outcast_errant";
						}
					}
					else
					{
						text3 = "tor_m_illfated_squire";
					}
					bool flag3 = text3 == "";
					if (flag3)
					{
						characterObject = null;
					}
					else
					{
						CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>(text3);
						characterObject = object2;
					}
				}
			}
			return characterObject;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00077358 File Offset: 0x00075558
		public static CharacterObject GetBretonnianEquivalent(CharacterObject mousillonTroop)
		{
			bool isHero = mousillonTroop.IsHero;
			CharacterObject characterObject;
			if (isHero)
			{
				characterObject = null;
			}
			else
			{
				bool flag = !mousillonTroop.IsEliteTroop();
				if (flag)
				{
					string text = mousillonTroop.StringId.Substring(7);
					string text2 = "tor_br_" + text;
					CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(text2);
					characterObject = @object;
				}
				else
				{
					string text3 = "";
					string stringId = mousillonTroop.StringId;
					string text4 = stringId;
					if (!(text4 == "tor_m_illfated_squire"))
					{
						if (!(text4 == "tor_m_outcast_errant"))
						{
							if (!(text4 == "tor_br_realm_knight"))
							{
								if (!(text4 == "tor_br_quest_knight"))
								{
									if (text4 == "tor_br_grail_knight")
									{
										text3 = "tor_m_knight_of_the_black_grail";
									}
								}
								else
								{
									text3 = "tor_m_doomed_questing_knight";
								}
							}
							else
							{
								text3 = "tor_m_knight_of_misfortune";
							}
						}
						else
						{
							text3 = "tor_br_knight_errant";
						}
					}
					else
					{
						text3 = "tor_br_noble";
					}
					bool flag2 = text3 == "";
					if (flag2)
					{
						characterObject = null;
					}
					else
					{
						CharacterObject object2 = MBObjectManager.Instance.GetObject<CharacterObject>(text3);
						characterObject = object2;
					}
				}
			}
			return characterObject;
		}
	}
}
