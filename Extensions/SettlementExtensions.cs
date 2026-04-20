using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TOR_Core.CampaignMechanics.Assimilation;
using TOR_Core.CampaignMechanics.RegimentsOfRenown;
using TOR_Core.CampaignMechanics.TORCustomSettlement;

namespace TOR_Core.Extensions
{
	// Token: 0x0200017F RID: 383
	public static class SettlementExtensions
	{
		// Token: 0x06000B13 RID: 2835 RVA: 0x0006BD38 File Offset: 0x00069F38
		public static CultureObject OriginalCulture(this Settlement settlement)
		{
			return AssimilationCampaignBehavior.GetOriginalCultureForSettlement(settlement);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0006BD50 File Offset: 0x00069F50
		public static bool IsBloodKeep(this Settlement settlement)
		{
			bool flag = settlement != null;
			return flag && settlement.StringId == "castle_BK1";
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0006BD80 File Offset: 0x00069F80
		public static bool IsRoRSettlement(this Settlement settlement)
		{
			return RORManager.GetTemplateFor(settlement.StringId) != null;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x0006BDA0 File Offset: 0x00069FA0
		public static RORSettlementTemplate GetRoRTemplate(this Settlement settlement)
		{
			return RORManager.GetTemplateFor(settlement.StringId);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0006BDC0 File Offset: 0x00069FC0
		public static bool IsBretonnianMajorSettlement(this Settlement settlement)
		{
			bool isVillage = settlement.IsVillage;
			bool flag;
			if (isVillage)
			{
				flag = false;
			}
			else
			{
				bool flag2 = settlement.IsCastle || settlement.IsTown;
				if (flag2)
				{
					string text = settlement.StringId.Substring(settlement.StringId.Length - 3, 3);
					bool flag3 = text.Contains("MS");
					if (flag3)
					{
						return true;
					}
					bool flag4 = text.Contains("PA");
					if (flag4)
					{
						return true;
					}
					bool flag5 = text.Contains("MO");
					if (flag5)
					{
						return true;
					}
					bool flag6 = text.Contains("BA");
					if (flag6)
					{
						return true;
					}
					bool flag7 = text.Contains("BL");
					if (flag7)
					{
						return true;
					}
					bool flag8 = text.Contains("AQ");
					if (flag8)
					{
						return true;
					}
					bool flag9 = text.Contains("BE");
					if (flag9)
					{
						return true;
					}
					bool flag10 = text.Contains("CC");
					if (flag10)
					{
						return true;
					}
					bool flag11 = text.Contains("QU");
					if (flag11)
					{
						return true;
					}
					bool flag12 = text.Contains("GX");
					if (flag12)
					{
						return true;
					}
					bool flag13 = text.Contains("LY");
					if (flag13)
					{
						return true;
					}
					bool flag14 = text.Contains("LA");
					if (flag14)
					{
						return true;
					}
					bool flag15 = text.Contains("CO");
					if (flag15)
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x0006BF40 File Offset: 0x0006A140
		public static bool IsTorLithanel(this Settlement settlement)
		{
			bool flag = !settlement.IsTown;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = settlement.Owner.Culture.StringId != "eonir";
				flag2 = !flag3 && settlement.StringId.Contains("town_LL1");
			}
			return flag2;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x0006BF98 File Offset: 0x0006A198
		public static bool IsDwarfKarak(this Settlement settlement)
		{
			bool flag = !settlement.IsTown;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = settlement.Owner.Culture.StringId != "sturgia";
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					string text = settlement.StringId.Substring(settlement.StringId.Length - 3, 3);
					bool flag4 = text.Contains("ZH");
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = text.Contains("KK");
						if (flag5)
						{
							flag2 = true;
						}
						else
						{
							bool flag6 = text.Contains("AN");
							if (flag6)
							{
								flag2 = true;
							}
							else
							{
								bool flag7 = text.Contains("KG");
								if (flag7)
								{
									flag2 = true;
								}
								else
								{
									bool flag8 = text.Contains("KH");
									if (flag8)
									{
										flag2 = true;
									}
									else
									{
										bool flag9 = text.Contains("KF");
										if (flag9)
										{
											flag2 = true;
										}
										else
										{
											bool flag10 = text.Contains("EZ");
											if (flag10)
											{
												flag2 = true;
											}
											else
											{
												bool flag11 = text.Contains("KI");
												if (flag11)
												{
													flag2 = true;
												}
												else
												{
													bool flag12 = text.Contains("ZI");
													if (flag12)
													{
														flag2 = true;
													}
													else
													{
														bool flag13 = text.Contains("NO");
														if (flag13)
														{
															flag2 = true;
														}
														else
														{
															bool flag14 = text.Contains("AZ");
															flag2 = flag14;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0006C0F4 File Offset: 0x0006A2F4
		public static bool IsGreenskinCamp(this Settlement settlement)
		{
			bool flag = !settlement.IsTown && !settlement.IsCastle;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				string text = settlement.StringId.Substring(settlement.StringId.Length - 3, 3);
				bool flag3 = settlement.Owner.Culture.StringId != "aserai";
				if (flag3)
				{
					flag2 = false;
				}
				else
				{
					bool flag4 = text.Contains("MC");
					if (flag4)
					{
						flag2 = true;
					}
					else
					{
						bool flag5 = text.Contains("BX");
						if (flag5)
						{
							flag2 = true;
						}
						else
						{
							bool flag6 = text.Contains("BZ");
							if (flag6)
							{
								flag2 = true;
							}
							else
							{
								bool flag7 = text.Contains("SM");
								if (flag7)
								{
									flag2 = true;
								}
								else
								{
									bool flag8 = text.Contains("BS");
									if (flag8)
									{
										flag2 = true;
									}
									else
									{
										bool flag9 = text.Contains("DG");
										if (flag9)
										{
											flag2 = true;
										}
										else
										{
											bool flag10 = text.Contains("RE");
											if (flag10)
											{
												flag2 = true;
											}
											else
											{
												bool flag11 = text.Contains("IT");
												if (flag11)
												{
													flag2 = true;
												}
												else
												{
													bool flag12 = text.Contains("CE");
													if (flag12)
													{
														flag2 = true;
													}
													else
													{
														bool flag13 = text.Contains("NS");
														if (flag13)
														{
															flag2 = true;
														}
														else
														{
															bool flag14 = text.Contains("RZ");
															if (flag14)
															{
																flag2 = true;
															}
															else
															{
																bool flag15 = text.Contains("BP");
																flag2 = flag15;
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0006C274 File Offset: 0x0006A474
		public static bool IsOakOfTheAges(this Settlement settlement)
		{
			return settlement.SettlementComponent is OakOfAgesComponent;
		}
	}
}
