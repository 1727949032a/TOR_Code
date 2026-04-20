using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View;
using TOR_Core.Extensions.ExtendedInfoSystem;

namespace TOR_Core.Extensions
{
	// Token: 0x02000171 RID: 369
	public static class BannerExtensions
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x000669CC File Offset: 0x00064BCC
		public static string GetBannerImageResource(this Banner banner)
		{
			return ExtendedInfoManager.GetBannerImageResource(banner);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x000669E4 File Offset: 0x00064BE4
		public static void AddBannerImageResource(this BannerVisual visual, ref MetaMesh metaMesh, string resourceName)
		{
			Texture fromResource = Texture.GetFromResource(resourceName);
			bool flag = fromResource == null || !fromResource.IsValid;
			if (!flag)
			{
				Material material = Material.GetFromResource("faction_banner_expo_mat").CreateCopy();
				material.SetTexture(Material.MBTextureType.DiffuseMap, fromResource);
				material.SetTexture(Material.MBTextureType.DiffuseMap2, fromResource);
				bool flag2 = material == null || !material.IsValid;
				if (!flag2)
				{
					metaMesh.GetMeshAtIndex(metaMesh.MeshCount - 1).ClearMesh();
					BannerData bannerData = visual.Banner.BannerDataList.Last<BannerData>();
					Mesh mesh = Mesh.CreateMeshWithMaterial(material);
					Vec3 vec = new Vec3(-0.5f, -0.5f, 0f, -1f);
					Vec3 vec2 = new Vec3(0.5f, -0.5f, 0f, -1f);
					Vec3 vec3 = new Vec3(0.5f, 0.5f, 0f, -1f);
					Vec3 vec4 = new Vec3(-0.5f, 0.5f, 0f, -1f);
					Vec3 vec5 = new Vec3(0f, 0f, 1f, -1f);
					Vec2 vec6 = new Vec2(0f, 0f);
					Vec2 vec7 = new Vec2(1f, 0f);
					Vec2 vec8 = new Vec2(1f, 1f);
					Vec2 vec9 = new Vec2(0f, 1f);
					UIntPtr uintPtr = mesh.LockEditDataWrite();
					int num = mesh.AddFaceCorner(vec, vec5, vec6, uint.MaxValue, uintPtr);
					int num2 = mesh.AddFaceCorner(vec2, vec5, vec7, uint.MaxValue, uintPtr);
					int num3 = mesh.AddFaceCorner(vec3, vec5, vec8, uint.MaxValue, uintPtr);
					int num4 = mesh.AddFaceCorner(vec4, vec5, vec9, uint.MaxValue, uintPtr);
					mesh.AddFace(num, num2, num3, uintPtr);
					mesh.AddFace(num3, num4, num, uintPtr);
					mesh.UnlockEditDataWrite(uintPtr);
					MatrixFrame meshMatrix = BannerVisual.GetMeshMatrix(ref mesh, bannerData.Position.x, bannerData.Position.y, bannerData.Size.x, bannerData.Size.y, bannerData.Mirror, bannerData.RotationValue * 2f * 3.1415927f, (float)metaMesh.MeshCount);
					mesh.SetLocalFrame(meshMatrix);
					metaMesh.AddMesh(mesh);
				}
			}
		}
	}
}
