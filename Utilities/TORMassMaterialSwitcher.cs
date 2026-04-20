using System;
using System.Collections.Generic;
using TaleWorlds.Engine;

namespace TOR_Core.Utilities
{
	// Token: 0x0200004C RID: 76
	public class TORMassMaterialSwitcher : ScriptComponentBehavior
	{
		// Token: 0x060001A3 RID: 419 RVA: 0x00007E54 File Offset: 0x00006054
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			bool flag = variableName == "SwitchAll";
			if (flag)
			{
				this.DoSwap();
			}
			bool flag2 = variableName == "Reverse";
			if (flag2)
			{
				this.DoReverse();
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007E98 File Offset: 0x00006098
		private void DoReverse()
		{
			bool flag = this.SourceMaterial == null || this.TargetMaterial == null;
			if (!flag)
			{
				Material sourceMaterial = this.SourceMaterial;
				Material targetMaterial = this.TargetMaterial;
				this.SourceMaterial = targetMaterial;
				this.TargetMaterial = sourceMaterial;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007EE8 File Offset: 0x000060E8
		private void DoSwap()
		{
			bool flag = this.SourceMaterial == null || this.TargetMaterial == null;
			if (!flag)
			{
				List<GameEntity> list = new List<GameEntity>();
				base.Scene.GetEntities(ref list);
				bool flag2 = list.Count > 0;
				if (flag2)
				{
					foreach (GameEntity gameEntity in list)
					{
						for (int i = 0; i < gameEntity.MultiMeshComponentCount; i++)
						{
							MetaMesh metaMesh = gameEntity.GetMetaMesh(i);
							bool flag3 = metaMesh != null;
							if (flag3)
							{
								for (int j = 0; j < metaMesh.MeshCount; j++)
								{
									Mesh meshAtIndex = metaMesh.GetMeshAtIndex(j);
									Material material = meshAtIndex.GetMaterial();
									bool flag4 = material == this.SourceMaterial || (this.UseMaterialNamePatternMatching && material.Name.Contains(this.SourceMaterial.Name));
									if (flag4)
									{
										meshAtIndex.SetMaterial(this.TargetMaterial);
										meshAtIndex.SetVectorArgument2((float)this.TextureScale, (float)this.TextureScale, 0f, 0f);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00008078 File Offset: 0x00006278
		protected override bool IsOnlyVisual()
		{
			return true;
		}

		// Token: 0x04000090 RID: 144
		public Material SourceMaterial;

		// Token: 0x04000091 RID: 145
		public Material TargetMaterial;

		// Token: 0x04000092 RID: 146
		public bool UseMaterialNamePatternMatching;

		// Token: 0x04000093 RID: 147
		public int TextureScale;

		// Token: 0x04000094 RID: 148
		public SimpleButton Reverse;

		// Token: 0x04000095 RID: 149
		public SimpleButton SwitchAll;
	}
}
