using UnityEngine;

namespace HierarchyColor.Categories
{
    /// <summary>
    /// メッシュカテゴリ
    /// SkinnedMeshRendererまたはMeshRendererを持つオブジェクト
    /// </summary>
    public class MeshCategory : IHierarchyCategory
    {
        public string Name => "Mesh";
        
        // ボーンより低い優先度
        public int Priority => 30;
        
        // グリーン
        public Color IconColor => new Color(0.188f, 0.82f, 0.345f, 1f); // #30D158

        public bool Matches(GameObject gameObject)
        {
            if (gameObject == null)
                return false;

            return gameObject.GetComponent<SkinnedMeshRenderer>() != null ||
                   gameObject.GetComponent<MeshRenderer>() != null;
        }
    }
}
